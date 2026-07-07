import { useEffect, useState } from 'react'
import { MapContainer, TileLayer, Marker, Popup } from 'react-leaflet'
import { Area, Category, reportApi, ReportSummary } from '../../core/api/reportApi'
import ShinyText from '../../core/components/ShinyText'
import { buildPublicReportParams } from '../../core/filters/publicReportFilters'
import 'leaflet/dist/leaflet.css'

const STATUS_LABEL: Record<string, string> = {
  New: 'Mới', Assigned: 'Đã phân công', InProgress: 'Đang xử lý',
  Resolved: 'Đã xử lý', Closed: 'Đã đóng', Escalated: 'Đã leo thang'
}

const FILTERS = [
  { value: '', label: 'Tất cả', icon: '◎' },
  { value: 'New', label: 'Mới', icon: '●', color: '#3b82f6' },
  { value: 'Assigned', label: 'Phân công', icon: '●', color: '#a855f7' },
  { value: 'InProgress', label: 'Đang xử lý', icon: '●', color: '#eab308' },
  { value: 'Resolved', label: 'Đã xử lý', icon: '●', color: '#22c55e' },
]

export default function PublicMapPage() {
  const [issues, setIssues] = useState<ReportSummary[]>([])
  const [categories, setCategories] = useState<Category[]>([])
  const [areas, setAreas] = useState<Area[]>([])
  const [statusFilter, setStatusFilter] = useState('')
  const [categoryFilter, setCategoryFilter] = useState('')
  const [areaFilter, setAreaFilter] = useState('')
  const [fromDate, setFromDate] = useState('')
  const [toDate, setToDate] = useState('')
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    reportApi.getCategories().then(setCategories).catch(() => setCategories([]))
    reportApi.getAreas().then(setAreas).catch(() => setAreas([]))
  }, [])

  useEffect(() => {
    setLoading(true)
    const params = buildPublicReportParams({
      status: statusFilter,
      categoryId: categoryFilter,
      areaId: areaFilter,
      from: fromDate,
      to: toDate
    })

    reportApi.getPublicReports(params)
      .then(setIssues).catch(() => setIssues([]))
      .finally(() => setLoading(false))
  }, [statusFilter, categoryFilter, areaFilter, fromDate, toDate])

  const stats = [
    { label: 'Tổng', value: issues.length, color: '#3b82f6' },
    { label: 'Mới', value: issues.filter(i => i.status === 'New').length, color: '#a855f7' },
    { label: 'Đang XL', value: issues.filter(i => i.status === 'InProgress').length, color: '#eab308' },
    { label: 'Hoàn thành', value: issues.filter(i => i.status === 'Resolved').length, color: '#22c55e' },
  ]

  return (
    <div style={{ animation: 'fade-in 0.4s ease' }}>
      {/* Header row */}
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: 24, flexWrap: 'wrap', gap: 16 }}>
        <div>
          <h1 style={{ fontSize: 26, marginBottom: 6, lineHeight: 1.1 }}>
            <ShinyText text="Bản đồ Sự cố Đô thị" />
          </h1>
          <p style={{ color: '#71717a', fontSize: 14 }}>Theo dõi công khai tiến độ xử lý sự cố hạ tầng Hà Nội</p>
        </div>

        {/* Mini stats */}
        <div style={{ display: 'flex', gap: 10 }}>
          {stats.map(s => (
            <div key={s.label} className="card" style={{
              padding: '12px 18px', textAlign: 'center', minWidth: 72,
              borderTop: `2px solid ${s.color}`, animation: 'fade-in 0.5s ease'
            }}>
              <div style={{ fontSize: 22, fontWeight: 800, color: s.color, lineHeight: 1 }}>{s.value}</div>
              <div style={{ fontSize: 10, color: '#52525b', fontWeight: 700, textTransform: 'uppercase', letterSpacing: '0.08em', marginTop: 4 }}>{s.label}</div>
            </div>
          ))}
        </div>
      </div>

      {/* Filter pills */}
      <div style={{ display: 'flex', gap: 6, marginBottom: 16, flexWrap: 'wrap' }}>
        {FILTERS.map(f => {
          const active = statusFilter === f.value
          return (
            <button key={f.value} onClick={() => setStatusFilter(f.value)} style={{
              background: active ? 'rgba(59,130,246,0.15)' : 'rgba(255,255,255,0.04)',
              color: active ? '#60a5fa' : '#71717a',
              border: `1px solid ${active ? 'rgba(59,130,246,0.4)' : 'rgba(255,255,255,0.08)'}`,
              padding: '6px 16px', borderRadius: 9999, cursor: 'pointer',
              fontSize: 13, fontWeight: 600, fontFamily: 'inherit',
              transition: 'all 0.18s ease',
              boxShadow: active ? '0 0 16px rgba(59,130,246,0.2)' : 'none',
              display: 'flex', alignItems: 'center', gap: 6
            }}>
              <span style={{ color: f.color || (active ? '#60a5fa' : '#52525b'), fontSize: 10 }}>{f.icon}</span>
              {f.label}
            </button>
          )
        })}
        {loading && <span style={{ color: '#52525b', fontSize: 13, padding: '6px 0', alignSelf: 'center' }}>⏳ Đang tải...</span>}
      </div>

      <div className="card" style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(150px, 1fr))', gap: 10, alignItems: 'end', marginBottom: 16 }}>
        <div>
          <label style={{ fontSize: 12, color: '#71717a' }}>Loại sự cố</label>
          <select value={categoryFilter} onChange={e => setCategoryFilter(e.target.value)}>
            <option value="">Tất cả loại</option>
            {categories.map(category => (
              <option key={category.id} value={category.id}>{category.name}</option>
            ))}
          </select>
        </div>
        <div>
          <label style={{ fontSize: 12, color: '#71717a' }}>Khu vực</label>
          <select value={areaFilter} onChange={e => setAreaFilter(e.target.value)}>
            <option value="">Tất cả khu vực</option>
            {areas.map(area => (
              <option key={area.id} value={area.id}>{area.name}</option>
            ))}
          </select>
        </div>
        <div>
          <label style={{ fontSize: 12, color: '#71717a' }}>Từ ngày</label>
          <input type="date" value={fromDate} onChange={e => setFromDate(e.target.value)} />
        </div>
        <div>
          <label style={{ fontSize: 12, color: '#71717a' }}>Đến ngày</label>
          <input type="date" value={toDate} onChange={e => setToDate(e.target.value)} />
        </div>
        <button
          className="ghost"
          onClick={() => {
            setStatusFilter('')
            setCategoryFilter('')
            setAreaFilter('')
            setFromDate('')
            setToDate('')
          }}
          style={{ height: 38, whiteSpace: 'nowrap' }}
        >
          Xóa lọc
        </button>
      </div>

      {/* Map */}
      <div className="card" style={{ padding: 0, overflow: 'hidden', height: 520 }}>
        <MapContainer center={[21.0278, 105.8342]} zoom={13} style={{ height: '100%', width: '100%' }}>
          <TileLayer
            url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
            attribution='&copy; OpenStreetMap contributors'
          />
          {issues.map(issue => (
            <Marker key={issue.id} position={[issue.latitude, issue.longitude]}>
              <Popup>
                <div style={{ minWidth: 180 }}>
                  <strong style={{ fontSize: 13 }}>{issue.title}</strong>
                  <div style={{ color: '#666', fontSize: 12, margin: '4px 0' }}>{issue.categoryName} — {issue.areaName}</div>
                  <span className={`status-badge status-${issue.status}`}>{STATUS_LABEL[issue.status] ?? issue.status}</span>
                  <div style={{ color: '#888', fontSize: 12, marginTop: 6 }}>👍 {issue.upvoteCount} ủng hộ</div>
                </div>
              </Popup>
            </Marker>
          ))}
        </MapContainer>
      </div>

      <div style={{ textAlign: 'center', marginTop: 10, color: '#3f3f46', fontSize: 12, fontWeight: 500 }}>
        {!loading && `${issues.length} sự cố đang hiển thị`}
      </div>
    </div>
  )
}
