import { useEffect, useState } from 'react'
import { Link, useSearchParams } from 'react-router-dom'
import { api } from '../api'
import { useFavorites } from '../favorites'
import ListingCard from '../components/ListingCard'
import MapView, { position } from '../components/MapView'
import { Arrow, Heart, Message, PageHead, Pager } from '../components/ui'
import { TYPES, FLAGS, money } from '../labels'

const SORTS = {
  '': 'Најнови прво', 'date-false': 'Најстари прво',
  'price-false': 'Цена: растечки', 'price-true': 'Цена: опаѓачки'
}
const MORE = ['minimumPrice', 'maximumArea', 'maximumRooms', 'propertyType', 'isFurnished', 'allowsPets', 'allowsSmoking']

function FilterBand({ initial, onSearch, onSave }) {
  const [f, setF] = useState(initial)
  const [more, setMore] = useState(() => MORE.some(k => k in initial))
  const input = name => ({ value: f[name] ?? '', onChange: e => setF({ ...f, [name]: e.target.value }) })
  const clean = () => Object.fromEntries(Object.entries(f).filter(([, v]) => v !== ''))
  const num = (name, label, placeholder) =>
    <label>{label}<input type="number" min="0" placeholder={placeholder} {...input(name)} /></label>

  return (
    <section className="band beige">
      <form className="wrap" onSubmit={e => { e.preventDefault(); onSearch(clean()) }}>
        <div className="filters">
          <label>Локација<input placeholder="Сите градови" {...input('location')} /></label>
          {num('minimumRooms', 'Број на соби', 'Било колку')}
          {num('minimumArea', 'Површина од (m²)', 'Било која')}
          {num('maximumPrice', 'Цена до (€)', 'Без лимит')}
          <button className="btn">Прикажи огласи <Arrow /></button>
        </div>
        {more && (
          <div className="filters extra">
            {num('minimumPrice', 'Цена од (€)', '0')}
            {num('maximumArea', 'Површина до (m²)', 'Без лимит')}
            {num('maximumRooms', 'Соби најмногу', 'Без лимит')}
            <label>Тип
              <select {...input('propertyType')}>
                <option value="">Сите</option>
                {Object.entries(TYPES).map(([v, l]) => <option key={v} value={v}>{l}</option>)}
              </select>
            </label>
            {Object.entries(FLAGS).map(([name, label]) =>
              <label key={name}>{label}
                <select {...input(name)}><option value="">Сеедно</option><option value="true">Да</option><option value="false">Не</option></select>
              </label>)}
          </div>
        )}
        <div className="row filter-links">
          <button type="button" className="link" onClick={() => setMore(!more)}>{more ? '− Помалку филтри' : '+ Повеќе филтри'}</button>
          <button type="button" className="link" onClick={() => onSearch({})}>Исчисти</button>
          {onSave && <button type="button" className="link" onClick={() => onSave(clean())}>Зачувај пребарување</button>}
        </div>
      </form>
    </section>
  )
}

function Table({ listings, favorites, toggle }) {
  return (
    <div className="table listings-table">
      <div className="tr th">
        <span>Бр.</span><span>Оглас</span><span>Соби</span><span>Метраж</span><span>Тип</span><span>Додатоци</span><span>Цена</span><span>Цена за m²</span><span /><span />
      </div>
      {listings.map((l, i) => (
        <div className="tr" key={l.id}>
          <span className="num">{String(i + 1).padStart(2, '0')}</span>
          <span><Link to={`/listings/${l.id}`} className="stretch">{l.title}</Link><small>{l.city}</small></span>
          <span data-label="Соби">{l.numberOfRooms}</span>
          <span data-label="Метраж">{l.area} m²</span>
          <span data-label="Тип">{TYPES[l.propertyType]}</span>
          <span data-label="Додатоци">{Object.entries(FLAGS).filter(([k]) => l[k]).map(([, v]) => v).join(', ') || '—'}</span>
          <span className="strong">{money(l.price)}</span>
          <span data-label="За m²">{money(Math.round(l.price / l.area * 100) / 100)}</span>
          <button className="icon above" aria-label="Омилен" aria-pressed={favorites.includes(l.id)} onClick={() => toggle(l.id)}><Heart filled={favorites.includes(l.id)} /></button>
          <span className="go"><Arrow up /></span>
        </div>
      ))}
    </div>
  )
}

export default function Listings({ auth }) {
  const [params, setParams] = useSearchParams()
  const [result, setResult] = useState(null)
  const [saved, setSaved] = useState([])
  const [tab, setTab] = useState('all')
  const [error, setError] = useState('')
  const [info, setInfo] = useState('')
  const [favorites, toggle] = useFavorites()
  const [view, setView] = useState('map')
  const [active, setActive] = useState(null)
  const query = params.toString()

  useEffect(() => {
    let current = true
    setError('')
    api(`/listings?pageSize=12&${query}`)
      .then(r => current && setResult(r))
      .catch(e => current && setError(e.message))
    return () => { current = false }
  }, [query])

  const favoriteKey = favorites.join()
  useEffect(() => {
    if (tab !== 'saved') return
    let current = true
    Promise.all(favorites.map(id => api(`/listings/${id}`).catch(() => null)))
      .then(all => current && setSaved(all.filter(Boolean)))
    return () => { current = false }
  }, [tab, favoriteKey])

  const all = Object.fromEntries(params)
  const { page, sortBy, sortDescending, ...filters } = all
  const sort = sortBy ? `${sortBy}-${sortDescending === 'true'}` : ''
  const sorting = sortBy ? { sortBy, sortDescending } : {}

  function changeSort(value) {
    const [by, desc] = value.split('-')
    setParams(value ? { ...filters, sortBy: by, sortDescending: desc } : filters)
  }

  async function save(values) {
    const name = window.prompt('Име на пребарувањето:')
    if (!name) return
    setError(''); setInfo('')
    // зачуваните пребарувања на backend-от немаат тип на недвижност
    const { propertyType, ...body } = values
    for (const key of Object.keys(body)) {
      if (key.startsWith('minimum') || key.startsWith('maximum')) body[key] = Number(body[key])
      else if (key !== 'location') body[key] = body[key] === 'true'
    }
    try {
      await api('/saved-searches', { method: 'POST', body: { name, ...body } })
      setInfo(propertyType ? 'Зачувано (типот на недвижност не се чува).' : 'Пребарувањето е зачувано.')
    } catch (e) { setError(e.message) }
  }

  const rows = tab === 'saved' ? saved.filter(l => favorites.includes(l.id)) : result?.listings

  return (
    <>
      <PageHead eyebrow={['Понуда', result && `${result.totalCount} достапни огласи`]} title="Најди" accent="стан">
        <p>Спореди ги достапните огласи. Кликни на срцето за да го зачуваш тој што ти се допаѓа.</p>
      </PageHead>
      <FilterBand key={query} initial={filters} onSearch={f => setParams({ ...f, ...sorting })} onSave={auth && save} />
      <section className="section wrap">
        <Message error={error} info={info} />
        <div className="tabs">
          <button className={tab === 'all' ? 'on' : ''} onClick={() => setTab('all')}>Сите ({result?.totalCount ?? '…'})</button>
          <button className={tab === 'saved' ? 'on' : ''} onClick={() => setTab('saved')}>Омилени ({favorites.length})</button>
          <span className="spacer" />
          <div className="views" role="group" aria-label="Приказ">
            <button aria-pressed={view === 'map'} onClick={() => setView('map')}>Картички и мапа</button>
            <button aria-pressed={view === 'table'} onClick={() => setView('table')}>Табела</button>
          </div>
          {tab === 'all' && (
            <select aria-label="Сортирање" value={sort} onChange={e => changeSort(e.target.value)}>
              {Object.entries(SORTS).map(([v, l]) => <option key={v} value={v}>{l}</option>)}
            </select>
          )}
        </div>
        {!rows && !error && <p className="empty">Се вчитува…</p>}
        {rows?.length === 0 && <p className="empty">{tab === 'saved' ? 'Немаш омилени огласи.' : 'Нема огласи за овие филтри.'}</p>}
        {rows?.length > 0 && view === 'table' && <Table listings={rows} favorites={favorites} toggle={toggle} />}
        {rows?.length > 0 && view === 'map' && (
          <div className="with-map">
            <div className="cards">
              {rows.map(l => <ListingCard key={l.id} listing={l} favorite={favorites.includes(l.id)} onFavorite={toggle} onHover={setActive} />)}
            </div>
            <aside>
              <MapView listings={rows} active={active} />
              <p className="hint">
                {rows.some(l => position(l)?.exact === false) && 'Ознаките со испрекината рамка се приближни (центар на градот). '}
                {rows.some(l => !position(l)) && 'Некои огласи немаат локација на мапата.'}
              </p>
            </aside>
          </div>
        )}
        {tab === 'all' && result && <Pager page={result.page} totalPages={result.totalPages} onPage={p => setParams({ ...all, page: p })} />}
      </section>
    </>
  )
}
