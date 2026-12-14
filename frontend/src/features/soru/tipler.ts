export type SoruTuru = 'CoktanSecmeli' | 'DogruYanlis' | 'Klasik'

export interface SoruItem {
  id: string
  soruTuru: SoruTuru
  metin: string
  sira: number
  sureSaniye: number
  puan: number
  secenekler: SecenekItem[]
}

export interface SecenekItem {
  id: string
  metin: string | null
  sira: number
  dogruMu: boolean
}

export interface SoruEkleIstegi {
  metin: string
  sureSaniye: number
  puan: number
  secenekler: { metin: string; dogruMu: boolean }[]
}
