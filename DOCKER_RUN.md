# Chạy dự án bằng Docker

## Yêu cầu

- Docker Desktop đang chạy.
- Port `1433`, `5000`, `5173` chưa bị ứng dụng khác chiếm.

## Chạy toàn bộ hệ thống

```powershell
docker compose up --build
```

Docker sẽ chạy 3 service:

- `db`: SQL Server 2022
- `backend`: ASP.NET Core API
- `frontend`: React/Vite build tĩnh qua nginx

## Mở ứng dụng

```text
Frontend: http://localhost:5173
Swagger:  http://localhost:5000/swagger
SQL:      localhost,1433
```

## Tài khoản test

```text
Admin: admin@gmail.com / Admin123!
Staff: staff@gmail.com / Staff123!
```

## Dừng hệ thống

```powershell
docker compose down
```

## Xóa luôn dữ liệu SQL Server container

Chỉ dùng khi muốn reset database demo:

```powershell
docker compose down -v
```

## Ghi chú

- Backend tự chạy migration và seed dữ liệu khi container khởi động.
- SQL Server có thể mất 30-60 giây để sẵn sàng ở lần chạy đầu.
- Ảnh upload được lưu trong container backend, phù hợp demo local nhưng không phải lưu trữ lâu dài.
