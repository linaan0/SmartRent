import hashlib
from uuid import UUID, uuid4

from config import Settings
from errors import DocumentNotFoundError, DuplicateDocumentError, IndexingError
from document_processing.chunk_indexer import ChunkIndexer
from document_processing.document_loader import process_document
from document_processing.models import Chunk, ProcessedDocument
from document_processing.text_extractor import get_extension
from storage.document_repository import DocumentRecord, DocumentRepository, utcnow

DEFAULT_SOURCE = "manual upload"


class DocumentService:
    def __init__(self, repository: DocumentRepository, indexer: ChunkIndexer, settings: Settings):
        self._repository = repository
        self._indexer = indexer
        self._settings = settings

    def list_all(self) -> list[DocumentRecord]:
        return self._repository.list_all()

    def get(self, document_id: UUID) -> DocumentRecord:
        record = self._repository.get(document_id)
        if record is None:
            raise DocumentNotFoundError(document_id)
        return record

    def preview(self, file_bytes: bytes, filename: str) -> list[Chunk]:
        """Shows the chunks a file would produce, without storing anything."""
        return process_document(file_bytes, filename, uuid4()).chunks

    def upload(self, file_bytes: bytes, filename: str, source: str | None) -> DocumentRecord:
        content_hash = hashlib.sha256(file_bytes).hexdigest()
        existing = self._repository.find_by_hash(content_hash)
        if existing:
            raise DuplicateDocumentError(existing.id)

        document_id = uuid4()
        source = source or DEFAULT_SOURCE
        processed = process_document(file_bytes, filename, document_id)
        self._index(document_id, processed, source)

        record = DocumentRecord(
            id=document_id,
            filename=filename,
            file_type=get_extension(filename).lstrip("."),
            source=source,
            size_bytes=len(file_bytes),
            content_hash=content_hash,
            page_count=processed.page_count,
            chunk_count=len(processed.chunks),
        )
        try:
            self._repository.add(record)
        except Exception:
            self._indexer.delete_document(document_id)  # do not leave chunks without a record
            raise
        return record

    def update(
        self,
        document_id: UUID,
        file_bytes: bytes | None,
        filename: str | None,
        source: str | None,
    ) -> DocumentRecord:
        record = self.get(document_id)

        if file_bytes is not None and filename is not None:
            content_hash = hashlib.sha256(file_bytes).hexdigest()
            duplicate = self._repository.find_by_hash(content_hash)
            if duplicate and duplicate.id != document_id:
                raise DuplicateDocumentError(duplicate.id)

            processed = process_document(file_bytes, filename, document_id)
            self._index(document_id, processed, source or record.source)  # replaces the old chunks
            record.filename = filename
            record.file_type = get_extension(filename).lstrip(".")
            record.size_bytes = len(file_bytes)
            record.content_hash = content_hash
            record.page_count = processed.page_count
            record.chunk_count = len(processed.chunks)

        if source is not None:
            record.source = source
        record.updated_at = utcnow()
        self._repository.update(record)
        return record

    def delete(self, document_id: UUID) -> None:
        self.get(document_id)
        try:
            self._indexer.delete_document(document_id)
        except Exception as exc:
            raise IndexingError("Could not delete the document's embeddings.") from exc
        self._repository.delete(document_id)

    def _index(self, document_id: UUID, processed: ProcessedDocument, source: str) -> None:
        try:
            self._indexer.index_chunks(document_id, processed.chunks, source)
        except Exception as exc:
            raise IndexingError("Could not index the document's chunks.") from exc
