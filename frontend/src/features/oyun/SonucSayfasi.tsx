import { useEffect, useState } from 'react'
import { useParams } from 'react-router-dom'
import { oturumSonuclariniGetir } from './oyunApi'
import type { OturumSonuc } from './tipler'

export default function SonucSayfasi() {
  const { oturumId = '' } = useParams()
  const [sonuc, setSonuc] = useState<OturumSonuc | null>(null)
  const [hata, setHata] = useState<string | null>(null)

  useEffect(() => {
    let aktif = true
    oturumSonuclariniGetir(oturumId)
      .then((veri) => { if (aktif) setSonuc(veri) })
      .catch((err) => { if (aktif) setHata(err instanceof Error ? err.message : 'Sonuçlar alınamadı.') })
    return () => { aktif = false }
  }, [oturumId])

  if (hata) return <p role="alert" className="mx-auto mt-10 max-w-xl rounded-lg bg-red-50 p-4 text-red-700">{hata}</p>
  if (!sonuc) return <p className="py-10 text-center text-slate-500">Sonuçlar yükleniyor...</p>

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
              <li
                key={item.sira}
                className={`flex items-center justify-between rounded-lg px-4 py-3 ${
                  item.sira <= 3 ? 'bg-amber-100 text-amber-950 ring-1 ring-amber-300' : 'bg-slate-50'
                }`}
              >
                <span><strong>{item.sira}. </strong>{item.takmaAd}</span>
                <span className="font-bold text-indigo-700">
                  {item.toplamPuan} puan · {item.dogruSayisi} doğru · Ort. {item.ortalamaCevapSuresiSaniye.toFixed(2)} sn
                </span>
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
                <p className="mt-1 text-sm text-slate-600">
                  {item.dogruSayisi}/{item.toplamCevap} doğru · %{item.dogruOraniYuzde}
                </p>
                <div className="mt-3 h-2 overflow-hidden rounded-full bg-slate-100">
                  <div className="h-full rounded-full bg-emerald-500" style={{ width: `${item.dogruOraniYuzde}%` }} />
                </div>
                <div className="mt-3 space-y-2">
                  {item.secenekDagilimi.map((secenek) => (
                    <div key={secenek.secenekId}>
                      <div className="mb-1 flex justify-between text-xs text-slate-600">
                        <span>{secenek.metin ?? 'Şık'}</span>
                        <span>{secenek.secilmeSayisi}</span>
                      </div>
                      <div className="h-2 overflow-hidden rounded-full bg-slate-100">
                        <div
                          className="h-full rounded-full bg-indigo-500"
                          style={{ width: `${item.toplamCevap ? secenek.secilmeSayisi * 100 / item.toplamCevap : 0}%` }}
                        />
                      </div>
                    </div>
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
