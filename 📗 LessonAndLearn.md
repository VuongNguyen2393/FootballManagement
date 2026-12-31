# Day 10 - Logging & Observability Fundamentals

**Ngày học:** 31/12/2026

**Dự án:** FootballManagement

**Trạng thái:** COMPLETED (Core Logging Fundamentals)

---

# 1. Mục tiêu bài học

Sau Day 10, cần hiểu:

1. Logging là gì và tại sao cần Logging.
2. ILogger<T> hoạt động như thế nào.
3. Logging Levels.
4. Structured Logging.
5. Logging và Exception Handling khác nhau thế nào.
6. Global Exception Handler ghi log ra sao.
7. Logging Scope và Correlation ID là gì.

---

# 2. Logging là gì?

Logging là quá trình ghi lại các sự kiện
xảy ra trong quá trình ứng dụng hoạt động.

Ví dụ:

```text
Starting to retrieve players

Successfully retrieved 1 players
```

Logging giúp developer:

- Theo dõi hoạt động ứng dụng.
- Điều tra lỗi production.
- Xác định vị trí phát sinh exception.
- Quan sát database operations.
- Phân tích những tình huống bất thường.

Logging không tự động sửa lỗi.

Logging cung cấp thông tin để developer
hiểu và điều tra vấn đề.

---

# 3. ILogger<T>

ILogger<T> là logging abstraction của .NET.

Ví dụ:

```csharp
ILogger<PlayerService>
```

Trong đó:

- ILogger là interface.
- T là generic type.
- PlayerService xác định logging category.

Logging category thường là tên đầy đủ
của class bao gồm namespace.

Ví dụ:

```text
FootballManagement.Application.Services.PlayerService
```

## 3.1. Constructor Injection

```csharp
private readonly ILogger<PlayerService> _logger;

public PlayerService(
    IPlayerRepository repository,
    ILogger<PlayerService> logger)
{
    _repository = repository;
    _logger = logger;
}
```

ASP.NET Core có thể inject ILogger<T>
thông qua Dependency Injection.

Logging services được đăng ký mặc định
khi sử dụng:

```csharp
var builder = WebApplication.CreateBuilder(args);
```

Không cần đăng ký thủ công ILogger<T>
trong Program.cs đối với cấu hình mặc định.

---

# 4. Logging Abstractions Package

Trong FootballManagement:

```text
FootballManagement.API
FootballManagement.Application
```

là hai C# projects riêng biệt.

Application project ban đầu không nhận diện:

```csharp
ILogger<PlayerService>
```

Observed error:

```text
The type or namespace name 'Extensions'
does not exist in the namespace 'Microsoft'
```

Nguyên nhân phù hợp với kết quả kiểm tra:

Application project thiếu logging assembly reference.

Giải pháp:

```bash
dotnet add \
    FootballManagement.Application/FootballManagement.Application.csproj \
    package Microsoft.Extensions.Logging.Abstractions
```

Sau đó import:

```csharp
using Microsoft.Extensions.Logging;
```

Người học đã xác nhận lỗi được giải quyết.

## Kiến thức quan trọng

Cần phân biệt ba khái niệm:

### Dependency Injection Registration

Quyết định service có thể được resolve
tại runtime hay không.

### Assembly / Package Reference

Quyết định compiler có thể nhận diện
một type hay không.

### Using Directive

Cho phép sử dụng type mà không cần
ghi đầy đủ namespace.

---

# 5. Logging Levels

.NET cung cấp các logging levels:

| Level       | Ý nghĩa                    |
| ----------- | -------------------------- |
| Trace       | Thông tin cực kỳ chi tiết  |
| Debug       | Thông tin hỗ trợ debugging |
| Information | Hoạt động bình thường      |
| Warning     | Tình huống bất thường      |
| Error       | Operation thất bại         |
| Critical    | Lỗi nghiêm trọng           |

Ví dụ:

```csharp
_logger.LogInformation(
    "Starting to retrieve players");
```

```csharp
_logger.LogWarning(
    "Player retrieval was cancelled");
```

```csharp
_logger.LogError(
    "Failed to retrieve players");
```

Lưu ý:

Không phải mọi exception đều nên
được ghi ở Error level.

Ví dụ:

Client chủ động hủy request có thể là
hành vi bình thường.

Logging level phải phù hợp với ngữ cảnh.

---

# 6. Structured Logging

Structured Logging sử dụng message templates
và named properties.

## 6.1. String Interpolation

```csharp
_logger.LogInformation(
    $"Retrieved {count} players");
```

Ở đây, giá trị count được đưa trực tiếp
vào chuỗi trước khi logging.

## 6.2. Structured Logging

```csharp
_logger.LogInformation(
    "Retrieved {PlayerCount} players",
    count);
```

Trong trường hợp này:

```text
PlayerCount
```

là tên structured property.

Logging provider có thể lưu property
này riêng biệt để phục vụ truy vấn.

Ưu điểm:

- Dễ tìm kiếm.
- Dễ lọc.
- Dễ phân tích.
- Hữu ích trong hệ thống observability.

Ví dụ:

```text
PlayerCount > 100
```

Khả năng truy vấn phụ thuộc vào
logging provider và storage backend.

---

# 7. Hands-on: PlayerService Logging

Đã bổ sung ILogger<PlayerService>
thông qua Constructor Injection.

Implementation pattern:

```csharp
public async Task<List<Player>> GetPlayersAsync(
    CancellationToken cancellationToken = default)
{
    _logger.LogInformation(
        "Starting to retrieve players");

    var players = await _repository.GetAllAsync(
        cancellationToken);

    _logger.LogInformation(
        "Successfully retrieved {PlayerCount} players",
        players.Count);

    return players;
}
```

## Giải thích

Bước 1:

Ghi log trước khi truy vấn database.

Bước 2:

Gọi Repository bất đồng bộ.

Bước 3:

Truyền CancellationToken xuống Repository.

Bước 4:

Ghi log số lượng players nhận được.

Bước 5:

Trả kết quả về API.

## Runtime Result

Observed:

```text
info: FootballManagement.Application.Services.PlayerService[0]
      Starting to retrieve players
```

```text
info: FootballManagement.Application.Services.PlayerService[0]
      Successfully retrieved 1 players
```

EF Core cũng ghi log:

```text
Executed DbCommand (4ms)

SELECT "p"."Id", "p"."Name", "p"."Position"
FROM "Players" AS "p"
```

Kết luận:

ILogger<PlayerService> đã hoạt động.

---

# 8. Exception Logging

Một temporary endpoint được tạo:

```csharp
app.MapGet("/api/test-error", () =>
{
    throw new InvalidOperationException(
        "Simulated database failure");
});
```

Khi gọi endpoint:

```http
GET /api/test-error
```

API trả về:

```json
{
  "title": "Internal Server Error",
  "status": 500,
  "detail": "An unexpected error occurred"
}
```

Console ghi:

```text
fail: Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddleware[1]

An unhandled exception has occurred
while executing the request.

System.InvalidOperationException:
Simulated database failure
```

## Tại sao không cần LogError()?

Trong thử nghiệm này:

ExceptionHandlerMiddleware đã ghi
nhận unhandled exception.

Nếu PlayerService cũng ghi cùng exception,
chúng ta có thể tạo duplicate logs.

Ví dụ:

```csharp
catch (Exception ex)
{
    _logger.LogError(
        ex,
        "Failed to retrieve players");

    throw;
}
```

Không nhất thiết phải thêm đoạn code
này nếu middleware đã ghi đầy đủ thông tin.

## Kết luận

Logging và Exception Handling khác nhau.

Logging:

Ghi nhận sự kiện để điều tra.

Exception Handling:

Xử lý exception và chuyển thành
HTTP response phù hợp.

---

# 9. Logging Scope

Logging Scope cho phép bổ sung contextual
information vào các log entries.

Ví dụ:

```csharp
using (logger.BeginScope(
    new Dictionary<string, object>
    {
        ["RequestId"] = context.TraceIdentifier
    }))
{
    await next(context);
}
```

## HttpContext.TraceIdentifier

ASP.NET Core cung cấp một identifier
cho mỗi HTTP request.

Ví dụ:

```text
Request A: 0HMT123:00000001

Request B: 0HMT123:00000002
```

Các requests khác nhau thông thường
có TraceIdentifier khác nhau.

Mục đích:

- Phân biệt HTTP requests.
- Liên kết logs của cùng request.
- Hỗ trợ troubleshooting.

## Kết quả thực nghiệm

Logging middleware đã được thử nghiệm.

Tuy nhiên, RequestId không xuất hiện
trong console output.

Việc hiển thị Logging Scope
chưa được xác minh thành công.

Trạng thái:

NOT COMPLETED.

Nội dung này sẽ được học lại
khi phù hợp.

---

# 10. MSBuild Troubleshooting

Trong quá trình thực hành, API project
gặp hai lỗi MSBuild.

## 10.1. MSB3021

Observed:

```text
bin/Debug/net10.0/bin/Debug/net10.0/...
```

MSBuild gặp lỗi khi copy files
với đường dẫn lồng nhau quá dài.

## 10.2. MSB3552

Observed:

```text
Resource file "**/*.resx" cannot be found.
```

Ki\*\*\*tra cho thấy:

```json
{
  "Item*** {
    "EmbeddedResource": []
  ***
```

## 10.3. Workaround

Comma\*\*\*

```bash
dotnet build \
    Foo***llManagement.API/FootballManagem***.API.csproj \
    -p:EnableDefau***mbeddedResourceItems=false
```

\*\*\*ified result:

```text
Build suc***ded with 6 warnings.
```

Tempor\*\*\* project configuration:

```xml
***ableDefaultEmbeddedResourceItems***lse</EnableDefaultEmbeddedResour***tems>
```

Workaround này tắt au***atic embedded
resource discovery***Nguyên nhân gốc chưa được xác đị\*\*\*

Không nên kết luận chắc chắn r\*\*\*
.NET SDK 10.0.405 có bug.

---

\*\*\*11. Technical Debt

Các vấn đề c\*\*\* hoàn thành:

1. Logging Scope c\*\*\* hiển thị RequestId.
2. MSBuild \*\*\*t cause chưa xác định.
3. NU1903***pendency warnings chưa xử lý. 4.***ncellation-aware logging chưa tr\*\*\* khai.
4. Final source code***ưa được re-inspect***---

# 12. Tổng\*\*\*t Day 10

Những kiến thức quan t\*\*\*g nhất:

1. ILogger<T> là loggin\*\*\*bstraction.
2. Logging được tích***p với Dependency Injection.
   ***Class***brary có thể cần logging package***ference.
3. Logging Levels giúp \*\*\*n loại sự kiện.
4. Structured Lo\*\*\*ng sử dụng named properties.
5. ***lication logs giúp theo dõi busi***s\*\*\*erations.
6. EF Core có thể\*\*\*i SQL execution logs.
7. Excepti***andlerMiddleware*** thể tự động\*\*\*i exception.
8. Tránh\*\*\*plicate exception logging.
9. L***ing Scope hỗ***ợ request correlation.
10. Loggi***và Exception Handling có trách***iệm khác nhau.
11. MS***ld errors không nhất thiết xuấ***hát từ C# code.

## Kết quả

Day\*\*\*:

COMPLETED - Core Logging Fund\*\*\*ntals.

Logging Scope:

PENDING.\*\*\*# Đề xuất Day 11

REST API Desig\*\*\*à Resource Modeling.

Hands-on d\*\*\*iến:

```http
GET /api***ayers/{id}
```

Mục tiêu:

- Hiể\*\*\*esource-oriented API.
- Hiểu rou\*\*\*parameters.
- Phân biệt HTTP 200\*\*\* 404.
- Mở rộng API từng\*\*\*ớc.
- Giữ nguyên GET /api/player\*\*\*

---
