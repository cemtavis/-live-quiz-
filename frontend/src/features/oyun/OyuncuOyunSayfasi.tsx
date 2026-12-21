import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { cevapGonder, oyunDurumuGetir } from './oyunApi'
import type { CevapSonuc, OyunDurum } from './tipler'

export default function OyuncuOyunSayfasi() {
  const { oturumId = '' } = useParams()
  const navigate = useNavigate()
  const [durum, setDurum] = useState<OyunDurum | null>(null)
  const [cevapSonuc, setCevapSonuc] = useState<CevapSonuc | null>(null)
  const [cevaplananSoruId, setCevaplananSoruId] = useState<string | null>(null)
  const [secilenSecenekId, setSecilenSecenekId] = useState<string | null>(null)
  const [hata, setHata] = useState<string | null>(null)
  const katilimciId =
    sessionStorage.getItem(`katilimciId:${oturumId}`)
    ?? sessionStorage.getItem('katilimciId')
    ?? ''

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
        if (veri.aktifSoru && veri.aktifSoru.oturumSorusuId !== cevaplananSoruId) {
          setCevaplananSoruId(veri.aktifSoru.oturumSorusuId)
          setCevapSonuc(null)
          setSecilenSecenekId(null)
        }
      } catch (err) {
        if (aktif) setHata(err instanceof Error ? err.message : 'Oyun durumu alınamadı.')
      }
    }
    void yenile()
    const zamanlayici = window.setInterval(() => void yenile(), 2000)
    return () => { aktif = false; window.clearInterval(zamanlayici) }
  }, [cevaplananSoruId, navigate, oturumId])

  async function cevapla(secenekId: string) {
    if (!katilimciId || cevapSonuc) return
    setSecilenSecenekId(secenekId)
    try {
      const veri = await cevapGonder(oturumId, {
        oturumKatilimcisiId: katilimciId,
        secenekId,
      })
      setCevapSonuc(veri)
    } catch (err) {
      setCevapSonuc({
        basarili: false,
        mesaj: err instanceof Error ? err.message : 'Cevap gönderilemedi.',
        dogruMu: null,
        kazanilanPuan: 0,
        toplamPuan: 0,
      })
    }
  }

  if (!katilimciId) {
    return <p role="alert" className="mx-auto mt-10 max-w-xl rounded-lg bg-amber-50 p-4 text-amber-800">Katılım kimliği bulunamadı. Önce quiz'e katılın.</p>
  }
  if (hata && !durum) return <p role="alert" className="mx-auto mt-10 max-w-xl rounded-lg bg-red-50 p-4 text-red-700">{hata}</p>
  if (!durum) return <p className="py-10 text-center text-slate-500">Oyun yükleniyor...</p>

  if (durum.durum !== 'SoruAktif' || !durum.aktifSoru) {
    return (
      <section className="mx-auto mt-12 max-w-lg rounded-2xl bg-white p-8 text-center shadow-sm">
        <h1 className="text-2xl font-bold text-slate-800">Bir sonraki soru bekleniyor</h1>
        <p className="mt-2 text-slate-600">Host ilerlemeyi başlatana kadar bekleyin.</p>
      </section>
    )
  }

  return (
    <section className="mx-auto max-w-3xl space-y-6 p-6">
      {hata && <p role="alert" className="rounded-lg bg-red-50 p-3 text-red-700">{hata}</p>}
      <header className="rounded-2xl bg-white p-6 text-center shadow-sm">
        <p className="text-sm text-slate-500">Soru {durum.aktifSoruSirasi} / {durum.toplamSoruSayisi}</p>
        <h1 className="mt-2 text-2xl font-bold text-slate-800">{durum.aktifSoru.metin}</h1>
      </header>
      <div className="grid gap-3 sm:grid-cols-2">
        {durum.aktifSoru.secenekler.map((secenek, index) => (
          <button
            key={secenek.id}
            type="button"
            disabled={Boolean(cevapSonuc)}
            aria-pressed={secilenSecenekId === secenek.id}
            onClick={() => void cevapla(secenek.id)}
            className={`rounded-xl p-6 text-lg font-semibold shadow-sm transition disabled:cursor-not-allowed ${
              secilenSecenekId === secenek.id
                ? 'bg-indigo-600 text-white ring-4 ring-indigo-200'
                : 'bg-white text-slate-700 hover:bg-indigo-50'
            }`}
          >
            <span className={`mr-2 ${secilenSecenekId === secenek.id ? 'text-white' : 'text-indigo-600'}`}>
              {String.fromCharCode(65 + index)}.
            </span>
            {secenek.metin}
            {secilenSecenekId === secenek.id && <span className="ml-2" aria-hidden="true">✓</span>}
          </button>
        ))}
      </div>
      {cevapSonuc && (
        <div role="status" className="flex flex-col items-center gap-4 rounded-2xl bg-white p-6 text-center shadow-sm">
          {cevapSonuc.basarili ? (
            <div
              className={`puan-rozeti ${
                cevapSonuc.dogruMu
                  ? 'puan-rozeti-dogru'
                  : 'puan-rozeti-yanlis'
              }`}
            >
              +{cevapSonuc.kazanilanPuan.toLocaleString('tr-TR')} puan!
            </div>
          ) : null}
          <p
            className={`font-bold ${
              cevapSonuc.basarili
                ? cevapSonuc.dogruMu
                  ? 'text-emerald-700'
                  : 'text-amber-800'
                : 'text-red-700'
            }`}
          >
            {cevapSonuc.mesaj}
            {cevapSonuc.basarili && ` · Toplam ${cevapSonuc.toplamPuan.toLocaleString('tr-TR')} puan`}
          </p>
        </div>
      )}
    </section>
  )
}
