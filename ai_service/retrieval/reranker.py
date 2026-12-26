import re

from database.models import SearchResult

_WORD = re.compile(r"\w+", re.UNICODE)
_MIN_WORD_LENGTH = 4  # short words ("и", "на", "да") say nothing about relevance


def _words(text: str) -> set[str]:
    return {w for w in _WORD.findall(text.lower()) if len(w) >= _MIN_WORD_LENGTH}


def _stem(word: str) -> str:
    # crude: compare only the first letters, so "оглас", "огласи", "огласот" match
    return word[:5]


def rerank(
    question: str,
    results: list[SearchResult],
    top_n: int,
    keyword_weight: float = 0.25,
) -> list[SearchResult]:
    """Light reranking without another model: vector score plus overlap of keywords
    The final score is (1 - keyword_weight) * vector score + keyword_weight * keyword overlap
    Chunks with the exact same text are kept once.
    """
    if top_n < 1 or not results:
        return []

    question_stems = {_stem(w) for w in _words(question)}
    seen_texts: set[str] = set()
    scored: list[tuple[float, SearchResult]] = []

    for result in results:
        key = " ".join(result.content.split())
        if key in seen_texts:
            continue
        seen_texts.add(key)

        overlap = 0.0
        if question_stems:
            chunk_stems = {_stem(w) for w in _words(result.content)}
            overlap = len(question_stems & chunk_stems) / len(question_stems)

        scored.append(((1 - keyword_weight) * result.score + keyword_weight * overlap, result))

    scored.sort(key=lambda pair: pair[0], reverse=True)
    return [result for _, result in scored[:top_n]]