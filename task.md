# Danh sách Công việc Dự án - Hệ thống Báo cáo & Xử lý Sự cố Hạ tầng Đô thị

## Sprint 1 & 2: Thiết lập Nền tảng & Tính năng Cốt lõi

- [x] **1. Thiết kế & Di chuyển Database sang SQL Server**
  - [x] Ánh xạ lại toàn bộ ERD cập nhật trong `AppDbContext.cs`
  - [x] Tạo SQL Server Migration mới (`InitialUpdatedERD`) và cập nhật database local

- [x] **2. Tầng Infrastructure - Bảo mật & Dữ liệu mồi Hà Nội**
  - [x] Tạo helper băm mật khẩu PBKDF2 chuẩn bảo mật (`PasswordHasher.cs`)
  - [x] Thiết lập `DbInitializer.cs` tự động dọn dẹp và seed mới dữ liệu Hà Nội:
    - 12 Quận Hà Nội làm danh mục khu vực
    - 10 danh mục sự cố thực tế chi tiết
    - 5 phòng ban/đơn vị chuyên trách Hà Nội ứng với các vai trò xử lý sự cố
    - Seed sẵn tài khoản Admin (`admin@gmail.com`) và Cán bộ (`staff@gmail.com`) để kiểm thử

- [x] **3. Tầng Application & API - Cơ chế Xác thực JWT**
  - [x] Hiện thực `AuthService.cs` (Register, Login, Refresh, tạo Token chứa Roles/Claims đặc thù)
  - [x] Tích hợp `AuthController.cs` xử lý bất đồng bộ các route xác thực
  - [x] Đăng ký DI dịch vụ và gọi hạt giống dữ liệu mồi trong `Program.cs`
  - [x] Cấu hình Swagger hiển thị nút Authorize khóa JWT Bearer để gán token dễ dàng

- [x] **4. Phát triển Luồng Công dân báo cáo sự cố (Citizen Flow)**
  - [x] Cập nhật API Client ở Frontend sử dụng `reportApi.ts` kiểu dữ liệu số (`number` ID)
  - [x] Tích hợp bản đồ Leaflet chọn vị trí click-to-pick tọa độ trong `ReportIssuePage.tsx`
  - [x] Tải danh mục loại sự cố và khu vực động từ API backend về Dropdown
  - [x] Tự động phát hiện sự cố trùng lặp trong phạm vi 100m dựa trên tọa độ và cho phép Upvote trực tiếp

- [x] **5. Phát triển Luồng Cán bộ & Quản trị viên (Admin & Staff Flow)**
  - [x] Bổ sung các API nghiệp vụ: lấy danh sách đơn vị, thống kê dashboard admin, lọc sự cố phòng ban
  - [x] Dựng giao diện `LoginPage.tsx` hỗ trợ cả Đăng nhập & Đăng ký tài khoản mới trực quan
  - [x] Thiết lập navbar động trong `App.tsx` hiển thị thông tin hồ sơ và nút Logout khi đăng nhập
  - [x] Hiện thực Không gian làm việc của Cán bộ (`StaffWorkspacePage.tsx`) lọc sự cố theo phòng ban và cập nhật tiến độ (InProgress, Resolved) kèm ghi chú giải trình
  - [x] Hiện thực Dashboard Quản trị (`AdminDashboardPage.tsx`) hiển thị thống kê tổng quan và bảng định tuyến sự cố mới về cho các Phòng ban chuyên trách
