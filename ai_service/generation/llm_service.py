import json
import urllib.error
import urllib.request
from typing import Protocol

from rag.rag_config import RagSettings, get_rag_settings


class LLMError(Exception):
    """The language model could not be reached or returned something unusable."""

class LLMService(Protocol):
    def chat(self, messages: list[dict[str, str]]) -> str: ...

class OllamaLLMService:
    """Talks to a local Ollama server. Uses only the standard library."""

    def __init__(self, settings: RagSettings | None = None):
        self.settings = settings or get_rag_settings()

    def chat(self, messages: list[dict[str, str]]) -> str:
        body = json.dumps(
            {
                "model": self.settings.ollama_model,
                "messages": messages,
                "stream": False,
                "options": {
                    "temperature": self.settings.llm_temperature,
                    "num_ctx": self.settings.llm_num_ctx,
                },
            }
        ).encode("utf-8")
        request = urllib.request.Request(
            f"{self.settings.ollama_base_url.rstrip('/')}/api/chat",
            data=body,
            headers={"Content-Type": "application/json"},
            method="POST",
        )
        try:
            with urllib.request.urlopen(request, timeout=self.settings.llm_timeout_seconds) as response:
                payload = json.loads(response.read().decode("utf-8"))
        except urllib.error.URLError as exc:
            raise LLMError(
                f"Cannot reach Ollama at {self.settings.ollama_base_url}. Is it running? ({exc})"
            ) from exc
        except TimeoutError as exc:
            raise LLMError("The language model took too long to answer.") from exc
        except json.JSONDecodeError as exc:
            raise LLMError("Ollama returned an invalid response.") from exc

        content = (payload.get("message") or {}).get("content", "").strip()
        if not content:
            raise LLMError("The language model returned an empty answer.")
        return content


def get_llm_service(settings: RagSettings | None = None) -> LLMService:
    settings = settings or get_rag_settings()
    if settings.llm_provider == "ollama":
        return OllamaLLMService(settings)
    raise LLMError(f"Unknown LLM provider '{settings.llm_provider}'.")