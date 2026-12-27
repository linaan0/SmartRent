import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api, setAuth } from '../api'
import { Photo } from '../components/Art'
import { Arrow, Eyebrow, Message } from '../components/ui'

export default function Login() {
  const navigate = useNavigate()
  const [register, setRegister] = useState(false)
  const [f, setF] = useState({ email: '', password: '', firstName: '', lastName: '', role: 'Tenant' })
  const [error, setError] = useState('')
  const input = name => ({ required: true, value: f[name], onChange: e => setF({ ...f, [name]: e.target.value }) })

  async function submit(e) {
    e.preventDefault()
    setError('')
    const body = register ? f : { email: f.email, password: f.password }
    try {
      setAuth(await api(`/auth/${register ? 'register' : 'login'}`, { method: 'POST', body }))
      navigate('/')
    } catch (err) { setError(err.status === 401 ? 'Погрешна е-пошта или лозинка.' : err.message) }
  }

  return (
    <section className="wrap section split auth">
      <Photo variant={1} arch />
      <form className="form" onSubmit={submit}>
        <Eyebrow items={['SmartRent', register ? 'Нова сметка' : 'Добредојде']} />
        <h1>{register ? <>Направи <em>сметка</em></> : <>Најави <em>се</em></>}</h1>
        <Message error={error} />
        {register && (
          <div className="pair">
            <label>Име<input {...input('firstName')} /></label>
            <label>Презиме<input {...input('lastName')} /></label>
          </div>
        )}
        <label>Е-пошта<input type="email" {...input('email')} /></label>
        <label>Лозинка<input type="password" {...input('password')} /></label>
        {register && (
          <>
            <p className="hint">Барем 8 знаци: голема и мала буква, бројка и симбол.</p>
            <label>Јас сум<select {...input('role')}><option value="Tenant">Кирајџија</option><option value="Owner">Сопственик</option></select></label>
          </>
        )}
        <button className="btn">{register ? 'Регистрирај се' : 'Најави се'} <Arrow up /></button>
        <button type="button" className="link" onClick={() => { setRegister(!register); setError('') }}>{register ? 'Веќе имам сметка' : 'Немам сметка — регистрирај ме'}</button>
      </form>
    </section>
  )
}
