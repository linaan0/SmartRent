import { useEffect, useState } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter, Routes, Route, Link, NavLink, Navigate, useLocation, useNavigate, useParams } from 'react-router-dom'
import '@fontsource/cormorant-garamond/500.css'
import '@fontsource/cormorant-garamond/500-italic.css'
import '@fontsource/cormorant-garamond/600.css'
import '@fontsource/manrope/400.css'
import '@fontsource/manrope/500.css'
import '@fontsource/manrope/700.css'
import '@fontsource/ibm-plex-mono/400.css'
import './styles.css'
import { api, getAuth, setAuth } from './api'
import { useFavorites } from './favorites'
import ChatWidget from './components/ChatWidget'
import { Arrow, Heart } from './components/ui'
import { ROLES } from './labels'
import Home from './pages/Home'
import Listings from './pages/Listings'
import ListingDetails from './pages/ListingDetails'
import ListingForm from './pages/ListingForm'
import SavedSearches from './pages/SavedSearches'
import Login from './pages/Login'
import Roommates from './pages/Roommates'
import Messages from './pages/Messages'
import Notifications from './pages/Notifications'
import Payments from './pages/Payments'
import Profile from './pages/Profile'

function Guard({ auth, role, children }) {
  if (!auth) return <Navigate to="/login" replace />
  if (role && auth.role !== role) return <Navigate to="/" replace />
  return children
}

// key: нова форма за секој оглас
function EditRoute() {
  const { id } = useParams()
  return <ListingForm key={id} id={id} />
}

function Header({ auth }) {
  const navigate = useNavigate()
  const { pathname } = useLocation()
  const [unread, setUnread] = useState(0)
  const [open, setOpen] = useState(false)
  const [favorites] = useFavorites()

  useEffect(() => { setOpen(false); window.scrollTo(0, 0) }, [pathname])
  useEffect(() => {
    if (!auth) return setUnread(0)
    const load = () => api('/notifications/unread-count').then(r => setUnread(r.count)).catch(() => {})
    load()
    const timer = setInterval(load, 15000)
    window.addEventListener('notifications', load)
    return () => { clearInterval(timer); window.removeEventListener('notifications', load) }
  }, [auth?.userId, pathname])

  return (
    <header className="site">
      <div className="topline">
        <div className="wrap">
          <span>{auth ? `${auth.firstName} ${auth.lastName} · ${ROLES[auth.role]}` : 'Изнајмување станови, куќи и соби'}</span>
          {auth
            ? <button onClick={() => { setAuth(null); navigate('/') }}>Одјави се</button>
            : <Link to="/login">Најави се</Link>}
        </div>
      </div>
      <div className="wrap bar">
        <Link to="/" className="logo">
          <svg viewBox="0 0 40 40" width="34" height="34" aria-hidden="true">
            <path d="M6 37V18C6 9 13 3 22 3h12v34" fill="none" stroke="currentColor" strokeWidth="1.6" />
            <path d="M15 37V24h10v13M2 37h36" fill="none" stroke="currentColor" strokeWidth="1.6" />
          </svg>
          <span>SmartRent</span>
        </Link>
        <button className="menu" aria-expanded={open} onClick={() => setOpen(!open)}>Мени</button>
        <nav className={open ? 'open' : ''}>
          <NavLink to="/" end>Почетна</NavLink>
          <NavLink to="/listings" end>Огласи</NavLink>
          <NavLink to="/roommates">Цимери</NavLink>
          {auth && <>
            <NavLink to="/messages">Пораки</NavLink>
            <NavLink to="/payments">Плаќања</NavLink>
            <NavLink to="/saved-searches">Пребарувања</NavLink>
            <NavLink to="/notifications">Известувања{unread > 0 && <sup>{unread}</sup>}</NavLink>
            <NavLink to="/profile">Профил</NavLink>
          </>}
        </nav>
        <span className="fav" title="Омилени огласи"><Heart filled={favorites.length > 0} />{favorites.length > 0 && <sup>{favorites.length}</sup>}</span>
        {auth?.role === 'Owner'
          ? <Link to="/listings/new" className="btn ghost">Објави оглас <Arrow up /></Link>
          : <Link to="/listings" className="btn ghost">Најди стан <Arrow up /></Link>}
      </div>
    </header>
  )
}

function Footer() {
  return (
    <footer>
      <div className="wrap">
        <div>
          <p className="footer-title">Следниот <em>дом</em> почнува тука.</p>
          <Link to="/listings" className="btn light">Погледни огласи <Arrow /></Link>
        </div>
        <div className="footer-links">
          <Link to="/listings">Огласи</Link>
          <Link to="/roommates">Цимери</Link>
          <Link to="/login">Сметка</Link>
          <small>© {new Date().getFullYear()} SmartRent</small>
        </div>
      </div>
    </footer>
  )
}

function App() {
  const [auth, setState] = useState(getAuth)
  useEffect(() => {
    const sync = () => setState(getAuth())
    window.addEventListener('auth', sync)
    return () => window.removeEventListener('auth', sync)
  }, [])
  const guard = (page, role) => <Guard auth={auth} role={role}>{page}</Guard>

  return (
    <>
      <Header auth={auth} />
      <main>
        <Routes>
          <Route path="/" element={<Home auth={auth} />} />
          <Route path="/listings" element={<Listings auth={auth} />} />
          <Route path="/listings/new" element={guard(<ListingForm />, 'Owner')} />
          <Route path="/listings/:id" element={<ListingDetails auth={auth} />} />
          <Route path="/listings/:id/edit" element={guard(<EditRoute />, 'Owner')} />
          <Route path="/login" element={<Login />} />
          <Route path="/roommates" element={guard(<Roommates auth={auth} />)} />
          <Route path="/messages" element={guard(<Messages auth={auth} />)} />
          <Route path="/messages/:id" element={guard(<Messages auth={auth} />)} />
          <Route path="/notifications" element={guard(<Notifications />)} />
          <Route path="/payments" element={guard(<Payments auth={auth} />)} />
          <Route path="/saved-searches" element={guard(<SavedSearches />)} />
          <Route path="/profile" element={guard(<Profile auth={auth} />)} />
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </main>
      <Footer />
      <ChatWidget />
    </>
  )
}

createRoot(document.getElementById('root')).render(<BrowserRouter><App /></BrowserRouter>)
