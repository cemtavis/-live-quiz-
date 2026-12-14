export type PuanlamaTuru = 'Statik' | 'HizaBagli'
export type IlerlemeTuru = 'Manuel' | 'Zamanli'

export interface Katilimci {
  id: string
  takmaAd: string
  geciciMi: boolean
  toplamPuan: number
  olusturulmaTarihi: string
}

export interface Oturum {
  id: string
  quizId: string
  quizBasligi: string
  katilimKodu: string
  durum: string
  puanlamaTuru: PuanlamaTuru
  ilerlemeTuru: IlerlemeTuru
  katilimcilar: Katilimci[]
}

export interface OturumOlusturIstegi {
  quizId: string
  hostKullaniciId: string
  puanlamaTuru: PuanlamaTuru
  ilerlemeTuru: IlerlemeTuru
}

export interface KatilimIstegi {
  katilimKodu: string
  takmaAd: string
  kullaniciId: string | null
}
