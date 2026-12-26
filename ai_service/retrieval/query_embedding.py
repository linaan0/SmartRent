from embeddings.embedding_service import get_embedding_service
from rag.rag_config import RagSettings, get_rag_settings


def prepare_question(question: str, settings: RagSettings | None = None) -> str:
    settings = settings or get_rag_settings()
    cleaned = " ".join((question or "").split())
    if not cleaned:
        raise ValueError("The question is empty.")
    if len(cleaned) > settings.rag_max_question_chars:
        raise ValueError(f"The question is longer than {settings.rag_max_question_chars} characters.")
    return cleaned


def embed_question(question: str):
    return get_embedding_service().embed_query(prepare_question(question))