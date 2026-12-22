import math
import re
import unicodedata
from collections import Counter

from document_processing.models import Page

_INVISIBLE = dict.fromkeys(map(ord, "\u00ad\u200b\u200c\u200d\u2060\ufeff"))
_CONTROL = re.compile(r"[\x00-\x08\x0b\x0e-\x1f\x7f]")
_PAGE_NUMBER = re.compile(r"^(page\s+)?\d{1,4}(\s*(/|of)\s*\d{1,4})?$", re.IGNORECASE)


def clean_text(text: str) -> str:
    text = unicodedata.normalize("NFKC", text)
    text = text.replace("\r\n", "\n").replace("\r", "\n").replace("\x0c", "\n")
    text = text.translate(_INVISIBLE)
    text = _CONTROL.sub("", text)
    text = re.sub(r"[ \t]+", " ", text)
    text = re.sub(r" ?\n ?", "\n", text)
    text = re.sub(r"([a-z])-\n([a-z])", r"\1\2", text)
    text = _join_wrapped_lines(text)
    text = re.sub(r"\n{3,}", "\n\n", text)
    return text.strip()


def _join_wrapped_lines(text: str) -> str:
    output: list[str] = []
    for line in text.split("\n"):
        if output and line and output[-1] and _continues(output[-1], line):
            output[-1] += " " + line
        else:
            output.append(line)
    return "\n".join(output)


def _continues(previous: str, line: str) -> bool:
    return line[0].islower() and previous[-1] not in ".!?:;" and not previous.startswith("#")


def clean_pages(pages: list[Page]) -> list[Page]:
    pages = _remove_repeated_lines(pages)
    cleaned = [Page(page.number, clean_text(page.text)) for page in pages]
    return [page for page in cleaned if page.text]


def _signature(line: str) -> str:
    return re.sub(r"\d+", "#", line.strip().lower())


def _remove_repeated_lines(pages: list[Page]) -> list[Page]:
    """Drop page numbers and headers/footers that repeat"""
    repeated: set[str] = set()
    if len(pages) >= 3:
        counts: Counter[str] = Counter()
        for page in pages:
            lines = {_signature(l) for l in page.text.splitlines() if 0 < len(l.strip()) <= 80}
            counts.update(lines)
        threshold = max(3, math.ceil(0.6 * len(pages)))
        repeated = {signature for signature, count in counts.items() if count >= threshold}

    result = []
    for page in pages:
        kept = [
            line for line in page.text.splitlines()
            if not _PAGE_NUMBER.match(line.strip()) and _signature(line) not in repeated
        ]
        result.append(Page(page.number, "\n".join(kept)))
    return result
