import { useCallback, useEffect, useRef, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { api } from '../api'
import { Arrow, Message, PageHead, UserName } from '../components/ui'
import { dateTime } from '../labels'

export default function Messages({ auth }) {
  const { id } = useParams()
  const [conversations, setConversations] = useState(null)
  const [messages, setMessages] = useState([])
  const [text, setText] = useState('')
  const [error, setError] = useState('')
  const box = useRef(null)

  const loadList = useCallback(() =>
    api('/conversations?PageSize=50').then(r => setConversations(r.items)).catch(e => setError(e.message)), [])

  // нема real-time на backend-от, па пораките се освежуваат на 5 секунди
  useEffect(() => {
    let current = true
    setMessages([]); setError('')
    async function load() {
      try {
        if (id) {
          const r = await api(`/conversations/${id}/messages?PageSize=100`)
          if (!current) return
          setMessages([...r.items].reverse())
          if (r.items.some(m => m.senderId !== auth.userId && m.status !== 'Read')) await api(`/conversations/${id}/read`, { method: 'PUT' })
        }
        await loadList()
      } catch (e) { if (current) setError(e.message) }
    }
    load()
    const timer = setInterval(load, 5000)
    return () => { current = false; clearInterval(timer) }
  }, [id])

  useEffect(() => { if (box.current) box.current.scrollTop = box.current.scrollHeight }, [messages.length])

  async function send(e) {
    e.preventDefault()
    if (!text.trim()) return
    try {
      const m = await api(`/conversations/${id}/messages`, { method: 'POST', body: { content: text } })
      setMessages(list => [...list, m]); setText(''); loadList()
    } catch (err) { setError(err.message) }
  }

  const other = c => c.participantIds.find(p => p !== auth.userId)
  const active = conversations?.find(c => c.id === id)

  return (
    <>
      <PageHead eyebrow={['Мој профил', 'Разговори']} title="Твоите" accent="пораки" />
      <section className="wrap section narrow-top">
        <Message error={error} />
        <div className="chat">
          <aside>
            {conversations?.length === 0 && <p className="empty">Немаш разговори. Започни од некој <Link className="underline" to="/listings">оглас</Link>.</p>}
            {conversations?.map(c => (
              <Link key={c.id} to={`/messages/${c.id}`} className={c.id === id ? 'on' : ''}>
                <b><UserName id={other(c)} /></b>
                <small>{dateTime(c.lastMessageAt ?? c.createdAt)}</small>
              </Link>
            ))}
          </aside>
          <div className="thread">
            {!id && <p className="empty">Избери разговор од листата.</p>}
            {id && (
              <>
                <header>
                  <h3>{active ? <UserName id={other(active)} /> : 'Разговор'}</h3>
                  {active?.listingId && <Link className="underline" to={`/listings/${active.listingId}`}>Погледни оглас <Arrow up /></Link>}
                </header>
                <div className="bubbles" ref={box}>
                  {messages.map(m => (
                    <div key={m.id} className={m.senderId === auth.userId ? 'mine' : ''}>
                      <p>{m.content}</p>
                      <small>{dateTime(m.sentAt)}{m.senderId === auth.userId && m.status === 'Read' && ' · прочитано'}</small>
                    </div>
                  ))}
                </div>
                <form className="row" onSubmit={send}>
                  <input aria-label="Порака" placeholder="Напиши порака…" value={text} onChange={e => setText(e.target.value)} />
                  <button className="btn">Испрати <Arrow /></button>
                </form>
              </>
            )}
          </div>
        </div>
      </section>
    </>
  )
}
