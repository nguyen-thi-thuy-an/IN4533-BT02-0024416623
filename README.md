# Bài tập 02: EduHub mini – Cơ sở dữ liệu PostgreSQL và REST API

- **Họ và tên:** Nguyễn Thị Thúy An
- **MSSV:** 0024416623
- **Học phần:** Lập trình Back End (IN4533)

## 1. Cách cài đặt và kết nối PostgreSQL
- Cài đặt trực tiếp PostgreSQL 18 trên Windows kèm công cụ đồ hoạ **pgAdmin 4**.
- Tạo cơ sở dữ liệu tên `eduhub` và kết nối thành công qua pgAdmin 4:

![Kết nối PostgreSQL](docs/images/01-pg-connect.png)

## 2. Cách khởi tạo CSDL
1. Mở **Query Tool** trong pgAdmin 4 trên database `eduhub`, chạy lần lượt 3 tệp trong thư mục `sql/`:
   - `sql/01-schema.sql` (xoá bảng cũ nếu có, tạo bảng và ràng buộc)
   - `sql/02-seed.sql` (nạp dữ liệu mẫu)
   - `sql/03-queries.sql` (chạy các câu truy vấn kiểm tra)

## 3. Cách chạy API
Yêu cầu: .NET SDK 10 (dự án dùng `net10.0`) và gói `Npgsql` (tự khôi phục khi chạy `dotnet run`).

1. Mở Terminal tại thư mục `src/`, thiết lập biến môi trường chuỗi kết nối (không ghi mật khẩu thật vào mã nguồn) rồi chạy API:
   ```powershell
   $env:EDUHU_DB_CONN="Host=localhost;Port=5432;Database=eduhub;Username=postgres;Password=<mat-khau-cua-ban>"
   dotnet run
   ```
2. API lắng nghe tại `http://localhost:5000`. Mở Terminal thứ hai và thử:
   ```powershell
   curl.exe -i http://localhost:5000/api/v1/courses/1/registrations
   ```
3. Các lệnh kiểm thử đầy đủ và mã trạng thái dự kiến nằm trong [docs/requests.md](docs/requests.md). Thiết kế API nằm trong [docs/api.md](docs/api.md).

## 4. Kết quả gọi thử API
![Kết quả gọi thử API](docs/images/02-api-test.png)

## 5. Phạm vi cài đặt (mục 3.2)
Đã cài đặt 2 endpoint bằng ASP.NET Core Minimal API kết nối PostgreSQL:
- `GET /api/v1/courses/{courseId}/registrations` (danh sách đăng ký của khoá học)
- `POST /api/v1/courses/{courseId}/registrations` (tạo đăng ký)

Hai chức năng xác nhận và huỷ đăng ký (`PATCH /api/v1/registrations/{id}`) mới dừng ở mức thiết kế trong `docs/api.md`, chưa cài đặt.
