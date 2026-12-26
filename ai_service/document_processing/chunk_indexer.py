import logging
from typing import Protocol
from uuid import UUID

from document_processing.models import Chunk

logger = logging.getLogger(__name__)


class ChunkIndexer(Protocol):


    def index_chunks(self, document_id: UUID, chunks: list[Chunk], source: str | None = None) -> None:
        """Embed and store the chunks of a document.

        """

    def delete_document(self, document_id: UUID) -> None:
        """Delete the document and all its chunks"""


class LoggingChunkIndexer:
    """Used when INDEXER=logging, no database is needed."""

    def index_chunks(self, document_id: UUID, chunks: list[Chunk], source: str | None = None) -> None:
        logger.info("STUB index_chunks: document=%s chunks=%d", document_id, len(chunks))

    def delete_document(self, document_id: UUID) -> None:
        logger.info("STUB delete_document: document=%s", document_id)
