import json
import os
import threading
from datetime import datetime, timezone
from pathlib import Path
from typing import Protocol
from uuid import UUID

from pydantic import BaseModel, Field


def utcnow() -> datetime:
    return datetime.now(timezone.utc)


class DocumentRecord(BaseModel):
    """Metadata of one uploaded document. The text itself lives as chunks in the vector DB."""

    id: UUID
    filename: str
    file_type: str
    source: str
    size_bytes: int
    content_hash: str
    page_count: int
    chunk_count: int
    uploaded_at: datetime = Field(default_factory=utcnow)
    updated_at: datetime = Field(default_factory=utcnow)


class DocumentRepository(Protocol):
    def list_all(self) -> list[DocumentRecord]: ...
    def get(self, document_id: UUID) -> DocumentRecord | None: ...
    def find_by_hash(self, content_hash: str) -> DocumentRecord | None: ...
    def add(self, record: DocumentRecord) -> None: ...
    def update(self, record: DocumentRecord) -> None: ...
    def delete(self, document_id: UUID) -> bool: ...


class JsonDocumentRepository:
    """Keeps the metadata in a JSON file"""

    def __init__(self, path: Path):
        self._path = path
        self._lock = threading.Lock()
        path.parent.mkdir(parents=True, exist_ok=True)

    def list_all(self) -> list[DocumentRecord]:
        with self._lock:
            records = list(self._load().values())
        return sorted(records, key=lambda r: r.uploaded_at, reverse=True)

    def get(self, document_id: UUID) -> DocumentRecord | None:
        with self._lock:
            return self._load().get(str(document_id))

    def find_by_hash(self, content_hash: str) -> DocumentRecord | None:
        with self._lock:
            return next((r for r in self._load().values() if r.content_hash == content_hash), None)

    def add(self, record: DocumentRecord) -> None:
        self.update(record)

    def update(self, record: DocumentRecord) -> None:
        with self._lock:
            records = self._load()
            records[str(record.id)] = record
            self._save(records)

    def delete(self, document_id: UUID) -> bool:
        with self._lock:
            records = self._load()
            removed = records.pop(str(document_id), None) is not None
            if removed:
                self._save(records)
            return removed

    def _load(self) -> dict[str, DocumentRecord]:
        if not self._path.exists():
            return {}
        items = json.loads(self._path.read_text(encoding="utf-8"))
        return {item["id"]: DocumentRecord.model_validate(item) for item in items}

    def _save(self, records: dict[str, DocumentRecord]) -> None:
        payload = [json.loads(r.model_dump_json()) for r in records.values()]
        temp = self._path.with_suffix(".tmp")
        temp.write_text(json.dumps(payload, indent=2), encoding="utf-8")
        os.replace(temp, self._path)  # the file is never left half-written
