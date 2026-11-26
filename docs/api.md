# Thiết kế REST API – EduHub

## 1. Bảng thiết kế các Endpoint

| Chức năng | Method | URI | Request body | Mã thành công | Các mã lỗi có thể gặp |
| :--- | :--- | :--- | :--- | :--- | :--- |
| Xem danh sách đăng ký của một khoá học | `GET` | `/api/v1/courses/{courseId}/registrations` | (không có) | `200 OK` | `404 Not Found` (không tìm thấy khoá học) |
| Tạo phiếu đăng ký mới | `POST` | `/api/v1/courses/{courseId}/registrations` | `{"memberId": 3}` | `201 Created` | `400 Bad Request` (dữ liệu sai), `404 Not Found` (không thấy khoá học/thành viên), `409 Conflict` (đã đăng ký trước đó) |
| Xác nhận phiếu đăng ký | `PATCH` | `/api/v1/registrations/{id}` | `{"status": "confirmed"}` | `200 OK` | `400 Bad Request` (status không hợp lệ), `404 Not Found` (không tìm thấy phiếu), `409 Conflict` (phiếu đã huỷ trước đó) |
| Huỷ phiếu đăng ký | `PATCH` | `/api/v1/registrations/{id}` | `{"status": "cancelled"}` | `200 OK` | `400 Bad Request` (status không hợp lệ), `404 Not Found` (không tìm thấy phiếu), `409 Conflict` (phiếu đã huỷ trước đó) |

Ghi chú: hai chức năng xác nhận và huỷ dùng chung method và URI, được phân biệt bằng giá trị `status` trong request body (`confirmed` hoặc `cancelled`).

---

## 2. Request và Response mẫu cho chức năng Tạo đăng ký

### Request
```http
POST /api/v1/courses/2/registrations
Content-Type: application/json

{
  "memberId": 3
}
```

### Response thành công (`201 Created`)
```http
HTTP/1.1 201 Created
Content-Type: application/json
Location: /api/v1/registrations/7

{
  "id": 7,
  "memberId": 3,
  "courseId": 2,
  "status": "pending"
}
```

### Response lỗi trùng đăng ký (`409 Conflict` – RFC 9457)
```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{
  "type": "https://api.eduhub.example.com/errors/duplicate-registration",
  "title": "Duplicate Registration",
  "status": 409,
  "detail": "Thành viên có ID 3 đã đăng ký khoá học có ID 2 trước đó.",
  "instance": "/api/v1/courses/2/registrations"
}
```
s