import { useEffect, useState } from 'react'
import { useParams } from 'react-router-dom'
import {
  oyunDurumuGetir,
  oturumSonuclariGetir,
  sonrakiSoru,
} from './oturumApi'
import type { OturumSonucu, OyunDurumu } from './tipler'

export function SonucPanel({ sonuc }: { sonuc: OturumSonucu }) {
  return (
    <section className="mx-auto max-w-5xl space-y-6 p-6">
      <header className="text-center">
        <p className="text-sm font-semibold uppercase tracking-wide text-indigo-600">{sonuc.quizBasligi}</p>
        <h1 className="mt-2 text-3xl font-bold text-slate-800">Sonuçlar</h1>
      </header>
      <div className="grid gap-6 lg:grid-cols-2">
        <section className="rounded-2xl bg-white p-6 shadow-sm">
          <h2 className="text-xl font-bold text-slate-800">Liderlik Tablosu</h2>
          <ol className="mt-4 space-y-2">
            {sonuc.siralama.map((item) => (
              <li key={item.sira} className="flex items-center justify-between rounded-lg bg-slate-50 px-4 py-3">
                <span><strong>{item.sira}. </strong>{item.takmaAd}</span>
                <span className="font-bold text-indigo-700">{item.toplamPuan} puan · {item.dogruSayisi} doğru</span>
              </li>
            ))}
          </ol>
        </section>
        <section className="rounded-2xl bg-white p-6 shadow-sm">
          <h2 className="text-xl font-bold text-slate-800">Soru İstatistikleri</h2>
          <div className="mt-4 space-y-4">
            {sonuc.soruIstatistikleri.map((item) => (
              <article key={item.soruSirasi} className="rounded-lg border border-slate-200 p-4">
                <p className="font-semibold text-slate-800">{item.soruSirasi}. {item.metin}</p>
                <p className="mt-1 text-sm text-slate-600">{item.dogruSayisi}/{item.toplamCevap} doğru · %{item.dogruOraniYuzde}</p>
                <div className="mt-2 flex flex-wrap gap-2">
                  {item.secenekDagilimi.map((secenek) => (
                    <span key={secenek.secenekId} className="rounded-full bg-indigo-50 px-3 py-1 text-sm text-indigo-700">
                      {secenek.metin ?? 'Şık'}: {secenek.secilmeSayisi}
                    </span>
                  ))}
                </div>
              </article>
            ))}
          </div>
        </section>
      </div>
    </section>
  )
}

export default function HostOyunSayfasi() {
  const { oturumId = '' } = useParams()
  const [durum, setDurum] = useState<OyunDurumu | null>(null)
  const [sonuc, setSonuc] = useState<OturumSonucu | null>(null)
  const [hata, setHata] = useState<string | null>(null)
  const [kalan, setKalan] = useState<number | null>(null)

  useEffect(() => {
    let aktif = true
    async function yenile() {
      try {
        const veri = await oyunDurumuGetir(oturumId)
        if (!aktif) return
        setDurum(veri)
        if (veri.durum === 'Tamamlandi') setSonuc(await oturumSonuclariGetir(oturumId))
      } catch (err) {
        if (aktif) setHata(err instanceof Error ? err.message : 'Oyun durumu alınamadı.')
      }
    }
    void yenile()
    const zamanlayici = window.setInterval(() => void yenile(), 2000)
    return () => { aktif = false; window.clearInterval(zamanlayici) }
  }, [oturumId])

  useEffect(() => {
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
  }, [durum])

  useEffect(() => {
    if (durum?.ilerlemeTuru !== 'Zamanli' || kalan !== 0 || durum.durum !== 'SoruAktif') return
    void sonrakiSoru(oturumId)
  }, [durum, kalan, oturumId])

  if (sonuc) return <SonucPanel sonuc={sonuc} />
  if (hata && !durum) return <p role="alert" className="mx-auto mt-10 max-w-xl rounded-lg bg-red-50 p-4 text-red-700">{hata}</p>
  if (!durum) return <p className="py-10 text-center text-slate-500">Oyun yükleniyor...</p>

  return (
    <section className="mx-auto max-w-4xl space-y-6 p-6">
      <header className="flex items-center justify-between rounded-2xl bg-white p-6 shadow-sm">
        <div>
          <p className="text-sm text-slate-500">Soru {durum.aktifSoruSirasi ?? '-'} / {durum.toplamSoruSayisi}</p>
          <h1 className="mt-1 text-2xl font-bold text-slate-800">{durum.aktifSoru?.metin ?? 'Quiz devam ediyor'}</h1>
        </div>
        {kalan !== null && <div className="text-4xl font-black text-indigo-700">{kalan}</div>}
      </header>
      {durum.aktifSoru && (
        <>
          <div className="grid gap-3 sm:grid-cols-2">
            {durum.aktifSoru.secenekler.map((secenek) => (
              <div key={secenek.id} className="rounded-xl bg-white p-5 text-center font-semibold text-slate-700 shadow-sm">
                {secenek.metin}
              </div>
            ))}
          </div>
          <div className="flex items-center justify-between rounded-xl bg-slate-100 p-4">
            <p className="text-slate-600">{durum.cevapVerenSayisi} / {durum.toplamKatilimciSayisi} cevap verdi</p>
            {durum.ilerlemeTuru === 'Manuel' && (
              <button type="button" onClick={() => void sonrakiSoru(oturumId)} className="rounded-lg bg-indigo-600 px-5 py-3 font-bold text-white">
                Sonraki Soru
              </button>
            )}
          </div>
        </>
      )}
    </section>
  )
}
