import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { QRCodeSVG } from 'qrcode.react'
import { oturumDetayGetir } from './oturumApi'
import type { Oturum } from './tipler'

export default function OturumLobiSayfasi() {
  const { oturumId = '' } = useParams()
  const [oturum, setOturum] = useState<Oturum | null>(null)
  const [hata, setHata] = useState<string | null>(null)
  const [yenileme, setYenileme] = useState(0)
  const [yenileniyor, setYenileniyor] = useState(false)

  useEffect(() => {
    let aktif = true
    async function yenile() {
      if (aktif) setYenileniyor(true)
      try {
        const detay = await oturumDetayGetir(oturumId)
        if (aktif) {
          setOturum(detay)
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

  const katilimUrl = `${window.location.origin}/katil?kod=${encodeURIComponent(oturum.katilimKodu)}`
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
      <section className="rounded-2xl bg-white p-6 shadow-sm">
        <div className="flex flex-wrap items-center justify-between gap-3">
          <h2 className="text-xl font-bold text-slate-800">Lobidekiler ({oturum.katilimcilar.length})</h2>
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
                {katilimci.takmaAd}
              </li>
            ))}
          </ul>
        )}
      </section>
      <p className="text-center text-sm text-slate-500">Lobi katılımcı listesi 3 saniyede bir otomatik yenilenir.</p>
    </section>
  )
}
