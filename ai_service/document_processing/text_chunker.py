import re
from collections.abc import Iterator
from typing import Any
from uuid import UUID

from document_processing.models import Chunk, Page

_HEADING = re.compile(r"^(#{1,6})\s+(.+?)\s*#*\s*$")
_SENTENCE_END = re.compile(r"(?<=[.!?]\s)")
_WORD_END = re.compile(r"(?<=\s)")


def split_text(text: str, chunk_size: int, overlap: int) -> list[str]:
    """Split text into pieces of at most `chunk_size` characters.

    The text is cut at sentence/line ends, never inside a sentence unless the sentence is longer
    than `chunk_size`. Consecutive pieces share about `overlap` characters, so an idea that sits on
    a boundary is fully present in at least one piece.
    """
    pieces = _to_pieces(text, chunk_size)
    chunks: list[str] = []
    current: list[str] = []
    total = 0
    for piece in pieces:
        if current and total + len(piece) > chunk_size:
            chunks.append("".join(current))
            while current and (total > overlap or total + len(piece) > chunk_size):
                total -= len(current.pop(0))
        current.append(piece)
        total += len(piece)
    if current:
        chunks.append("".join(current))
    return [chunk.strip() for chunk in chunks if chunk.strip()]


def _to_pieces(text: str, size: int) -> list[str]:
    pieces: list[str] = []
    for line in text.splitlines(keepends=True):
        for sentence in _SENTENCE_END.split(line):
            if len(sentence) <= size:
                pieces.append(sentence)
                continue
            for word in _WORD_END.split(sentence):
                pieces.extend(word[i:i + size] for i in range(0, len(word), size))  # hard cut as last resort
    return [p for p in pieces if p]


def _iter_sections(pages: list[Page]) -> Iterator[tuple[str, int | None, str]]:
    stack: list[tuple[int, str]] = []
    for page in pages:
        buffer: list[str] = []

        def flush() -> Iterator[tuple[str, int | None, str]]:
            body = "\n".join(buffer).strip()
            buffer.clear()
            if body:
                yield " > ".join(title for _, title in stack), page.number, body

        for line in page.text.split("\n"):
            match = _HEADING.match(line)
            if match:
                yield from flush()
                level = len(match.group(1))
                while stack and stack[-1][0] >= level:
                    stack.pop()
                stack.append((level, match.group(2)))
            else:
                buffer.append(line)
        yield from flush()


def chunk_pages(
    pages: list[Page],
    document_id: UUID,
    base_metadata: dict[str, Any],
    chunk_size: int,
    overlap: int,
) -> list[Chunk]:
    chunks: list[Chunk] = []
    for section, page_number, text in _iter_sections(pages):
        for piece in split_text(text, chunk_size, overlap):
            metadata = dict(base_metadata)
            if section:
                metadata["section"] = section
            if page_number is not None:
                metadata["page"] = page_number
            content = f"{section}\n\n{piece}" if section else piece
            chunks.append(Chunk(document_id, len(chunks), content, metadata))
    return chunks
