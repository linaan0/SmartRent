import { useCallback, useEffect, useState } from 'react'
import { api } from '../api'
import { date } from '../labels'
import { Message, UserName } from './ui'

const stars = n => '★'.repeat(n) + '☆'.repeat(5 - n)

export default function Reviews({ userId, listingId, auth }) {
  const [reviews, setReviews] = useState([])
  const [average, setAverage] = useState(0)
  const [rating, setRating] = useState(5)
  const [comment, setComment] = useState('')
  const [error, setError] = useState('')

  const load = useCallback(async () => {
    try {
      setReviews(await api(`/reviews/user/${userId}`))
      setAverage((await api(`/reviews/user/${userId}/average`)).averageRating)
    } catch (e) { setError(e.message) }
  }, [userId])
  useEffect(() => { load() }, [load])

  async function run(action) {
    setError('')
    try { await action(); await load() } catch (e) { setError(e.message) }
  }
  const submit = e => {
    e.preventDefault()
    run(async () => {
      await api('/reviews', { method: 'POST', body: { reviewedUserId: userId, listingId: listingId ?? null, rating, comment } })
      setComment('')
    })
  }
  const canAdd = auth && auth.userId !== userId && !reviews.some(r => r.reviewerId === auth.userId)

  return (
    <div className="reviews">
      <p className="average">{reviews.length ? <>{Number(average).toFixed(1)} <small>од 5 · {reviews.length} {reviews.length === 1 ? 'рецензија' : 'рецензии'}</small></> : <small>Сè уште нема рецензии.</small>}</p>
      <Message error={error} />
      {reviews.map(r => (
        <div className="line" key={r.id}>
          <div>
            <b>{stars(r.rating)}</b>
            <p>{r.comment}</p>
            <small>{auth && <><UserName id={r.reviewerId} /> · </>}{date(r.createdAt)}</small>
          </div>
          {auth?.userId === r.reviewerId && <button className="link" onClick={() => run(() => api(`/reviews/${r.id}`, { method: 'DELETE' }))}>Избриши</button>}
        </div>
      ))}
      {canAdd && (
        <form className="review-form" onSubmit={submit}>
          <select aria-label="Оцена" value={rating} onChange={e => setRating(Number(e.target.value))}>
            {[5, 4, 3, 2, 1].map(n => <option key={n} value={n}>{stars(n)}</option>)}
          </select>
          <input aria-label="Коментар" required maxLength="2000" placeholder="Твојот коментар" value={comment} onChange={e => setComment(e.target.value)} />
          <button className="btn light">Остави рецензија</button>
        </form>
      )}
    </div>
  )
}
