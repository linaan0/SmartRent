import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api } from '../api'
import LocationPicker from '../components/LocationPicker'
import { Arrow, Message, PageHead } from '../components/ui'
import { TYPES, FLAGS } from '../labels'

const EMPTY = {
  title: '', description: '', price: '', city: '', address: '', latitude: 0, longitude: 0,
  area: '', numberOfRooms: 1, numberOfBathrooms: 1, propertyType: 'Apartment',
  isFurnished: false, allowsPets: false, allowsSmoking: false
}
// [поле, лабела, дополнителни атрибути]
const FIELDS = [
  ['title', 'Наслов', { maxLength: 150 }],
  ['city', 'Град', { maxLength: 100 }],
  ['address', 'Адреса', { maxLength: 200 }],
  ['price', 'Месечна кирија (€)', { type: 'number', min: 1, max: 1000000, step: '0.01' }],
  ['area', 'Квадратура (m²)', { type: 'number', min: 1, max: 100000, step: 'any' }],
  ['numberOfRooms', 'Соби', { type: 'number', min: 1, max: 100 }],
  ['numberOfBathrooms', 'Бањи', { type: 'number', min: 0, max: 100 }]
]

export default function ListingForm({ id }) {
  const navigate = useNavigate()
  const [data, setData] = useState(id ? null : EMPTY)
  const [error, setError] = useState('')

  useEffect(() => {
    if (id) api(`/listings/${id}`).then(setData).catch(e => setError(e.message))
  }, [id])

  if (!data) return <div className="wrap section">{error ? <Message error={error} /> : <p className="empty">Се вчитува…</p>}</div>

  const set = (name, value) => setData({ ...data, [name]: value })

  async function submit(e) {
    e.preventDefault()
    setError('')
    const body = Object.fromEntries(Object.keys(EMPTY).map(k =>
      [k, k === 'latitude' || k === 'longitude' || FIELDS.some(([n, , a]) => n === k && a.type === 'number') ? Number(data[k]) : data[k]]))
    try {
      if (id) await api(`/listings/${id}`, { method: 'PUT', body })
      const created = id ? null : await api('/listings', { method: 'POST', body })
      navigate(`/listings/${id ?? created.id}`)
    } catch (err) { setError(err.message) }
  }

  return (
    <>
      <PageHead eyebrow={['Сопственик', 'Оглас']} title={id ? 'Уреди' : 'Нов'} accent="оглас">
        {!id && <p>Фотографиите се додаваат на страницата на огласот, по објавувањето.</p>}
      </PageHead>
      <section className="wrap section narrow-top">
        <Message error={error} />
        <form className="form grid" onSubmit={submit}>
          {FIELDS.map(([name, label, attrs]) =>
            <label key={name} className={name === 'title' ? 'wide' : ''}>{label}<input required {...attrs} value={data[name]} onChange={e => set(name, e.target.value)} /></label>)}
          <label>Тип
            <select value={data.propertyType} onChange={e => set('propertyType', e.target.value)}>
              {Object.entries(TYPES).map(([v, l]) => <option key={v} value={v}>{l}</option>)}
            </select>
          </label>
          <LocationPicker latitude={data.latitude} longitude={data.longitude} address={`${data.address}, ${data.city}`}
            onChange={(latitude, longitude) => setData(d => ({ ...d, latitude, longitude }))} />
          <label className="wide">Опис<textarea required maxLength="4000" rows="5" value={data.description} onChange={e => set('description', e.target.value)} /></label>
          <div className="wide row">
            {Object.entries(FLAGS).map(([name, label]) =>
              <label key={name} className="check"><input type="checkbox" checked={data[name]} onChange={e => set(name, e.target.checked)} />{label}</label>)}
          </div>
          <div className="wide"><button className="btn">{id ? 'Зачувај измени' : 'Објави оглас'} <Arrow up /></button></div>
        </form>
      </section>
    </>
  )
}
