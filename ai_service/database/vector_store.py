"""The public interface of part 2. Parts 1 and 3 only need this class."""
from uuid import UUID

import numpy as np
import psycopg

from database.connection import connect
from database.models import SearchResult, StoredDocument
from database.vector_repository import VectorRepository
from embeddings.embedding_service import EmbeddingService, get_embedding_service
from errors import IndexingError


class VectorStore:
    def __init__(self, embeddings: EmbeddingService | None = None, database_url: str | None = None):
        self.embeddings = embeddings or get_embedding_service()
        self.database_url = database_url

    # ---- for part 1 (documents) ----

    def index_document(self, document_id: UUID, chunks: list, source: str | None = None) -> int:
        """Adds a document, or replaces all its chunks if it is already indexed."""
        if not chunks:
            raise IndexingError("There are no chunks to index.")
        if any(chunk.document_id != document_id for chunk in chunks):
            raise IndexingError("All chunks must belong to the same document.")
        # embed before touching the database, so a model failure changes nothing
        vectors = self._embed([chunk.content for chunk in chunks])

        def work(repository):
            self._save_document(repository, chunks[0], source)
            repository.delete_chunks(document_id)
            for chunk, vector in zip(chunks, vectors):
                repository.upsert_chunk(chunk, vector, self.embeddings.model_name)
            return len(chunks)

        return self._run(work)

    def save_embedding(self, chunk, source: str | None = None) -> UUID:
        vector = self._embed([chunk.content])[0]

        def work(repository):
            self._save_document(repository, chunk, source)
            return repository.upsert_chunk(chunk, vector, self.embeddings.model_name)

        return self._run(work)

    def update_embedding(self, chunk_id: UUID, content: str | None = None) -> bool:
        """Recomputes a chunk's vector, optionally with new text. False if the chunk does not exist."""

        def work(repository):
            current = repository.get_chunk_content(chunk_id)
            if current is None:
                return False
            text = current if content is None else content
            repository.update_chunk(chunk_id, text, self._embed([text])[0], self.embeddings.model_name)
            return True

        return self._run(work)

    def delete_embeddings(self, document_id: UUID) -> bool:
        """Removes the document and all its chunks. False if it was not indexed."""
        return self._run(lambda repository: repository.delete_document(document_id))

    def list_documents(self) -> list[StoredDocument]:
        return self._run(lambda repository: repository.list_documents())

    # ---- for part 3 (retrieval) ----

    def search(self, question: str, top_k: int = 5, min_score: float = 0.0) -> list[SearchResult]:
        if not question.strip() or top_k < 1:
            return []
        vector = np.asarray(self.embeddings.embed_query(question), dtype=np.float32)
        return self._run(
            lambda repository: repository.search(vector, self.embeddings.model_name, top_k, min_score)
        )

    # ---- helpers ----

    def _embed(self, texts: list[str]) -> list:
        try:
            return [np.asarray(v, dtype=np.float32) for v in self.embeddings.embed_passages(texts)]
        except Exception as exc:
            raise IndexingError(f"Embedding failed: {exc}") from exc

    @staticmethod
    def _save_document(repository, chunk, source):
        repository.upsert_document(
            chunk.document_id,
            chunk.metadata.get("filename", "unknown"),
            chunk.metadata.get("file_type", ""),
            source,
        )

    def _run(self, work):
        try:
            with connect(self.database_url) as connection:
                return work(VectorRepository(connection))
        except psycopg.Error as exc:
            raise IndexingError(f"Database error: {exc}") from exc