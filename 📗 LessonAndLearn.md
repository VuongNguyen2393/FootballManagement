# Day 11 — REST API Design and Resource Modeling

**Date:** 2027-01-01  
**Project:** FootballManagement  
**Status:** Completed

## 1. Learning Objectives

Sau buổi học, cần hiểu và thực hành được:

- REST API là gì và cách thiết kế endpoint theo Resource.
- Phân biệt Collection Resource và Single Resource.
- Hiểu vai trò của HTTP Methods và HTTP Status Codes.
- Thiết kế API Endpoint theo RESTful conventions.
- Phân biệt trách nhiệm giữa API, Service và Repository.
- Hiểu Route Constraint và Model Binding trong ASP.NET Core Minimal API.
- Xử lý trường hợp Resource không tồn tại.
- Truyền `CancellationToken` xuyên suốt các layer.

## 2. REST API Fundamentals

### 2.1. Resource-oriented design

REST API tập trung vào Resource (tài nguyên), thay vì mô tả hành động trong URL.

Ví dụ với Player:

| Endpoint                | Ý nghĩa                     |
| ----------------------- | --------------------------- |
| `GET /api/players`      | Lấy danh sách cầu thủ       |
| `GET /api/players/1`    | Lấy cầu thủ có ID = 1       |
| `POST /api/players`     | Tạo cầu thủ mới             |
| `PUT /api/players/1`    | Thay thế thông tin cầu thủ  |
| `PATCH /api/players/1`  | Cập nhật một phần thông tin |
| `DELETE /api/players/1` | Xóa cầu thủ                 |

**Không nên thiết kế theo kiểu action-oriented:**

```http
GET /api/getPlayerById/1
GET /api/deletePlayer/1
```

Thay vào đó, sử dụng Resource kết hợp HTTP Method để thể hiện mục đích của request.

### 2.2. Collection Resource vs Single Resource

Hai endpoint:

```http
GET /api/players
GET /api/players/1
```

Có ý nghĩa khác nhau:

- `/api/players`: Trả về một collection. Nếu chưa có dữ liệu, thông thường vẫn trả `200 OK` với collection rỗng `[]`.
- `/api/players/1`: Trả về một resource cụ thể. Nếu không tìm thấy, trả `404 Not Found`.

Đây là sự khác biệt quan trọng khi thiết kế API.

### 2.3. HTTP Methods

| Method | Purpose        | Ý nghĩa                    |
| ------ | -------------- | -------------------------- |
| GET    | Read           | Lấy dữ liệu                |
| POST   | Create         | Tạo resource               |
| PUT    | Replace        | Thay thế toàn bộ resource  |
| PATCH  | Partial Update | Cập nhật một phần resource |
| DELETE | Delete         | Xóa resource               |

Cần nhớ:

- GET nên được sử dụng cho thao tác đọc dữ liệu.
- POST thường dùng để tạo resource.
- PUT thể hiện việc thay thế toàn bộ representation của resource.
- PATCH chỉ cập nhật những trường được yêu cầu.
- DELETE dùng để xóa resource.

## 3. HTTP Status Codes

Các HTTP Status Codes cần nhớ:

| Status                    | Ý nghĩa                            | Trường hợp sử dụng                  |
| ------------------------- | ---------------------------------- | ----------------------------------- |
| 200 OK                    | Thành công                         | GET trả về dữ liệu                  |
| 201 Created               | Đã tạo thành công                  | POST tạo resource                   |
| 204 No Content            | Thành công, không có response body | DELETE hoặc thao tác không cần body |
| 400 Bad Request           | Request không hợp lệ               | Dữ liệu đầu vào không hợp lệ        |
| 401 Unauthorized          | Chưa xác thực                      | Thiếu hoặc sai thông tin xác thực   |
| 403 Forbidden             | Không có quyền                     | Đã xác thực nhưng không được phép   |
| 404 Not Found             | Không tìm thấy                     | Resource không tồn tại              |
| 500 Internal Server Error | Lỗi server                         | Exception không được xử lý          |

**Phân biệt 400 và 404:**

- `400`: Request không hợp lệ hoặc không thể binding thành công.
- `404`: Không tìm thấy resource được yêu cầu.

## 4. Layered Architecture: API → Service → Repository

Một API không nên xử lý toàn bộ logic trong Endpoint.

Luồng xử lý:

```text
HTTP Request
     |
     v
API Endpoint
     |
     v
Service Layer
     |
     v
Repository Layer
     |
     v
Database
```

Trách nhiệm của từng layer:

### API Layer

- Nhận HTTP Request.
- Binding và kiểm tra dữ liệu đầu vào ở mức phù hợp.
- Gọi Service.
- Chuyển kết quả thành HTTP Response.
- Quyết định Status Code.

API Layer hiểu về HTTP.

### Service Layer

- Xử lý business logic.
- Điều phối các thao tác nghiệp vụ.
- Gọi Repository để lấy hoặc lưu dữ liệu.
- Không nên phụ thuộc vào HTTP Status Code hoặc ASP.NET Core `IResult`.

Service Layer hiểu về nghiệp vụ.

### Repository Layer

- Làm việc trực tiếp với Database.
- Thực hiện truy vấn dữ liệu.
- Trả về Entity hoặc `null` khi không tìm thấy.
- Không nên quyết định HTTP Status Code.

Repository Layer hiểu về Data Access.

**Nguyên tắc quan trọng:**

Repository không nên trả về `NotFound()` hoặc `Results.Ok()` vì đây là trách nhiệm của API Layer.

## 5. Implement GET Player By ID

### 5.1. Repository Interface

Thêm method:

```csharp
Task<Player?> GetByIdAsync(
    int id,
    CancellationToken cancellationToken = default);
```

Ý nghĩa:

- `Task`: Thao tác bất đồng bộ.
- `Player?`: Có thể trả về Player hoặc null.
- `int id`: ID của Player cần tìm.
- `CancellationToken`: Cho phép hủy thao tác.

### 5.2. Repository Implementation

```csharp
public async Task<Player?> GetByIdAsync(
    int id,
    CancellationToken cancellationToken = default)
{
    return await _context.Players
        .AsNoTracking()
        .FirstOrDefaultAsync(
            p => p.Id == id,
            cancellationToken);
}
```

Những kiến thức cần nhớ:

**AsNoTracking()**

- Phù hợp với truy vấn chỉ đọc.
- EF Core không cần theo dõi Entity trong Change Tracker.
- Giúp giảm overhead khi chỉ lấy dữ liệu.

**FirstOrDefaultAsync()**

- Trả về phần tử đầu tiên thỏa mãn điều kiện.
- Nếu không có phần tử phù hợp, trả về `null`.
- Phù hợp với trường hợp tìm Player theo ID.

Vì ID là Primary Key nên dữ liệu chỉ có tối đa một kết quả.

### 5.3. Service Interface

```csharp
Task<Player?> GetPlayerByIdAsync(
    int id,
    CancellationToken cancellationToken = default);
```

### 5.4. Service Implementation

```csharp
public async Task<Player?> GetPlayerByIdAsync(
    int id,
    CancellationToken cancellationToken = default)
{
    _logger.LogInformation(
        "Starting to retrieve player with ID {PlayerId}",
        id);

    var player = await _repository.GetByIdAsync(
        id,
        cancellationToken);

    if (player is null)
    {
        _logger.LogWarning(
            "Player with ID {PlayerId} was not found",
            id);

        return null;
    }

    _logger.LogInformation(
        "Successfully retrieved player with ID {PlayerId}",
        id);

    return player;
}
```

Điểm cần chú ý:

- Service nhận kết quả từ Repository.
- Nếu không tìm thấy, Service trả về `null`.
- Service không tự chuyển `null` thành HTTP 404.
- Structured Logging sử dụng placeholder `{PlayerId}` để log có cấu trúc.

### 5.5. API Endpoint

Thêm endpoint trong `Program.cs`:

```csharp
app.MapGet("/api/players/{id:int}", async (
    int id,
    IPlayerService playerService,
    CancellationToken cancellationToken) =>
{
    var player = await playerService.GetPlayerByIdAsync(
        id,
        cancellationToken);

    if (player is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(player);
});
```

Endpoint này thực hiện:

1. Nhận ID từ URL.
2. Gọi Service.
3. Nếu không tìm thấy Player, trả về `404 Not Found`.
4. Nếu tìm thấy, trả về `200 OK` cùng dữ liệu Player.

## 6. Route Constraint và Model Binding

Đây là phần quan trọng cần hiểu rõ trong ASP.NET Core Minimal API.

### 6.1. Route Constraint

Trong endpoint:

```csharp
"/api/players/{id:int}"
```

`{id:int}` là Route Constraint.

Nó yêu cầu giá trị của `id` trên URL phải phù hợp với kiểu integer để route được match.

Ví dụ:

```http
GET /api/players/1
```

Route match thành công.

```http
GET /api/players/abc
```

Route không match vì `abc` không phải integer.

### 6.2. Nếu bỏ `:int` thì sao?

Giả sử endpoint được viết:

```csharp
app.MapGet("/api/players/{id}", async (
    int id,
    IPlayerService playerService) =>
{
    // ...
});
```

Khi gửi:

```http
GET /api/players/abc
```

Route có thể match, nhưng ASP.NET Core không thể binding chuỗi `"abc"` thành `int`.

Request bị từ chối với `400 Bad Request` trong trường hợp binding này.

Điểm quan trọng:

- Route Constraint kiểm soát việc route có match hay không.
- Model Binding chuyển dữ liệu từ request sang kiểu dữ liệu mà endpoint yêu cầu.
- Database chưa được gọi nếu request thất bại ở bước routing hoặc binding.

### 6.3. Phân biệt hai trường hợp

| Request               | Endpoint có `:int` | Kết quả                                      |
| --------------------- | ------------------ | -------------------------------------------- |
| `/api/players/1`      | Có                 | Route match, xử lý bình thường               |
| `/api/players/999999` | Có                 | Route match, DB không tìm thấy → 404         |
| `/api/players/abc`    | Có                 | Route không match → 404                      |
| `/api/players/abc`    | Không              | Route match nhưng binding int thất bại → 400 |

**Bài học:** Không phải tất cả HTTP 404 đều có nghĩa là dữ liệu không tồn tại trong Database.

## 7. CancellationToken End-to-End

Trong buổi học, tiếp tục sử dụng CancellationToken xuyên suốt các layer:

```text
HTTP Request
     |
     v
Endpoint
     |
     | CancellationToken
     v
Service
     |
     | CancellationToken
     v
Repository
     |
     | CancellationToken
     v
EF Core
```

Ví dụ:

```csharp
await _context.Players
    .AsNoTracking()
    .FirstOrDefaultAsync(
        p => p.Id == id,
        cancellationToken);
```

Lợi ích:

- Cho phép hủy truy vấn khi request bị client hủy.
- Tránh tiếp tục thực hiện những công việc không còn cần thiết.
- Giúp sử dụng tài nguyên hiệu quả hơn.

ASP.NET Core Minimal API có thể tự binding `CancellationToken` từ request cancellation.

## 8. Runtime Testing

Sau khi implement, thực hiện kiểm tra bằng `curl`.

### Test 1: Lấy danh sách Player

```bash
curl -i http://localhost:5248/api/players
```

Expected:

```http
HTTP/1.1 200 OK
```

Response:

```json
[
  {
    "id": 1,
    "name": "Messi",
    "position": "Forward"
  }
]
```

### Test 2: Lấy Player tồn tại

```bash
curl -i http://localhost:5248/api/players/1
```

Expected:

```http
HTTP/1.1 200 OK
```

Response:

```json
{
  "id": 1,
  "name": "Messi",
  "position": "Forward"
}
```

### Test 3: Lấy Player không tồn tại

```bash
curl -i http://localhost:5248/api/players/999999
```

Expected:

```http
HTTP/1.1 404 Not Found
```

### Test 4: ID không hợp lệ

```bash
curl -i http://localhost:5248/api/players/abc
```

Expected:

```http
HTTP/1.1 404 Not Found
```

Lý do: Route Constraint `:int` không cho phép route match.

**Kết quả thực tế:** Cả 4 test đều cho kết quả như mong đợi. `dotnet build` cũng thành công.

## 9. Key Takeaways

Những điều quan trọng nhất cần ghi nhớ sau buổi học:

1. REST API nên thiết kế theo Resource, không nên đưa hành động vào URL.
2. HTTP Method thể hiện mục đích của thao tác.
3. Collection Resource và Single Resource có cách xử lý khác nhau.
4. HTTP Status Code phải phản ánh đúng kết quả xử lý request.
5. API Layer chịu trách nhiệm chuyển kết quả nghiệp vụ thành HTTP Response.
6. Service Layer không nên phụ thuộc vào HTTP.
7. Repository chỉ nên tập trung vào Data Access.
8. `null` là một kết quả hợp lệ khi tìm kiếm Resource không tồn tại.
9. Route Constraint và Model Binding là hai cơ chế khác nhau.
10. Request có thể thất bại trước khi đi đến Service hoặc Database.
11. CancellationToken nên được truyền xuyên suốt các layer.
12. Build thành công chưa đủ; cần kiểm tra hành vi thực tế bằng HTTP Request.

## 10. Self-Assessment

Sau buổi học, có thể tự trả lời những câu hỏi sau:

- [ ] Vì sao `/api/players/1` tốt hơn `/api/getPlayerById/1`?
- [ ] Khi nào nên trả về `200 OK` với `[]`, khi nào nên trả về `404`?
- [ ] PUT và PATCH khác nhau như thế nào?
- [ ] Tại sao Repository không nên trả về `Results.NotFound()`?
- [ ] Vì sao Service nên trả về `Player?` thay vì HTTP Status Code?
- [ ] `AsNoTracking()` có tác dụng gì?
- [ ] `FirstOrDefaultAsync()` trả về gì khi không tìm thấy dữ liệu?
- [ ] Route Constraint `:int` có tác dụng gì?
- [ ] Điều gì xảy ra khi bỏ `:int` và gửi `abc` vào tham số `int id`?
- [ ] Tại sao cần truyền CancellationToken đến EF Core?

## 11. Remaining Improvements

Những việc chưa xác nhận hoàn thành, cần xem xét trong các buổi tiếp theo:

- [ ] Chuyển các field trong `PlayerService` thành `readonly`.
- [ ] Xóa `using System.Security;` không sử dụng trong `IPlayerService`.
- [ ] Chuẩn hóa placeholder logging thành `{PlayerId}`.
- [ ] Kiểm tra và dọn dẹp `InMemoryPlayerRepository` nếu vẫn giữ lại.
- [ ] Kiểm tra `git status`, commit và push thay đổi Day 11.

---

**Day 11 Result:** Completed.

**Next Topic:** Day 12 — Continue REST API implementation, focusing on creating resources with POST and handling request DTOs, validation, and appropriate HTTP responses.
