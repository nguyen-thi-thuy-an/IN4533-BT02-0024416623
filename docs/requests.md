# Kiểm thử API – EduHub

Địa chỉ API chạy cục bộ: `http://localhost:5000`

Dữ liệu mẫu lấy từ `sql/02-seed.sql` (chạy lại `01-schema.sql` rồi `02-seed.sql` để đưa CSDL về trạng thái ban đầu trước khi thử).

Lưu ý: trên Windows PowerShell hãy gõ `curl.exe` (không gõ `curl`, vì `curl` là bí danh của `Invoke-WebRequest`) và thay `\` cuối dòng bằng dấu huyền `` ` `` hoặc viết lệnh trên một dòng.

## 1. Xem danh sách đăng ký của một khoá học

```bash
curl -i http://localhost:5000/api/v1/courses/1/registrations
```

- Mã dự kiến: `200 OK` (khoá học 1 có 3 phiếu; body là mảng JSON).
- Thử khoá học không tồn tại: `curl -i http://localhost:5000/api/v1/courses/999/registrations` → `404 Not Found`.

## 2. Tạo đăng ký

```bash
curl -i -X POST http://localhost:5000/api/v1/courses/2/registrations \
  -H "Content-Type: application/json" \
  -d '{"memberId": 3}'
```

- Lần gọi đầu: `201 Created` (kèm header `Location: /api/v1/registrations/7`, status `pending`).
- Gọi lại đúng lệnh trên lần thứ hai: `409 Conflict` (`application/problem+json`, trùng đăng ký).
- Thử `memberId` sai (ví dụ `{"memberId": 0}`): `400 Bad Request`.
- Thử thành viên không tồn tại (ví dụ `{"memberId": 999}`): `404 Not Found`.

## 3. Xác nhận đăng ký

```bash
curl -i -X PATCH http://localhost:5000/api/v1/registrations/3 \
  -H "Content-Type: application/json" \
  -d '{"status": "confirmed"}'
```

- Mã dự kiến: `200 OK` (phiếu 3 đang `pending` chuyển sang `confirmed`).
- Phiếu không tồn tại: `404 Not Found`; phiếu đã huỷ: `409 Conflict`.

## 4. Huỷ đăng ký

```bash
curl -i -X PATCH http://localhost:5000/api/v1/registrations/6 \
  -H "Content-Type: application/json" \
  -d '{"status": "cancelled"}'
```

- Mã dự kiến: `200 OK` (phiếu 6 chuyển sang `cancelled`).
- Phiếu không tồn tại: `404 Not Found`; phiếu đã huỷ trước đó: `409 Conflict`.

## Ghi chú về phạm vi cài đặt

Theo mục 3.2 của đề, mã trong `src/` cài đặt hai endpoint: `GET` danh sách đăng ký của khoá học (mục 1) và `POST` tạo đăng ký (mục 2). Hai lệnh `PATCH` ở mục 3 và 4 là phần thiết kế (xem `docs/api.md`), chưa cài đặt trong mã nên hiện chưa chạy được.
