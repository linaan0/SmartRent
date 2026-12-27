export const API = import.meta.env.VITE_API_URL ?? 'https://localhost:7001/api'
const ORIGIN = API.replace(/\/api\/?$/, '')

// Сликите од backend-от доаѓаат како /uploads/..., а од огласите како цела адреса
export const fileUrl = url => (!url ? null : url.startsWith('/') ? ORIGIN + url : url)

export function getAuth() {
  try {
    const a = JSON.parse(localStorage.getItem('auth'))
    return a && new Date(a.expiresAt) > new Date() ? a : null
  } catch { return null }
}
export function setAuth(a) {
  try {
    if (a) localStorage.setItem('auth', JSON.stringify(a))
    else localStorage.removeItem('auth')
  } catch { /* приватен режим */ }
  window.dispatchEvent(new Event('auth'))
}

export async function api(path, { method = 'GET', body } = {}) {
  const headers = {}
  const auth = getAuth()
  const isForm = body instanceof FormData
  if (auth) headers.Authorization = `Bearer ${auth.token}`
  if (body && !isForm) headers['Content-Type'] = 'application/json'

  let res
  try {
    res = await fetch(API + path, { method, headers, body: isForm ? body : body && JSON.stringify(body) })
  } catch {
    throw new Error('Нема врска со серверот. Дали backend-от работи?')
  }
  if (res.status === 401 && auth) setAuth(null)

  const data = await res.json().catch(() => null)
  if (!res.ok) {
    const errors = data?.errors ? Object.values(data.errors).flat().join(' ') : ''
    const fallback = { 401: 'Најави се.', 403: 'Немаш дозвола.', 404: 'Не е пронајдено.' }[res.status]
    const error = new Error(errors || data?.message || data?.error || fallback || `Грешка ${res.status}`)
    error.status = res.status
    throw error
  }
  return data
}
