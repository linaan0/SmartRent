from uuid import UUID


class DocumentProcessingError(Exception):
    """The file could not be turned into text chunks."""


class UnsupportedFileTypeError(DocumentProcessingError):
    pass


class ExtractionError(DocumentProcessingError):
    pass


class EmptyDocumentError(ExtractionError):
    pass


class DocumentNotFoundError(Exception):
    def __init__(self, document_id: UUID):
        super().__init__(f"Document {document_id} was not found.")


class DuplicateDocumentError(Exception):
    def __init__(self, existing_id: UUID):
        self.existing_id = existing_id
        super().__init__(f"The same file is already uploaded as document {existing_id}.")


class IndexingError(Exception):
    """The vector store failed to index or delete chunks."""
