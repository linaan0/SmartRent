import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { api } from '../api'
import { Arrow, Message, PageHead, Pager, UserName } from '../components/ui'
import { PAY_TYPES, PAY_STATUS, money, date } from '../labels'

export default function Payments({ auth }) {
  const [params, setParams] = useSearchParams()
  const receiverId = params.get('receiver')
  const listingId = params.get('listing')
  const [result, setResult] = useState(null)
  const [page, setPage] = useState(0)
  const [form, setForm] = useState({ amount: params.get('amount') ?? '', type: 'Deposit', cardNumber: '4242424242424242' })
  const [error, setError] = useState('')
  const [info, setInfo] = useState('')
  const pending = result?.items.some(p => p.status === 'Pending')

  const load = () => api(`/payments?PageNumber=${page}&PageSize=10`).then(setResult).catch(e => setError(e.message))
  useEffect(() => { load() }, [page])
  // плаќањето се обработува во позадина
  useEffect(() => {
    if (!pending) return
    const timer = setInterval(load, 3000)
    return () => clearInterval(timer)
  }, [pending, page])

  async function pay(e) {
    e.preventDefault()
    setError(''); setInfo('')
    try {
      await api('/payments', { method: 'POST', body: { receiverId, listingId, amount: Number(form.amount), currency: 'EUR', type: form.type, cardNumber: form.cardNumber || null } })
      setParams({}); setInfo('Плаќањето е примено и се обработува.')
      await load()
    } catch (err) { setError(err.message) }
  }
  const field = k => ({ value: form[k], onChange: e => setForm({ ...form, [k]: e.target.value }) })

  return (
    <>
      <PageHead eyebrow={['Мој профил', 'Sandbox']} title="Твоите" accent="плаќања">
        <p>Ова е тест плаќање: не се наплаќаат вистински пари. Ново плаќање започни од страницата на некој оглас.</p>
      </PageHead>
      {receiverId && (
        <section className="band beige">
          <form className="wrap filters" onSubmit={pay}>
            <label>Прима<span className="static"><UserName id={receiverId} /></span></label>
            <label>Вид<select {...field('type')}><option value="Deposit">Депозит</option><option value="Rent">Кирија</option></select></label>
            <label>Износ (€)<input required type="number" min="0.01" max="1000000" step="0.01" {...field('amount')} /></label>
            <label>Тест картичка<input inputMode="numeric" {...field('cardNumber')} /></label>
            <button className="btn">Плати <Arrow up /></button>
          </form>
        </section>
      )}
      <section className="wrap section">
        <Message error={error} info={info} />
        {result?.items.length === 0 && <p className="empty">Сè уште нема плаќања.</p>}
        {result?.items.length > 0 && (
          <div className="table payments-table">
            <div className="tr th"><span>Датум</span><span>Вид</span><span>Насока</span><span>Износ</span><span>Статус</span></div>
            {result.items.map(p => (
              <div className="tr" key={p.id}>
                <span>{date(p.createdAt)}</span>
                <span>{PAY_TYPES[p.type]}</span>
                <span>{p.userId === auth.userId ? <>До <UserName id={p.receiverId} /></> : <>Од <UserName id={p.userId} /></>}</span>
                <span className="strong">{money(p.amount, p.currency)}</span>
                <span><em className={`badge ${p.status}`}>{PAY_STATUS[p.status]}</em>{p.failureReason && <small>{p.failureReason}</small>}</span>
              </div>
            ))}
          </div>
        )}
        {result && <Pager page={result.pageNumber + 1} totalPages={result.totalPages} onPage={p => setPage(p - 1)} />}
      </section>
    </>
  )
}
