import { useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { quizOlustur } from './quizApi'
import type { PuanlamaTuru } from './tipler'

export default function QuizOlusturSayfasi() {
  const navigate = useNavigate()
  const [baslik, setBaslik] = useState('')
  const [aciklama, setAciklama] = useState('')
  const [puanlama, setPuanlama] = useState<PuanlamaTuru>('Statik')
  const [sure, setSure] = useState(30)
  const [yukleniyor, setYukleniyor] = useState(false)
  const [hata, setHata] = useState<string | null>(null)

  async function gonder(e: FormEvent) {
    e.preventDefault()
    const kullaniciId = localStorage.getItem('kullaniciId')
    if (!kullaniciId) return
    setYukleniyor(true)
    setHata(null)
    try {
      const quiz = await quizOlustur({
        kullaniciId,
        baslik,
        aciklama: aciklama.trim() || null,
        varsayilanPuanlamaTuru: puanlama,
        varsayilanSureSaniye: sure,
      })
      navigate(`/quizler/${quiz.id}`)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Quiz oluşturulamadı.')
    } finally {
      setYukleniyor(false)
    }
  }

  return (
    <section className="mx-auto max-w-2xl p-6">
      <Link to="/quizler" className="text-sm font-semibold text-indigo-600">← Quizlerim</Link>
      <form onSubmit={gonder} className="mt-4 space-y-5 rounded-2xl bg-white p-6 shadow-sm">
        <h1 className="text-2xl font-bold text-slate-800">Yeni Quiz Oluştur</h1>
        <label className="block">
          <span className="text-sm font-medium text-slate-700">Başlık</span>
          <input required maxLength={200} value={baslik} onChange={(e) => setBaslik(e.target.value)}
            className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" />
        </label>
        <label className="block">
          <span className="text-sm font-medium text-slate-700">Açıklama</span>
          <textarea maxLength={1000} value={aciklama} onChange={(e) => setAciklama(e.target.value)}
            rows={3} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" />
        </label>
        <div className="grid gap-4 sm:grid-cols-2">
          <label className="block">
            <span className="text-sm font-medium text-slate-700">Varsayılan puanlama</span>
            <select value={puanlama} onChange={(e) => setPuanlama(e.target.value as PuanlamaTuru)}
              className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2">
              <option value="Statik">Statik</option>
              <option value="HizaBagli">Hıza bağlı</option>
            </select>
          </label>
          <label className="block">
            <span className="text-sm font-medium text-slate-700">Varsayılan süre (saniye)</span>
            <input type="number" min={1} max={3600} required value={sure}
              onChange={(e) => setSure(Number(e.target.value))}
              className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" />
          </label>
        </div>
        {hata && <p role="alert" className="rounded-lg bg-red-50 p-3 text-sm text-red-700">{hata}</p>}
        <button disabled={yukleniyor} className="rounded-lg bg-indigo-600 px-5 py-2.5 font-semibold text-white disabled:opacity-60">
          {yukleniyor ? 'Oluşturuluyor...' : 'Quiz Oluştur'}
        </button>
      </form>
    </section>
  )
}
