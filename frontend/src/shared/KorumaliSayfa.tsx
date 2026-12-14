import { Navigate, Outlet, useLocation } from 'react-router-dom'

export default function KorumaliSayfa() {
  const location = useLocation()

  if (!localStorage.getItem('kullaniciId')) {
    return <Navigate to="/giris" replace state={{ from: location }} />
  }

  return <Outlet />
}
