import { useEffect, useState, type FormEvent } from 'react'
import { Link, useParams } from 'react-router-dom'
import { quizDetayGetir, quizVarsayilanSureGuncelle } from './quizApi'
import type { QuizDetay } from './tipler'
import SoruEkleFormu from '../soru/SoruEkleFormu'
import SoruDuzenleFormu from '../soru/SoruDuzenleFormu'
import OturumBaslatFormu from '../oturum/OturumBaslatFormu'

export default function QuizDetaySayfasi() {
  const { quizId = '' } = useParams()
  const [quiz, setQuiz] = useState<QuizDetay | null>(null)
  const [yenileme, setYenileme] = useState(0)
  const [yukleniyor, setYukleniyor] = useState(true)
  const [hata, setHata] = useState<string | null>(null)
  const [duzenlenenSoruId, setDuzenlenenSoruId] = useState<string | null>(null)
  const [varsayilanSure, setVarsayilanSure] = useState(30)
  const [sureKaydediyor, setSureKaydediyor] = useState(false)

  useEffect(() => {
    let aktif = true
    async function getir() {
      try {
        const sonuc = await quizDetayGetir(quizId)
        if (aktif) {
          setQuiz(sonuc)
          setVarsayilanSure(sonuc.varsayilanSureSaniye)
        }
      } catch (err) {
        if (aktif) setHata(err instanceof Error ? err.message : 'Quiz yüklenemedi.')
      } finally {
        if (aktif) setYukleniyor(false)
      }
    }

    void getir()
    return () => {
      aktif = false
    }
  }, [quizId, yenileme])

  async function varsayilanSureyiKaydet(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    setSureKaydediyor(true)
    setHata(null)
    try {
      await quizVarsayilanSureGuncelle(quizId, varsayilanSure)
      setQuiz((onceki) => onceki
        ? { ...onceki, varsayilanSureSaniye: varsayilanSure }
        : onceki)
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Varsayılan süre güncellenemedi.')
    } finally {
      setSureKaydediyor(false)
    }
  }

  return (
    <section className="mx-auto max-w-5xl space-y-6 p-6">
      <Link to="/quizler" className="text-sm font-semibold text-indigo-600">← Quizlerim</Link>
      {hata && <p role="alert" className="rounded-lg bg-red-50 p-3 text-red-700">{hata}</p>}
      {yukleniyor ? <p className="py-8 text-center text-slate-500">Quiz yükleniyor...</p> : quiz && (
        <>
          <header className="rounded-2xl bg-white p-6 shadow-sm">
            <h1 className="text-3xl font-bold text-slate-800">{quiz.baslik}</h1>
            {quiz.aciklama && <p className="mt-2 text-slate-600">{quiz.aciklama}</p>}
            <form onSubmit={varsayilanSureyiKaydet} className="mt-4 flex flex-wrap items-end gap-3">
              <label className="block text-sm font-medium text-slate-700">
                Varsayılan soru süresi (saniye)
                <input type="number" min={1} max={3600} required value={varsayilanSure}
                  onChange={(e) => setVarsayilanSure(Number(e.target.value))}
                  className="mt-1 block w-44 rounded-lg border border-slate-300 px-3 py-2" />
              </label>
              <button type="submit" disabled={sureKaydediyor}
                className="rounded-lg border border-indigo-200 px-4 py-2 font-semibold text-indigo-700 disabled:opacity-60">
                {sureKaydediyor ? 'Kaydediliyor...' : 'Varsayılan süreyi kaydet'}
              </button>
            </form>
          </header>

          <OturumBaslatFormu
            quizId={quizId}
            varsayilanPuanlamaTuru={quiz.varsayilanPuanlamaTuru}
            soruSayisi={quiz.sorular.length}
          />

          <section className="space-y-3">
            <h2 className="text-xl font-bold text-slate-800">Sorular ({quiz.sorular.length})</h2>
            {quiz.sorular.length === 0 ? (
              <p className="rounded-xl bg-white p-5 text-slate-500">Bu quizde henüz soru yok.</p>
            ) : quiz.sorular.map((soru) => (
              <article key={soru.id} className="rounded-xl border border-slate-200 bg-white p-5">
                {duzenlenenSoruId === soru.id ? (
                  <SoruDuzenleFormu
                    quizId={quizId}
                    soru={soru}
                    onIptal={() => setDuzenlenenSoruId(null)}
                    onSoruGuncellendi={() => {
                      setDuzenlenenSoruId(null)
                      setYenileme((deger) => deger + 1)
                    }}
                  />
                ) : (
                  <>
                    <div className="flex items-start justify-between gap-4">
                      <h3 className="font-semibold text-slate-800">{soru.sira}. {soru.metin}</h3>
                      <button type="button" onClick={() => setDuzenlenenSoruId(soru.id)}
                        className="shrink-0 rounded-lg border border-indigo-200 px-3 py-1.5 text-sm font-semibold text-indigo-700">
                        Düzenle
                      </button>
                    </div>
                    <ol className="mt-3 grid gap-2 sm:grid-cols-2">
                      {soru.secenekler.map((secenek) => (
                        <li key={secenek.id} className={`rounded-lg p-3 ${secenek.dogruMu ? 'bg-emerald-50 text-emerald-800' : 'bg-slate-50 text-slate-700'}`}>
                          {secenek.sira}. {secenek.metin}{secenek.dogruMu ? ' — Doğru cevap' : ''}
                        </li>
                      ))}
                    </ol>
                  </>
                )}
              </article>
            ))}
          </section>

          <SoruEkleFormu
            quizId={quizId}
            varsayilanSureSaniye={quiz.varsayilanSureSaniye}
            onSoruEklendi={() => {
              setHata(null)
              setYenileme((deger) => deger + 1)
            }}
          />
        </>
      )}
    </section>
  )
}
