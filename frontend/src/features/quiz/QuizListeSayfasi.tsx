import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { quizleriListele, quizSil } from './quizApi'
import type { QuizItem } from './tipler'

export default function QuizListeSayfasi() {
  const [quizler, setQuizler] = useState<QuizItem[]>([])
  const [yukleniyor, setYukleniyor] = useState(true)
  const [silinenQuizId, setSilinenQuizId] = useState<string | null>(null)
  const [hata, setHata] = useState<string | null>(null)

  useEffect(() => {
    const kullaniciId = localStorage.getItem('kullaniciId')
    if (!kullaniciId) return
    let aktif = true
    quizleriListele(kullaniciId)
      .then((sonuc) => {
        if (aktif) setQuizler(sonuc)
      })
      .catch((err) => {
        if (aktif) setHata(err instanceof Error ? err.message : 'Quizler yüklenemedi.')
      })
      .finally(() => {
        if (aktif) setYukleniyor(false)
      })

    return () => {
      aktif = false
    }
  }, [])

  async function quizSilVeListedenKaldir(quiz: QuizItem) {
    const kullaniciId = localStorage.getItem('kullaniciId')
    if (!kullaniciId) {
      setHata('Quiz silmek için giriş yapmalısınız.')
      return
    }
    if (!window.confirm(`"${quiz.baslik}" quizini silmek istiyor musunuz?`))
      return

    setSilinenQuizId(quiz.id)
    setHata(null)
    try {
      await quizSil(quiz.id, kullaniciId)
      setQuizler((mevcutQuizler) => mevcutQuizler.filter((x) => x.id !== quiz.id))
    } catch (err) {
      setHata(err instanceof Error ? err.message : 'Quiz silinemedi.')
    } finally {
      setSilinenQuizId(null)
    }
  }

  return (
    <section className="mx-auto max-w-5xl space-y-6 p-6">
      <header className="flex flex-wrap items-center justify-between gap-4">
        <div>
          <h1 className="text-3xl font-bold text-slate-800">Quizlerim</h1>
          <p className="mt-1 text-slate-600">Oluşturduğunuz quizler ve sorularınız.</p>
        </div>
        <Link
          to="/quizler/yeni"
          className="rounded-lg bg-indigo-600 px-4 py-2.5 font-semibold text-white hover:bg-indigo-700"
        >
          Yeni Quiz Oluştur
        </Link>
      </header>

      {hata && <p role="alert" className="rounded-lg bg-red-50 p-3 text-red-700">{hata}</p>}
      {yukleniyor ? (
        <p className="py-10 text-center text-slate-500">Quizler yükleniyor...</p>
      ) : quizler.length === 0 ? (
        <div className="rounded-2xl border border-dashed border-slate-300 bg-white p-10 text-center">
          <p className="font-medium text-slate-700">Henüz bir quiz oluşturmadınız.</p>
          <Link to="/quizler/yeni" className="mt-3 inline-block font-semibold text-indigo-600">
            İlk quizinizi oluşturun
          </Link>
        </div>
      ) : (
        <ul className="grid gap-4 sm:grid-cols-2">
          {quizler.map((quiz) => (
            <li key={quiz.id} className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
              <Link
                to={`/quizler/${quiz.id}`}
                className="block transition hover:text-indigo-700"
              >
                <h2 className="text-xl font-bold text-slate-800">{quiz.baslik}</h2>
                <p className="mt-2 min-h-6 text-sm text-slate-600">{quiz.aciklama || 'Açıklama eklenmemiş.'}</p>
                <p className="mt-4 text-sm text-slate-500">
                  {quiz.soruSayisi} soru · {new Date(quiz.olusturulmaTarihi).toLocaleDateString('tr-TR')}
                </p>
              </Link>
              <button
                type="button"
                disabled={silinenQuizId !== null}
                onClick={() => void quizSilVeListedenKaldir(quiz)}
                className="mt-4 rounded-lg border border-red-200 px-3 py-1.5 text-sm font-semibold text-red-700 hover:bg-red-50 disabled:opacity-60"
              >
                {silinenQuizId === quiz.id ? 'Siliniyor...' : "Quiz'i sil"}
              </button>
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}
