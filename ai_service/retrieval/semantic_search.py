from database.models import SearchResult
from database.vector_store import VectorStore
from rag.rag_config import RagSettings, get_rag_settings
from retrieval.query_embedding import prepare_question
from retrieval.reranker import rerank


def retrieve_relevant_chunks(
    question: str,
    store: VectorStore | None = None,
    settings: RagSettings | None = None,) -> list[SearchResult]:
    """The most relevant chunks for a question, best first. Empty if nothing is relevant enough."""
    settings = settings or get_rag_settings()
    store = store or VectorStore()
    cleaned = prepare_question(question, settings)

    if settings.rag_rerank_enabled:
        candidates = store.search(cleaned, settings.rag_rerank_candidates, settings.rag_min_score)
        return rerank(cleaned, candidates, settings.rag_top_k)

    return store.search(cleaned, settings.rag_top_k, settings.rag_min_score)