import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api'
import { Arrow, Message, PageHead, Pager } from '../components/ui'
import { dateTime } from '../labels'

const link = n => ({
  Conversation: `/messages/${n.relatedEntityId}`,
  Payment: '/payments',
  Listing: `/listings/${n.relatedEntityId}`
})[n.relatedEntityType]

export default function Notifications() {
  const [result, setResult] = useState(null)
  const [page, setPage] = useState(0)
  const [error, setError] = useState('')

  const load = () => api(`/notifications?PageNumber=${page}&PageSize=15`).then(setResult).catch(e => setError(e.message))
  useEffect(() => { load() }, [page])

  async function mark(path) {
    try {
      await api(path, { method: 'PUT' })
      await load()
      window.dispatchEvent(new Event('notifications'))
    } catch (e) { setError(e.message) }
  }

  return (
    <>
      <PageHead eyebrow={['Мој профил', result && `${result.totalCount} вкупно`]} title="Твоите" accent="известувања">
        <button className="btn ghost" onClick={() => mark('/notifications/read-all')}>Означи ги сите како прочитани</button>
      </PageHead>
      <section className="wrap section narrow-top">
        <Message error={error} />
        {result?.items.length === 0 && <p className="empty">Нема известувања.</p>}
        {result?.items.map(n => (
          <div key={n.id} className={`line ${n.isRead ? 'read' : ''}`}>
            <span className="dot" aria-label={n.isRead ? 'Прочитано' : 'Ново'} />
            <div className="grow"><b>{n.title}</b><p>{n.content}</p><small>{dateTime(n.createdAt)}</small></div>
            {link(n) && <Link className="underline" to={link(n)} onClick={() => !n.isRead && mark(`/notifications/${n.id}/read`)}>Отвори <Arrow up /></Link>}
            {!n.isRead && <button className="link" onClick={() => mark(`/notifications/${n.id}/read`)}>Прочитано</button>}
          </div>
        ))}
        {result && <Pager page={result.pageNumber + 1} totalPages={result.totalPages} onPage={p => setPage(p - 1)} />}
      </section>
    </>
  )
}
