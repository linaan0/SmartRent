from functools import lru_cache
from typing import Literal

from pydantic import model_validator
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_file=".env", extra="ignore")

    jwt_key: str = ""
    jwt_issuer: str = "SmartRent"
    jwt_audience: str = "SmartRentClient"
    auth_required: bool = True
    admin_roles: str = "Admin"

    indexer: Literal["logging", "pgvector"] = "logging"

    min_chunk_chars: int = 40
    chunk_size: int = 800
    chunk_overlap: int = 150
    max_upload_mb: int = 10
    data_dir: str = "data"

    @model_validator(mode="after")
    def _check_chunking(self) -> "Settings":
        if self.chunk_size < 100:
            raise ValueError("CHUNK_SIZE must be at least 100")
        if not 0 <= self.chunk_overlap < self.chunk_size:
            raise ValueError("CHUNK_OVERLAP must be >= 0 and smaller than CHUNK_SIZE")
        return self

    @property
    def admin_role_list(self) -> list[str]:
        return [r.strip() for r in self.admin_roles.split(",") if r.strip()]

    @property
    def max_upload_bytes(self) -> int:
        return self.max_upload_mb * 1024 * 1024


@lru_cache
def get_settings() -> Settings:
    return Settings()
