export type PuanlamaTuru = 'Statik' | 'HizaBagli'
export type IlerlemeTuru = 'Manuel' | 'Zamanli'

export interface Katilimci {
  oturumId: string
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

export interface AktifSoru {
  oturumSorusuId: string
  metin: string
  sureSaniye: number
  puan: number
  baslamaZamani: string
  secenekler: Array<{ id: string; metin: string | null; sira: number }>
}

export interface OyunDurumu {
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

export interface CevapSonucu {
  basarili: boolean
  mesaj: string
  dogruMu: boolean | null
  kazanilanPuan: number
  toplamPuan: number
}

export interface OturumSonucu {
  quizBasligi: string
  siralama: Array<{ sira: number; takmaAd: string; toplamPuan: number; dogruSayisi: number }>
  soruIstatistikleri: Array<{
    soruSirasi: number
    metin: string
    toplamCevap: number
    dogruSayisi: number
    dogruOraniYuzde: number
    secenekDagilimi: Array<{ secenekId: string; metin: string | null; secilmeSayisi: number }>
  }>
}
