from typing import TYPE_CHECKING
from uuid import UUID

from document_processing.models import Chunk

if TYPE_CHECKING:
    from database.vector_store import VectorStore


class PgVectorChunkIndexer:
    """Connects the document service to the vector store.
    """

    def __init__(self, store: "VectorStore | None" = None):
        self._store = store

    @property
    def store(self) -> "VectorStore":
        if self._store is None:
            from database.vector_store import VectorStore  # heavy imports (numpy, psycopg)

            self._store = VectorStore()
        return self._store

    def index_chunks(self, document_id: UUID, chunks: list[Chunk], source: str | None = None) -> None:
        self.store.index_document(document_id, chunks, source)

    def delete_document(self, document_id: UUID) -> None:
        self.store.delete_embeddings(document_id)
