import { useEffect, useState } from 'react'
import { reportApi, ReportSummary } from '../../core/api/reportApi'
import { useAuth } from '../../core/auth/AuthContext'
import SpotlightCard from '../../core/components/SpotlightCard'
import ShinyText from '../../core/components/ShinyText'

const STATUS_LABEL: Record<string, string> = {
  New: 'Mới', Assigned: 'Đã phân công', InProgress: 'Đang xử lý',
  Resolved: 'Đã giải quyết', Closed: 'Đã đóng', Rejected: 'Từ chối'
}

export default function StaffWorkspacePage() {
  const [reports, setReports] = useState<ReportSummary[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [selectedReport, setSelectedReport] = useState<ReportSummary | null>(null)
  const [newStatus, setNewStatus] = useState('InProgress')
  const [note, setNote] = useState('')
  const [updating, setUpdating] = useState(false)
  const { user } = useAuth()

  const fetchAssignedReports = () => {
    setLoading(true); setError(null)
    reportApi.getAssignedReports()
      .then(setReports)
      .catch(err => setError(err.response?.data?.message || 'Không thể tải danh sách sự cố.'))
      .finally(() => setLoading(false))
  }

  useEffect(() => {
    if (user && (user.role === 'DepartmentStaff' || user.role === 'Admin')) fetchAssignedReports()
    else setLoading(false)
  }, [user])

  const handleUpdateStatusSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    if (!selectedReport) return
    setUpdating(true)
    try {
      await reportApi.updateStatus(selectedReport.id, newStatus, note)
      setSelectedReport(null)
      fetchAssignedReports()
    } catch { alert('Cập nhật trạng thái thất bại.') }
    finally { setUpdating(false) }
  }

  if (!user || (user.role !== 'DepartmentStaff' && user.role !== 'Admin')) {
    return (
      <SpotlightCard className="card" style={{ maxWidth: 440, margin: '60px auto', textAlign: 'center' }}>
        <div style={{ fontSize: 40, marginBottom: 12 }}>🔒</div>
        <h3 style={{ color: '#ef4444', marginBottom: 8, fontWeight: 700 }}>Không có quyền truy cập</h3>
        <p style={{ color: '#71717a', fontSize: 14 }}>Vui lòng đăng nhập bằng tài khoản <strong style={{ color: '#a1a1aa' }}>Cán bộ xử lý</strong>.</p>
      </SpotlightCard>
    )
  }

  const priorityColors: Record<string, string> = { High: '#ef4444', Medium: '#eab308', Low: '#22c55e' }

  return (
    <div style={{ animation: 'fade-in 0.4s ease' }}>
      {/* Header */}
      <div style={{ marginBottom: 28 }}>
        <h1 style={{ fontSize: 24, lineHeight: 1.1, marginBottom: 6 }}>
          <ShinyText text="Không gian làm việc" />
        </h1>
        <p style={{ color: '#71717a', fontSize: 14 }}>
          Các sự cố đã được phân công cho đơn vị của bạn — {reports.length} sự cố
        </p>
      </div>

      {error && (
        <div style={{ background: 'rgba(239,68,68,0.08)', color: '#f87171', padding: '12px 16px', borderRadius: 10, marginBottom: 20, border: '1px solid rgba(239,68,68,0.2)', fontSize: 14 }}>
          ⚠ {error}
        </div>
      )}

      {loading ? (
        <div style={{ textAlign: 'center', padding: '80px 0', color: '#52525b' }}>⏳ Đang tải...</div>
      ) : reports.length === 0 ? (
        <SpotlightCard className="card" style={{ textAlign: 'center', padding: '60px 20px' }}>
          <div style={{ fontSize: 40, marginBottom: 12 }}>📭</div>
          <p style={{ color: '#52525b', fontSize: 14 }}>Chưa có sự cố nào được phân công cho đơn vị của bạn.</p>
        </SpotlightCard>
      ) : (
        <div style={{ display: 'grid', gap: 14 }}>
          {reports.map((report, i) => (
            <SpotlightCard key={report.id} className="card" style={{
              borderLeft: `3px solid ${priorityColors[report.priority] || '#3b82f6'}`,
              padding: '20px 24px',
              animation: `fade-in 0.4s ease ${i * 0.05}s both`
            }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', gap: 16 }}>
                <div style={{ flex: 1 }}>
                  <div style={{ display: 'flex', alignItems: 'center', gap: 10, marginBottom: 8 }}>
                    <h3 style={{ fontWeight: 700, fontSize: 15, color: '#f4f4f5' }}>{report.title}</h3>
                    <span className={`status-badge status-${report.status}`}>{STATUS_LABEL[report.status]}</span>
                  </div>
                  <p style={{ color: '#71717a', fontSize: 13, marginBottom: 10 }}>{report.description}</p>
                  <div style={{ display: 'flex', gap: 16, flexWrap: 'wrap' }}>
                    <span style={{ fontSize: 12, color: '#52525b' }}>📍 {report.address}</span>
                    <span style={{ fontSize: 12, color: '#52525b' }}>🕒 {new Date(report.createdAt).toLocaleDateString('vi-VN')}</span>
                    {report.dueAt && <span style={{ fontSize: 12, color: '#eab308' }}>⌛ Hạn: {new Date(report.dueAt).toLocaleDateString('vi-VN')}</span>}
                  </div>
                </div>
                <div style={{ display: 'flex', flexDirection: 'column', alignItems: 'flex-end', gap: 8 }}>
                  <span style={{ fontSize: 11, fontWeight: 700, color: priorityColors[report.priority] || '#71717a', textTransform: 'uppercase', letterSpacing: '0.08em' }}>
                    {report.priority}
                  </span>
                  <button className="primary" style={{ padding: '8px 16px', fontSize: 13 }} onClick={() => {
                    setSelectedReport(report)
                    setNewStatus(report.status === 'Assigned' ? 'InProgress' : 'Resolved')
                    setNote('')
                  }}>
                    Cập nhật →
                  </button>
                </div>
              </div>
            </SpotlightCard>
          ))}
        </div>
      )}

      {/* Update Modal */}
      {selectedReport && (
        <div style={{
          position: 'fixed', inset: 0,
          background: 'rgba(0,0,0,0.75)', backdropFilter: 'blur(12px)',
          display: 'flex', justifyContent: 'center', alignItems: 'center', zIndex: 1000
        }}>
          <SpotlightCard className="card" style={{ width: '100%', maxWidth: 480, margin: 20, animation: 'slide-up 0.25s ease' }}>
            <div style={{ position: 'absolute', top: 0, left: 0, right: 0, height: 2, background: 'linear-gradient(90deg, transparent, #3b82f6, transparent)', borderRadius: '16px 16px 0 0' }} />
            <h3 style={{ fontWeight: 700, fontSize: 16, marginBottom: 4 }}>⚙️ Cập nhật tiến độ</h3>
            <p style={{ color: '#71717a', fontSize: 13, marginBottom: 20 }}><strong style={{ color: '#a1a1aa' }}>{selectedReport.title}</strong></p>
            <form onSubmit={handleUpdateStatusSubmit}>
              <label>Trạng thái mới</label>
              <select value={newStatus} onChange={e => setNewStatus(e.target.value)} required>
                <option value="InProgress">Đang xử lý</option>
                <option value="Resolved">Đã giải quyết</option>
                <option value="Rejected">Từ chối</option>
              </select>
              <label>Ghi chú giải trình</label>
              <textarea rows={4} value={note} onChange={e => setNote(e.target.value)} required placeholder="Mô tả công việc đã thực hiện hoặc lý do từ chối..." />
              <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 10, marginTop: 4 }}>
                <button type="button" className="ghost" onClick={() => setSelectedReport(null)}>Hủy</button>
                <button type="submit" className="primary" disabled={updating}>
                  {updating ? 'Đang cập nhật...' : 'Xác nhận →'}
                </button>
              </div>
            </form>
          </SpotlightCard>
        </div>
      )}
    </div>
  )
}
