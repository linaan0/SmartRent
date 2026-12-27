import { useEffect, useState } from 'react'

// Омилени огласи: се чуваат само во овој прелистувач (backend-от нема ваква функција)
const read = () => { try { return JSON.parse(localStorage.getItem('favorites')) ?? [] } catch { return [] } }

export function useFavorites() {
  const [ids, setIds] = useState(read)
  useEffect(() => {
    const sync = () => setIds(read())
    window.addEventListener('favorites', sync)
    return () => window.removeEventListener('favorites', sync)
  }, [])
  const toggle = id => {
    const next = ids.includes(id) ? ids.filter(x => x !== id) : [...ids, id]
    try { localStorage.setItem('favorites', JSON.stringify(next)) } catch { /* приватен режим */ }
    setIds(next)
    window.dispatchEvent(new Event('favorites'))
  }
  return [ids, toggle]
}
