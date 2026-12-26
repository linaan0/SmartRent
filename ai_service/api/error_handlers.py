from fastapi import FastAPI, Request
from fastapi.responses import JSONResponse

from errors import (
    DocumentNotFoundError,
    DocumentProcessingError,
    DuplicateDocumentError,
    IndexingError,
    UnsupportedFileTypeError,
)


def _handler(status_code: int):
    async def handle(_: Request, exc: Exception) -> JSONResponse:
        return JSONResponse(status_code=status_code, content={"detail": str(exc)})

    return handle


def register_error_handlers(app: FastAPI) -> None:
    app.add_exception_handler(UnsupportedFileTypeError, _handler(415))
    app.add_exception_handler(DocumentProcessingError, _handler(422))
    app.add_exception_handler(DuplicateDocumentError, _handler(409))
    app.add_exception_handler(DocumentNotFoundError, _handler(404))
    app.add_exception_handler(IndexingError, _handler(502))
