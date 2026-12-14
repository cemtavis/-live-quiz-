import { apiIstegi } from '../../shared/api/istemci'
import type { KatilimIstegi, Katilimci, Oturum, OturumOlusturIstegi } from './tipler'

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
