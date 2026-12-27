import { useEffect, useRef } from 'react'
import { useNavigate } from 'react-router-dom'
import L from 'leaflet'
import 'leaflet/dist/leaflet.css'
import { money } from '../labels'

// Приближни координати на градови, за огласи без точна локација
const CITIES = [
  [['скопје', 'skopje'], 41.9973, 21.428], [['битола', 'bitola'], 41.0297, 21.3292],
  [['охрид', 'ohrid'], 41.1231, 20.8016], [['куманово', 'kumanovo'], 42.1322, 21.7144],
  [['прилеп', 'prilep'], 41.3464, 21.5542], [['тетово', 'tetovo'], 42.0106, 20.9714],
  [['велес', 'veles'], 41.7153, 21.7756], [['штип', 'stip', 'štip'], 41.7458, 22.1958],
  [['струмица', 'strumica'], 41.4378, 22.6427], [['гостивар', 'gostivar'], 41.7958, 20.9086],
  [['кавадарци', 'kavadarci'], 41.4331, 22.0119], [['кочани', 'kocani', 'kočani'], 41.9164, 22.4128],
  [['струга', 'struga'], 41.1778, 20.6783], [['кичево', 'kicevo', 'kičevo'], 41.5127, 20.9589],
  [['гевгелија', 'gevgelija'], 41.1392, 22.5025]
]

export function position(listing) {
  if (listing.latitude || listing.longitude) return { at: [listing.latitude, listing.longitude], exact: true }
  const city = listing.city.trim().toLowerCase()
  const found = CITIES.find(([names]) => names.includes(city))
  return found ? { at: [found[1], found[2]], exact: false } : null
}

const CENTER = [41.61, 21.75]
export function createMap(element) {
  const map = L.map(element, { scrollWheelZoom: false }).setView(CENTER, 8)
  L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
    maxZoom: 19, attribution: '© <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
  }).addTo(map)
  return map
}
export const pin = (label, className = '') =>
  L.divIcon({ className: 'pin-box', html: `<span class="pin ${className}">${label}</span>`, iconSize: [0, 0] })

export default function MapView({ listings, active, zoom = 13 }) {
  const element = useRef(null)
  const map = useRef(null)
  const markers = useRef(new Map())
  const navigate = useNavigate()

  useEffect(() => {
    map.current = createMap(element.current)
    return () => map.current.remove()
  }, [])

  const key = listings.map(l => `${l.id}:${l.latitude}:${l.longitude}:${l.price}`).join()
  useEffect(() => {
    const layer = L.layerGroup().addTo(map.current)
    const used = {}
    const points = []
    markers.current = new Map()
    for (const l of listings) {
      const p = position(l)
      if (!p) continue
      // огласите на иста точка малку ги разместуваме за да се гледаат сите
      const spot = p.at.join()
      const n = used[spot] = (used[spot] ?? -1) + 1
      const at = [p.at[0] - n * 0.0025, p.at[1] + n * 0.0015]
      points.push(at)
      const marker = L.marker(at, { icon: pin(money(l.price), p.exact ? '' : 'approx'), title: l.title, keyboard: true })
        .on('click', () => navigate(`/listings/${l.id}`)).addTo(layer)
      markers.current.set(l.id, marker)
    }
    if (points.length) map.current.fitBounds(points, { padding: [50, 50], maxZoom: zoom, animate: false })
    return () => layer.remove()
  }, [key])

  useEffect(() => {
    markers.current.forEach((m, id) => {
      m.getElement()?.querySelector('.pin')?.classList.toggle('on', id === active)
      m.setZIndexOffset(id === active ? 1000 : 0)
    })
  }, [active, key])

  return <div className="map" ref={element} />
}
