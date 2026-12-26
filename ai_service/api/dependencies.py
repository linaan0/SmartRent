from functools import lru_cache
from pathlib import Path

from fastapi import Depends

from config import Settings, get_settings
from document_processing.chunk_indexer import ChunkIndexer, LoggingChunkIndexer
from services.document_service import DocumentService
from storage.document_repository import DocumentRepository, JsonDocumentRepository


@lru_cache
def get_repository() -> DocumentRepository:
    return JsonDocumentRepository(Path(get_settings().data_dir) / "documents.json")


@lru_cache
def get_indexer() -> ChunkIndexer:
    if get_settings().indexer == "pgvector":
        from services.pgvector_chunk_indexer import PgVectorChunkIndexer

        return PgVectorChunkIndexer()
    return LoggingChunkIndexer()


def get_document_service(
    repository: DocumentRepository = Depends(get_repository),
    indexer: ChunkIndexer = Depends(get_indexer),
    settings: Settings = Depends(get_settings),
) -> DocumentService:
    return DocumentService(repository, indexer, settings)
