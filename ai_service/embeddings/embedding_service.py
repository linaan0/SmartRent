from functools import lru_cache

from embeddings.embedding_config import EmbeddingSettings, get_embedding_settings


class EmbeddingService:
    """Turns text into vectors. The model is loaded on first use (and downloaded the very first time)."""

    def __init__(self, settings: EmbeddingSettings | None = None, model=None):
        self.settings = settings or get_embedding_settings()
        self._model = model

    @property
    def model_name(self) -> str:
        return self.settings.embedding_model

    @property
    def model(self):
        if self._model is None:
            from sentence_transformers import SentenceTransformer  # slow import

            self._model = SentenceTransformer(self.model_name)
        return self._model

    def embed_passages(self, texts: list[str]) -> list:
        """For document chunks."""
        return self._encode(texts, self.settings.embedding_passage_prefix)

    def embed_query(self, question: str):
        """For user questions."""
        return self._encode([question], self.settings.embedding_query_prefix)[0]

    def _encode(self, texts: list[str], prefix: str) -> list:
        if not texts:
            return []
        if any(not text or not text.strip() for text in texts):
            raise ValueError("Cannot embed empty text.")
        vectors = self.model.encode(
            [prefix + text for text in texts],
            batch_size=self.settings.embedding_batch_size,
            normalize_embeddings=True,
        )
        if len(vectors[0]) != self.settings.embedding_dimension:
            raise ValueError(
                f"Model '{self.model_name}' returns {len(vectors[0])} dimensions, "
                f"but EMBEDDING_DIMENSION is {self.settings.embedding_dimension}."
            )
        return list(vectors)


@lru_cache
def get_embedding_service() -> EmbeddingService:
    return EmbeddingService()


def generate_embedding(text: str):
    """Embedding of a piece of document text."""
    return get_embedding_service().embed_passages([text])[0]