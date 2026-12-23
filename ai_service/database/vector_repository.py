"""SQL only. Each method runs inside the connection (transaction) it is given."""
from uuid import UUID, uuid4

from psycopg.types.json import Jsonb

from database.models import SearchResult, StoredDocument


class VectorRepository:
    def __init__(self, connection):
        self.connection = connection

    def upsert_document(self, document_id: UUID, filename: str, file_type: str, source: str | None) -> None:
        self.connection.execute(
            "INSERT INTO documents (id, filename, file_type, source) VALUES (%s, %s, %s, %s) "
            "ON CONFLICT (id) DO UPDATE SET filename = EXCLUDED.filename, file_type = EXCLUDED.file_type, "
            "source = COALESCE(EXCLUDED.source, documents.source), updated_at = now()",
            (document_id, filename, file_type, source),
        )

    def upsert_chunk(self, chunk, embedding, model: str) -> UUID:
        return self.connection.execute(
            "INSERT INTO document_chunks "
            "(id, document_id, chunk_index, content, embedding, embedding_model, metadata) "
            "VALUES (%s, %s, %s, %s, %s, %s, %s) "
            "ON CONFLICT (document_id, chunk_index) DO UPDATE SET content = EXCLUDED.content, "
            "embedding = EXCLUDED.embedding, embedding_model = EXCLUDED.embedding_model, "
            "metadata = EXCLUDED.metadata "
            "RETURNING id",
            (uuid4(), chunk.document_id, chunk.chunk_index, chunk.content, embedding, model,
             Jsonb(chunk.metadata)),
        ).fetchone()[0]

    def delete_chunks(self, document_id: UUID) -> int:
        return self.connection.execute(
            "DELETE FROM document_chunks WHERE document_id = %s", (document_id,)
        ).rowcount

    def delete_document(self, document_id: UUID) -> bool:
        # the chunks go with it (ON DELETE CASCADE)
        return self.connection.execute("DELETE FROM documents WHERE id = %s", (document_id,)).rowcount > 0

    def get_chunk_content(self, chunk_id: UUID) -> str | None:
        row = self.connection.execute(
            "SELECT content FROM document_chunks WHERE id = %s FOR UPDATE", (chunk_id,)
        ).fetchone()
        return row[0] if row else None

    def update_chunk(self, chunk_id: UUID, content: str, embedding, model: str) -> None:
        self.connection.execute(
            "UPDATE document_chunks SET content = %s, embedding = %s, embedding_model = %s WHERE id = %s",
            (content, embedding, model, chunk_id),
        )

    def list_documents(self) -> list[StoredDocument]:
        rows = self.connection.execute(
            "SELECT d.id, d.filename, d.file_type, d.source, count(c.id) FROM documents d "
            "LEFT JOIN document_chunks c ON c.document_id = d.id "
            "GROUP BY d.id ORDER BY d.created_at"
        ).fetchall()
        return [StoredDocument(*row) for row in rows]

    def search(self, embedding, model: str, top_k: int, min_score: float) -> list[SearchResult]:
        # <=> is cosine distance. Only vectors made by the same model are comparable.
        rows = self.connection.execute(
            "SELECT id, document_id, content, metadata, 1 - (embedding <=> %(q)s) FROM document_chunks "
            "WHERE embedding_model = %(model)s ORDER BY embedding <=> %(q)s LIMIT %(k)s",
            {"q": embedding, "model": model, "k": top_k},
        ).fetchall()
        return [SearchResult(*row) for row in rows if row[4] >= min_score]