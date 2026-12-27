import { Link } from 'react-router-dom'
import { Photo } from './Art'
import { Arrow, Heart } from './ui'
import { TYPES, money, rooms } from '../labels'

export default function ListingCard({ listing: l, favorite, onFavorite, onHover }) {
  return (
    <article className="card" onMouseEnter={() => onHover(l.id)} onMouseLeave={() => onHover(null)} onFocus={() => onHover(l.id)}>
      <Photo listing={l} />
      <button className="card-heart" aria-label="Омилен" aria-pressed={favorite} onClick={() => onFavorite(l.id)}><Heart filled={favorite} /></button>
      <div className="card-body">
        <p className="card-place">{l.city} · {TYPES[l.propertyType]}</p>
        <h3><Link to={`/listings/${l.id}`} className="stretch">{l.title}</Link></h3>
        <p className="muted">{l.address}</p>
        <p className="card-facts"><span>{l.area} m²</span><span>{rooms(l.numberOfRooms)}</span><span>{l.isFurnished ? 'Наместен' : 'Ненаместен'}</span></p>
        <p className="card-price"><strong>{money(l.price)}</strong> <small>/ месечно</small><Arrow up /></p>
      </div>
    </article>
  )
}
