# Frontend — Urban Issue Reporting (React + TypeScript + Vite)

## Chạy dự án

```bash
npm install
npm run dev
# mở http://localhost:5173
```

Vite dev server đã cấu hình proxy `/api` → `https://localhost:5001` (backend .NET).
Đổi target trong `vite.config.ts` nếu backend chạy port khác.

## Cấu trúc thư mục
- `core/api` — axios client + các hàm gọi API theo domain (issueApi...)
- `core/auth` — AuthContext (quản lý user/JWT ở client)
- `features/*` — mỗi tính năng chính là 1 module riêng (public-map, issue-report, staff-workspace, admin, auth)

## Việc còn cần làm (TODO Sprint 1–2)
- [ ] Hoàn thiện luồng đăng nhập/đăng ký khi `AuthService` backend xong (bọc `AuthProvider` quanh `<App />` trong `main.tsx`)
- [ ] Route Guard: chặn `/staff`, `/admin` nếu chưa đăng nhập đúng vai trò
- [ ] Dropdown chọn Category/Area thực tế (hiện đang hardcode GUID rỗng trong ReportIssuePage)
- [ ] Chọn vị trí bằng click trên bản đồ thay vì nhập tay lat/lng
- [ ] Nén ảnh phía client trước upload (gợi ý dùng `browser-image-compression`)
- [ ] Marker clustering khi số lượng sự cố lớn (`react-leaflet-cluster`)
- [ ] Trang chi tiết sự cố (timeline trạng thái, bình luận nếu làm mở rộng)
- [ ] State management: nếu cần chia sẻ state phức tạp, dùng `zustand` (đã thêm sẵn dependency)

## Ghi chú kỹ thuật
- Dùng `react-leaflet` (OpenStreetMap, miễn phí) cho bản đồ — không cần API key.
- Toàn bộ TODO quan trọng đã được đánh dấu bằng comment `// TODO:` trong code để dễ tìm.
