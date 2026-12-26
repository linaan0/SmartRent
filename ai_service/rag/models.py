from dataclasses import dataclass, field
from uuid import UUID

@dataclass(frozen=True)
class Source:
    document_id: UUID
    chunk_id: UUID
    filename: str
    page: int | None
    section: str | None
    score: float

@dataclass
class RagAnswer:
    answer: str
    sources: list[Source] = field(default_factory=list)
    # False when nothing relevant was found, then no LLM call was needed
    has_context: bool = True