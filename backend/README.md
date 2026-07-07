# Backend — Urban Issue Reporting API (.NET 10)

## Kiến trúc: Clean Architecture (4 layer)
- **Domain**: Entities, Enums — không phụ thuộc layer khác
- **Application**: DTOs, Interfaces, Services (business logic)
- **Infrastructure**: EF Core DbContext, kết nối DB (PostgreSQL)
- **API**: Controllers, Program.cs, cấu hình JWT/CORS/Swagger

## Cách chạy (trên máy có cài .NET 10 SDK)

```bash
# 1. Cài đặt SDK: https://dotnet.microsoft.com/download/dotnet/10.0

# 2. Restore packages
cd src/API
dotnet restore

# 3. Chỉnh ConnectionStrings & Jwt:Key trong appsettings.json

# 4. Tạo migration đầu tiên (cần cài dotnet-ef: dotnet tool install --global dotnet-ef)
dotnet ef migrations add InitialCreate --project ../Infrastructure --startup-project .
dotnet ef database update --project ../Infrastructure --startup-project .

# 5. Chạy API
dotnet run
# Swagger UI: https://localhost:5001/swagger
```

## Việc còn cần làm (TODO Sprint 1–2)
- [ ] Hiện thực `AuthService` (hash mật khẩu với BCrypt/Argon2, phát hành JWT access + refresh token)
- [ ] Thêm validation (FluentValidation) cho các Request DTO
- [ ] Viết EF Core Configurations chi tiết (Fluent API) cho từng entity nếu cần
- [ ] Seed dữ liệu mẫu (Categories, Departments, Areas) qua migration hoặc DbInitializer
- [ ] Background job (Hangfire hoặc IHostedService) kiểm tra SLA quá hạn → escalation
- [ ] Upload ảnh: tích hợp lưu trữ (local disk / Azure Blob / S3-compatible)
- [ ] Unit test cho `IssueService` (đặc biệt thuật toán phát hiện trùng lặp)
- [ ] Rate limiting cho `/api/public/*` (dùng middleware `Microsoft.AspNetCore.RateLimiting` built-in .NET)

## Ghi chú
- `IssueService.GetNearbyDuplicatesAsync` đã hiện thực thuật toán phát hiện trùng lặp bằng công thức Haversine (khoảng cách theo mét) kết hợp lọc theo `categoryId`.
- Đổi `Npgsql.EntityFrameworkCore.PostgreSQL` sang `Microsoft.EntityFrameworkCore.SqlServer` trong `Infrastructure.csproj` + `Program.cs` nếu nhóm chọn SQL Server thay vì PostgreSQL.
