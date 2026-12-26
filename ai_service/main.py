import logging
from contextlib import asynccontextmanager

from fastapi import FastAPI

from api.document_controller import router as document_router
from api.error_handlers import register_error_handlers
from config import get_settings

logging.basicConfig(level=logging.INFO)


@asynccontextmanager
async def lifespan(_: FastAPI):
    settings = get_settings()
    if settings.auth_required and len(settings.jwt_key.encode()) < 32:
        raise RuntimeError("JWT_KEY must be set (same value as Jwt:Key in ASP.NET Core) or set AUTH_REQUIRED=false.")
    yield


def create_app() -> FastAPI:
    app = FastAPI(title="SmartRent AI Service", lifespan=lifespan)
    register_error_handlers(app)
    app.include_router(document_router)

    @app.get("/health")
    def health():
        return {"status": "ok"}

    return app


app = create_app()
