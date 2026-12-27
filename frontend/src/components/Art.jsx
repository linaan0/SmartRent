import { fileUrl } from '../api'

// Оригинална илустрација на зграда: се користи кога огласот нема фотографија
export function Building({ variant = 0 }) {
  const sky = ['#dfe3dc', '#e9ddd0', '#d9dde3'][variant % 3]
  const wall = ['#b98d6f', '#9a4a38', '#c9b79c'][variant % 3]
  const floors = [0, 1, 2, 3]
  return (
    <svg viewBox="0 0 640 480" preserveAspectRatio="xMidYMid slice" role="img" aria-label="Илустрација на станбена зграда">
      <rect width="640" height="480" fill={sky} />
      <circle cx="540" cy="86" r="40" fill="#f6ead6" />
      {variant % 3 === 1
        ? <path d="M140 170 320 62l180 108v260H140z" fill={wall} />
        : <rect x="130" y="96" width="390" height="334" rx={variant % 3 === 0 ? 34 : 4} fill={wall} />}
      {floors.map(f => (
        <g key={f} transform={`translate(0 ${f * 78})`}>
          {[0, 1, 2, 3].map(w => (
            <g key={w}>
              <rect x={172 + w * 84} y="132" width="52" height="56" fill="#2e2a33" />
              <rect x={172 + w * 84} y="132" width="24" height="56" fill={(f + w) % 3 === 0 ? '#e8c792' : '#566070'} />
            </g>
          ))}
          <rect x="140" y="190" width={variant % 3 === 1 ? 360 : 372} height="8" fill="#efe7da" />
          {Array.from({ length: 30 }, (_, i) => <rect key={i} x={146 + i * 12} y="172" width="1.5" height="18" fill="#1b2436" opacity=".55" />)}
        </g>
      ))}
      <rect y="428" width="640" height="52" fill="#57232d" opacity=".9" />
      {[[62, 372, 54], [104, 402, 38], [566, 384, 62], [520, 416, 30]].map(([x, y, r]) => (
        <g key={x}>
          <rect x={x - 3} y={y} width="6" height={430 - y} fill="#3b332c" />
          <circle cx={x} cy={y} r={r} fill="#55664a" />
          <circle cx={x - r / 3} cy={y - r / 3} r={r / 2} fill="#6c7d5a" />
        </g>
      ))}
    </svg>
  )
}

export function Photo({ listing, src, variant, arch, className = '' }) {
  const images = listing?.images ?? []
  const image = src ?? (images.find(i => i.isPrimary) ?? images[0])?.imageUrl
  const pick = variant ?? (listing ? listing.title.length + listing.numberOfRooms : 0)
  return (
    <div className={`photo ${arch ? 'arch' : ''} ${className}`}>
      {image ? <img src={fileUrl(image)} alt={listing?.title ?? ''} /> : <Building variant={pick} />}
    </div>
  )
}
