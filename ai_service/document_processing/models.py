from dataclasses import dataclass, field
from typing import Any
from uuid import UUID


@dataclass(frozen=True)
class Page:
    """Text of one page. `number` is None for formats without pages (txt, md, docx)."""

    number: int | None
    text: str


@dataclass
class Chunk:

    document_id: UUID
    chunk_index: int
    content: str
    metadata: dict[str, Any] = field(default_factory=dict)  # filename, file_type, section, page


@dataclass
class ProcessedDocument:
    chunks: list[Chunk]
    page_count: int
    char_count: int
