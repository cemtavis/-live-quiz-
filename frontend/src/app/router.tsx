import { createBrowserRouter, Navigate } from 'react-router-dom'
import RootLayout from './RootLayout'
import GirisSayfasi from '../features/kullanici/GirisSayfasi'
import KayitSayfasi from '../features/kullanici/KayitSayfasi'
import OrnekTabloSayfasi from '../features/ornekTablo/OrnekTabloSayfasi'
import QuizListeSayfasi from '../features/quiz/QuizListeSayfasi'
import QuizOlusturSayfasi from '../features/quiz/QuizOlusturSayfasi'
import QuizDetaySayfasi from '../features/quiz/QuizDetaySayfasi'
import KorumaliSayfa from '../shared/KorumaliSayfa'
import OturumLobiSayfasi from '../features/oturum/OturumLobiSayfasi'
import KatilSayfasi from '../features/oturum/KatilSayfasi'
import HostOyunSayfasi from '../features/oyun/HostOyunSayfasi'
import OyuncuOyunSayfasi from '../features/oyun/OyuncuOyunSayfasi'
import SonucSayfasi from '../features/oyun/SonucSayfasi'

/**
 * Tüm sayfa yönlendirmeleri burada tanımlanır.
 * Yeni sayfa eklerken:
 * 1. features/<ozellik>/ altına sayfanızı yazın.
 * 2. Aşağıdaki children listesine sadece bir satır ekleyin.
 */
export const router = createBrowserRouter([
  {
    path: '/',
    element: <RootLayout />,
    children: [
      { index: true, element: <Navigate to="/giris" replace /> },
      //{ index: true, element: <Navigate to="/ornek-tablo" replace /> },
      { path: 'kayit', element: <KayitSayfasi /> },
      { path: 'giris', element: <GirisSayfasi /> },
      { path: 'katil', element: <KatilSayfasi /> },
      { path: 'oyun/:oturumId', element: <OyuncuOyunSayfasi /> },
      { path: 'oturumlar/:oturumId/sonuc', element: <SonucSayfasi /> },
      { path: 'ornek-tablo', element: <OrnekTabloSayfasi /> },
      {
        path: 'oturumlar/:oturumId/lobi',
        element: <KorumaliSayfa />,
        children: [{ index: true, element: <OturumLobiSayfasi /> }],
      },
      {
        path: 'oturumlar/:oturumId/oyun',
        element: <KorumaliSayfa />,
        children: [{ index: true, element: <HostOyunSayfasi /> }],
      },
      {
        path: 'quizler',
        element: <KorumaliSayfa />,
        children: [
          { index: true, element: <QuizListeSayfasi /> },
          { path: 'yeni', element: <QuizOlusturSayfasi /> },
          { path: ':quizId', element: <QuizDetaySayfasi /> },
        ],
      },
    ],
  },
])
