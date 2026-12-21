import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { QRCodeSVG } from 'qrcode.react'
import { oturumDetayGetir, oturumuBaslat } from './oturumApi'
import type { Oturum } from './tipler'

export default function OturumLobiSayfasi() {
  const { oturumId = '' } = useParams()
  const [oturum, setOturum] = useState<Oturum | null>(null)
  const [hata, setHata] = useState<string | null>(null)
  const [yenileme, setYenileme] = useState(0)
  const [yenileniyor, setYenileniyor] = useState(false)
  const [kopyalamaDurumu, setKopyalamaDurumu] = useState<'bekliyor' | 'basarili' | 'hata'>('bekliyor')

  async function koduKopyala(kod: string) {
    setKopyalamaDurumu('bekliyor')
    try {
      await navigator.clipboard.writeText(kod)
      setKopyalamaDurumu('basarili')
    } catch {
      setKopyalamaDurumu('hata')
    }
  }

  async function quiziBaslat() {
    try {
      await oturumuBaslat(oturumId)
      window.location.assign(`/oturumlar/${oturumId}/oyun`)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Quiz başlatılamadı.')
    }
  }

  useEffect(() => {
    let aktif = true
    async function yenile() {
      if (aktif) setYenileniyor(true)
      try {
        const detay = await oturumDetayGetir(oturumId)
        if (aktif) {
          setOturum(detay)
          if (detay.durum !== 'Lobi') window.location.assign(`/oturumlar/${oturumId}/oyun`)
          setHata(null)
        }
      } catch (err) {
        if (aktif) setHata(err instanceof Error ? err.message : 'Oturum bilgisi alınamadı.')
      } finally {
        if (aktif) setYenileniyor(false)
      }
    }

    void yenile()
    const zamanlayici = window.setInterval(() => void yenile(), 3000)
    return () => {
      aktif = false
      window.clearInterval(zamanlayici)
    }
  }, [oturumId, yenileme])

  if (hata && !oturum) {
    return <p role="alert" className="mx-auto mt-10 max-w-xl rounded-lg bg-red-50 p-4 text-red-700">{hata}</p>
  }
  if (!oturum) return <p className="py-10 text-center text-slate-500">Lobi açılıyor...</p>

  const katilimAdresi = new URL(
    '/katil',
    import.meta.env.VITE_JOIN_ORIGIN || window.location.origin,
  )
  katilimAdresi.searchParams.set('kod', oturum.katilimKodu)
  const katilimUrl = katilimAdresi.toString()
  return (
    <section className="mx-auto max-w-5xl space-y-6 p-6">
      <Link to={`/quizler/${oturum.quizId}`} className="text-sm font-semibold text-indigo-600">← Quize dön</Link>
      <header className="text-center">
        <p className="text-sm font-semibold uppercase tracking-wide text-indigo-600">{oturum.quizBasligi}</p>
        <h1 className="mt-2 text-3xl font-bold text-slate-800">Katılımcı lobisi</h1>
      </header>
      {hata && <p role="alert" className="rounded-lg bg-amber-50 p-3 text-amber-800">{hata} Katılımcı listesi yenilenemedi.</p>}
      <div className="grid items-center gap-6 rounded-2xl bg-white p-6 shadow-sm md:grid-cols-2">
        <div className="text-center">
          <p className="text-sm font-medium text-slate-500">Katılım kodu</p>
          <p className="my-3 text-5xl font-black tracking-[0.3em] text-slate-900">{oturum.katilimKodu}</p>
          <button
            type="button"
            onClick={() => void koduKopyala(oturum.katilimKodu)}
            className="rounded-lg bg-indigo-600 px-4 py-2 text-sm font-semibold text-white hover:bg-indigo-700"
          >
            {kopyalamaDurumu === 'basarili' ? 'Kopyalandı!' : 'Kodu Kopyala'}
          </button>
          {kopyalamaDurumu === 'hata' && (
            <p role="alert" className="mt-2 text-sm text-red-700">Kod kopyalanamadı. Tarayıcı izinlerini kontrol edin.</p>
          )}
          <p className="text-slate-600">Katılımcılar <strong>/katil</strong> sayfasında kodu girebilir.</p>
        </div>
        <div className="flex flex-col items-center gap-3 rounded-2xl border-2 border-indigo-200 bg-indigo-50 p-5">
          <p className="text-sm font-bold uppercase tracking-wide text-indigo-700">QR ile Katıl</p>
          <div className="rounded-xl border border-slate-200 bg-white p-3 shadow-sm" role="img" aria-label="Katılım QR kodu">
            <QRCodeSVG
              value={katilimUrl}
              size={180}
              level="M"
              bgColor="#ffffff"
              fgColor="#1e293b"
              marginSize={2}
              title={`Katılım kodu ${oturum.katilimKodu}`}
            />
          </div>
          <a href={katilimUrl} className="text-sm font-semibold text-indigo-600 underline" target="_blank" rel="noreferrer">
            Katılım bağlantısını aç
          </a>
        </div>
      </div>
      {oturum.durum === 'Lobi' && (
        <button
          type="button"
          disabled={oturum.katilimcilar.length === 0}
          onClick={() => void quiziBaslat()}
          className="mx-auto block rounded-xl bg-emerald-600 px-8 py-4 text-lg font-bold text-white shadow-sm hover:bg-emerald-700 disabled:cursor-not-allowed disabled:opacity-50"
        >
          ▶ Quizi Başlat
        </button>
      )}
      <section className="rounded-2xl bg-white p-6 shadow-sm">
        <div className="flex flex-wrap items-center justify-between gap-3">
          <h2 className="text-xl font-bold text-slate-800">Katılımcılar ({oturum.katilimcilar.length})</h2>
          <button
            type="button"
            disabled={yenileniyor}
            onClick={() => setYenileme((deger) => deger + 1)}
            className="rounded-lg border border-slate-300 px-3 py-2 text-sm font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50"
          >
            {yenileniyor ? 'Yenileniyor...' : '🔄 Yenile'}
          </button>
        </div>
        {oturum.katilimcilar.length === 0 ? (
          <p className="mt-4 text-slate-500">Henüz katılımcı yok. Kod veya QR bağlantısını paylaşın.</p>
        ) : (
          <ul className="mt-4 grid gap-2 sm:grid-cols-2 lg:grid-cols-3">
            {oturum.katilimcilar.map((katilimci) => (
              <li key={katilimci.id} className="rounded-lg bg-slate-50 px-4 py-3 font-medium text-slate-700">
                <div className="flex items-center justify-between gap-3">
                  <span>{katilimci.takmaAd}</span>
                  <span
                    className={`shrink-0 rounded-full px-2.5 py-1 text-xs font-semibold ${
                      katilimci.geciciMi
                        ? 'bg-amber-100 text-amber-800'
                        : 'bg-emerald-100 text-emerald-800'
                    }`}
                  >
                    {katilimci.geciciMi ? 'Misafir' : 'Üye'}
                  </span>
                </div>
              </li>
            ))}
          </ul>
        )}
      </section>
      <p className="text-center text-sm text-slate-500">Lobi katılımcı listesi 3 saniyede bir otomatik yenilenir.</p>
    </section>
  )
}
