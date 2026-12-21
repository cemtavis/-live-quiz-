import { apiIstegi } from '../../shared/api/istemci'
import type { CevapGonderIstegi, CevapSonuc, OyunDurum, OturumSonuc } from './tipler'

const BASE_PATH = '/api/oturumlar'

export function oturumuBaslat(oturumId: string): Promise<OyunDurum> {
  return apiIstegi<OyunDurum>(`${BASE_PATH}/${oturumId}/baslat`, { method: 'POST' })
}

export function sonrakiSoruyaGec(oturumId: string): Promise<OyunDurum> {
  return apiIstegi<OyunDurum>(`${BASE_PATH}/${oturumId}/sonraki-soru`, { method: 'POST' })
}

export function oyunDurumuGetir(oturumId: string): Promise<OyunDurum> {
  return apiIstegi<OyunDurum>(`${BASE_PATH}/${oturumId}/durum`)
}

export function cevapGonder(oturumId: string, istek: CevapGonderIstegi): Promise<CevapSonuc> {
  return apiIstegi<CevapSonuc>(`${BASE_PATH}/${oturumId}/cevapla`, {
    method: 'POST',
    body: JSON.stringify(istek),
  })
}

export function oturumSonuclariniGetir(oturumId: string): Promise<OturumSonuc> {
  return apiIstegi<OturumSonuc>(`${BASE_PATH}/${oturumId}/sonuclar`)
}
