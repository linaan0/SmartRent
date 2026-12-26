from functools import lru_cache

from pydantic_settings import BaseSettings, SettingsConfigDict


class RagSettings(BaseSettings):

    model_config = SettingsConfigDict(env_file=".env", extra="ignore")

    # --- retrieval ---
    rag_top_k: int = 5
    # chunks with a lower cosine similarity are not used. Tune it with real questions
    rag_min_score: float = 0.45
    rag_max_question_chars: int = 1000
    # reranking is optional; it fetches more chunks and keeps the best rag_top_k
    rag_rerank_enabled: bool = False
    rag_rerank_candidates: int = 15
    # the context that goes to the LLM is cut at this size (characters)
    rag_max_context_chars: int = 6000

    # --- LLM (Ollama by default, runs locally and is free) ---
    llm_provider: str = "ollama"
    ollama_base_url: str = "http://localhost:11434"
    ollama_model: str = "llama3.1"
    llm_temperature: float = 0.1
    # CPU only machines are slow, so the timeout is generous
    llm_timeout_seconds: int = 300
    llm_num_ctx: int = 4096


@lru_cache
def get_rag_settings() -> RagSettings:
    return RagSettings()