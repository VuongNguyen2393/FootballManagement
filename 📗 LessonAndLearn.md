# Day 12 – Create Player with POST API

## 1. REST API – POST

- `POST` được sử dụng để tạo một resource mới.
- Khi tạo thành công, API thường trả về `201 Created`.
- Header `Location` chứa URI của resource vừa được tạo.
- Response body có thể chứa thông tin resource mới.

Ví dụ:

```http
POST /api/players
```

Response:

```http
HTTP/1.1 201 Created
Location: /api/players/2
```

## 2. Request DTO vs Domain Entity

Sử dụng `CreatePlayerRequest` thay vì nhận trực tiếp `Player` từ client.

Lý do:

- Client chỉ được gửi những trường cần thiết.
- Không cho client tự quyết định database ID.
- API contract độc lập với Domain Model.
- Tránh phụ thuộc giữa Application Layer và API Layer.

Ví dụ:

```csharp
public class CreatePlayerRequest
{
    public string Name { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
}
```

## 3. Application Service tạo Domain Entity

Application Service chịu trách nhiệm điều phối use case tạo Player.

```csharp
public async Task<Player> CreatePlayerAsync(
    string name,
    string position,
    CancellationToken cancellationToken = default)
{
    var player = new Player
    {
        Name = name,
        Position = position
    };

    return await _repository.AddAsync(player, cancellationToken);
}
```

Application không nên nhận API DTO vì sẽ tạo dependency ngược vào API Layer.

## 4. Repository và SaveChangesAsync

Repository chịu trách nhiệm persistence.

```csharp
public async Task<Player> AddAsync(
    Player player,
    CancellationToken cancellationToken = default)
{
    await _context.Players.AddAsync(player, cancellationToken);
    await _context.SaveChangesAsync(cancellationToken);

    return player;
}
```

Phân biệt:

- `AddAsync()`: đưa entity vào trạng thái Added trong EF Core Change Tracker.
- `SaveChangesAsync()`: thực hiện lưu thay đổi xuống database.

Nếu chỉ gọi `AddAsync()` mà không gọi `SaveChangesAsync()`, dữ liệu chưa được lưu xuống SQLite.

## 5. Input Validation

API Endpoint kiểm tra dữ liệu đầu vào cơ bản:

```csharp
if (string.IsNullOrWhiteSpace(request.Name) ||
    string.IsNullOrWhiteSpace(request.Position))
{
    return Results.BadRequest(new
    {
        Message = "Name and Position are required"
    });
}
```

Phân biệt:

- Input validation: kiểm tra request có hợp lệ về mặt cấu trúc và dữ liệu đầu vào hay không.
- Business validation: kiểm tra các quy tắc nghiệp vụ của hệ thống.

Không nên mặc định mọi validation đều thuộc API Layer.

## 6. HTTP Status Codes

| Status          | Ý nghĩa              | Trường hợp sử dụng       |
| --------------- | -------------------- | ------------------------ |
| 200 OK          | Thành công           | GET resource             |
| 201 Created     | Tạo thành công       | POST resource            |
| 400 Bad Request | Request không hợp lệ | Thiếu Name hoặc Position |
| 404 Not Found   | Không tìm thấy       | Player không tồn tại     |

## 7. CancellationToken

Truyền `CancellationToken` xuyên suốt các layer:

API → Application Service → Repository → EF Core.

Điều này giúp các thao tác bất đồng bộ có thể phản hồi khi request bị hủy.

## 8. Những điều cần ghi nhớ

1. Không nhận trực tiếp Domain Entity làm request body nếu API chỉ cần một số trường cụ thể.
2. Application Layer không phụ thuộc API DTO.
3. Service chịu trách nhiệm tạo Domain Entity.
4. Repository chịu trách nhiệm lưu dữ liệu.
5. `AddAsync()` không đồng nghĩa với dữ liệu đã được lưu xuống database.
6. POST tạo resource thành công nên trả về `201 Created`.
7. `Location` giúp client biết URI của resource vừa tạo.

## 9. Thực hành Day 12

Đã thực hiện:

- Build thành công.
- POST tạo Kevin De Bruyne thành công.
- Nhận `201 Created`.
- Nhận `Location: /api/players/2`.
- GET `/api/players/2` trả về `200 OK`.
- Xác nhận dữ liệu được lưu và truy xuất thành công.
