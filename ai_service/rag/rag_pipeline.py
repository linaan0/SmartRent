from database.models import SearchResult
from database.vector_store import VectorStore
from generation.llm_service import LLMService, get_llm_service
from generation.prompt_template import NO_INFO_ANSWER, build_context
from generation.response_generator import generate_response
from rag.models import RagAnswer, Source
from rag.rag_config import RagSettings, get_rag_settings
from retrieval.semantic_search import retrieve_relevant_chunks

#question -> relevant chunks -> context -> LLM -> answer with sources
class RagPipeline:

    def __init__(
        self,
        store: VectorStore | None = None,
        llm: LLMService | None = None,
        settings: RagSettings | None = None,
    ):
        self.settings = settings or get_rag_settings()
        self._store = store
        self._llm = llm

    @property
    def store(self) -> VectorStore:
        if self._store is None:
            self._store = VectorStore()
        return self._store

    @property
    def llm(self) -> LLMService:
        if self._llm is None:
            self._llm = get_llm_service(self.settings)
        return self._llm

    def answer(self, question: str) -> RagAnswer:
        chunks = retrieve_relevant_chunks(question, self.store, self.settings)

        if not chunks:
            # nothing relevant, so the model is not even asked (it cannot make something up)
            return RagAnswer(answer=NO_INFO_ANSWER, sources=[], has_context=False)

        context = build_context(chunks, self.settings.rag_max_context_chars)
        text = generate_response(question, context, self.llm)

        if text is None:
            return RagAnswer(answer=NO_INFO_ANSWER, sources=[], has_context=False)

        return RagAnswer(answer=text, sources=_to_sources(chunks))


def _to_sources(chunks: list[SearchResult]) -> list[Source]:
    #One source per document page, the best chunk first
    sources: list[Source] = []
    seen: set[tuple] = set()
    for chunk in chunks:
        page = chunk.metadata.get("page")
        key = (chunk.document_id, page)
        if key in seen:
            continue
        seen.add(key)
        sources.append(
            Source(
                document_id=chunk.document_id,
                chunk_id=chunk.chunk_id,
                filename=chunk.metadata.get("filename", "unknown"),
                page=page,
                section=chunk.metadata.get("section"),
                score=round(chunk.score, 4),
            )
        )
    return sources


def ask(question: str) -> RagAnswer:
    return RagPipeline().answer(question)