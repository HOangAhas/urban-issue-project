# Báo cáo hoàn thành - Tái cấu trúc Backend & Tích hợp Xác thực tài khoản (JWT Authentication) & Seeding

Chúng ta đã hoàn thành tích hợp trọn vẹn tính năng xác thực tài khoản bảo mật bằng cơ chế JWT và tạo dữ liệu mồi (Roles, Categories, Areas, Departments) trực tiếp vào SQL Server để phục vụ việc kiểm thử nhanh toàn bộ luồng nghiệp vụ.

## Các phần việc đã hoàn thành

### 1. Tầng Infrastructure - Bảo mật & Dữ liệu mồi
- **Tạo mới helper [PasswordHasher.cs](file:///e:/FSA/Final_Project/urban-issue-project-scaffold/project/backend/src/Infrastructure/Auth/PasswordHasher.cs)**:
  - Sử dụng thuật toán PBKDF2 (`Rfc2898DeriveBytes` kết hợp thuật toán băm SHA256) chuẩn của .NET.
  - Hỗ trợ băm mật khẩu kèm muối ngẫu nhiên (salt) cực kỳ bảo mật và so khớp mật khẩu bằng so sánh thời gian cố định (Fixed-time comparison) chống tấn công timing.
- **Tạo mới [DbInitializer.cs](file:///e:/FSA/Final_Project/urban-issue-project-scaffold/project/backend/src/Infrastructure/Data/DbInitializer.cs)**:
  - Tự động chạy lệnh Migration của EF Core khi start app.
  - Tự động kiểm tra và chèn dữ liệu mồi nếu DB rỗng:
    - 3 vai trò hệ thống: `Admin` (Id=1), `DepartmentStaff` (Id=2), `Citizen` (Id=3).
    - 4 danh mục sự cố: `Đường bộ`, `Chiếu sáng`, `Môi trường`, `Thoát nước`.
    - 3 khu vực hành chính: `Quận 1`, `Quận 3`, `Quận Bình Thạnh`.
    - 3 phòng ban chức năng tương ứng để tiếp nhận sự cố.

### 2. Tầng Application - AuthService
- **Hiện thực lớp [AuthService.cs](file:///e:/FSA/Final_Project/urban-issue-project-scaffold/project/backend/src/Application/Services/AuthService.cs)**:
  - **Register**: Đăng ký người dùng mới, tự động băm mật khẩu, gán vai trò mặc định là `Citizen` (Công dân) và tạo token.
  - **Login**: Kiểm tra thông tin đăng nhập, đối chiếu mật khẩu băm, tạo Access Token JWT (chứa thông tin ID, Email, Họ tên, Role, DepartmentId) và Refresh Token lưu vào database.
  - **Refresh**: Hỗ trợ gia hạn Access Token sử dụng Refresh Token để duy trì trạng thái đăng nhập.

### 3. Tầng API - Cấu hình & Endpoints
- **Hoàn thiện [AuthController.cs](file:///e:/FSA/Final_Project/urban-issue-project-scaffold/project/backend/src/API/Controllers/AuthController.cs)**:
  - Chuyển thành dạng bất đồng bộ `async/await`.
  - Tiêm `IAuthService` để xử lý các route `/api/auth/register`, `/api/auth/login` và `/api/auth/refresh`.
- **Tích hợp vào [Program.cs](file:///e:/FSA/Final_Project/urban-issue-project-scaffold/project/backend/src/API/Program.cs)**:
  - Đăng ký DI `builder.Services.AddScoped<IAuthService, AuthService>()`.
  - Thiết lập khối code gọi `DbInitializer.SeedAsync(context)` ngay tại thời điểm ứng dụng được build thành công.

---

## Kết quả Kiểm tra (Verification Results)

1. **Biên dịch**: `dotnet build` đạt kết quả **0 Warnings, 0 Errors**.
2. **Khởi chạy ứng dụng**: Server đã được kích hoạt thành công trên cổng **http://localhost:5000** ở chế độ **Development**.
3. **Database Seeding thành công**:
   - Khi ứng dụng khởi chạy, logs Console hiển thị EF Core đã tự động kích hoạt `SET IDENTITY_INSERT` và thêm thành công dữ liệu mồi cho `Roles`, `Categories`, `Areas`, `Departments` vào SQL Server.
