export type PuanlamaTuru = 'Statik' | 'HizaBagli'
export type IlerlemeTuru = 'Manuel' | 'Zamanli'

export interface OyunSecenek {
  id: string
  metin: string | null
  sira: number
}

export interface AktifSoru {
  oturumSorusuId: string
  metin: string
  sureSaniye: number
  puan: number
  baslamaZamani: string
  secenekler: OyunSecenek[]
}

export interface OyunDurum {
  oturumId: string
  durum: 'Lobi' | 'SoruAktif' | 'SoruSonucu' | 'Tamamlandi' | 'Iptal'
  ilerlemeTuru: IlerlemeTuru
  aktifSoruSirasi: number | null
  toplamSoruSayisi: number
  aktifSoru: AktifSoru | null
  cevapVerenSayisi: number
  toplamKatilimciSayisi: number
}

export interface CevapGonderIstegi {
  oturumKatilimcisiId: string
  secenekId: string
}

export interface CevapSonuc {
  basarili: boolean
  mesaj: string
  dogruMu: boolean | null
  kazanilanPuan: number
  toplamPuan: number
}

export interface SiralamaItem {
  sira: number
  takmaAd: string
  toplamPuan: number
  dogruSayisi: number
  ortalamaCevapSuresiSaniye: number
}

export interface SecenekIstatistik {
  secenekId: string
  metin: string | null
  secilmeSayisi: number
}

export interface SoruIstatistik {
  soruSirasi: number
  metin: string
  toplamCevap: number
  dogruSayisi: number
  dogruOraniYuzde: number
  secenekDagilimi: SecenekIstatistik[]
}

export interface OturumSonuc {
  quizBasligi: string
  siralama: SiralamaItem[]
  soruIstatistikleri: SoruIstatistik[]
}
