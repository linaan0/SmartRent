from dataclasses import dataclass

import jwt
from fastapi import Depends, HTTPException, status
from fastapi.security import HTTPAuthorizationCredentials, HTTPBearer

from config import Settings, get_settings

NAME_ID_CLAIM = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
EMAIL_CLAIM = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"
ROLE_CLAIM = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"

_bearer = HTTPBearer(auto_error=False)


@dataclass
class CurrentUser:
    id: str | None
    email: str | None
    role: str | None


def _unauthorized(detail: str) -> HTTPException:
    return HTTPException(status.HTTP_401_UNAUTHORIZED, detail, headers={"WWW-Authenticate": "Bearer"})


def get_current_user(
    credentials: HTTPAuthorizationCredentials | None = Depends(_bearer),
    settings: Settings = Depends(get_settings),
) -> CurrentUser:
    if not settings.auth_required:  # local development only
        return CurrentUser("dev", None, (settings.admin_role_list or [None])[0])
    if credentials is None:
        raise _unauthorized("Missing bearer token.")
    try:
        payload = jwt.decode(
            credentials.credentials,
            settings.jwt_key,
            algorithms=["HS256"],
            audience=settings.jwt_audience,
            issuer=settings.jwt_issuer,
            options={"require": ["exp"]},
        )
    except jwt.PyJWTError:
        raise _unauthorized("Invalid or expired token.")
    return CurrentUser(payload.get(NAME_ID_CLAIM), payload.get(EMAIL_CLAIM), payload.get(ROLE_CLAIM))


def require_admin(
    user: CurrentUser = Depends(get_current_user),
    settings: Settings = Depends(get_settings),
) -> CurrentUser:
    if settings.auth_required and user.role not in settings.admin_role_list:
        raise HTTPException(status.HTTP_403_FORBIDDEN, "Only administrators can manage documents.")
    return user
