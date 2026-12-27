"""HTTP API за chatbot-от: прашање -> RagPipeline (дел 3) -> одговор со извори.

Не менува ништо во ai_service. Се пушта од папката ai_service (за да се прочита нејзиниот .env):

    python -m uvicorn chat_api:app --app-dir <патека до chat-server> --port 8001
"""
import logging

from fastapi import FastAPI, HTTPException
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel, Field

from generation.llm_service import LLMError
from rag.rag_pipeline import RagPipeline

logger = logging.getLogger("chat_api")
app = FastAPI(title="SmartRent Chat")
app.add_middleware(
    CORSMiddleware,
    allow_origins=["http://localhost:5173"],
    allow_methods=["POST", "GET"],
    allow_headers=["Content-Type"],
)
pipeline = RagPipeline()


class Question(BaseModel):
    question: str = Field(min_length=1, max_length=1000)


@app.get("/health")
def health():
    return {"status": "ok"}


@app.post("/api/chat")
def chat(body: Question):
    question = body.question.strip()
    if not question:
        raise HTTPException(400, "Внесете прашање.")
    try:
        result = pipeline.answer(question)
    except LLMError as exc:
        logger.warning("LLM error: %s", exc)
        raise HTTPException(503, "Јазичниот модел не одговара. Проверете дали Ollama работи.")
    except Exception:
        logger.exception("Chat failed")
        raise HTTPException(503, "Асистентот моментално не е достапен. Проверете ја RAG базата.")
    return {
        "answer": result.answer,
        "has_context": result.has_context,
        "sources": [{"filename": s.filename, "page": s.page, "section": s.section} for s in result.sources],
    }
