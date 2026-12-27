import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api'
import { Arrow, Message, PageHead } from '../components/ui'
import { FLAGS } from '../labels'

const LABELS = {
  location: 'Локација', minimumPrice: 'Цена од', maximumPrice: 'Цена до', minimumRooms: 'Соби од',
  maximumRooms: 'Соби до', minimumArea: 'm² од', maximumArea: 'm² до', ...FLAGS
}
const entries = s => Object.keys(LABELS).filter(k => s[k] !== null && s[k] !== undefined && s[k] !== '').map(k => [k, s[k]])

export default function SavedSearches() {
  const [items, setItems] = useState(null)
  const [error, setError] = useState('')

  useEffect(() => { api('/saved-searches').then(setItems).catch(e => setError(e.message)) }, [])

  async function remove(id) {
    try {
      await api(`/saved-searches/${id}`, { method: 'DELETE' })
      setItems(list => list.filter(s => s.id !== id))
    } catch (e) { setError(e.message) }
  }

  return (
    <>
      <PageHead eyebrow={['Мој профил', 'Пребарувања']} title="Зачувани" accent="пребарувања" />
      <section className="wrap section narrow-top">
        <Message error={error} />
        {items?.length === 0 && <p className="empty">Сè уште немаш зачувани пребарувања. <Link to="/listings" className="underline">Пребарај огласи</Link></p>}
        {items?.map((s, i) => (
          <div key={s.id} className="line">
            <span className="num">{String(i + 1).padStart(2, '0')}</span>
            <div className="grow">
              <b>{s.name || '(без име)'}</b>
              <p>{entries(s).map(([k, v]) => `${LABELS[k]}: ${typeof v === 'boolean' ? (v ? 'да' : 'не') : v}`).join(' · ') || 'Сите огласи'}</p>
            </div>
            <Link className="btn" to={`/listings?${new URLSearchParams(entries(s))}`}>Пребарај <Arrow /></Link>
            <button className="btn ghost" onClick={() => remove(s.id)}>Избриши</button>
          </div>
        ))}
      </section>
    </>
  )
}
