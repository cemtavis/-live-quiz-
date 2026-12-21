import { apiIstegi } from '../../shared/api/istemci'
import type { QuizDetay, QuizEkleIstegi, QuizItem } from './tipler'

const BASE_PATH = '/api/quizler'

export function quizleriListele(kullaniciId: string): Promise<QuizItem[]> {
  return apiIstegi<QuizItem[]>(`${BASE_PATH}?kullaniciId=${encodeURIComponent(kullaniciId)}`)
}

export function quizOlustur(istek: QuizEkleIstegi): Promise<QuizItem> {
  return apiIstegi<QuizItem>(BASE_PATH, {
    method: 'POST',
    body: JSON.stringify(istek),
  })
}

export function quizDetayGetir(quizId: string): Promise<QuizDetay> {
  return apiIstegi<QuizDetay>(`${BASE_PATH}/${quizId}`)
}

export function quizVarsayilanSureGuncelle(quizId: string, varsayilanSureSaniye: number): Promise<void> {
  return apiIstegi<void>(`${BASE_PATH}/${quizId}/varsayilan-sure`, {
    method: 'PUT',
    body: JSON.stringify({ varsayilanSureSaniye }),
  })
}

export function quizSil(quizId: string, kullaniciId: string): Promise<void> {
  return apiIstegi<void>(
    `${BASE_PATH}/${quizId}?kullaniciId=${encodeURIComponent(kullaniciId)}`,
    { method: 'DELETE' },
  )
}
