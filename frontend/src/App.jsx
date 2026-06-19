import { Routes, Route, Navigate } from 'react-router-dom'
import AppLayout from './layouts/AppLayout'
import RequireAuth from './components/guards/RequireAuth'
import RequireRole from './components/guards/RequireRole'

import Dashboard     from './pages/dashboard/Dashboard'
import TownDetail    from './pages/dashboard/TownDetail'
import TownsList     from './pages/TownsList'
import ActiveTown    from './pages/dashboard/ActiveTown'
import Performance   from './pages/dashboard/Performance'
import Players       from './pages/dashboard/Players'
import PlayerDetail  from './pages/dashboard/PlayerDetail'
import DemoWidgets   from './pages/dashboard/DemoWidgets'
import LoginPage     from './pages/auth/LoginPage'
import RegisterPage  from './pages/auth/RegisterPage'
import AccountPage   from './pages/account/AccountPage'
import AdminUsersPage from './pages/admin/UsersPage'

export default function App() {
  return (
    <AppLayout>
      <Routes>
        <Route path="/"             element={<Dashboard />} />
        <Route path="/login"        element={<LoginPage />} />
        <Route path="/register"     element={<RegisterPage />} />

        <Route path="/towns"        element={<RequireAuth><TownsList /></RequireAuth>} />
        <Route path="/towns/:id"    element={<RequireAuth><TownDetail /></RequireAuth>} />
        <Route path="/town/active"  element={<RequireAuth><ActiveTown /></RequireAuth>} />
        <Route path="/performance"  element={<RequireAuth><Performance /></RequireAuth>} />
        <Route path="/players"      element={<RequireAuth><Players /></RequireAuth>} />
        <Route path="/players/:id"  element={<RequireAuth><PlayerDetail /></RequireAuth>} />
        <Route path="/demo"        element={<RequireAuth><DemoWidgets /></RequireAuth>} />
        <Route path="/account"      element={<RequireAuth><AccountPage /></RequireAuth>} />

        <Route path="/admin/users"  element={<RequireRole roles={['ADMIN']}><AdminUsersPage /></RequireRole>} />

        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </AppLayout>
  )
}
