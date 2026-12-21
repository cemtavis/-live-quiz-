/**
 * Backend ile konusan ortak fetch sarmalayicisi.
 * API adresi .env dosyasindaki VITE_API_URL ile degistirilebilir.
 */
const API_URL = import.meta.env.VITE_API_URL ?? ''

export class ApiHatasi extends Error {
  durum: number
  detay: unknown

  constructor(durum: number, mesaj: string, detay?: unknown) {
    super(mesaj)
    this.durum = durum
    this.detay = detay
  }
}

export async function apiIstegi<T>(yol: string, secenekler: RequestInit = {}): Promise<T> {
  const cevap = await fetch(`${API_URL}${yol}`, {
    ...secenekler,
    headers: { 'Content-Type': 'application/json', ...secenekler.headers },
  })

  const metin = await cevap.text()
  let veri: Record<string, unknown> | null = null
  if (metin) {
    try {
      veri = JSON.parse(metin) as Record<string, unknown>
    } catch {
      if (!cevap.ok) {
        throw new ApiHatasi(cevap.status, metin, metin)
      }
      throw new ApiHatasi(cevap.status, 'Sunucudan geçersiz JSON yanıtı alındı.', metin)
    }
  }

  if (!cevap.ok) {
    // Backend: { mesaj } (is kurali hatasi) veya ASP.NET ProblemDetails { errors: {...} }
    const errors = veri?.errors
    const mesaj =
      (typeof veri?.mesaj === 'string' && veri.mesaj) ||
      (typeof veri?.Mesaj === 'string' && veri.Mesaj) ||
      (typeof errors === 'object' && errors !== null
        ? Object.values(errors).flat().filter((item): item is string => typeof item === 'string').join(' ')
        : '') ||
      'Beklenmeyen bir hata olustu'
    throw new ApiHatasi(cevap.status, mesaj, veri)
  }
  return veri as T
}
