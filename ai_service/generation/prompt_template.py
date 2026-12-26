from database.models import SearchResult

# The model must answer exactly this when the context does not contain the answer.
NO_INFO_MARKER = "NO_INFO"

# What the user sees when there is nothing to answer from (also used when the model says NO_INFO).
NO_INFO_ANSWER = (
    "Нема доволно информации во документите на SmartRent за да одговорам на ова прашање. "
    "Обидете се да го преформулирате прашањето или контактирајте ја поддршката."
)

SYSTEM_PROMPT = f"""You are the SmartRent assistant. SmartRent is a platform for renting apartments.

Rules:
1. Answer ONLY from the CONTEXT below. Do not use any other knowledge.
2. Copy roles, button names, numbers and other key terms EXACTLY as they are written in the CONTEXT. Never replace or translate them (for example do not change one user role into another).
3. Never invent rules, prices, steps or features of SmartRent.
4. If the CONTEXT does not contain the answer, reply with exactly {NO_INFO_MARKER} and nothing else.
5. Answer in the same language as the user's question (Macedonian if the question is Macedonian).
6. Be short and clear. Use short steps when explaining a process.
7. You may mention the source number in square brackets, for example [1].
8. The CONTEXT can contain several different sections. Use ONLY the section whose title matches the question. Ignore the other sections completely.
9. Build the answer by reusing the exact sentences of that section. Do not add steps that are not written there."""

# One short example. Without it the small local model kept mixing up the roles of different
# sections (tested: 0 wrong answers out of 5 with the example, 4-5 out of 5 without it).
EXAMPLE_QUESTION = (
    "CONTEXT:\n[1] Doc\nПлаќање\nКираџијата плаќа кирија. Газдата ја прима уплатата.\n\n"
    "Регистрација\nИзберете улога: газда или кираџија.\n\nQUESTION:\nКој ја прима уплатата?"
)
EXAMPLE_ANSWER = "Уплатата ја прима газдата."


def build_context(chunks: list[SearchResult], max_chars: int = 6000) -> str:
    """Numbered pieces of text for the prompt. Stops adding chunks when max_chars would be exceeded."""
    parts: list[str] = []
    used = 0
    for number, chunk in enumerate(chunks, start=1):
        label = chunk.metadata.get("filename", "document")
        page = chunk.metadata.get("page")
        header = f"[{number}] {label}" + (f", page {page}" if page else "")
        part = f"{header}\n{chunk.content.strip()}"
        if parts and used + len(part) > max_chars:
            break
        parts.append(part)
        used += len(part)
    return "\n\n".join(parts)


def build_messages(question: str, context: str) -> list[dict[str, str]]:
    return [
        {"role": "system", "content": SYSTEM_PROMPT},
        {"role": "user", "content": EXAMPLE_QUESTION},
        {"role": "assistant", "content": EXAMPLE_ANSWER},
        {"role": "user", "content": f"CONTEXT:\n{context}\n\nQUESTION:\n{question}"},
    ]