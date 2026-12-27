import { useEffect, useRef, useState } from 'react'
import { Arrow } from './ui'

const CHAT_URL = import.meta.env.VITE_CHAT_URL ?? 'http://localhost:8001/api/chat'
const SUGGESTIONS = ['Како да објавам оглас?', 'Како да најдам цимер?', 'Како функционира плаќањето?']

export default function ChatWidget() {
  const [open, setOpen] = useState(false)
  const [messages, setMessages] = useState([])
  const [text, setText] = useState('')
  const [busy, setBusy] = useState(false)
  const box = useRef(null)
  const input = useRef(null)

  useEffect(() => { if (box.current) box.current.scrollTop = box.current.scrollHeight }, [messages, busy, open])
  useEffect(() => { if (open) input.current?.focus() }, [open])

  async function ask(question) {
    if (!question.trim() || busy) return
    setMessages(m => [...m, { mine: true, text: question }])
    setText('')
    setBusy(true)
    let reply
    try {
      const res = await fetch(CHAT_URL, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ question }) })
      const data = await res.json().catch(() => null)
      if (!res.ok) reply = { error: true, text: typeof data?.detail === 'string' ? data.detail : `Грешка ${res.status}` }
      else reply = { text: data.answer, sources: data.sources }
    } catch {
      reply = { error: true, text: 'Нема врска со chat серверот. Провери дали работи на порта 8001.' }
    }
    setMessages(m => [...m, reply])
    setBusy(false)
  }

  if (!open) return <button className="chat-button" onClick={() => setOpen(true)}>Прашај SmartRent <Arrow up /></button>

  return (
    <section className="assistant" aria-label="SmartRent асистент" onKeyDown={e => e.key === 'Escape' && setOpen(false)}>
      <header>
        <div><small>Асистент</small><h3>Прашај <em>SmartRent</em></h3></div>
        <button aria-label="Затвори" onClick={() => setOpen(false)}>✕</button>
      </header>
      <div className="assistant-body" ref={box} aria-live="polite">
        {messages.length === 0 && (
          <>
            <p className="muted">Одговарам врз основа на документите на SmartRent. Пробај:</p>
            {SUGGESTIONS.map(s => <button key={s} className="suggestion" onClick={() => ask(s)}>{s} <Arrow /></button>)}
          </>
        )}
        {messages.map((m, i) => (
          <div key={i} className={`bubble ${m.mine ? 'mine' : ''} ${m.error ? 'error' : ''}`}>
            <p>{m.text}</p>
            {m.sources?.length > 0 && <small>Извор: {[...new Set(m.sources.map(s => s.filename + (s.page ? ` (стр. ${s.page})` : '')))].join(', ')}</small>}
          </div>
        ))}
        {busy && <p className="muted">Размислувам… ова може да потрае.</p>}
      </div>
      <form onSubmit={e => { e.preventDefault(); ask(text) }}>
        <input ref={input} aria-label="Прашање" maxLength="1000" placeholder="Постави прашање…" value={text} onChange={e => setText(e.target.value)} />
        <button className="btn" disabled={busy || !text.trim()}>Прати <Arrow /></button>
      </form>
    </section>
  )
}
