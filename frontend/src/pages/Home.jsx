import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api } from '../api'
import { Photo } from '../components/Art'
import { Arrow, Eyebrow, Stat } from '../components/ui'
import { TYPES, money, rooms } from '../labels'

export default function Home({ auth }) {
  const navigate = useNavigate()
  const [result, setResult] = useState(null)
  const [error, setError] = useState('')
  const [city, setCity] = useState('')

  useEffect(() => { api('/listings?pageSize=3').then(setResult).catch(e => setError(e.message)) }, [])

  const search = e => {
    e.preventDefault()
    navigate(`/listings${city ? `?location=${encodeURIComponent(city)}` : ''}`)
  }

  return (
    <>
      <section className="hero wrap">
        <div className="hero-text">
          <Eyebrow items={['Изнајмување', result ? `${result.totalCount} огласи` : 'SmartRent']} />
          <h1>Најди дом што <em>ти одговара</em></h1>
          <p>Станови, куќи и соби директно од сопствениците. Спореди, зачувај пребарување и пиши му на сопственикот на едно место.</p>
          <form className="hero-search" onSubmit={search}>
            <input aria-label="Град или адреса" placeholder="Град или адреса" value={city} onChange={e => setCity(e.target.value)} />
            <button className="btn">Пребарај <Arrow /></button>
          </form>
        </div>
        <Photo variant={0} arch className="hero-photo" />
      </section>

      <section className="section wrap">
        <header className="page-head flush">
          <div>
            <Eyebrow items={['Понуда', 'Најнови']} />
            <h2>Ново <em>во понудата</em></h2>
          </div>
          <div className="lead">
            <p>Последните објавени огласи. <Link to="/listings" className="underline">Погледни ги сите <Arrow /></Link></p>
          </div>
        </header>

        {error && <p className="msg error">{error}</p>}
        {result?.totalCount === 0 && <p className="empty">Сè уште нема објавени огласи.</p>}
        {result?.listings.map((l, i) => (
          <article className="feature" key={l.id}>
            <Link to={`/listings/${l.id}`} className="feature-photo" tabIndex="-1">
              <Photo listing={l} variant={i + 1} arch={i === 0} />
            </Link>
            <div className="feature-text">
              <Eyebrow items={[String(i + 1).padStart(2, '0'), `${l.city}, ${l.address}`]} />
              <h3 className="display">{l.title}</h3>
              <p className="clamp">{l.description}</p>
              <div className="stats two">
                <Stat label="Метраж">{l.area} m²</Stat>
                <Stat label={TYPES[l.propertyType]}>{rooms(l.numberOfRooms)}</Stat>
              </div>
              <div className="row between">
                <Link to={`/listings/${l.id}`} className="btn">Погледни го огласот <Arrow /></Link>
                <strong className="price">{money(l.price)} <small>/ месечно</small></strong>
              </div>
            </div>
          </article>
        ))}
      </section>

      <section className="band burgundy">
        <div className="wrap">
          <h2>Како <em>функционира</em></h2>
          <ol className="steps">
            {[
              ['Пребарај', 'Филтрирај по град, цена, соби и површина. Зачувај го пребарувањето за подоцна.'],
              ['Јави се', 'Испрати интерес или порака директно до сопственикот.'],
              ['Плати', 'Депозит и кирија преку тест (sandbox) плаќање, со историја и статус.']
            ].map(([t, d], i) => <li key={t}><span>0{i + 1}</span><h3>{t}</h3><p>{d}</p></li>)}
          </ol>
        </div>
      </section>

      <section className="section wrap split">
        <Photo variant={2} arch />
        <div>
          <Eyebrow items={['Цимери', 'Совпаѓање']} />
          <h2>Не сакаш <em>сам да живееш?</em></h2>
          <p>Направи профил со буџет, локација и навики. SmartRent ги предлага луѓето што се совпаѓаат со тебе.</p>
          <Link to={auth ? '/roommates' : '/login'} className="btn">Најди цимер <Arrow up /></Link>
        </div>
      </section>
    </>
  )
}
