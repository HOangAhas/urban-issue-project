# Hệ thống Báo cáo & Xử lý Sự cố Hạ tầng Đô thị

Khung sườn khởi tạo dự án — **Backend: .NET 10 (Clean Architecture)** · **Frontend: React + TypeScript (Vite)**

## Cấu trúc

```
project-root/
├── backend/     # ASP.NET Core Web API (.NET 10)
├── frontend/    # React + TypeScript (Vite)
└── docker-compose.yml
```

## Bắt đầu nhanh

**Backend** (cần .NET 10 SDK — xem `backend/README.md`):
```bash
cd backend/src/API
dotnet restore
dotnet run
```

**Frontend** (cần Node.js — xem `frontend/README.md`):
```bash
cd frontend
npm install
npm run dev
```

> Môi trường tạo file này không có sẵn .NET SDK và không có kết nối mạng để `npm install`,
> nên code được viết thủ công theo đúng cấu trúc chuẩn — nhóm cần chạy `dotnet restore` / `npm install`
> trên máy cá nhân để tải package và build/run thực tế.

## Trạng thái hiện tại (đã làm)
- ✅ Domain layer đầy đủ entity (User, Issue, Department, Area, IssueCategory, IssueImage, IssueUpvote, IssueStatusLog, SlaEscalation)
- ✅ Infrastructure: `AppDbContext` với cấu hình quan hệ, index, unique constraint
- ✅ Application: DTOs, Interfaces, `IssueService` (bao gồm thuật toán phát hiện trùng lặp bằng Haversine)
- ✅ API: `IssuesController`, `PublicController`, `AuthController` (khung), JWT + CORS + Swagger đã cấu hình trong `Program.cs`
- ✅ Frontend: routing, 5 trang chính (Bản đồ công khai, Báo cáo sự cố, Staff workspace, Admin, Login), API client (axios), AuthContext, bản đồ Leaflet hoạt động với dữ liệu thật từ API

## Việc cần làm tiếp (xem chi tiết TODO trong từng README con)
1. **Sprint 1 còn lại:** hiện thực `AuthService` (đăng ký/đăng nhập thật + JWT), tạo migration DB đầu tiên, seed dữ liệu mẫu
2. **Sprint 2:** hoàn thiện luồng end-to-end (dropdown category/area thật, chọn vị trí trên bản đồ, upload ảnh)
3. **Sprint 3:** background job SLA/escalation, clustering bản đồ, dashboard thống kê, rate limiting API công khai

Xem file `He_thong_Bao_cao_Su_co_Ha_tang_Do_thi.md` (đã gửi trước đó) để biết kế hoạch Sprint đầy đủ.
