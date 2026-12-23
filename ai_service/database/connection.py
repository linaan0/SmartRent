from contextlib import contextmanager

import psycopg
from pgvector.psycopg import register_vector

from embeddings.embedding_config import get_embedding_settings


@contextmanager
def connect(database_url: str | None = None):
    """One connection, one transaction: commits on success, rolls back on error."""
    with psycopg.connect(database_url or get_embedding_settings().database_url) as connection:
        register_vector(connection)
        yield connection