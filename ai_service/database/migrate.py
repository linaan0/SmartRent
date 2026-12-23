"""Creates the tables. Run from ai_service:  python -m database.migrate"""
from pathlib import Path

import psycopg

from embeddings.embedding_config import get_embedding_settings

MIGRATIONS = Path(__file__).resolve().parent.parent / "migrations"


def migrate(database_url: str | None = None, dimension: int | None = None) -> list[str]:
    settings = get_embedding_settings()
    dimension = dimension or settings.embedding_dimension
    applied = []
    with psycopg.connect(database_url or settings.database_url) as connection:
        connection.execute("CREATE TABLE IF NOT EXISTS schema_migrations (name TEXT PRIMARY KEY)")
        done = {row[0] for row in connection.execute("SELECT name FROM schema_migrations")}
        for path in sorted(MIGRATIONS.glob("*.sql")):
            if path.name in done:
                continue
            connection.execute(path.read_text(encoding="utf-8").format(dimension=int(dimension)))
            connection.execute("INSERT INTO schema_migrations (name) VALUES (%s)", (path.name,))
            applied.append(path.name)

        column = connection.execute(
            "SELECT atttypmod FROM pg_attribute "
            "WHERE attrelid = 'document_chunks'::regclass AND attname = 'embedding'"
        ).fetchone()[0]
        if column != dimension:
            raise RuntimeError(f"The table has VECTOR({column}) but EMBEDDING_DIMENSION is {dimension}.")
    return applied


if __name__ == "__main__":
    print("Applied:", migrate() or "nothing, already up to date")