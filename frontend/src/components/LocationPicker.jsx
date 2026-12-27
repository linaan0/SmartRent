import { useEffect, useRef, useState } from 'react'
import { createMap, pin } from './MapView'
import L from 'leaflet'

// Клик на мапата ја поставува локацијата на огласот
export default function LocationPicker({ latitude, longitude, address, onChange }) {
  const element = useRef(null)
  const map = useRef(null)
  const marker = useRef(null)
  const change = useRef(onChange)
  change.current = onChange
  const [note, setNote] = useState('')
  const lat = Number(latitude), lng = Number(longitude)
  const set = lat !== 0 || lng !== 0

  useEffect(() => {
    map.current = createMap(element.current)
    map.current.on('click', e => change.current(+e.latlng.lat.toFixed(6), +e.latlng.lng.toFixed(6)))
    return () => { map.current.remove(); marker.current = null }
  }, [])

  useEffect(() => {
    marker.current?.remove()
    marker.current = null
    if (!set) return
    marker.current = L.marker([lat, lng], { icon: pin('Тука', 'on') }).addTo(map.current)
    if (!map.current.getBounds().contains([lat, lng]) || map.current.getZoom() < 12) map.current.setView([lat, lng], 15, { animate: false })
  }, [lat, lng])

  async function find() {
    setNote('Барам…')
    try {
      const res = await fetch(`https://nominatim.openstreetmap.org/search?format=json&limit=1&q=${encodeURIComponent(address)}`)
      const [hit] = await res.json()
      if (!hit) return setNote('Адресата не е пронајдена. Кликни на мапата.')
      onChange(+Number(hit.lat).toFixed(6), +Number(hit.lon).toFixed(6))
      setNote('Провери ја точката и поправи ја со клик ако треба.')
    } catch { setNote('Пребарувањето не успеа. Кликни на мапата.') }
  }

  return (
    <div className="wide picker">
      <div className="row between">
        <span className="label">Локација на мапа</span>
        <div className="row">
          <button type="button" className="link" onClick={find}>Најди по адреса</button>
          {set && <button type="button" className="link" onClick={() => { onChange(0, 0); setNote('') }}>Отстрани</button>}
        </div>
      </div>
      <div className="map" ref={element} />
      <p className="hint">{note || (set ? `${lat}, ${lng}` : 'Кликни на мапата за да ја означиш точната локација.')}</p>
    </div>
  )
}
