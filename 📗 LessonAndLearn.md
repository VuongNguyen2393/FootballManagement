# 📚 Day 6 - HTTP Status Codes, Middleware & Exception Handling

**Ngày học:** 27/12/2026  
**Dự án:** FootballManagement  
**Trạng thái:** ✅ Hoàn thành

---

# 1. HTTP Status Codes

## 1.1. HTTP Status Code là gì?

HTTP Status Code là mã trạng thái được server trả về để thông báo kết quả xử lý HTTP request.

Một HTTP response thường bao gồm:

- Status Code
- Response Headers
- Response Body

Ví dụ:

```http
HTTP/1.1 200 OK
Content-Type: application/json
```

```json
[
  {
    "id": 1,
    "name": "Messi",
    "position": "Forward"
  }
]
```

Trong đó:

- `200 OK`: Request được xử lý thành công.
- JSON: Dữ liệu trả về cho client.

## 1.2. Các HTTP Status Codes quan trọng

| Status Code               | Ý nghĩa                 | Ví dụ                        |
| ------------------------- | ----------------------- | ---------------------------- |
| 200 OK                    | Request thành công      | Lấy danh sách cầu thủ        |
| 201 Created               | Tạo resource thành công | Thêm cầu thủ mới             |
| 400 Bad Request           | Request không hợp lệ    | Dữ liệu đầu vào không hợp lệ |
| 404 Not Found             | Không tìm thấy resource | Cầu thủ không tồn tại        |
| 500 Internal Server Error | Server gặp lỗi          | Database query thất bại      |

## 1.3. Phân biệt 200, 400 và 404

### Trường hợp 1: Danh sách cầu thủ rỗng

Request:

```http
GET /api/players
```

Response:

```http
200 OK
```

```json
[]
```

Đây là response hợp lệ.

Lý do:

- Request hợp lệ.
- Server xử lý thành công.
- Database không có dữ liệu.

**Danh sách rỗng không đồng nghĩa với lỗi.**

### Trường hợp 2: Cầu thủ không tồn tại

Request:

```http
GET /api/players/999
```

Nếu ID 999 hợp lệ nhưng không tồn tại:

```http
404 Not Found
```

### Trường hợp 3: Request không hợp lệ

Ví dụ API yêu cầu ID là số nguyên nhưng client gửi dữ liệu không đúng định dạng.

Server có thể trả về:

```http
400 Bad Request
```

Lưu ý: Status thực tế còn phụ thuộc vào route constraint,
model binding và validation của API.

### Bài học

- 200: Request xử lý thành công.
- 400: Request không hợp lệ.
- 404: Resource được yêu cầu không tồn tại.
- 500: Server không thể hoàn tất request do lỗi nội bộ.

---

# 2. Middleware trong ASP.NET Core

## 2.1. Middleware là gì?

Middleware là thành phần tham gia vào HTTP Request Pipeline.

Nó có thể:

1. Xử lý request trước khi chuyển đến thành phần tiếp theo.
2. Chuyển request đến middleware tiếp theo.
3. Xử lý response khi các thành phần phía sau hoàn thành.
4. Dừng pipeline và trực tiếp trả về response.

Middleware thường được đăng ký trong `Program.cs`.

Ví dụ:

```csharp
app.UseHttpsRedirection();
```

Hoặc:

```csharp
app.UseExceptionHandler(...);
```

## 2.2. HTTP Request Pipeline

Ví dụ minh họa:

```text
Client
  |
  v
Exception Handling Middleware
  |
  v
HTTPS Redirection Middleware
  |
  v
Authentication Middleware
  |
  v
Authorization Middleware
  |
  v
API Endpoint
  |
  v
Application Service
  |
  v
Repository
  |
  v
Database
```

Response quay ngược qua các middleware đã gọi thành phần tiếp theo.

Lưu ý:
Đây là pipeline minh họa, không phải toàn bộ middleware
đã được triển khai trong FootballManagement.

## 2.3. Middleware hoạt động như thế nào?

Ví dụ:

```csharp
app.Use(async (context, next) =>
{
    Console.WriteLine("A");

    await next(context);

    Console.WriteLine("B");
});

app.Use(async (context, next) =>
{
    Console.WriteLine("C");

    await next(context);

    Console.WriteLine("D");
});

app.MapGet("/test", () =>
{
    Console.WriteLine("E");

    return Results.Ok();
});
```

Khi gọi:

```http
GET /test
```

Thứ tự thực thi:

```text
A -> C -> E -> D -> B
```

Giải thích:

1. Middleware 1 thực thi A.
2. Middleware 1 gọi next().
3. Middleware 2 thực thi C.
4. Middleware 2 gọi next().
5. Endpoint thực thi E.
6. Quay về Middleware 2, thực thi D.
   7
