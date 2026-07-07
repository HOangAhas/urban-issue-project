import { useEffect, useState } from 'react'
import { reportApi, ReportSummary, DashboardSummary, Department } from '../../core/api/reportApi'
import { useAuth } from '../../core/auth/AuthContext'
import SpotlightCard from '../../core/components/SpotlightCard'
import ShinyText from '../../core/components/ShinyText'

const STATUS_LABEL: Record<string, string> = {
  New: 'Mới', Assigned: 'Đã phân công', InProgress: 'Đang xử lý',
  Resolved: 'Đã giải quyết', Closed: 'Đã đóng', Rejected: 'Từ chối'
}

const STAT_CARDS = [
  { key: 'totalReports',    label: 'Tổng số',        icon: '◉', color: '#3b82f6' },
  { key: 'newReports',      label: 'Mới báo cáo',    icon: '⊕', color: '#a855f7' },
  { key: 'assignedReports', label: 'Đã phân công',   icon: '⊙', color: '#06b6d4' },
  { key: 'inProgressReports',label: 'Đang xử lý',   icon: '⟳', color: '#eab308' },
  { key: 'resolvedReports', label: 'Đã xử lý',       icon: '✓', color: '#22c55e' },
  { key: 'closedReports',   label: 'Đã đóng',        icon: '◌', color: '#71717a' },
]

export default function AdminDashboardPage() {
  const [summary, setSummary] = useState<DashboardSummary | null>(null)
  const [reports, setReports] = useState<ReportSummary[]>([])
  const [departments, setDepartments] = useState<Department[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [selectedReportId, setSelectedReportId] = useState<string | null>(null)
  const [targetDeptId, setTargetDeptId] = useState<number | ''>('')
  const [assigning, setAssigning] = useState(false)
  const { user } = useAuth()

  const fetchAdminData = async () => {
    setLoading(true); setError(null)
    try {
      const [sumRes, repRes, deptRes] = await Promise.all([
        reportApi.getDashboardSummary(), reportApi.getAllReports(), reportApi.getDepartments()
      ])
      setSummary(sumRes); setReports(repRes); setDepartments(deptRes)
    } catch (err: any) {
      setError(err.response?.data?.message || 'Không thể tải dữ liệu quản trị.')
    } finally { setLoading(false) }
  }

  useEffect(() => {
    if (user?.role === 'Admin') fetchAdminData()
    else setLoading(false)
  }, [user])

  const handleAssignSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    if (!selectedReportId || targetDeptId === '') return
    setAssigning(true)
    try {
      await reportApi.assignReport(selectedReportId, { departmentId: Number(targetDeptId), staffId: null })
      setSelectedReportId(null); setTargetDeptId('')
      fetchAdminData()
    } catch { alert('Phân công thất bại.') }
    finally { setAssigning(false) }
  }

  if (!user || user.role !== 'Admin') {
    return (
      <SpotlightCard className="card" style={{ maxWidth: 440, margin: '60px auto', textAlign: 'center' }}>
        <div style={{ fontSize: 40, marginBottom: 12 }}>🔒</div>
        <h3 style={{ color: '#ef4444', marginBottom: 8, fontSize: 18, fontWeight: 700 }}>Quyền truy cập bị từ chối</h3>
        <p style={{ color: '#71717a', fontSize: 14 }}>Bạn cần đăng nhập bằng tài khoản <strong style={{ color: '#a1a1aa' }}>Quản trị viên</strong> để xem trang này.</p>
      </SpotlightCard>
    )
  }

  return (
    <div style={{ animation: 'fade-in 0.4s ease' }}>
      {/* Header */}
      <div style={{ marginBottom: 28 }}>
        <h1 style={{ fontSize: 26, lineHeight: 1.1, marginBottom: 6 }}>
          <ShinyText text="Dashboard Quản trị" />
        </h1>
        <p style={{ color: '#71717a', fontSize: 14 }}>Điều phối và theo dõi toàn bộ sự cố hạ tầng Hà Nội</p>
      </div>

      {error && (
        <div style={{ background: 'rgba(239,68,68,0.08)', color: '#f87171', padding: '12px 16px', borderRadius: 10, marginBottom: 20, border: '1px solid rgba(239,68,68,0.2)', fontSize: 14 }}>
          ⚠ {error}
        </div>
      )}

      {loading ? (
        <div style={{ textAlign: 'center', padding: '80px 0', color: '#52525b' }}>⏳ Đang tải...</div>
      ) : (
        <>
          {/* STAT CARDS */}
          {summary && (
            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(170px, 1fr))', gap: 14, marginBottom: 28 }}>
              {STAT_CARDS.map((card, i) => (
                <SpotlightCard key={card.key} className="card" style={{
                  padding: '20px 22px',
                  borderTop: `2px solid ${card.color}`,
                  animation: `fade-in 0.4s ease ${i * 0.06}s both`
                }} spotlightColor={`${card.color}18`}>
                  <div style={{ fontSize: 20, marginBottom: 10, color: card.color }}>{card.icon}</div>
                  <div style={{ fontSize: 30, fontWeight: 900, color: card.color, lineHeight: 1, letterSpacing: '-0.04em' }}>
                    {(summary as any)[card.key]}
                  </div>
                  <div style={{ fontSize: 11, color: '#52525b', fontWeight: 700, textTransform: 'uppercase', letterSpacing: '0.08em', marginTop: 8 }}>
                    {card.label}
                  </div>
                </SpotlightCard>
              ))}
            </div>
          )}

          {/* Main grid */}
          <div style={{ display: 'grid', gridTemplateColumns: '1fr 320px', gap: 20, alignItems: 'start' }}>
            {/* Reports table */}
            <SpotlightCard className="card" style={{ padding: 0 }}>
              <div style={{ padding: '20px 24px', borderBottom: '1px solid rgba(255,255,255,0.06)', display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <div>
                  <h3 style={{ fontWeight: 700, fontSize: 15 }}>Danh sách sự cố</h3>
                  <p style={{ color: '#52525b', fontSize: 12, marginTop: 2 }}>{reports.length} bản ghi</p>
                </div>
              </div>
              <div style={{ overflowX: 'auto' }}>
                <table>
                  <thead>
                    <tr>
                      <th style={{ paddingLeft: 24 }}>Tiêu đề</th>
                      <th>Khu vực</th>
                      <th>Thể loại</th>
                      <th>Trạng thái</th>
                      <th style={{ paddingRight: 24 }}>Hành động</th>
                    </tr>
                  </thead>
                  <tbody>
                    {reports.map(report => (
                      <tr key={report.id}>
                        <td style={{ paddingLeft: 24, fontWeight: 600, color: '#d4d4d8', maxWidth: 180 }}>
                          <div style={{ overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>{report.title}</div>
                        </td>
                        <td style={{ fontSize: 13 }}>{report.areaName}</td>
                        <td style={{ fontSize: 12, color: '#52525b' }}>{report.categoryName}</td>
                        <td><span className={`status-badge status-${report.status}`}>{STATUS_LABEL[report.status] || report.status}</span></td>
                        <td style={{ paddingRight: 24 }}>
                          {report.status === 'New' ? (
                            <button className="primary" style={{ padding: '5px 12px', fontSize: 12 }} onClick={() => setSelectedReportId(report.id)}>
                              Phân công →
                            </button>
                          ) : (
                            <span style={{ color: '#3f3f46', fontSize: 12 }}>—</span>
                          )}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
                {reports.length === 0 && (
                  <div style={{ textAlign: 'center', padding: '40px 24px', color: '#52525b', fontSize: 13 }}>Chưa có sự cố nào.</div>
                )}
              </div>
            </SpotlightCard>

            {/* Category chart */}
            <SpotlightCard className="card">
              <h3 style={{ fontWeight: 700, fontSize: 15, marginBottom: 18 }}>Phân bố thể loại</h3>
              {summary && summary.categoryStats.length > 0 ? (
                <div style={{ display: 'flex', flexDirection: 'column', gap: 14 }}>
                  {summary.categoryStats.sort((a, b) => b.count - a.count).map((stat, i) => {
                    const max = Math.max(...summary.categoryStats.map(s => s.count))
                    const pct = Math.round((stat.count / max) * 100)
                    const colors = ['#3b82f6', '#a855f7', '#22c55e', '#eab308', '#f97316', '#06b6d4', '#ef4444', '#ec4899']
                    const c = colors[i % colors.length]
                    return (
                      <div key={stat.categoryName}>
                        <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 5 }}>
                          <span style={{ fontSize: 12, fontWeight: 600, color: '#a1a1aa' }}>{stat.categoryName}</span>
                          <span style={{ fontSize: 12, fontWeight: 700, color: c }}>{stat.count}</span>
                        </div>
                        <div style={{ height: 5, background: 'rgba(255,255,255,0.06)', borderRadius: 999, overflow: 'hidden' }}>
                          <div style={{
                            height: '100%', width: `${pct}%`,
                            background: `linear-gradient(90deg, ${c}88, ${c})`,
                            borderRadius: 999,
                            boxShadow: `0 0 8px ${c}55`,
                            transition: 'width 0.7s cubic-bezier(0.4,0,0.2,1)'
                          }} />
                        </div>
                      </div>
                    )
                  })}
                </div>
              ) : (
                <p style={{ color: '#52525b', fontSize: 13 }}>Chưa có dữ liệu.</p>
              )}
            </SpotlightCard>
          </div>
        </>
      )}

      {/* MODAL */}
      {selectedReportId && (
        <div style={{
          position: 'fixed', inset: 0,
          background: 'rgba(0,0,0,0.7)', backdropFilter: 'blur(12px)',
          display: 'flex', justifyContent: 'center', alignItems: 'center', zIndex: 1000
        }}>
          <SpotlightCard className="card" style={{ width: '100%', maxWidth: 480, margin: 20, animation: 'slide-up 0.25s ease' }}>
            <div style={{ position: 'absolute', top: 0, left: 0, right: 0, height: 2, background: 'linear-gradient(90deg, transparent, #3b82f6, transparent)', borderRadius: '16px 16px 0 0' }} />
            <h3 style={{ fontWeight: 700, fontSize: 16, marginBottom: 6 }}>📌 Định tuyến sự cố</h3>
            <p style={{ color: '#71717a', fontSize: 13, marginBottom: 20 }}>Chọn đơn vị chuyên trách để tiếp nhận và xử lý sự cố này.</p>
            <form onSubmit={handleAssignSubmit}>
              <label>Đơn vị xử lý</label>
              <select value={targetDeptId} onChange={e => setTargetDeptId(e.target.value ? Number(e.target.value) : '')} required>
                <option value="">— Chọn đơn vị —</option>
                {departments.map(d => <option key={d.id} value={d.id}>{d.name}</option>)}
              </select>
              <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 10, marginTop: 4 }}>
                <button type="button" className="ghost" onClick={() => { setSelectedReportId(null); setTargetDeptId('') }}>Hủy</button>
                <button type="submit" className="primary" disabled={assigning}>
                  {assigning ? 'Đang gửi...' : 'Xác nhận phân công →'}
                </button>
              </div>
            </form>
          </SpotlightCard>
        </div>
      )}
    </div>
  )
}
