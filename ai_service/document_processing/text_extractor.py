import io
import re
from collections import Counter
from dataclasses import dataclass
from pathlib import Path

from docx import Document
from docx.table import Table
from docx.text.paragraph import Paragraph
import pymupdf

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
        pass
    if re.search(rb"[\x80-\xff]{3,}", data):
        return data.decode("cp1251", errors="replace")
    return data.decode("cp1252", errors="replace")


def _extract_pdf(data: bytes) -> list[Page]:
    # the content is checked, not just the extension
    if not data.lstrip().startswith(b"%PDF"):
        raise ExtractionError("The file is not a valid PDF.")
    try:
        with pymupdf.open(stream=data, filetype="pdf") as document:
            if document.needs_pass and not document.authenticate(""):
                raise ExtractionError("Password-protected PDFs are not supported.")
            pages_lines = [_page_lines(page) for page in document]
    except ExtractionError:
        raise
    except Exception as exc:
        raise ExtractionError("The PDF could not be read.") from exc

    level_of = _heading_classifier(pages_lines)
    return [Page(number, _render(lines, level_of)) for number, lines in enumerate(pages_lines, start=1)]

_MAX_HEADING_CHARS = 100
_BULLET_START = re.compile(r"^[\u2022\u25aa\u25cf\u25e6\u00a7\-\*\u2013\u27a2]")


@dataclass
class _PdfLine:
    text: str
    size: float
    bold: bool
    block: int


def _is_bold(span: dict) -> bool:
    font = span.get("font", "").lower()
    return bool(span.get("flags", 0) & 16) or "bold" in font or "black" in font


def _page_lines(page) -> list[_PdfLine]:
    lines = []
    for block_number, block in enumerate(page.get_text("dict")["blocks"]):
        if block.get("type") != 0:  # 0 = text, the rest are images
            continue
        for line in block["lines"]:
            spans = [span for span in line["spans"] if span["text"].strip()]
            text = "".join(span["text"] for span in line["spans"]).strip()
            if not spans or not text:
                continue
            lines.append(_PdfLine(
                text=text,
                size=round(max(span["size"] for span in spans), 1),
                bold=all(_is_bold(span) for span in spans),
                block=block_number,
            ))
    return lines


def _heading_classifier(pages_lines: list[list[_PdfLine]]):
    """Returns a function: line -> heading level (1 = biggest), 0 if it is not a heading."""
    lines = [line for page in pages_lines for line in page]
    if not lines:
        return lambda line: 0

    weight: Counter[float] = Counter()
    for line in lines:
        weight[line.size] += len(line.text)
    body_size = weight.most_common(1)[0][0]
    bold_chars = sum(len(line.text) for line in lines if line.bold)
    use_bold = bold_chars <= 0.5 * sum(weight.values())  # a mostly bold document has no "bold headings"

    def kind(line: _PdfLine) -> str | None:
        if len(line.text) > _MAX_HEADING_CHARS or _BULLET_START.match(line.text) or line.text[-1] in ".,;:":
            return None  # sentences, list items and lead-ins are not titles
        if line.size >= body_size * 1.15:
            return "big"
        if use_bold and line.bold and line.size >= body_size * 0.95:
            return "bold"
        return None

    big_sizes = sorted({line.size for line in lines if kind(line) == "big"}, reverse=True)

    def level(line: _PdfLine) -> int:
        match kind(line):
            case "big":
                return min(big_sizes.index(line.size) + 1, 3)  # the biggest text is level 1
            case "bold":
                return 3
            case _:
                return 0

    return level


def _render(lines: list[_PdfLine], level_of) -> str:
    output: list[str] = []
    previous_block = None
    for line in lines:
        if previous_block is not None and line.block != previous_block:
            output.append("")  # a new text block is a new paragraph
        previous_block = line.block
        level = level_of(line)
        output.append(f"{'#' * level} {line.text}" if level else line.text)
    return "\n".join(output)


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
