import { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { api, fileUrl } from '../api'
import { useFavorites } from '../favorites'
import MapView, { position } from '../components/MapView'
import ImageManager from '../components/ImageManager'
import Reviews from '../components/Reviews'
import { Photo } from '../components/Art'
import { Arrow, Eyebrow, Heart, Message, Stat, UserName } from '../components/ui'
import { TYPES, STATUSES, FLAGS, money, date } from '../labels'

export default function ListingDetails({ auth }) {
  const { id } = useParams()
  const navigate = useNavigate()
  const [listing, setListing] = useState(null)
  const [interests, setInterests] = useState([])
  const [text, setText] = useState('')
  const [info, setInfo] = useState('')
  const [error, setError] = useState('')
  const [shown, setShown] = useState(null)
  const [favorites, toggle] = useFavorites()

  const isOwner = !!listing && auth?.userId === listing.ownerId

  const load = useCallback(() => api(`/listings/${id}`).then(setListing).catch(e => setError(e.message)), [id])
  useEffect(() => { load() }, [load, auth?.userId])
  useEffect(() => {
    if (isOwner) api(`/listings/${id}/interests`).then(setInterests).catch(e => setError(e.message))
    else setInterests([])
  }, [id, isOwner])

  async function run(action) {
    setError(''); setInfo('')
    try { await action() } catch (e) { setError(e.message) }
  }
  const sendInterest = e => {
    e.preventDefault()
    run(async () => {
      await api(`/listings/${id}/interests`, { method: 'POST', body: { message: text } })
      setText(''); setInfo('Интересот е испратен до сопственикот.')
    })
  }
  const chat = otherUserId => run(async () => {
    const c = await api('/conversations', { method: 'POST', body: { otherUserId, listingId: id } })
    navigate(`/messages/${c.id}`)
  })
  const setStatus = status => run(async () => {
    await api(`/listings/${id}/status?status=${status}`, { method: 'PUT' })
    await load()
  })
  const remove = () => window.confirm('Да го избришам огласот?') && run(async () => {
    await api(`/listings/${id}`, { method: 'DELETE' })
    navigate('/listings')
  })

  if (!listing) return <div className="wrap section">{error ? <Message error={error} /> : <p className="empty">Се вчитува…</p>}</div>

  const images = [...listing.images].sort((a, b) => b.isPrimary - a.isPrimary || a.displayOrder - b.displayOrder)
  const words = listing.title.trim().split(' ')
  const accent = words.length > 1 ? words.splice(Math.ceil(words.length / 2)).join(' ') : ''
  const favorite = favorites.includes(listing.id)
  const rows = [
    ['Тип на недвижност', TYPES[listing.propertyType]],
    ...Object.entries(FLAGS).map(([k, l]) => [l, listing[k] ? 'Да' : 'Не']),
    ['Објавен', date(listing.createdAt)]
  ]

  return (
    <>
      <div className="wrap crumbs">
        <Eyebrow items={[<Link to="/listings">Огласи</Link>, listing.city, TYPES[listing.propertyType]]} />
        <button className="save" aria-pressed={favorite} onClick={() => toggle(listing.id)}>
          {favorite ? 'Зачуван' : 'Зачувај оглас'} <Heart filled={favorite} />
        </button>
      </div>

      <section className="wrap detail">
        <div>
          <div className="detail-photo"><Photo listing={listing} src={shown} arch /></div>
          {images.length > 1 && (
            <div className="strip">
              {images.map(i => <button key={i.id} aria-label="Прикажи фотографија" onClick={() => setShown(i.imageUrl)}><img src={fileUrl(i.imageUrl)} alt="" /></button>)}
            </div>
          )}
        </div>
        <div>
          <p className={`status ${listing.status}`}>{STATUSES[listing.status]}</p>
          <h1 className="detail-title">{words.join(' ')} <em>{accent}</em></h1>
          <p className="muted">{listing.address}, {listing.city}</p>
          <div className="stats three">
            <Stat label="Површина">{listing.area} m²</Stat>
            <Stat label="Соби">{listing.numberOfRooms}</Stat>
            <Stat label="Бањи">{listing.numberOfBathrooms}</Stat>
          </div>
          <small className="label">Месечна кирија</small>
          <p className="big-price">{money(listing.price)} <small>{money(Math.round(listing.price / listing.area * 100) / 100)}/m²</small></p>
          <Message error={error} info={info} />

          {!auth && <Link to="/login" className="btn">Најави се за контакт <Arrow up /></Link>}
          {auth && !isOwner && (
            <div className="row">
              <button className="btn" onClick={() => chat(listing.ownerId)}>Пиши му на сопственикот <Arrow up /></button>
              {auth.role === 'Tenant' && <Link className="btn ghost" to={`/payments?receiver=${listing.ownerId}&listing=${listing.id}&amount=${listing.price}`}>Плати депозит <Arrow /></Link>}
            </div>
          )}
          {isOwner && (
            <div className="row">
              <Link className="btn" to={`/listings/${id}/edit`}>Уреди <Arrow up /></Link>
              <select aria-label="Статус" value={listing.status} onChange={e => setStatus(e.target.value)}>
                {Object.entries(STATUSES).map(([v, l]) => <option key={v} value={v}>{l}</option>)}
              </select>
              <button className="btn ghost" onClick={remove}>Избриши</button>
            </div>
          )}
        </div>
      </section>

      <section className="section wrap list-split">
        <div>
          <Eyebrow items={['За огласот']} />
          <h2>Опис и <em>услови</em></h2>
          <p className="description">{listing.description}</p>
        </div>
        <ul className="numbered">
          {rows.map(([k, v], i) => <li key={k}><span className="n">0{i + 1}</span><span>{k}</span><b>{v}</b></li>)}
        </ul>
      </section>

      {position(listing) && (
        <section className="wrap location">
          <Eyebrow items={['Локација', listing.city]} />
          <h2>Каде <em>се наоѓа</em></h2>
          <MapView listings={[listing]} zoom={position(listing).exact ? 15 : 12} />
          {!position(listing).exact && <p className="hint">Приближна локација: сопственикот не ја означил точната адреса.</p>}
        </section>
      )}

      {auth?.role === 'Tenant' && !isOwner && (
        <section className="band beige">
          <form className="wrap list-split" onSubmit={sendInterest}>
            <div><h2>Те <em>интересира?</em></h2><p className="muted">Остави кратка порака; сопственикот ќе ја види кај огласот.</p></div>
            <div>
              <textarea aria-label="Порака" maxLength="1000" rows="4" value={text} onChange={e => setText(e.target.value)} placeholder="Здраво, би сакал/а да го видам станот…" />
              <button className="btn">Испрати интерес <Arrow /></button>
            </div>
          </form>
        </section>
      )}

      {isOwner && (
        <section className="section wrap list-split">
          <ImageManager listing={listing} onChange={load} />
          <div>
            <h3>Заинтересирани ({interests.length})</h3>
            {interests.length === 0 && <p className="muted">Сè уште нема пријави.</p>}
            {interests.map(i => (
              <div className="line" key={i.id}>
                <div><b>{i.firstName} {i.lastName}</b><p>{i.message || '(без порака)'}</p><small>{date(i.createdAt)}</small></div>
                <button className="btn ghost" onClick={() => chat(i.userId)}>Пиши <Arrow up /></button>
              </div>
            ))}
          </div>
        </section>
      )}

      {!isOwner && (
        <section className="band burgundy">
          <div className="wrap">
            <h2>Сопственик: <em>{auth ? <UserName id={listing.ownerId} /> : 'оцени и рецензии'}</em></h2>
            <Reviews userId={listing.ownerId} listingId={listing.id} auth={auth} />
          </div>
        </section>
      )}
    </>
  )
}
