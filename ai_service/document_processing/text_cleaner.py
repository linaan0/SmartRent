import math
import re
import unicodedata
from collections import Counter

from document_processing.models import Page

_INVISIBLE = dict.fromkeys(map(ord, "\u00ad\u200b\u200c\u200d\u2060\ufeff"))
_CONTROL = re.compile(r"[\x00-\x08\x0b\x0e-\x1f\x7f]")
_PAGE_NUMBER = re.compile(r"^(page\s+)?\d{1,4}(\s*(/|of)\s*\d{1,4})?$", re.IGNORECASE)

_CYR_TO_LAT = {"а": "a", "е": "e", "о": "o", "р": "p", "с": "c", "х": "x", "у": "y", "ј": "j", "ѕ": "s",
               "А": "A", "В": "B", "Е": "E", "К": "K", "М": "M", "Н": "H", "О": "O", "Р": "P", "С": "C",
               "Т": "T", "Х": "X", "У": "Y", "Ј": "J", "Ѕ": "S"}
_LAT_TO_CYR = {latin: cyrillic for cyrillic, latin in _CYR_TO_LAT.items()}
_WORD = re.compile(r"[^\W\d_]+")


def _is_cyrillic(ch: str) -> bool:
    return "\u0400" <= ch <= "\u04ff"


def _fix_mixed_script_word(match: re.Match) -> str:
    word = match.group(0)
    cyrillic = sum(_is_cyrillic(c) for c in word)
    latin = len(word) - cyrillic
    if not cyrillic or not latin or cyrillic == latin:
        return word
    table, foreign = (_LAT_TO_CYR, lambda c: not _is_cyrillic(c)) if cyrillic > latin else (_CYR_TO_LAT, _is_cyrillic)
    stray = [c for c in word if foreign(c)]
    # only when EVERY stray letter has a look-alike; otherwise it is not a slip, leave it alone
    return "".join(table[c] if foreign(c) else c for c in word) if all(c in table for c in stray) else word


def clean_text(text: str) -> str:
    text = unicodedata.normalize("NFKC", text)
    text = _WORD.sub(_fix_mixed_script_word, text)
    text = text.replace("\r\n", "\n").replace("\r", "\n").replace("\x0c", "\n")
    text = text.translate(_INVISIBLE)
    text = _CONTROL.sub("", text)
    text = re.sub(r"[ \t]+", " ", text)
    text = re.sub(r" ?\n ?", "\n", text)
    text = re.sub(r"([^\W\d_])-\n([^\W\d_])", _repair_hyphenation, text)  # regis-\ntration -> registration
    text = _join_wrapped_lines(text)
    text = re.sub(r"\n{3,}", "\n\n", text)
    return text.strip()


def _repair_hyphenation(match: re.Match) -> str:
    before, after = match.group(1), match.group(2)
    # any alphabet (Latin, Cyrillic); only lowercase letters, so "A-\nB" is left alone
    return before + after if before.islower() and after.islower() else match.group(0)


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
