import { useEffect, useRef, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { oyunDurumuGetir, sonrakiSoruyaGec } from './oyunApi'
import type { OyunDurum } from './tipler'

export default function HostOyunSayfasi() {
  const { oturumId = '' } = useParams()
  const navigate = useNavigate()
  const [durum, setDurum] = useState<OyunDurum | null>(null)
  const [kalan, setKalan] = useState<number | null>(null)
  const [hata, setHata] = useState<string | null>(null)
  const otomatikGecisRef = useRef(false)

  useEffect(() => {
    let aktif = true
    async function yenile() {
      try {
        const veri = await oyunDurumuGetir(oturumId)
        if (!aktif) return
        setDurum(veri)
        setHata(null)
        if (veri.durum === 'Tamamlandi') {
          navigate(`/oturumlar/${oturumId}/sonuc`, { replace: true })
        }
      } catch (err) {
        if (aktif) setHata(err instanceof Error ? err.message : 'Oyun durumu alınamadı.')
      }
    }
    void yenile()
    const zamanlayici = window.setInterval(() => void yenile(), 2000)
    return () => { aktif = false; window.clearInterval(zamanlayici) }
  }, [navigate, oturumId])

  useEffect(() => {
    otomatikGecisRef.current = false
    if (!durum?.aktifSoru) {
      setKalan(null)
      return
    }
    function say() {
      const gecen = (Date.now() - new Date(durum!.aktifSoru!.baslamaZamani).getTime()) / 1000
      setKalan(Math.max(0, Math.ceil(durum!.aktifSoru!.sureSaniye - gecen)))
    }
    say()
    const zamanlayici = window.setInterval(say, 250)
    return () => window.clearInterval(zamanlayici)
  }, [durum?.aktifSoru?.oturumSorusuId])

  useEffect(() => {
    const aktifSoru = durum?.aktifSoru
    if (
      durum?.ilerlemeTuru !== 'Zamanli'
      || kalan !== 0
      || durum.durum !== 'SoruAktif'
      || !aktifSoru
      || Date.now() < new Date(aktifSoru.baslamaZamani).getTime() + aktifSoru.sureSaniye * 1000
      || otomatikGecisRef.current
    ) return
    otomatikGecisRef.current = true
    void sonrakiSoruyaGec(oturumId)
  }, [durum, kalan, oturumId])

  async function sonrakiSoru() {
    try {
      const veri = await sonrakiSoruyaGec(oturumId)
      setDurum(veri)
      if (veri.durum === 'Tamamlandi') navigate(`/oturumlar/${oturumId}/sonuc`, { replace: true })
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Sonraki soruya geçilemedi.')
    }
  }

  if (hata && !durum) return <p role="alert" className="mx-auto mt-10 max-w-xl rounded-lg bg-red-50 p-4 text-red-700">{hata}</p>
  if (!durum) return <p className="py-10 text-center text-slate-500">Oyun yükleniyor...</p>

  const sonSoru = durum.aktifSoruSirasi === durum.toplamSoruSayisi

  return (
    <section className="mx-auto max-w-4xl space-y-6 p-6">
      {hata && <p role="alert" className="rounded-lg bg-red-50 p-3 text-red-700">{hata}</p>}
      <header className="flex items-center justify-between rounded-2xl bg-white p-6 shadow-sm">
        <div>
          <p className="text-sm font-medium text-slate-500">Soru {durum.aktifSoruSirasi ?? '-'} / {durum.toplamSoruSayisi}</p>
          <h1 className="mt-2 text-2xl font-bold text-slate-800">{durum.aktifSoru?.metin ?? 'Quiz devam ediyor'}</h1>
        </div>
        {kalan !== null && (
          <div className={`text-5xl font-black ${kalan <= 5 ? 'text-red-600' : 'text-indigo-700'}`}>{kalan}</div>
        )}
      </header>
      {durum.aktifSoru && (
        <>
          <div className="grid gap-3 sm:grid-cols-2">
            {durum.aktifSoru.secenekler.map((secenek, index) => (
              <div key={secenek.id} className="rounded-xl bg-white p-5 text-center font-semibold text-slate-700 shadow-sm">
                <span className="mr-2 text-indigo-600">{String.fromCharCode(65 + index)}.</span>{secenek.metin}
              </div>
            ))}
          </div>
          <div className="flex flex-wrap items-center justify-between gap-3 rounded-xl bg-slate-100 p-4">
            <p className="font-medium text-slate-600">
              {durum.cevapVerenSayisi} / {durum.toplamKatilimciSayisi} cevapladı
            </p>
            {durum.ilerlemeTuru === 'Manuel' && (
              <button
                type="button"
                onClick={() => void sonrakiSoru()}
                className="rounded-lg bg-indigo-600 px-5 py-3 font-bold text-white hover:bg-indigo-700"
              >
                {sonSoru ? 'Quizi Bitir' : 'Sonraki Soru'}
              </button>
            )}
          </div>
        </>
      )}
    </section>
  )
}
