import { useState } from 'react'
import { api, fileUrl } from '../api'
import { Arrow, Message } from './ui'

export default function ImageManager({ listing, onChange }) {
  const [url, setUrl] = useState('')
  const [error, setError] = useState('')

  async function run(action) {
    setError('')
    try { await action(); await onChange() } catch (e) { setError(e.message) }
  }

  const add = e => {
    e.preventDefault()
    const displayOrder = Math.max(0, ...listing.images.map(i => i.displayOrder)) + 1
    run(async () => {
      await api(`/listings/${listing.id}/images`, { method: 'POST', body: { imageUrl: url, isPrimary: listing.images.length === 0, displayOrder } })
      setUrl('')
    })
  }

  return (
    <div>
      <h3>Уреди фотографии</h3>
      <Message error={error} />
      <div className="thumbs">
        {listing.images.map(i => (
          <figure key={i.id}>
            <img src={fileUrl(i.imageUrl)} alt="" />
            <figcaption>
              {i.isPrimary ? <span>★ Главна</span>
                : <button className="link" onClick={() => run(() => api(`/listings/images/${i.id}/primary`, { method: 'PUT' }))}>Постави главна</button>}
              <button className="link" onClick={() => run(() => api(`/listings/images/${i.id}`, { method: 'DELETE' }))}>Избриши</button>
            </figcaption>
          </figure>
        ))}
      </div>
      <form className="row" onSubmit={add}>
        <input type="url" required aria-label="Адреса на слика" placeholder="https://… адреса на фотографија" value={url} onChange={e => setUrl(e.target.value)} />
        <button className="btn">Додај <Arrow up /></button>
      </form>
    </div>
  )
}
