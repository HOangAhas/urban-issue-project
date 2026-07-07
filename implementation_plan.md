# Kế hoạch triển khai - Tích hợp Xác thực tài khoản (JWT Authentication)

Kế hoạch này mô tả các bước để hiện thực hóa cơ chế Đăng ký, Đăng nhập, mã hóa mật khẩu và phát hành JWT Token (Access Token + Refresh Token) để bảo mật hệ thống và cho phép kiểm thử các API nghiệp vụ cốt lõi.

## Yêu cầu Người dùng Xem xét

> [!NOTE]
> - Chúng ta sẽ sử dụng thư viện bảo mật gốc của .NET (`System.Security.Cryptography.Rfc2898DeriveBytes` - PBKDF2) để băm mật khẩu, đảm bảo hiệu năng và không phụ thuộc vào thư viện ngoài.
> - JWT Token sẽ chứa các Claim cần thiết như `sub` (User ID), `email`, `role` (Tên Role) và `departmentId` (nếu có) để phục vụ cho phân quyền `[Authorize(Roles = "...")]`.

## Các Bước Thực Hiện Đề Xuất

### 1. Dữ liệu mồi (Data Seeding) cho Bảng Roles
Vì bảng `Users` có khóa ngoại trỏ sang bảng `Roles`, chúng ta bắt buộc phải có sẵn các dòng dữ liệu Role trong database (`Admin`, `DepartmentStaff`, `Citizen`).
- **Giải pháp**: Xây dựng một class `DbInitializer` ở tầng Infrastructure để tự động kiểm tra và thêm các Role này khi ứng dụng khởi động.

### 2. Hiện thực cơ chế băm mật khẩu (Password Hashing)
Tạo class helper `PasswordHasher` sử dụng thuật toán PBKDF2 (băm mật khẩu kèm muối ngẫu nhiên).

### 3. Viết Service xác thực (`AuthService.cs`)
Tầng `Application` đã có interface `IAuthService`. Chúng ta sẽ viết file hiện thực `AuthService.cs`:
- **Register**:
  - Kiểm tra email trùng lặp.
  - Mã hóa mật khẩu.
  - Gán vai trò mặc định là `Citizen` (Công dân).
  - Lưu vào database và phát hành bộ token (JWT Access Token + Refresh Token).
- **Login**:
  - Kiểm tra email và so khớp mật khẩu đã băm.
  - Phát hành bộ token mới, lưu Refresh Token vào database để quản lý phiên làm việc.
- **Refresh**:
  - Gia hạn Access Token mới bằng Refresh Token hợp lệ.

### 4. Đăng ký Service & Cập nhật API Controller
- Đăng ký `IAuthService` vào Container DI trong `Program.cs`.
- Gọi hàm khởi chạy `DbInitializer` khi chạy ứng dụng.
- Hoàn thiện logic trong `AuthController.cs` để nhận payload và trả về Token.

---

## Chi tiết các file thay đổi

### Tầng Infrastructure
#### [NEW] [PasswordHasher.cs](file:///e:/FSA/Final_Project/urban-issue-project-scaffold/project/backend/src/Infrastructure/Auth/PasswordHasher.cs)
- Lớp mã hóa và giải mã mật khẩu sử dụng `Rfc2898DeriveBytes`.

#### [NEW] [DbInitializer.cs](file:///e:/FSA/Final_Project/urban-issue-project-scaffold/project/backend/src/Infrastructure/Data/DbInitializer.cs)
- Chứa logic seeding 3 vai trò hệ thống: `Admin` (Id=1), `DepartmentStaff` (Id=2), `Citizen` (Id=3).

### Tầng Application
#### [NEW] [AuthService.cs](file:///e:/FSA/Final_Project/urban-issue-project-scaffold/project/backend/src/Application/Services/AuthService.cs)
- Hiện thực lớp `AuthService` xử lý logic Đăng ký, Đăng nhập, Tạo mã JWT và quản lý Refresh Token.

### Tầng API
#### [MODIFY] [AuthController.cs](file:///e:/FSA/Final_Project/urban-issue-project-scaffold/project/backend/src/API/Controllers/AuthController.cs)
- Tiêm (Inject) `IAuthService` và gọi các hàm `RegisterAsync`, `LoginAsync` tương ứng.

#### [MODIFY] [Program.cs](file:///e:/FSA/Final_Project/urban-issue-project-scaffold/project/backend/src/API/Program.cs)
- Đăng ký `IAuthService` và `AuthService`.
- Tự động gọi `DbInitializer.SeedAsync` khi API start để bảo đảm dữ liệu mồi.

---

## Kế hoạch Xác minh (Verification Plan)

### Kiểm thử tự động (Automated Tests)
- Chạy `dotnet build` để bảo đảm dự án compile thành công 100%.

### Xác minh thủ công (Manual Verification)
1. Khởi chạy API và kiểm tra database xem bảng `Roles` đã được tự động thêm 3 bản ghi hệ thống hay chưa.
2. Gọi API `/api/auth/register` qua Swagger để tạo tài khoản mới.
3. Gọi API `/api/auth/login` qua Swagger với tài khoản vừa tạo để nhận JWT Token.
4. Copy JWT Token nhận được, nhấn nút **Authorize** trên Swagger và paste vào dưới dạng: `Bearer <token_của_bạn>`.
5. Thử gọi API tạo sự cố `POST /api/reports` để kiểm tra quyền truy cập được cấp thành công.
