import { FormEvent, useState } from 'react'
import { authApi } from '../../core/api/authApi'
import { useAuth } from '../../core/auth/AuthContext'
import { useNavigate } from 'react-router-dom'
import SpotlightCard from '../../core/components/SpotlightCard'

export default function LoginPage() {
  const [isRegister, setIsRegister] = useState(false)
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [fullName, setFullName] = useState('')
  const [phoneNumber, setPhoneNumber] = useState('')
  const [submitting, setSubmitting] = useState(false)
  const [error, setError] = useState<string | null>(null)

  const { login } = useAuth()
  const navigate = useNavigate()

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault()
    setSubmitting(true)
    setError(null)
    try {
      if (isRegister) {
        const res = await authApi.register({ fullName, email, password, phoneNumber })
        login({ fullName: res.fullName, role: res.role }, res.accessToken)
      } else {
        const res = await authApi.login({ email, password })
        login({ fullName: res.fullName, role: res.role }, res.accessToken)
      }
      navigate('/')
    } catch (err: any) {
      setError(err.response?.data?.message || 'Đã có lỗi xảy ra. Vui lòng kiểm tra lại thông tin.')
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <div style={{
      display: 'flex', justifyContent: 'center', alignItems: 'center',
      minHeight: '75vh', animation: 'fade-in 0.4s ease'
    }}>
      <SpotlightCard className="card" style={{ width: '100%', maxWidth: 420 }}>
        {/* Accent top border */}
        <div style={{
          position: 'absolute', top: 0, left: 0, right: 0, height: 2,
          background: 'linear-gradient(90deg, transparent, #3b82f6, transparent)',
          borderRadius: '16px 16px 0 0'
        }} />

        <div style={{ textAlign: 'center', marginBottom: 28 }}>
          <div style={{
            width: 48, height: 48, borderRadius: 14,
            background: 'rgba(59,130,246,0.12)',
            border: '1px solid rgba(59,130,246,0.2)',
            display: 'flex', alignItems: 'center', justifyContent: 'center',
            margin: '0 auto 16px', fontSize: 22
          }}>
            {isRegister ? '📝' : '🔐'}
          </div>
          <h2 style={{ fontSize: 22, fontWeight: 800, letterSpacing: '-0.03em', color: '#fafafa' }}>
            {isRegister ? 'Tạo tài khoản' : 'Đăng nhập'}
          </h2>
          <p style={{ color: '#71717a', fontSize: 13, marginTop: 6 }}>
            {isRegister
              ? 'Đăng ký để gửi phản ánh đô thị'
              : 'Vui lòng đăng nhập để tiếp tục'}
          </p>
        </div>

        {error && (
          <div style={{
            background: 'rgba(239,68,68,0.08)', color: '#f87171',
            padding: '12px 14px', borderRadius: 10, fontSize: 13,
            marginBottom: 20, fontWeight: 500,
            border: '1px solid rgba(239,68,68,0.2)'
          }}>
            ⚠ {error}
          </div>
        )}

        <form onSubmit={handleSubmit}>
          {isRegister && (
            <>
              <label>Họ và tên</label>
              <input type="text" value={fullName} onChange={e => setFullName(e.target.value)} required placeholder="Nguyễn Văn A" />
              <label>Số điện thoại</label>
              <input type="text" value={phoneNumber} onChange={e => setPhoneNumber(e.target.value)} required placeholder="0987654321" />
            </>
          )}
          <label>Email</label>
          <input type="email" value={email} onChange={e => setEmail(e.target.value)} required placeholder="email@gmail.com" />
          <label>Mật khẩu</label>
          <input type="password" value={password} onChange={e => setPassword(e.target.value)} required placeholder="••••••••" />

          <button type="submit" className="primary" style={{ width: '100%', padding: '12px', fontSize: 14, marginTop: 4 }} disabled={submitting}>
            {submitting ? 'Đang xử lý...' : isRegister ? 'Đăng ký ngay →' : 'Đăng nhập →'}
          </button>
        </form>

        <div style={{ marginTop: 22, paddingTop: 18, borderTop: '1px solid rgba(255,255,255,0.06)', textAlign: 'center', fontSize: 13, color: '#71717a' }}>
          {isRegister ? 'Đã có tài khoản?' : 'Chưa có tài khoản?'}
          <button type="button" onClick={() => { setIsRegister(!isRegister); setError(null) }} style={{
            background: 'none', border: 'none', color: '#3b82f6',
            fontWeight: 600, cursor: 'pointer', marginLeft: 6, fontSize: 13, fontFamily: 'inherit'
          }}>
            {isRegister ? 'Đăng nhập' : 'Đăng ký →'}
          </button>
        </div>
      </SpotlightCard>
    </div>
  )
}
