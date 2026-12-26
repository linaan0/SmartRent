from pathlib import Path
from uuid import UUID

from fastapi import APIRouter, Depends, File, Form, HTTPException, UploadFile, status
from pydantic import BaseModel

from api.auth import get_current_user, require_admin
from api.dependencies import get_document_service
from config import Settings, get_settings
from services.document_service import DocumentService
from storage.document_repository import DocumentRecord

router = APIRouter(prefix="/api/documents", tags=["documents"])


class ChunkPreview(BaseModel):
    chunk_index: int
    char_count: int
    content: str
    metadata: dict


def _read_upload(file: UploadFile, settings: Settings) -> tuple[bytes, str]:
    filename = Path(file.filename or "").name
    if not filename:
        raise HTTPException(status.HTTP_400_BAD_REQUEST, "The file must have a name.")
    data = file.file.read(settings.max_upload_bytes + 1)
    if len(data) > settings.max_upload_bytes:
        raise HTTPException(
            413, f"The file is larger than {settings.max_upload_mb} MB."
        )
    return data, filename


@router.post("/upload", response_model=DocumentRecord, status_code=status.HTTP_201_CREATED,
             dependencies=[Depends(require_admin)])
def upload_document(
    file: UploadFile = File(...),
    source: str | None = Form(None, max_length=200),
    service: DocumentService = Depends(get_document_service),
    settings: Settings = Depends(get_settings),
):
    data, filename = _read_upload(file, settings)
    return service.upload(data, filename, source)


@router.post("/preview-chunks", response_model=list[ChunkPreview], dependencies=[Depends(require_admin)])
def preview_chunks(
    file: UploadFile = File(...),
    service: DocumentService = Depends(get_document_service),
    settings: Settings = Depends(get_settings),
):
    """Development tool: shows how a file is split, without saving anything."""
    data, filename = _read_upload(file, settings)
    return [
        ChunkPreview(chunk_index=c.chunk_index, char_count=len(c.content), content=c.content, metadata=c.metadata)
        for c in service.preview(data, filename)
    ]


@router.get("", response_model=list[DocumentRecord], dependencies=[Depends(get_current_user)])
def list_documents(service: DocumentService = Depends(get_document_service)):
    return service.list_all()


@router.get("/{document_id}", response_model=DocumentRecord, dependencies=[Depends(get_current_user)])
def get_document(document_id: UUID, service: DocumentService = Depends(get_document_service)):
    return service.get(document_id)


@router.put("/{document_id}", response_model=DocumentRecord, dependencies=[Depends(require_admin)])
def update_document(
    document_id: UUID,
    file: UploadFile | None = File(None),
    source: str | None = Form(None, max_length=200),
    service: DocumentService = Depends(get_document_service),
    settings: Settings = Depends(get_settings),
):
    data, filename = _read_upload(file, settings) if file is not None and file.filename else (None, None)
    return service.update(document_id, data, filename, source)


@router.delete("/{document_id}", status_code=status.HTTP_204_NO_CONTENT, dependencies=[Depends(require_admin)])
def delete_document(document_id: UUID, service: DocumentService = Depends(get_document_service)):
    service.delete(document_id)
