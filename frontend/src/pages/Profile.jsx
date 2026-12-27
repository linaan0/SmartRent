import { useEffect, useState } from 'react'
import { api, fileUrl, getAuth, setAuth } from '../api'
import Reviews from '../components/Reviews'
import { Arrow, Message, PageHead } from '../components/ui'
import { ROLES, date } from '../labels'

export default function Profile({ auth }) {
  const [user, setUser] = useState(null)
  const [form, setForm] = useState({ firstName: '', lastName: '', phoneNumber: '' })
  const [pass, setPass] = useState({ currentPassword: '', newPassword: '' })
  const [error, setError] = useState('')
  const [info, setInfo] = useState('')

  const fill = u => { setUser(u); setForm({ firstName: u.firstName, lastName: u.lastName, phoneNumber: u.phoneNumber ?? '' }) }
  useEffect(() => { api('/users/me').then(fill).catch(e => setError(e.message)) }, [])

  async function run(action, ok) {
    setError(''); setInfo('')
    try { await action(); setInfo(ok) } catch (e) { setError(e.message) }
  }
  const save = e => {
    e.preventDefault()
    run(async () => {
      await api('/users/me', { method: 'PUT', body: form })
      fill(await api('/users/me'))
      setAuth({ ...getAuth(), firstName: form.firstName, lastName: form.lastName })
    }, 'Податоците се зачувани.')
  }
  const changePassword = e => {
    e.preventDefault()
    run(async () => {
      await api('/users/me/password', { method: 'PUT', body: pass })
      setPass({ currentPassword: '', newPassword: '' })
    }, 'Лозинката е сменета.')
  }
  const upload = e => {
    const file = e.target.files[0]
    if (!file) return
    const data = new FormData()
    data.append('file', file)
    run(async () => {
      await api('/users/me/photo', { method: 'POST', body: data })
      fill(await api('/users/me'))
    }, 'Фотографијата е сменета.')
  }
  const field = k => ({ value: form[k], onChange: e => setForm({ ...form, [k]: e.target.value }) })
  const secret = k => ({ type: 'password', required: true, value: pass[k], onChange: e => setPass({ ...pass, [k]: e.target.value }) })

  return (
    <>
      <PageHead eyebrow={[ROLES[auth.role], user && `Член од ${date(user.createdAt)}`]} title="Мој" accent="профил" />
      <section className="wrap section narrow-top">
        <Message error={error} info={info} />
        <div className="profile">
          <div>
            <div className="photo arch avatar">
              {user?.profilePictureUrl ? <img src={fileUrl(user.profilePictureUrl)} alt="Профилна фотографија" /> : <span>{auth.firstName[0]}{auth.lastName[0]}</span>}
            </div>
            <label className="btn ghost upload">Смени фотографија<input type="file" accept="image/jpeg,image/png" onChange={upload} /></label>
            <p className="hint">JPG или PNG, најмногу 2 MB.</p>
          </div>
          <form className="form" onSubmit={save}>
            <h3>Лични податоци</h3>
            <label>Име<input required {...field('firstName')} /></label>
            <label>Презиме<input required {...field('lastName')} /></label>
            <label>Телефон<input {...field('phoneNumber')} /></label>
            <p className="hint">{user?.email}</p>
            <button className="btn">Зачувај <Arrow up /></button>
          </form>
          <form className="form" onSubmit={changePassword}>
            <h3>Промени лозинка</h3>
            <label>Сегашна лозинка<input {...secret('currentPassword')} /></label>
            <label>Нова лозинка<input {...secret('newPassword')} /></label>
            <button className="btn ghost">Смени лозинка</button>
          </form>
        </div>
      </section>
      <section className="band burgundy">
        <div className="wrap">
          <h2>Рецензии <em>за тебе</em></h2>
          <Reviews userId={auth.userId} auth={auth} />
        </div>
      </section>
    </>
  )
}
