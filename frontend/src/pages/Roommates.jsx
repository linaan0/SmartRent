import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api } from '../api'
import { Arrow, Message, PageHead, Stat, UserName } from '../components/ui'
import { money } from '../labels'

const EMPTY = { age: '', minimumBudget: '', maximumBudget: '', preferredLocation: '', isSmoker: false, hasPets: false, lifestyleDescription: '', preferences: '' }

function Person({ p, onChat }) {
  return (
    <article className="person">
      <p className="eyebrow">{p.preferredLocation || 'Било каде'}</p>
      <h3 className="display"><UserName id={p.userId} />, <em>{p.age}</em></h3>
      <p>{p.lifestyleDescription || 'Без опис.'}</p>
      {p.preferences && <p className="muted">Бара: {p.preferences}</p>}
      <div className="stats two">
        <Stat label="Буџет">{money(p.minimumBudget)} – {money(p.maximumBudget)}</Stat>
        <Stat label="Навики">{p.isSmoker ? 'Пушач' : 'Непушач'} · {p.hasPets ? 'има миленик' : 'без миленик'}</Stat>
      </div>
      <button className="btn ghost" onClick={() => onChat(p.userId)}>Пиши порака <Arrow up /></button>
    </article>
  )
}

export default function Roommates({ auth }) {
  const navigate = useNavigate()
  const [tab, setTab] = useState('all')
  const [list, setList] = useState(null)
  const [filter, setFilter] = useState({ location: '', minBudget: '', maxBudget: '' })
  const [query, setQuery] = useState('')
  const [profile, setProfile] = useState(EMPTY)
  const [exists, setExists] = useState(false)
  const [error, setError] = useState('')
  const [info, setInfo] = useState('')

  useEffect(() => {
    api('/roommate-profiles/me').then(p => { setProfile(p); setExists(true) })
      .catch(e => { if (e.status !== 404) setError(e.message) })
  }, [])

  useEffect(() => {
    if (tab === 'mine') return
    let current = true
    setList(null); setError('')
    api(tab === 'all' ? `/roommates?${query}` : '/roommate-matching')
      .then(r => current && setList(r.filter(p => p.userId !== auth.userId)))
      .catch(e => { if (current) { setList([]); setError(e.message) } })
    return () => { current = false }
  }, [tab, query])

  const open = t => { setTab(t); setError(''); setInfo('') }
  const search = e => {
    e.preventDefault()
    setQuery(new URLSearchParams(Object.entries(filter).filter(([, v]) => v !== '')).toString())
  }
  const chat = async otherUserId => {
    try {
      const c = await api('/conversations', { method: 'POST', body: { otherUserId, listingId: null } })
      navigate(`/messages/${c.id}`)
    } catch (e) { setError(e.message) }
  }
  const set = (k, v) => setProfile({ ...profile, [k]: v })
  const field = k => ({ value: profile[k] ?? '', onChange: e => set(k, e.target.value) })

  async function save(e) {
    e.preventDefault()
    setError(''); setInfo('')
    const body = { ...profile, age: Number(profile.age), minimumBudget: Number(profile.minimumBudget), maximumBudget: Number(profile.maximumBudget) }
    try {
      setProfile(await api('/roommate-profiles', { method: exists ? 'PUT' : 'POST', body }))
      setExists(true); setInfo('Профилот е зачуван.')
    } catch (err) { setError(err.message) }
  }
  async function remove() {
    if (!window.confirm('Да го избришам профилот за цимер?')) return
    try {
      await api('/roommate-profiles', { method: 'DELETE' })
      setProfile(EMPTY); setExists(false); setInfo('Профилот е избришан.')
    } catch (err) { setError(err.message) }
  }

  return (
    <>
      <PageHead eyebrow={['Заедно', 'Цимери']} title="Најди" accent="цимер">
        <p>Направи свој профил, па погледни кој се совпаѓа по буџет, локација и навики.</p>
      </PageHead>
      {tab === 'all' && (
        <section className="band beige">
          <form className="wrap filters" onSubmit={search}>
            <label>Локација<input placeholder="Сите градови" value={filter.location} onChange={e => setFilter({ ...filter, location: e.target.value })} /></label>
            <label>Буџет од (€)<input type="number" min="0" placeholder="0" value={filter.minBudget} onChange={e => setFilter({ ...filter, minBudget: e.target.value })} /></label>
            <label>Буџет до (€)<input type="number" min="0" placeholder="Без лимит" value={filter.maxBudget} onChange={e => setFilter({ ...filter, maxBudget: e.target.value })} /></label>
            <button className="btn">Прикажи <Arrow /></button>
          </form>
        </section>
      )}
      <section className="wrap section">
        <div className="tabs">
          {[['all', 'Сите профили'], ['match', 'Совпаѓања за мене'], ['mine', 'Мој профил']].map(([k, l]) =>
            <button key={k} className={tab === k ? 'on' : ''} onClick={() => open(k)}>{l}</button>)}
        </div>
        <Message error={error} info={info} />
        {tab !== 'mine' && (
          <>
            {!list && <p className="empty">Се вчитува…</p>}
            {list?.length === 0 && !error && <p className="empty">Нема профили за приказ.</p>}
            <div className="people">{list?.map(p => <Person key={p.id} p={p} onChat={chat} />)}</div>
          </>
        )}
        {tab === 'mine' && (
          <form className="form grid" onSubmit={save}>
            <label>Возраст<input required type="number" min="18" max="100" {...field('age')} /></label>
            <label>Буџет од (€)<input required type="number" min="0" max="100000" {...field('minimumBudget')} /></label>
            <label>Буџет до (€)<input required type="number" min="0" max="100000" {...field('maximumBudget')} /></label>
            <label className="wide">Посакувана локација<input maxLength="200" {...field('preferredLocation')} /></label>
            <label className="wide">Начин на живот<textarea rows="3" {...field('lifestyleDescription')} /></label>
            <label className="wide">Што барам кај цимер<textarea rows="3" {...field('preferences')} /></label>
            <div className="wide row">
              <label className="check"><input type="checkbox" checked={profile.isSmoker} onChange={e => set('isSmoker', e.target.checked)} />Пушач</label>
              <label className="check"><input type="checkbox" checked={profile.hasPets} onChange={e => set('hasPets', e.target.checked)} />Имам миленик</label>
            </div>
            <div className="wide row">
              <button className="btn">Зачувај профил <Arrow up /></button>
              {exists && <button type="button" className="btn ghost" onClick={remove}>Избриши профил</button>}
            </div>
          </form>
        )}
      </section>
    </>
  )
}
