from dataclasses import dataclass, field
from typing import Any
from uuid import UUID


@dataclass(frozen=True)
class StoredDocument:
    id: UUID
    filename: str
    file_type: str
    source: str | None
    chunk_count: int


@dataclass(frozen=True)
class SearchResult:
    chunk_id: UUID
    document_id: UUID
    content: str
    metadata: dict[str, Any] = field(default_factory=dict)  # filename, file_type, section, page
    score: float = 0.0  # cosine similarity, higher is better