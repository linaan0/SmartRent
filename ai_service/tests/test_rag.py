from uuid import uuid4

import pytest

from database.models import SearchResult
from generation.llm_service import LLMError, OllamaLLMService
from generation.prompt_template import NO_INFO_ANSWER, NO_INFO_MARKER, build_context, build_messages
from generation.response_generator import generate_response
from rag.rag_config import RagSettings
from rag.rag_pipeline import RagPipeline
from retrieval.query_embedding import prepare_question
from retrieval.reranker import rerank
from retrieval.semantic_search import retrieve_relevant_chunks


def make_result(content, score=0.8, filename="Rules.pdf", page=1, document_id=None):
    return SearchResult(
        chunk_id=uuid4(),
        document_id=document_id or uuid4(),
        content=content,
        metadata={"filename": filename, "page": page},
        score=score,
    )


class FakeStore:
    def __init__(self, results):
        self.results = results
        self.calls = []

    def search(self, question, top_k=5, min_score=0.0):
        self.calls.append((question, top_k, min_score))
        return [r for r in self.results if r.score >= min_score][:top_k]


class FakeLLM:
    def __init__(self, reply):
        self.reply = reply
        self.messages = None

    def chat(self, messages):
        self.messages = messages
        return self.reply


SETTINGS = RagSettings(rag_top_k=3, rag_min_score=0.5)


# question

def test_prepare_question_cleans_whitespace():
    assert prepare_question("  Како   да\nобјавам стан? ", SETTINGS) == "Како да објавам стан?"


def test_prepare_question_rejects_empty_and_too_long():
    with pytest.raises(ValueError):
        prepare_question("   ", SETTINGS)
    with pytest.raises(ValueError):
        prepare_question("а" * 5000, SETTINGS)


#retrieval

def test_retrieve_uses_settings_for_top_k_and_min_score():
    store = FakeStore([make_result("a", 0.9), make_result("b", 0.4)])
    chunks = retrieve_relevant_chunks("прашање", store, SETTINGS)
    assert store.calls == [("прашање", 3, 0.5)]
    assert [c.content for c in chunks] == ["a"]  # 0.4 is below min_score


def test_rerank_prefers_chunk_with_question_keywords_and_drops_duplicates():
    vague = make_result("Општи информации за платформата.", score=0.70)
    exact = make_result("Објавување оглас: газдата креира нов оглас со слики.", score=0.66)
    duplicate = make_result("Објавување оглас: газдата креира нов оглас со слики.", score=0.65)
    ranked = rerank("Како да објавам оглас за стан", [vague, exact, duplicate], top_n=5)
    assert ranked[0] is exact
    assert len(ranked) == 2


def test_rerank_handles_empty_and_bad_top_n():
    assert rerank("x", [], 3) == []
    assert rerank("x", [make_result("a")], 0) == []


def test_retrieve_with_rerank_asks_for_more_candidates():
    settings = RagSettings(rag_top_k=2, rag_min_score=0.1, rag_rerank_enabled=True, rag_rerank_candidates=9)
    store = FakeStore([make_result(f"chunk {i}", 0.9 - i / 100) for i in range(6)])
    chunks = retrieve_relevant_chunks("chunk", store, settings)
    assert store.calls[0][1] == 9
    assert len(chunks) == 2


#prompt

def test_build_context_numbers_chunks_and_shows_file_and_page():
    context = build_context([make_result("First", page=2), make_result("Second", filename="FAQ.txt", page=None)])
    assert context.startswith("[1] Rules.pdf, page 2\nFirst")
    assert "[2] FAQ.txt\nSecond" in context


def test_build_context_respects_max_chars_but_keeps_first_chunk():
    chunks = [make_result("x" * 100), make_result("y" * 100)]
    assert "y" not in build_context(chunks, max_chars=150)
    assert "x" in build_context(chunks, max_chars=10)


def test_messages_contain_question_context_and_rules():
    messages = build_messages("Како да се регистрирам?", "CTX")
    assert messages[0]["role"] == "system" and NO_INFO_MARKER in messages[0]["content"]
    assert "CTX" in messages[-1]["content"] and "Како да се регистрирам?" in messages[-1]["content"]


#generation

def test_generate_response_returns_text_or_none():
    assert generate_response("q", "c", FakeLLM("Одговор [1]")) == "Одговор [1]"
    assert generate_response("q", "c", FakeLLM("NO_INFO")) is None
    assert generate_response("q", "c", FakeLLM("no_info.")) is None


# pipeline

def test_pipeline_answers_with_sources():
    doc = uuid4()
    store = FakeStore([make_result("Газдата креира оглас.", 0.9, "Rules.pdf", 2, doc),
                       make_result("Слики се задолжителни.", 0.8, "Rules.pdf", 2, doc),
                       make_result("Плаќање со картичка.", 0.7, "FAQ.pdf", 1)])
    llm = FakeLLM("Најавете се како газда и креирајте оглас. [1]")
    result = RagPipeline(store, llm, SETTINGS).answer("Како да објавам стан?")

    assert result.has_context and "газда" in result.answer
    assert [(s.filename, s.page) for s in result.sources] == [("Rules.pdf", 2), ("FAQ.pdf", 1)]
    assert "Газдата креира оглас." in llm.messages[-1]["content"]


def test_pipeline_does_not_call_llm_when_nothing_is_relevant():
    llm = FakeLLM("should not be used")
    result = RagPipeline(FakeStore([make_result("a", 0.1)]), llm, SETTINGS).answer("Колку е времето?")
    assert result.answer == NO_INFO_ANSWER and result.sources == [] and not result.has_context
    assert llm.messages is None


def test_pipeline_no_info_from_model_gives_standard_answer_without_sources():
    result = RagPipeline(FakeStore([make_result("a", 0.9)]), FakeLLM("NO_INFO"), SETTINGS).answer("Нешто?")
    assert result.answer == NO_INFO_ANSWER and result.sources == [] and not result.has_context


def test_pipeline_propagates_llm_error():
    class Broken:
        def chat(self, messages):
            raise LLMError("down")

    with pytest.raises(LLMError):
        RagPipeline(FakeStore([make_result("a", 0.9)]), Broken(), SETTINGS).answer("Нешто?")


#Ollama client
def test_ollama_unreachable_gives_clear_error():
    service = OllamaLLMService(RagSettings(ollama_base_url="http://127.0.0.1:9", llm_timeout_seconds=2))
    with pytest.raises(LLMError, match="Cannot reach Ollama"):
        service.chat([{"role": "user", "content": "hi"}])