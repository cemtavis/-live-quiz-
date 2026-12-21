import { useEffect, useState } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { oyunDurumuGetir, oturumaKatil } from './oturumApi'
import type { Katilimci } from './tipler'

export default function KatilSayfasi() {
  const [searchParams] = useSearchParams()
  const navigate = useNavigate()
  const [katilimKodu, setKatilimKodu] = useState(searchParams.get('kod') ?? '')
  const [takmaAd, setTakmaAd] = useState('')
  const [katilimci, setKatilimci] = useState<Katilimci | null>(null)
  const [hata, setHata] = useState<string | null>(null)
  const [yukleniyor, setYukleniyor] = useState(false)

  useEffect(() => {
    if (!katilimci) return
    let aktif = true
    async function bekle() {
      try {
        const durum = await oyunDurumuGetir(katilimci!.oturumId)
        if (!aktif) return
        if (durum.durum === 'SoruAktif') {
          navigate(`/oyun/${katilimci!.oturumId}`, { replace: true })
        } else if (durum.durum === 'Tamamlandi') {
          navigate(`/oturumlar/${katilimci!.oturumId}/sonuc`, { replace: true })
        }
      } catch {
        // Bir sonraki sorguda tekrar denenir.
      }
    }
    void bekle()
    const zamanlayici = window.setInterval(() => void bekle(), 2000)
    return () => {
      aktif = false
      window.clearInterval(zamanlayici)
    }
  }, [katilimci, navigate])

  async function katil(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setHata(null)
    setYukleniyor(true)
    try {
      const uyeId = localStorage.getItem('kullaniciId')
      const sonuc = await oturumaKatil({
        katilimKodu,
        takmaAd,
        kullaniciId: uyeId,
      })
      sessionStorage.setItem('katilimciId', sonuc.id)
      sessionStorage.setItem(`katilimciId:${sonuc.oturumId}`, sonuc.id)
      setKatilimci(sonuc)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Lobiye katılınamadı.')
    } finally {
      setYukleniyor(false)
    }
  }

  if (katilimci) {
    return (
      <section className="mx-auto mt-12 max-w-lg rounded-2xl bg-white p-8 text-center shadow-sm">
        <div className="text-4xl" aria-hidden="true">✓</div>
        <h1 className="mt-3 text-2xl font-bold text-slate-800">Hoş geldin, {katilimci.takmaAd}!</h1>
        <p className="mt-2 text-slate-600">Lobiye katıldınız. Host oyunu başlatana kadar bekleyin.</p>
      </section>
    )
  }

  return (
    <section className="mx-auto mt-10 max-w-lg rounded-2xl bg-white p-6 shadow-sm sm:p-8">
      <h1 className="text-3xl font-bold text-slate-800">Quiz'e katıl</h1>
      <p className="mt-2 text-slate-600">Lobiye katılmak için kodunuzu ve bir takma ad girin.</p>
      {hata && <p role="alert" className="mt-5 rounded-lg bg-red-50 p-3 text-red-700">{hata}</p>}
      <form className="mt-6 space-y-4" onSubmit={(event) => void katil(event)}>
        <label className="grid gap-1 text-sm font-medium text-slate-700">
          Katılım kodu
          <input
            required
            maxLength={10}
            autoComplete="one-time-code"
            value={katilimKodu}
            onChange={(event) => setKatilimKodu(event.target.value.toUpperCase())}
            className="rounded-lg border border-slate-300 px-3 py-3 text-center text-xl font-bold uppercase tracking-[0.2em]"
            placeholder="A7K9P2"
          />
        </label>
        <label className="grid gap-1 text-sm font-medium text-slate-700">
          Takma ad
          <input
            required
            maxLength={50}
            minLength={3}
            value={takmaAd}
            onChange={(event) => setTakmaAd(event.target.value)}
            className="rounded-lg border border-slate-300 px-3 py-3"
            placeholder="Adınızı yazın"
          />
        </label>
        <button
          type="submit"
          disabled={yukleniyor}
          className="w-full rounded-lg bg-indigo-600 px-4 py-3 font-semibold text-white hover:bg-indigo-700 disabled:opacity-50"
        >
          {yukleniyor ? 'Katılınıyor...' : 'Katıl'}
        </button>
      </form>
    </section>
  )
}
