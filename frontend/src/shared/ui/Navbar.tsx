import { useEffect, useState } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'

export default function Navbar() {
  const location = useLocation()
  const navigate = useNavigate()
  const [kullanici, setKullanici] = useState(() => localStorage.getItem('kullanici'))

  useEffect(() => {
    const kullaniciGuncelle = () => setKullanici(localStorage.getItem('kullanici'))
    window.addEventListener('storage', kullaniciGuncelle)
    window.addEventListener('kullanici-guncellendi', kullaniciGuncelle)

    return () => {
      window.removeEventListener('storage', kullaniciGuncelle)
      window.removeEventListener('kullanici-guncellendi', kullaniciGuncelle)
    }
  }, [])

  function cikisYap() {
    localStorage.removeItem('kullanici')
    localStorage.removeItem('kullaniciId')
    setKullanici(null)
    navigate('/giris')
  }

  const linkler = [
    ...(kullanici
      ? [{ baslik: 'Quizlerim', yol: '/quizler' }]
      : [
          { baslik: 'Kayıt Ol', yol: '/kayit' },
          { baslik: 'Giriş Yap', yol: '/giris' },
        ]),
    { baslik: 'Quize Katıl', yol: '/katil' },
    { baslik: 'Örnek CRUD Tablosu', yol: '/ornek-tablo' },
  ]

  return (
    <header className="bg-white border-b border-slate-200 sticky top-0 z-50">
      <div className="max-w-5xl mx-auto px-6 h-16 flex items-center justify-between">
        <Link to="/" className="flex items-center space-x-2">
          <span className="text-xl font-black bg-gradient-to-r from-indigo-600 to-violet-600 bg-clip-text text-transparent">
            Live Quiz
          </span>
          <span className="text-xs font-semibold px-2 py-0.5 rounded-full bg-indigo-50 text-indigo-700">
            v1.0
          </span>
        </Link>

        <nav className="flex items-center space-x-1">
          {linkler.map(({ baslik, yol }) => {
            const aktif = location.pathname === yol
            return (
              <Link
                key={yol}
                to={yol}
                className={`px-3 py-1.5 rounded-lg text-sm font-semibold transition-colors ${
                  aktif
                    ? 'bg-indigo-600 text-white'
                    : 'text-slate-600 hover:bg-slate-100 hover:text-slate-900'
                }`}
              >
                {baslik}
              </Link>
            )
          })}
          {kullanici && (
            <div className="ml-3 flex items-center space-x-3">
              <span className="text-sm font-medium text-slate-700">Hoş geldin, {kullanici}</span>
              <button
                type="button"
                onClick={cikisYap}
                className="px-3 py-1.5 rounded-lg text-sm font-semibold text-slate-600 hover:bg-slate-100 hover:text-slate-900"
              >
                Çıkış Yap
              </button>
            </div>
          )}
        </nav>
      </div>
    </header>
  )
}
