import { FormEvent, useEffect, useState } from 'react'
import { MapContainer, TileLayer, Marker, useMapEvents } from 'react-leaflet'
import { reportApi, Category, Area, ReportSummary } from '../../core/api/reportApi'
import SpotlightCard from '../../core/components/SpotlightCard'
import ShinyText from '../../core/components/ShinyText'
import { compressImage } from '../../core/images/compressImage'
import 'leaflet/dist/leaflet.css'

// Helper component to handle click events on the Leaflet map
function MapClickHandler({ onLocationSelect }: { onLocationSelect: (lat: number, lng: number) => void }) {
  useMapEvents({
    click(e) {
      onLocationSelect(e.latlng.lat, e.latlng.lng)
    }
  })
  return null
}

export default function ReportIssuePage() {
  const [categories, setCategories] = useState<Category[]>([])
  const [areas, setAreas] = useState<Area[]>([])

  const [title, setTitle] = useState('')
  const [description, setDescription] = useState('')
  const [categoryId, setCategoryId] = useState<number | ''>('')
  const [areaId, setAreaId] = useState<number | ''>('')
  const [address, setAddress] = useState('')
  const [lat, setLat] = useState<number | ''>('')
  const [lng, setLng] = useState<number | ''>('')
  const [imageFile, setImageFile] = useState<File | null>(null)
  const [imagePreviewUrl, setImagePreviewUrl] = useState<string | null>(null)

  const [duplicates, setDuplicates] = useState<ReportSummary[]>([])
  const [checkingDuplicates, setCheckingDuplicates] = useState(false)
  const [submitting, setSubmitting] = useState(false)
  const [message, setMessage] = useState<string | null>(null)
  const [messageType, setMessageType] = useState<'success' | 'error' | 'info'>('success')

  // Load Categories & Areas on Component Mount
  useEffect(() => {
    reportApi.getCategories()
      .then(setCategories)
      .catch(() => setMessage('Không thể tải danh sách loại sự cố.'))

    reportApi.getAreas()
      .then(setAreas)
      .catch(() => setMessage('Không thể tải danh sách quận/huyện.'))
  }, [])

  // Check for duplicates when location (lat, lng) and category change
  useEffect(() => {
    if (lat !== '' && lng !== '' && categoryId !== '') {
      setCheckingDuplicates(true)
      reportApi.getNearbyDuplicates(Number(lat), Number(lng), Number(categoryId))
        .then(setDuplicates)
        .catch(() => setDuplicates([]))
        .finally(() => setCheckingDuplicates(false))
    } else {
      setDuplicates([])
    }
  }, [lat, lng, categoryId])

  const handleLocationSelect = (selectedLat: number, selectedLng: number) => {
    setLat(parseFloat(selectedLat.toFixed(6)))
    setLng(parseFloat(selectedLng.toFixed(6)))
  }

  const handleUpvoteDuplicate = async (reportId: string, duplicateTitle: string) => {
    try {
      await reportApi.upvote(reportId)
      setMessage(`Đã bình chọn (Upvote) sự cố trùng lặp "${duplicateTitle}" thành công!`)
      setMessageType('success')
      // Reset form
      resetForm()
    } catch {
      setMessage('Bình chọn thất bại. Bạn có thể đã bình chọn sự cố này rồi.')
      setMessageType('error')
    }
  }

  const resetForm = () => {
    setTitle('')
    setDescription('')
    setCategoryId('')
    setAreaId('')
    setAddress('')
    setLat('')
    setLng('')
    setImageFile(null)
    if (imagePreviewUrl) URL.revokeObjectURL(imagePreviewUrl)
    setImagePreviewUrl(null)
    setDuplicates([])
  }

  const handleImageChange = (file: File | null) => {
    if (imagePreviewUrl) URL.revokeObjectURL(imagePreviewUrl)
    setImageFile(file)
    setImagePreviewUrl(file ? URL.createObjectURL(file) : null)
  }

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault()
    if (categoryId === '' || areaId === '' || lat === '' || lng === '') {
      setMessage('Vui lòng nhập đầy đủ các thông tin bắt buộc.')
      setMessageType('error')
      return
    }

    setSubmitting(true)
    setMessage(null)

    try {
      let imageUrls: string[] | undefined
      if (imageFile) {
        const compressed = await compressImage(imageFile)
        const upload = await reportApi.uploadReportImage(compressed)
        imageUrls = [upload.url]
      }

      await reportApi.createReport({
        title,
        description,
        categoryId: Number(categoryId),
        areaId: Number(areaId),
        address,
        latitude: Number(lat),
        longitude: Number(lng),
        imageUrls
      })
      setMessage('Đã gửi báo cáo sự cố thành công!')
      setMessageType('success')
      resetForm()
    } catch (err: any) {
      const errorMsg = err.response?.data?.message || err.message || 'Gửi báo cáo thất bại. Vui lòng kiểm tra lại kết nối server.'
      setMessage(errorMsg)
      setMessageType('error')
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '24px', alignItems: 'start' }}>
      
      {/* LEFT: REPORT FORM */}
      <SpotlightCard className="card">
        <h2 style={{ marginBottom: '8px' }}><ShinyText text="Báo cáo Sự cố Hạ tầng Đô thị" /></h2>
        <p style={{ color: '#6b7280', fontSize: '14px', marginBottom: '20px' }}>
          Vui lòng cung cấp thông tin sự cố. Bạn có thể bấm chọn vị trí trực tiếp trên bản đồ ở bên phải.
        </p>

        {message && (
          <div style={{
            padding: '12px',
            borderRadius: '8px',
            marginBottom: '16px',
            fontSize: '14px',
            fontWeight: 500,
            background: messageType === 'success' ? '#dcfce7' : messageType === 'error' ? '#fee2e2' : '#dbeafe',
            color: messageType === 'success' ? '#166534' : messageType === 'error' ? '#991b1b' : '#1e40af'
          }}>
            {message}
          </div>
        )}

        <form onSubmit={handleSubmit}>
          <label style={{ fontWeight: '600', fontSize: '14px', display: 'block', marginBottom: '4px' }}>Tiêu đề sự cố *</label>
          <input 
            value={title} 
            onChange={e => setTitle(e.target.value)} 
            required 
            placeholder="VD: Ổ gà lớn ngập nước, nắp cống bể..." 
          />

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '12px' }}>
            <div>
              <label style={{ fontWeight: '600', fontSize: '14px', display: 'block', marginBottom: '4px' }}>Loại sự cố *</label>
              <select value={categoryId} onChange={e => setCategoryId(e.target.value ? Number(e.target.value) : '')} required>
                <option value="">-- Chọn loại sự cố --</option>
                {categories.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}
              </select>
            </div>
            
            <div>
              <label style={{ fontWeight: '600', fontSize: '14px', display: 'block', marginBottom: '4px' }}>Quận/Huyện *</label>
              <select value={areaId} onChange={e => setAreaId(e.target.value ? Number(e.target.value) : '')} required>
                <option value="">-- Chọn quận/huyện --</option>
                {areas.map(a => <option key={a.id} value={a.id}>{a.name}</option>)}
              </select>
            </div>
          </div>

          <label style={{ fontWeight: '600', fontSize: '14px', display: 'block', marginBottom: '4px' }}>Địa chỉ cụ thể *</label>
          <input 
            value={address} 
            onChange={e => setAddress(e.target.value)} 
            required 
            placeholder="VD: Trước số nhà 123 đường Nguyễn Huệ..." 
          />

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '12px' }}>
            <div>
              <label style={{ fontWeight: '600', fontSize: '14px', display: 'block', marginBottom: '4px' }}>Vĩ độ (Latitude) *</label>
              <input 
                type="number" 
                step="any"
                value={lat} 
                onChange={e => setLat(e.target.value ? parseFloat(e.target.value) : '')} 
                required 
                placeholder="VD: 10.7769" 
              />
            </div>
            <div>
              <label style={{ fontWeight: '600', fontSize: '14px', display: 'block', marginBottom: '4px' }}>Kinh độ (Longitude) *</label>
              <input 
                type="number" 
                step="any"
                value={lng} 
                onChange={e => setLng(e.target.value ? parseFloat(e.target.value) : '')} 
                required 
                placeholder="VD: 106.7009" 
              />
            </div>
          </div>

          <label style={{ fontWeight: '600', fontSize: '14px', display: 'block', marginBottom: '4px' }}>Mô tả chi tiết sự cố *</label>
          <textarea 
            rows={3} 
            value={description} 
            onChange={e => setDescription(e.target.value)} 
            required 
            placeholder="Mô tả kích thước sự cố, mức độ ảnh hưởng giao thông..."
          />

          <label style={{ fontWeight: '600', fontSize: '14px', display: 'block', marginBottom: '4px' }}>Ảnh chụp sự cố (Tùy chọn)</label>
          <input
            type="file"
            accept="image/png,image/jpeg,image/webp"
            onChange={e => handleImageChange(e.target.files?.[0] ?? null)}
          />
          {imagePreviewUrl && (
            <div style={{ marginTop: 8, marginBottom: 10 }}>
              <img
                src={imagePreviewUrl}
                alt="Ảnh sự cố đã chọn"
                style={{ width: '100%', maxHeight: 160, objectFit: 'cover', borderRadius: 8, border: '1px solid #e5e7eb' }}
              />
              <p style={{ color: '#6b7280', fontSize: 12, marginTop: 4 }}>
                Ảnh sẽ được tự động nén trước khi gửi.
              </p>
            </div>
          )}

          <button type="submit" className="primary" style={{ width: '100%', padding: '12px', marginTop: '8px' }} disabled={submitting}>
            {submitting ? 'Đang gửi...' : 'Gửi báo cáo sự cố'}
          </button>
        </form>

        {/* DUPLICATE WARNINGS */}
        {duplicates.length > 0 && (
          <div style={{
            marginTop: '20px',
            border: '1px solid #f59e0b',
            borderRadius: '8px',
            background: '#fffbeb',
            padding: '16px'
          }}>
            <h4 style={{ color: '#b45309', marginBottom: '8px', display: 'flex', alignItems: 'center', gap: '6px' }}>
              ⚠️ Phát hiện sự cố trùng lặp gần đây!
            </h4>
            <p style={{ fontSize: '13px', color: '#78350f', marginBottom: '12px' }}>
              Chúng tôi tìm thấy một số sự cố cùng thể loại đã được báo cáo trong khu vực này. Bạn có muốn ủng hộ (Upvote) sự cố cũ thay vì tạo sự cố mới không?
            </p>
            <div style={{ display: 'grid', gap: '8px' }}>
              {duplicates.map(d => (
                <div key={d.id} style={{
                  background: '#fff',
                  border: '1px solid #fde68a',
                  padding: '10px',
                  borderRadius: '6px',
                  display: 'flex',
                  justifyContent: 'space-between',
                  alignItems: 'center'
                }}>
                  <div>
                    <strong style={{ fontSize: '13px', display: 'block' }}>{d.title}</strong>
                    <span style={{ fontSize: '12px', color: '#6b7280' }}>{d.address}</span>
                  </div>
                  <button 
                    onClick={() => handleUpvoteDuplicate(d.id, d.title)} 
                    style={{
                      background: '#f59e0b',
                      color: '#fff',
                      border: 'none',
                      padding: '6px 12px',
                      borderRadius: '6px',
                      cursor: 'pointer',
                      fontSize: '12px',
                      fontWeight: '600'
                    }}
                  >
                    👍 Upvote ({d.upvoteCount})
                  </button>
                </div>
              ))}
            </div>
          </div>
        )}
      </SpotlightCard>

      {/* RIGHT: MAP SELECTOR */}
      <SpotlightCard className="card" style={{ height: '600px', display: 'flex', flexDirection: 'column' }}>
        <h3 style={{ marginBottom: '8px' }}>Chọn vị trí trên Bản đồ</h3>
        <p style={{ color: '#6b7280', fontSize: '13px', marginBottom: '12px' }}>
          Bấm chuột trái vào điểm bất kỳ trên bản đồ dưới đây để tự động điền Tọa độ vĩ độ và kinh độ.
        </p>
        <div style={{ flex: 1, border: '1px solid #e5e7eb', borderRadius: '8px', overflow: 'hidden' }}>
          <MapContainer center={[21.0278, 105.8342]} zoom={13} style={{ height: '100%', width: '100%' }}>
            <TileLayer
              url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
              attribution='&copy; OpenStreetMap contributors'
            />
            <MapClickHandler onLocationSelect={handleLocationSelect} />
            {lat !== '' && lng !== '' && (
              <Marker position={[Number(lat), Number(lng)]} />
            )}
          </MapContainer>
        </div>
      </SpotlightCard>

    </div>
  )
}
