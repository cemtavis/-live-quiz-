import { useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { girisYap } from './kullaniciApi'
import type { GirisIstegi } from './tipler'

const BOS_FORM: GirisIstegi = { email: '', sifre: '' }

export default function GirisSayfasi() {
  const navigate = useNavigate()
  const [form, setForm] = useState<GirisIstegi>(BOS_FORM)
  const [yukleniyor, setYukleniyor] = useState(false)
  const [mesaj, setMesaj] = useState<{ tur: 'basari' | 'hata'; metin: string } | null>(null)

  async function gonder(e: FormEvent) {
    e.preventDefault()
    setYukleniyor(true)
    setMesaj(null)

    try {
      const sonuc = await girisYap(form)
      if (!sonuc.basarili || !sonuc.adSoyad || !sonuc.kullaniciId) {
        setMesaj({ tur: 'hata', metin: sonuc.mesaj })
        return
      }

      localStorage.setItem('kullanici', sonuc.adSoyad)
      localStorage.setItem('kullaniciId', sonuc.kullaniciId)
      window.dispatchEvent(new Event('kullanici-guncellendi'))
      navigate('/quizler')
    } catch (hata) {
      setMesaj({
        tur: 'hata',
        metin: hata instanceof Error ? hata.message : 'Giriş sırasında hata oluştu',
      })
    } finally {
      setYukleniyor(false)
    }
  }

  return (
    <main className="min-h-screen flex items-center justify-center bg-slate-100 p-4">
      <form
        onSubmit={gonder}
        className="w-full max-w-md bg-white rounded-2xl shadow-lg p-8 space-y-4"
      >
        <h1 className="text-2xl font-bold text-slate-800">Live Quiz - Giriş Yap</h1>

        <label className="block">
          <span className="text-sm font-medium text-slate-700">E-posta</span>
          <input
            type="email"
            required
            value={form.email}
            onChange={(e) => setForm({ ...form, email: e.target.value })}
            className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
          />
        </label>

        <label className="block">
          <span className="text-sm font-medium text-slate-700">Şifre</span>
          <input
            type="password"
            required
            value={form.sifre}
            onChange={(e) => setForm({ ...form, sifre: e.target.value })}
            className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 focus:outline-none focus:ring-2 focus:ring-indigo-500"
          />
        </label>

        {mesaj && (
          <p
            role="alert"
            className={
              mesaj.tur === 'basari'
                ? 'rounded-lg bg-green-50 text-green-700 px-3 py-2 text-sm'
                : 'rounded-lg bg-red-50 text-red-700 px-3 py-2 text-sm'
            }
          >
            {mesaj.metin}
          </p>
        )}

        <button
          type="submit"
          disabled={yukleniyor}
          className="w-full rounded-lg bg-indigo-600 py-2.5 font-semibold text-white hover:bg-indigo-700 disabled:opacity-60"
        >
          {yukleniyor ? 'Giriş yapılıyor...' : 'Giriş Yap'}
        </button>

        <p className="text-center text-sm text-slate-600">
          Hesabınız yok mu?{' '}
          <Link to="/kayit" className="font-semibold text-indigo-600 hover:text-indigo-700">
            Kayıt Olun
          </Link>
        </p>
      </form>
    </main>
  )
}
