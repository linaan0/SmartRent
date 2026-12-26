from generation.llm_service import LLMService
from generation.prompt_template import NO_INFO_MARKER, build_messages


def generate_response(question: str, context: str, llm: LLMService) -> str | None:
    answer = llm.chat(build_messages(question, context)).strip()
    if answer.upper().startswith(NO_INFO_MARKER):
        return None
    return answer