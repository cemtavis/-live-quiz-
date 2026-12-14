import type { SoruItem } from '../soru/tipler'

export type PuanlamaTuru = 'Statik' | 'HizaBagli'

export interface QuizItem {
  id: string
  baslik: string
  aciklama: string | null
  soruSayisi: number
  olusturulmaTarihi: string
  varsayilanPuanlamaTuru: PuanlamaTuru
  varsayilanSureSaniye: number
}

export interface QuizDetay extends QuizItem {
  kapakGorselId: string | null
  sorular: SoruItem[]
}

export interface QuizEkleIstegi {
  kullaniciId: string
  baslik: string
  aciklama: string | null
  varsayilanPuanlamaTuru: PuanlamaTuru
  varsayilanSureSaniye: number
}
