from functools import lru_cache

from pydantic_settings import BaseSettings, SettingsConfigDict


class EmbeddingSettings(BaseSettings):
    """Settings for part 2, read from the same .env file as the rest of the service."""

    model_config = SettingsConfigDict(env_file=".env", extra="ignore")

    database_url: str = "postgresql://smartrent:smartrent@localhost:5433/smartrent_rag"
    # multilingual model, so Macedonian questions work. Changing it requires re-indexing.
    embedding_model: str = "intfloat/multilingual-e5-base"
    embedding_dimension: int = 768
    embedding_batch_size: int = 16
    # e5 models expect these prefixes; set both to "" for models that do not
    embedding_query_prefix: str = "query: "
    embedding_passage_prefix: str = "passage: "


@lru_cache
def get_embedding_settings() -> EmbeddingSettings:
    return EmbeddingSettings()