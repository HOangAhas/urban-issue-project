import { Routes, Route, NavLink } from 'react-router-dom'
import PublicMapPage from './features/public-map/PublicMapPage'
import ReportIssuePage from './features/issue-report/ReportIssuePage'
import StaffWorkspacePage from './features/staff-workspace/StaffWorkspacePage'
import AdminDashboardPage from './features/admin/AdminDashboardPage'
import LoginPage from './features/auth/LoginPage'
import { useAuth } from './core/auth/AuthContext'

export default function App() {
  const { user, logout } = useAuth()

  return (
    <>
      <nav className="navbar">
        {/* Logo */}
        <div className="nav-logo">
          <div className="nav-logo-dot" />
          <span>HANOI <span style={{ color: '#3b82f6' }}>SMART</span> CITY</span>
        </div>

        {/* Nav links */}
        <div className="nav-links">
          <NavLink to="/" end>Bản đồ</NavLink>
          <NavLink to="/report">Báo cáo sự cố</NavLink>
          {user && (user.role === 'DepartmentStaff' || user.role === 'Admin') && (
            <NavLink to="/staff">Xử lý sự cố</NavLink>
          )}
          {user && user.role === 'Admin' && (
            <NavLink to="/admin">Quản trị</NavLink>
          )}
        </div>

        {/* User zone */}
        <div>
          {user ? (
            <div className="nav-user-pill">
              <span style={{ fontSize: 12 }}>
                <span style={{ color: '#3b82f6', fontWeight: 700 }}>●</span>&nbsp;
                {user.fullName}
                <span style={{ color: '#52525b', marginLeft: 6 }}>
                  {user.role === 'Admin' ? 'Admin' : user.role === 'DepartmentStaff' ? 'Cán bộ' : 'Công dân'}
                </span>
              </span>
              <button onClick={logout} className="danger" style={{ padding: '5px 12px', fontSize: 12 }}>
                Đăng xuất
              </button>
            </div>
          ) : (
            <NavLink to="/login" className="nav-login-link" style={{
              background: '#3b82f6',
              color: '#fff',
              padding: '7px 16px',
              borderRadius: 9999,
              fontWeight: 600,
              fontSize: 13
            }}>
              Đăng nhập
            </NavLink>
          )}
        </div>
      </nav>

      <div className="container">
        <Routes>
          <Route path="/" element={<PublicMapPage />} />
          <Route path="/report" element={<ReportIssuePage />} />
          <Route path="/staff" element={<StaffWorkspacePage />} />
          <Route path="/admin" element={<AdminDashboardPage />} />
          <Route path="/login" element={<LoginPage />} />
        </Routes>
      </div>
    </>
  )
}
