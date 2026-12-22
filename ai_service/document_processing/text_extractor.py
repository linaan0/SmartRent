import io
import re
from pathlib import Path

from docx import Document
from docx.table import Table
from docx.text.paragraph import Paragraph
from pypdf import PdfReader

from errors import EmptyDocumentError, ExtractionError, UnsupportedFileTypeError
from document_processing.models import Page

SUPPORTED_EXTENSIONS = {".txt", ".md", ".pdf", ".docx"}


def get_extension(filename: str) -> str:
    return Path(filename).suffix.lower()


def extract_pages(file_bytes: bytes, filename: str) -> list[Page]:
    extension = get_extension(filename)
    if extension not in SUPPORTED_EXTENSIONS:
        allowed = ", ".join(sorted(SUPPORTED_EXTENSIONS))
        raise UnsupportedFileTypeError(f"Unsupported file type '{extension or filename}'. Allowed: {allowed}.")
    if not file_bytes:
        raise EmptyDocumentError("The file is empty.")

    if extension == ".pdf":
        return _extract_pdf(file_bytes)
    if extension == ".docx":
        return _extract_docx(file_bytes)
    return [Page(None, _decode_text(file_bytes))]


def _decode_text(data: bytes) -> str:
    try:
        return data.decode("utf-8-sig")
    except UnicodeDecodeError:
        return data.decode("cp1252", errors="replace")


def _extract_pdf(data: bytes) -> list[Page]:
    # the content is checked, not just the extension
    if not data.lstrip().startswith(b"%PDF"):
        raise ExtractionError("The file is not a valid PDF.")
    try:
        reader = PdfReader(io.BytesIO(data))
        if reader.is_encrypted and not reader.decrypt(""):
            raise ExtractionError("Password-protected PDFs are not supported.")
        return [Page(number, page.extract_text() or "") for number, page in enumerate(reader.pages, start=1)]
    except ExtractionError:
        raise
    except Exception as exc:
        raise ExtractionError("The PDF could not be read.") from exc


_HEADING_STYLE = re.compile(r"^Heading (\d)$")


def _extract_docx(data: bytes) -> list[Page]:
    if not data.startswith(b"PK"):
        raise ExtractionError("The file is not a valid DOCX document.")
    try:
        document = Document(io.BytesIO(data))
        blocks: list[tuple[str, str]] = []  # (kind, text); kind: heading | item | text
        for block in document.iter_inner_content():
            if isinstance(block, Paragraph):
                _add_paragraph(block, blocks)
            elif isinstance(block, Table):
                blocks.extend(("text", row) for row in _table_rows(block))
    except Exception as exc:
        raise ExtractionError("The DOCX file could not be read.") from exc

    output = ""
    for index, (kind, text) in enumerate(blocks):
        if index:
            output += "\n" if kind == "item" and blocks[index - 1][0] == "item" else "\n\n"
        output += text
    return [Page(None, output)]


def _add_paragraph(paragraph: Paragraph, blocks: list[tuple[str, str]]) -> None:
    text = paragraph.text.strip()
    if not text:
        return
    style = paragraph.style.name if paragraph.style is not None else ""
    match = _HEADING_STYLE.match(style)
    if style == "Title":
        blocks.append(("heading", f"# {text}"))
    elif match:
        blocks.append(("heading", f"{'#' * int(match.group(1))} {text}"))
    elif style.startswith("List"):
        blocks.append(("item", f"- {text}"))
    else:
        blocks.append(("text", text))


def _table_rows(table: Table) -> list[str]:
    rows = []
    for row in table.rows:
        seen, cells = set(), []
        for cell in row.cells:
            if id(cell._tc) in seen:
                continue
            seen.add(id(cell._tc))
            cells.append(cell.text.strip().replace("\n", " "))
        if any(cells):
            rows.append(" | ".join(cells))
    return rows
