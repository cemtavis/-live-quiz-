import { useState, type FormEvent } from 'react'
import { soruEkle } from './soruApi'

interface SoruEkleFormuProps {
  quizId: string
  varsayilanSureSaniye: number
  onSoruEklendi: () => void
}

const BOS_SECENEKLER = ['', '', '', '', '']

export default function SoruEkleFormu({
  quizId,
  varsayilanSureSaniye,
  onSoruEklendi,
}: SoruEkleFormuProps) {
  const [metin, setMetin] = useState('')
  const [ozelSure, setOzelSure] = useState<number | null>(null)
  const sure = ozelSure ?? varsayilanSureSaniye
  const [puan, setPuan] = useState(100)
  const [secenekler, setSecenekler] = useState(BOS_SECENEKLER)
  const [dogruIndex, setDogruIndex] = useState(0)
  const [kaydediyor, setKaydediyor] = useState(false)
  const [hata, setHata] = useState<string | null>(null)

  async function gonder(e: FormEvent) {
    e.preventDefault()
    setKaydediyor(true)
    setHata(null)
    try {
      if (!secenekler[dogruIndex]?.trim()) {
        setHata('Doğru cevabı, metni dolu bir seçenekten seçin.')
        return
      }

      await soruEkle(quizId, {
        metin,
        sureSaniye: sure,
        puan,
        secenekler: secenekler
          .map((secenek, index) => ({ secenek, index }))
          .filter(({ secenek }) => secenek.trim().length > 0)
          .map(({ secenek, index }) => ({
          metin: secenek,
          dogruMu: index === dogruIndex,
          })),
      })
      setMetin('')
      setSecenekler(BOS_SECENEKLER)
      setDogruIndex(0)
      onSoruEklendi()
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Soru eklenemedi.')
    } finally {
      setKaydediyor(false)
    }
  }

  return (
    <form onSubmit={gonder} className="space-y-4 rounded-2xl bg-white p-6 shadow-sm">
      <h2 className="text-xl font-bold text-slate-800">Çoktan Seçmeli Soru Ekle</h2>
      <label className="block">
        <span className="text-sm font-medium text-slate-700">Soru metni</span>
        <textarea required maxLength={4000} value={metin} onChange={(e) => setMetin(e.target.value)}
          rows={3} className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2" />
      </label>
      <div className="space-y-3">
        {secenekler.map((secenek, index) => (
          <div key={index} className="flex items-center gap-3">
            <input type="radio" name="dogruSecenek" checked={dogruIndex === index}
              disabled={!secenek.trim()}
              onChange={() => setDogruIndex(index)} aria-label={`${index + 1}. seçenek doğru`} />
            <input required={index < 2} maxLength={1000} value={secenek}
              onChange={(e) => setSecenekler((oncekiler) => oncekiler.map((x, i) => i === index ? e.target.value : x))}
              placeholder={`${index + 1}. seçenek`}
              className="w-full rounded-lg border border-slate-300 px-3 py-2" />
          </div>
        ))}
        <p className="text-xs text-slate-500">İlk iki seçenek zorunludur. Ek seçenek ekleyebilirsiniz; doğru cevabı radyo düğmesinden işaretleyin.</p>
      </div>
      <div className="grid gap-4 sm:grid-cols-2">
        <label className="block text-sm font-medium text-slate-700">Süre (saniye)
          <input type="number" min={1} max={3600} required value={sure} onChange={(e) => setOzelSure(Number(e.target.value))}
            className="mt-1 block w-full rounded-lg border border-slate-300 px-3 py-2" />
        </label>
        <label className="block text-sm font-medium text-slate-700">Puan
          <input type="number" min={1} max={1000} required value={puan} onChange={(e) => setPuan(Number(e.target.value))}
            className="mt-1 block w-full rounded-lg border border-slate-300 px-3 py-2" />
        </label>
      </div>
      {hata && <p role="alert" className="rounded-lg bg-red-50 p-3 text-sm text-red-700">{hata}</p>}
      <button disabled={kaydediyor} className="rounded-lg bg-indigo-600 px-5 py-2.5 font-semibold text-white disabled:opacity-60">
        {kaydediyor ? 'Ekleniyor...' : 'Soruyu Ekle'}
      </button>
    </form>
  )
}
