# Day 9 - CancellationToken & Request Cancellation

**Dự án:** FootballManagement  
**Ngày hoàn thành:** 30/12/2026  
**Trạng thái:** Completed  
**Công nghệ:** .NET 10, ASP.NET Core Minimal API, EF Core, SQLite

---

## 1. Mục tiêu bài học

Sau Day 9, cần hiểu:

1. CancellationToken là gì.
2. CancellationTokenSource hoạt động như thế nào.
3. Cooperative Cancellation là gì.
4. Sự khác biệt giữa `Cancel()` và `CancelAfter()`.
5. Cách Task phản ứng với cancellation.
6. `HttpContext.RequestAborted` hoạt động như thế nào.
7. Cách truyền CancellationToken qua nhiều tầng.
8. Cách EF Core hỗ trợ cancellation.
9. Tại sao optional parameter không thay đổi interface contract.
10. Cách áp dụng cancellation vào FootballManagement.

---

## 2. CancellationToken là gì?

`CancellationToken` là một `struct` trong .NET, đại diện cho tín hiệu yêu cầu hủy một operation.

Ví dụ:

```csharp
CancellationToken cancellationToken;
```

CancellationToken **không trực tiếp dừng một Task**.

Nó cho phép operation biết rằng đã có yêu cầu hủy.

Operation cần hỗ trợ hoặc chủ động kiểm tra tín hiệu đó.

### Ví dụ thực tế

Một HTTP request đang thực hiện truy vấn database.

Client đóng trình duyệt trước khi truy vấn hoàn thành.

Nếu server tiếp tục thực hiện công việc không còn cần thiết, tài nguyên có thể bị lãng phí.

CancellationToken giúp operation có cơ hội dừng sớm.

---

## 3. CancellationTokenSource

`CancellationTokenSource` là đối tượng quản lý việc phát tín hiệu cancellation.

Ví dụ:

```csharp
using var cts = new CancellationTokenSource();

CancellationToken token = cts.Token;
```

Trong đó:

| Thành phần              | Vai trò                                    |
| ----------------------- | ------------------------------------------ |
| CancellationTokenSource | Quản lý yêu cầu cancellation               |
| CancellationToken       | Truyền tín hiệu cancellation đến operation |
| Cancel()                | Yêu cầu cancellation                       |
| CancelAfter()           | Lên lịch yêu cầu cancellation              |
| IsCancellationRequested | Kiểm tra tín hiệu cancellation             |

Để yêu cầu cancellation:

```csharp
cts.Cancel();
```

Sau khi gọi:

```csharp
token.IsCancellationRequested
```

Kết quả:

```csharp
true
```

**Lưu ý:** `Cancel()` không có nghĩa là mọi Task lập tức dừng.

---

## 4. Cooperative Cancellation

### 4.1. Khái niệm

Cooperative Cancellation nghĩa là operation **hợp tác với yêu cầu hủy**.

Có hai thành phần:

1. Bên yêu cầu cancellation.
2. Bên thực hiện operation và phản ứng với cancellation.

### 4.2. Ví dụ

```csharp
using var cts = new CancellationTokenSource();

cts.CancelAfter(2000);

await Task.Delay(10000, cts.Token);
```

Giải thích:

- `Task.Delay()` được yêu cầu chờ 10 giây.
- `CancelAfter(2000)` lên lịch yêu cầu hủy sau khoảng 2 giây.
- `Task.Delay()` nhận được token.
- Khi cancellation được yêu cầu, Task bị hủy.

Nếu không truyền token:

```csharp
await Task.Delay(10000);
```

`Task.Delay()` không nhận được tín hiệu cancellation và vẫn hoàn thành sau khoảng 10 giây.

### Kết luận

> CancellationTokenSource phát tín hiệu hủy, nhưng operation phải hỗ trợ hoặc kiểm tra tín hiệu đó để phản ứng.

---

## 5. Cancel() và CancelAfter()

### 5.1. Cancel()

```csharp
cts.Cancel();
```

Yêu cầu cancellation ngay khi được gọi.

### 5.2. CancelAfter()

```csharp
cts.CancelAfter(2000);
```

Lên lịch yêu cầu cancellation sau khoảng 2000 ms.

### So sánh

| Phương thức         | Ý nghĩa                                |
| ------------------- | -------------------------------------- |
| `Cancel()`          | Yêu cầu cancellation ngay              |
| `CancelAfter(2000)` | Yêu cầu cancellation sau khoảng 2 giây |

**Quan trọng:** `CancelAfter()` không đảm bảo operation chắc chắn kết thúc sau đúng khoảng thời gian được chỉ định.

Thời điểm dừng thực tế phụ thuộc vào khả năng hỗ trợ cancellation của operation.

---

## 6. OperationCanceledException

Khi một operation hỗ trợ cancellation, nó có thể kết thúc bằng `OperationCanceledException`.

Ví dụ:

```csharp
using var cts = new CancellationTokenSource();

cts.CancelAfter(2000);

try
{
    await Task.Delay(10000, cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Operation cancelled");
}
```

### TaskCanceledException

`Task.Delay()` thường ném `TaskCanceledException` khi bị hủy trong lúc `await`.

`TaskCanceledException` kế thừa `OperationCanceledException`.

Do đó:

```csharp
catch (OperationCanceledException)
```

có thể xử lý cả hai trường hợp.

**Không nên mặc định xem mọi cancellation là lỗi HTTP 500.**

---

## 7. Hands-on 1: Task.Delay và CancellationToken

### 7.1. Trường hợp có CancellationToken

Code:

```csharp
using var cts = new CancellationTokenSource();

cts.CancelAfter(2000);

await Task.Delay(10000, cts.Token);
```

Kết quả thực tế:

```json
{
  "message": "Operation was cancelled",
  "elapsedMs": 2004,
  "isCancellationRequested": true
}
```

**Nhận xét:**

- Operation không chờ đủ 10 giây.
- Cancellation xảy ra sau khoảng 2 giây.
- Token nhận được tín hiệu cancellation.

### 7.2. Trường hợp không có CancellationToken

Code:

```csharp
using var cts = new CancellationTokenSource();

cts.CancelAfter(2000);

await Task.Delay(10000);
```

Kết quả:

```text
Completed
```

Thời gian thực tế: khoảng 10 giây.

### 7.3. Bài học

CancellationTokenSource vẫn yêu cầu cancellation sau khoảng 2 giây.

Nhưng `Task.Delay()` không nhận được token nên không phản ứng.

---

## 8. HttpContext.RequestAborted

ASP.NET Core cung cấp:

```csharp
HttpContext.RequestAborted
```

Đây là `CancellationToken` đại diện cho tín hiệu hủy HTTP request.

Khi client ngắt kết nối và server phát hiện, token có thể được yêu cầu hủy.

### Minimal API

```csharp
app.MapGet("/api/example",
    async (CancellationToken ct) =>
{
    await Task.Delay(10000, ct);

    return Results.Ok("Completed");
});
```

ASP.NET Core tự động cung cấp request cancellation token cho tham số `CancellationToken`.

Chúng ta không cần tự tạo `CancellationTokenSource` để nhận tín hiệu hủy request thông thường.

---

## 9. Hands-on 2: Client hủy HTTP Request

### 9.1. Endpoint thử nghiệm

```csharp
app.MapGet("/api/test-request-cancellation",
    async (HttpContext context, CancellationToken ct) =>
{
    var stopwatch =
        System.Diagnostics.Stopwatch.StartNew();

    Console.WriteLine("Request started");

    try
    {
        await Task.Delay(10000, ct);

        return Results.Ok("Completed");
    }
    catch (OperationCanceledException)
        when (ct.IsCancellationRequested)
    {
        stopwatch.Stop();

        Console.WriteLine(
            $"Request cancelled after " +
            $"{stopwatch.ElapsedMilliseconds} ms");

        Console.WriteLine(
            $"RequestAborted: " +
            $"{context.RequestAborted.IsCancellationRequested}");

        return Results.Empty;
    }
});
```

### 9.2. Gửi request bằng curl

```bash
curl -v --max-time 2 \
http://localhost:5000/api/test-request-cancellation
```

`localhost:5000` là địa chỉ ví dụ, cần thay bằng địa chỉ API thực tế.

### 9.3. Kết quả server thực tế

```text
Request started
Request cancelled after 1450 ms
RequestAborted: True
```

### 9.4. Giải thích

1. Client gửi HTTP request.
2. Server bắt đầu xử lý.
3. Client hủy request.
4. ASP.NET Core phát hiện kết nối bị hủy.
5. `RequestAborted` nhận tín hiệu cancellation.
6. `Task.Delay(10000, ct)` phản ứng và kết thúc sớm.

### Tại sao không đúng 2000 ms?

`curl --max-time 2` đo tổng thời gian thực hiện request từ phía client.

Trong khi đó, `Stopwatch` trong endpoint chỉ đo thời gian từ khi server bắt đầu xử lý.

Vì vậy, hai khoảng thời gian không nhất thiết bằng nhau.

---

## 10. CancellationToken Propagation

FootballManagement sử dụng kiến trúc nhiều tầng:

```text
API
 |
 v
Application
 |
 v
Infrastructure
 |
 v
EF Core
 |
 v
SQLite
```

ASP.NET Core cung cấp CancellationToken tại API.

Tuy nhiên, các tầng bên dưới không tự động nhận được token.

Chúng ta phải truyền token qua từng tầng.

Đây gọi là **CancellationToken Propagation**.

### Nguyên tắc

> Một operation muốn hỗ trợ request cancellation phải nhận được cancellation token và truyền nó đến các thao tác bên dưới có hỗ trợ cancellation.

---

## 11. Áp dụng vào FootballManagement

### 11.1. IPlayerRepository

```csharp
public interface IPlayerRepository
{
    Task<List<Player>> GetAllAsync(
        CancellationToken cancellationToken = default);
}
```

### 11.2. PlayerRepository

```csharp
public async Task<List<Player>> GetAllAsync(
    CancellationToken cancellationToken = default)
{
    return await _context.Players
        .AsNoTracking()
        .ToListAsync(cancellationToken);
}
```

Điểm quan trọng:

```csharp
.ToListAsync(cancellationToken)
```

EF Core nhận cancellation token và có thể chuyển yêu cầu hủy xuống database provider.

Tuy nhiên, không phải mọi database provider đều hỗ trợ cancellation giống nhau.

### 11.3. InMemoryPlayerRepository

```csharp
public Task<List<Player>> GetAllAsync(
    CancellationToken cancellationToken = default)
{
    var players = new List<Player>
    {
        // Existing sample data
    };

    return Task.FromResult(players);
}
```

`Task.FromResult()` tạo một Task đã hoàn thành.

Nó không thực hiện asynchronous I/O.

Implementation hiện tại không chủ động kiểm tra CancellationToken.

### 11.4. IPlayerService

```csharp
public interface IPlayerService
{
    Task<List<Player>> GetPlayersAsync(
        CancellationToken cancellationToken = default);
}
```

### 11.5. PlayerService

```csharp
public async Task<List<Player>> GetPlayersAsync(
    CancellationToken cancellationToken = default)
{
    return await _repository.GetAllAsync(
        cancellationToken);
}
```

PlayerService nhận token và chuyển tiếp xuống Repository.

Nếu quên truyền token:

```csharp
return await _repository.GetAllAsync();
```

Code vẫn compile, nhưng Repository không nhận được request cancellation token.

### 11.6. Minimal API

```csharp
app.MapGet("/api/players",
    async (
        IPlayerService playerService,
        CancellationToken cancellationToken) =>
{
    var players = await playerService
        .GetPlayersAsync(cancellationToken);

    return Results.Ok(players);
});
```

ASP.NET Core cung cấp request token.

API truyền token xuống Application.

Application truyền token xuống Infrastructure.

Infrastructure truyền token vào EF Core.

---

## 12. Optional Parameters

Cú pháp:

```csharp
CancellationToken cancellationToken = default
```

cho phép người gọi không truyền tham số.

Ví dụ:

```csharp
await repository.GetAllAsync();
```

Hoặc:

```csharp
await repository.GetAllAsync(cancellationToken);
```

### Ưu điểm

- Tương thích với các lời gọi cũ.
- Dễ triển khai từng bước.
- Cho phép operation hỗ trợ cancellation khi cần.

### Nhược điểm

- Có thể vô tình quên truyền token.
- Cancellation không được đảm bảo xuyên suốt.

Trong hệ thống production, cần cân nhắc sử dụng tham số bắt buộc để giảm nguy cơ bỏ sót cancellation propagation.

---

## 13. Lỗi CS0535

Trong quá trình refactor, đã gặp lỗi:

```text
error CS0535

'InMemoryPlayerRepository' does not implement
interface member
'IPlayerRepository.GetAllAsync(CancellationToken)'
```

### Nguyên nhân

Interface thay đổi từ:

```csharp
Task<List<Player>> GetAllAsync();
```

Thành:

```csharp
Task<List<Player>> GetAllAsync(
    CancellationToken cancellationToken = default);
```

Nhưng implementation vẫn sử dụng method cũ.

Trong C#, hai method có chữ ký khác nhau.

**Optional parameter không thay đổi yêu cầu implementation phải khớp interface.**

Sau khi cập nhật InMemoryPlayerRepository, lỗi CS0535 được giải quyết.

---

## 14. CancellationToken và EF Core

EF Core hỗ trợ CancellationToken trong nhiều asynchronous database operations.

Ví dụ:

```csharp
await context.Players
    .AsNoTracking()
    .ToListAsync(cancellationToken);
```

Hoặc:

```csharp
await context.SaveChangesAsync(cancellationToken);
```

Tuy nhiên, CancellationToken không đảm bảo database query luôn bị dừng ngay lập tức.

Khả năng cancellation phụ thuộc vào:

- Database provider.
- Database driver.
- Loại operation.
- Thời điểm nhận cancellation.

Đặc biệt, SQLite có những hạn chế liên quan đến asynchronous I/O.

**Trong Day 9, chúng ta chưa thực nghiệm cancellation của một SQLite query thực tế.**

---

## 15. Async vs CancellationToken

Hai khái niệm giải quyết hai vấn đề khác nhau.

| Tiêu chí | Async/Await                                 | CancellationToken                           |
| -------- | ------------------------------------------- | ------------------------------------------- |
| Mục tiêu | Tránh block thread khi chờ asynchronous I/O | Cho phép operation phản ứng với yêu cầu hủy |
| Cơ chế   | Bất đồng bộ                                 | Cooperative Cancellation                    |
| Lợi ích  | Cải thiện khả năng mở rộng                  | Tránh công việc không cần thiết             |
| Ví dụ    | `await Task.Delay(10000)`                   | `await Task.Delay(10000, ct)`               |

### Kết luận

**Async giúp sử dụng thread hiệu quả hơn.**

**CancellationToken giúp tránh tiếp tục những công việc không còn cần thiết.**

Hai cơ chế bổ sung cho nhau.

---

## 16. Những sai lầm thường gặp

### Sai lầm 1: Nghĩ Cancel() tự động dừng Task

Không chính xác.

Operation phải hỗ trợ cancellation.

### Sai lầm 2: Nhận token nhưng không truyền tiếp

```csharp
public async Task<List<Player>> GetPlayersAsync(
    CancellationToken ct)
{
    return await _repository.GetAllAsync();
}
```

Token bị mất tại Service.

### Sai lầm 3: Nghĩ async luôn tạo thread mới

Không chính xác.

Task không đồng nghĩa với thread.

### Sai lầm 4: Nghĩ cancellation luôn xảy ra ngay lập tức

Không chính xác.

Cancellation là cooperative.

### Sai lầm 5: Xem mọi OperationCanceledException là HTTP 500

Không phải mọi cancellation đều là lỗi server.

Cần phân biệt:

- Client cancellation.
- Application timeout.
- Unexpected server failure.

### Sai lầm 6: Nghĩ EF Core luôn hủy được database query

Không chính xác.

Khả năng cancellation phụ thuộc database provider.

---

## 17. Kết quả Day 9

### Đã xác nhận

- [x] Hiểu CancellationToken.
- [x] Hiểu CancellationTokenSource.
- [x] Hiểu Cooperative Cancellation.
- [x] Thực nghiệm CancelAfter().
- [x] Quan sát cancellation sau 2004 ms.
- [x] Quan sát Task.Delay không nhận token chạy khoảng 10 giây.
- [x] Thực nghiệm HttpContext.RequestAborted.
- [x] Quan sát request cancellation sau 1450 ms.
- [x] Refactor Repository và Service.
- [x] Truyền CancellationToken qua các tầng.
- [x] Cập nhật Minimal API.
- [x] Build thành công.
- [x] GET /api/players trả HTTP 200.
- [x] Build và API regression test sau cleanup thành công.

### Không thay đổi

- Database schema.
- EF Core migrations.
- HTTP endpoint URL.
- Successful response contract.

---

## 18. Kiến thức cần ghi nhớ

1. CancellationToken là tín hiệu yêu cầu hủy.
2. CancellationTokenSource phát tín hiệu cancellation.
3. Cancel() không cưỡng chế dừng Task.
4. Cancellation là cooperative.
5. Task.Delay phải nhận token để phản ứng.
6. ASP.NET Core cung cấp RequestAborted.
7. Minimal API tự động bind CancellationToken.
8. Token phải được truyền qua từng tầng.
9. EF Core hỗ trợ cancellation nhưng phụ thuộc provider.
10. Optional parameter không thay đổi interface signature.
11. Async và cancellation giải quyết hai vấn đề khác nhau.
12. Không phải mọi cancellation đều là lỗi HTTP 500.

---

## 19. Các vấn đề cần theo dõi

- Chưa kiểm chứng cancellation trên SQLite query thực tế.
- Chưa xác minh cancellation-specific logging.
- Chưa xác minh Git commit/push của Day 9.
- Cần xử lý NU1903 dependency warnings.
- Cần tiếp tục kiểm tra exception handling trong production.

---

## 20. Chuẩn bị Day 10

**Chủ đề:** Logging & Observability Fundamentals

### Nội dung dự kiến

- `ILogger<T>`
- Logging Levels
- Structured Logging
- Logging Scopes
- Correlation ID
- TraceIdentifier
- Logs vs Metrics vs Traces
- Exception Logging
- Cancellation-aware Logging
- Sensitive Data Protection

### Mục tiêu

Hiểu cách quan sát hành vi của một backend application trong môi trường thực tế, đặc biệt khi xảy ra lỗi, request cancellation hoặc performance issues.

---
