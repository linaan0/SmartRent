import { useEffect, useState } from 'react'
import { api } from '../api'

export const Arrow = ({ up }) => <span aria-hidden="true" className="arrow">{up ? '↗' : '→'}</span>

export const Heart = ({ filled }) => (
  <svg width="20" height="20" viewBox="0 0 24 24" fill={filled ? 'currentColor' : 'none'} stroke="currentColor" strokeWidth="1.5" aria-hidden="true">
    <path d="M12 20s-8-4.8-8-11a4.4 4.4 0 0 1 8-2.5A4.4 4.4 0 0 1 20 9c0 6.2-8 11-8 11z" />
  </svg>
)

export function Eyebrow({ items }) {
  return (
    <p className="eyebrow">
      {items.filter(Boolean).map((t, i) => <span key={i}>{i > 0 && <i>/</i>}{t}</span>)}
    </p>
  )
}

export function PageHead({ eyebrow, title, accent, children }) {
  return (
    <header className="page-head wrap">
      <div>
        <Eyebrow items={eyebrow} />
        <h1>{title} {accent && <em>{accent}</em>}</h1>
      </div>
      {children && <div className="lead">{children}</div>}
    </header>
  )
}

export function Message({ error, info }) {
  return (
    <>
      {error && <p className="msg error" role="alert">{error}</p>}
      {info && <p className="msg info" role="status">{info}</p>}
    </>
  )
}

export function Pager({ page, totalPages, onPage }) {
  if (totalPages <= 1) return null
  return (
    <div className="pager">
      <button className="btn ghost" disabled={page <= 1} onClick={() => onPage(page - 1)}>← Претходна</button>
      <span>{page} / {totalPages}</span>
      <button className="btn ghost" disabled={page >= totalPages} onClick={() => onPage(page + 1)}>Следна →</button>
    </div>
  )
}

export const Stat = ({ label, children }) => <div className="stat"><small>{label}</small><span>{children}</span></div>

// Име на друг корисник (GET /users/{id}); се памти за да не се бара повторно
const cache = new Map()
export function useUser(id) {
  const [user, setUser] = useState(null)
  useEffect(() => {
    let current = true
    setUser(null)
    if (!id) return
    if (!cache.has(id)) cache.set(id, api(`/users/${id}`).catch(() => { cache.delete(id); return null }))
    cache.get(id).then(u => current && setUser(u))
    return () => { current = false }
  }, [id])
  return user
}
export function UserName({ id }) {
  const user = useUser(id)
  return <>{user ? `${user.firstName} ${user.lastName}` : 'Корисник'}</>
}
