import { apiIstegi } from '../../shared/api/istemci'
import type {
  CevapGonderIstegi,
  CevapSonucu,
  KatilimIstegi,
  Katilimci,
  Oturum,
  OturumOlusturIstegi,
  OyunDurumu,
  OturumSonucu,
} from './tipler'

const BASE_PATH = '/api/oturumlar'

export function oturumOlustur(istek: OturumOlusturIstegi): Promise<Oturum> {
  return apiIstegi<Oturum>(BASE_PATH, {
    method: 'POST',
    body: JSON.stringify(istek),
  })
}

export function oturumDetayGetir(oturumId: string): Promise<Oturum> {
  return apiIstegi<Oturum>(`${BASE_PATH}/${oturumId}`)
}

export function oturumaKatil(istek: KatilimIstegi): Promise<Katilimci> {
  return apiIstegi<Katilimci>(`${BASE_PATH}/katil`, {
    method: 'POST',
    body: JSON.stringify(istek),
  })
}

export function oturumuBaslat(oturumId: string): Promise<OyunDurumu> {
  return apiIstegi<OyunDurumu>(`${BASE_PATH}/${oturumId}/baslat`, { method: 'POST' })
}

export function sonrakiSoru(oturumId: string): Promise<OyunDurumu> {
  return apiIstegi<OyunDurumu>(`${BASE_PATH}/${oturumId}/sonraki-soru`, { method: 'POST' })
}

export function oyunDurumuGetir(oturumId: string): Promise<OyunDurumu> {
  return apiIstegi<OyunDurumu>(`${BASE_PATH}/${oturumId}/durum`)
}

export function oyundaCevapla(oturumId: string, istek: CevapGonderIstegi): Promise<CevapSonucu> {
  return apiIstegi<CevapSonucu>(`${BASE_PATH}/${oturumId}/cevapla`, {
    method: 'POST',
    body: JSON.stringify(istek),
  })
}

export function oturumSonuclariGetir(oturumId: string): Promise<OturumSonucu> {
  return apiIstegi<OturumSonucu>(`${BASE_PATH}/${oturumId}/sonuclar`)
}
