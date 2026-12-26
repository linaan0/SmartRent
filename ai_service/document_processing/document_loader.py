from uuid import UUID

from config import get_settings
from errors import EmptyDocumentError
from document_processing.models import ProcessedDocument
from document_processing.text_chunker import chunk_pages
from document_processing.text_cleaner import clean_pages
from document_processing.text_extractor import extract_pages, get_extension


def process_document(
    file_bytes: bytes,
    filename: str,
    document_id: UUID,
    chunk_size: int | None = None,
    chunk_overlap: int | None = None,
) -> ProcessedDocument:
    settings = get_settings()
    chunk_size = chunk_size or settings.chunk_size
    chunk_overlap = settings.chunk_overlap if chunk_overlap is None else chunk_overlap

    raw_pages = extract_pages(file_bytes, filename)
    pages = clean_pages(raw_pages)
    if not pages:
        raise EmptyDocumentError(
            "No text could be extracted from the file."
        )

    metadata = {"filename": filename, "file_type": get_extension(filename).lstrip(".")}
    chunks = chunk_pages(pages, document_id, metadata, chunk_size, chunk_overlap)
    if not chunks:
        raise EmptyDocumentError("The document has headings but no text under them.")
    return ProcessedDocument(
        chunks=chunks,
        page_count=len(raw_pages),
        char_count=sum(len(page.text) for page in pages),
    )
