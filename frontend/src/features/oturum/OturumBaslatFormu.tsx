import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { oturumOlustur } from './oturumApi'
import type { IlerlemeTuru, PuanlamaTuru } from './tipler'

interface Props {
  quizId: string
  varsayilanPuanlamaTuru: PuanlamaTuru
  soruSayisi: number
}

export default function OturumBaslatFormu({ quizId, varsayilanPuanlamaTuru, soruSayisi }: Props) {
  const navigate = useNavigate()
  const [puanlamaTuru, setPuanlamaTuru] = useState<PuanlamaTuru>(varsayilanPuanlamaTuru)
  const [ilerlemeTuru, setIlerlemeTuru] = useState<IlerlemeTuru>('Manuel')
  const [hata, setHata] = useState<string | null>(null)
  const [yukleniyor, setYukleniyor] = useState(false)

  async function baslat() {
    const hostKullaniciId = localStorage.getItem('kullaniciId')
    if (!hostKullaniciId) {
      setHata('Oturum başlatmak için giriş yapmalısınız.')
      return
    }

    setHata(null)
    setYukleniyor(true)
    try {
      const oturum = await oturumOlustur({ quizId, hostKullaniciId, puanlamaTuru, ilerlemeTuru })
      navigate(`/oturumlar/${oturum.id}/lobi`)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Oturum başlatılamadı.')
    } finally {
      setYukleniyor(false)
    }
  }

  return (
    <section className="space-y-4 rounded-2xl border border-indigo-100 bg-indigo-50 p-5">
      <div>
        <h2 className="text-xl font-bold text-slate-800">Quiz oturumu başlat</h2>
        <p className="mt-1 text-sm text-slate-600">Katılımcılar kod veya QR ile lobiye katılabilir.</p>
      </div>
      {soruSayisi === 0 && (
        <p className="rounded-lg bg-amber-50 p-3 text-sm text-amber-800">Oturum başlatmak için quizde en az bir soru olmalı.</p>
      )}
      <div className="grid gap-4 sm:grid-cols-2">
        <label className="grid gap-1 text-sm font-medium text-slate-700">
          Puanlama türü
          <select
            value={puanlamaTuru}
            onChange={(event) => setPuanlamaTuru(event.target.value as PuanlamaTuru)}
            className="rounded-lg border border-slate-300 bg-white px-3 py-2"
          >
            <option value="Statik">Statik</option>
            <option value="HizaBagli">Hıza bağlı</option>
          </select>
        </label>
        <label className="grid gap-1 text-sm font-medium text-slate-700">
          İlerleme türü
          <select
            value={ilerlemeTuru}
            onChange={(event) => setIlerlemeTuru(event.target.value as IlerlemeTuru)}
            className="rounded-lg border border-slate-300 bg-white px-3 py-2"
          >
            <option value="Manuel">Manuel</option>
            <option value="Zamanli">Zamanlı</option>
          </select>
        </label>
      </div>
      {hata && <p role="alert" className="text-sm text-red-700">{hata}</p>}
      <button
        type="button"
        disabled={yukleniyor || soruSayisi === 0}
        onClick={() => void baslat()}
        className="rounded-lg bg-indigo-600 px-4 py-2.5 font-semibold text-white hover:bg-indigo-700 disabled:cursor-not-allowed disabled:opacity-50"
      >
        {yukleniyor ? 'Oturum açılıyor...' : '▶ Oturum Başlat'}
      </button>
    </section>
  )
}
