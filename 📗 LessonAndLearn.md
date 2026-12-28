# Day 8 - Asynchronous Programming trong .NET

**Ngày học:** 29/12/2026  
**Dự án:** FootballManagement  
**Trạng thái:** Hoàn thành bài học và refactor async

---

## 1. Mục tiêu bài học

Day 8 tập trung vào lập trình bất đồng bộ trong .NET.

Các kiến thức chính:

1. Synchronous và Asynchronous Programming.
2. Task và Task<T>.
3. async và await.
4. Thread Pool.
5. Blocking và Non-blocking.
6. I/O-bound và CPU-bound.
7. Thread.Sleep() và Task.Delay().
8. Async scalability.
9. Task.FromResult().
10. Sync-over-Async.
11. EF Core ToListAsync().
12. Async All The Way.
13. Exception Handling trong async/await.

---

## 2. Synchronous Programming

Synchronous Programming là cách thực thi mà một thao tác
phải hoàn thành trước khi luồng thực thi tiếp tục công việc
phụ thuộc vào kết quả của thao tác đó.

Ví dụ:

```csharp
Thread.Sleep(3000);
```

Thread hiện tại bị block trong khoảng 3 giây.

Trong thời gian đó, thread không thể thực hiện công việc khác.

### Ví dụ trong FootballManagement

Repository ban đầu:

```csharp
public List<Player> GetAll()
{
    return _context.Players
        .AsNoTracking()
        .ToList();
}
```

ToList() thực hiện truy vấn database theo cách synchronous.

Thread gọi phương thức phải chờ thao tác hoàn thành.

---

## 3. Asynchronous Programming

Asynchronous Programming cho phép một phương thức tạm
dừng việc thực thi khi chờ một asynchronous operation
hoàn thành.

Ví dụ:

```csharp
public async Task WaitAsync()
{
    await Task.Delay(3000);
}
```

Khi gặp await trên một Task chưa hoàn thành:

1. Phương thức async tạm dừng.
2. Thread hiện tại không cần tiếp tục chờ.
3. Thread có thể được Thread Pool sử dụng cho công việc khác.
4. Khi Task hoàn thành, phần code còn lại được lên lịch thực thi.

### Lưu ý quan trọng

Async không có nghĩa là:

- Luôn tạo thread mới.
- Luôn chạy song song.
- Luôn chạy nhanh hơn.
- Luôn sử dụng nhiều CPU hơn.

Async đặc biệt hữu ích với các thao tác I/O-bound.

---

## 4. Task và Task<T>

### 4.1. Task

Task đại diện cho một thao tác bất đồng bộ.

Ví dụ:

```csharp
public async Task WaitAsync()
{
    await Task.Delay(1000);
}
```

Phương thức không trả về giá trị kết quả.

### 4.2. Task<T>

Task<T> đại diện cho một thao tác bất đồng bộ
có kết quả kiểu T.

Ví dụ:

```csharp
public async Task<int> GetNumberAsync()
{
    await Task.Delay(1000);

    return 100;
}
```

Sử dụng:

```csharp
int number = await GetNumberAsync();
```

Kết quả:

```text
number = 100
```

### 4.3. Task không phải Thread

Task là abstraction đại diện cho một operation.

Thread là đơn vị thực thi code.

Một Task không nhất thiết sở hữu một thread riêng.

Một asynchronous I/O operation có thể chờ hoàn thành
mà không cần giữ worker thread bị block.

---

## 5. async và await

### async

Cho phép sử dụng await trong phương thức.

Ví dụ:

```csharp
public async Task<int> GetValueAsync()
{
    await Task.Delay(1000);

    return 10;
}
```

### await

Chờ kết quả của một awaitable operation.

Nếu Task chưa hoàn thành, await có thể tạm dừng
phương thức mà không block thread.

Nếu Task đã hoàn thành, await có thể tiếp tục
thực thi ngay lập tức.

### Lưu ý

Không phải mọi phương thức trả về Task đều cần
khai báo async.

Ví dụ hợp lệ:

```csharp
public Task<int> GetValueAsync()
{
    return Task.FromResult(10);
}
```

---

## 6. Thread Pool

Thread Pool quản lý và tái sử dụng các worker threads
để thực thi công việc.

ASP.NET Core sử dụng Thread Pool trong quá trình
xử lý HTTP requests.

### Với synchronous blocking

Nếu nhiều requests cùng thực hiện:

```csharp
Thread.Sleep(3000);
```

Mỗi request đang thực hiện Sleep sẽ giữ một thread
bị block trong khoảng 3 giây.

### Với asynchronous waiting

Nếu nhiều requests cùng thực hiện:

```csharp
await Task.Delay(3000);
```

Các requests có thể cùng chờ mà không cần giữ
một worker thread bị block cho mỗi request.

### Kết luận

Async giúp sử dụng worker threads hiệu quả hơn,
đặc biệt khi ứng dụng có nhiều thao tác chờ I/O.

---

## 7. I/O-bound và CPU-bound

### I/O-bound

Là công việc mà thời gian chủ yếu dành cho việc
chờ các thao tác nhập/xuất.

Ví dụ:

- Truy vấn database.
- Gọi HTTP API.
- Đọc file.
- Giao tiếp qua network.

Với các provider hỗ trợ asynchronous I/O thực sự,
async/await giúp tránh block thread trong lúc chờ.

### CPU-bound

Là công việc mà thời gian chủ yếu dành cho tính toán.

Ví dụ:

- Tính toán thuật toán phức tạp.
- Xử lý dữ liệu lớn trong memory.
- Mã hóa hoặc xử lý hình ảnh.

Async/await không tự động làm công việc CPU-bound
chạy nhanh hơn.

Task.Run() có thể chuyển công việc CPU-bound sang
Thread Pool, nhưng không làm giảm tổng lượng CPU
cần thiết.

Trong ASP.NET Core, không nên sử dụng Task.Run()
chỉ để bọc synchronous database operations.

---

## 8. Hands-on 1: Thread.Sleep vs Task.Delay

### Mục tiêu

So sánh blocking và non-blocking operations.

Hai endpoint tạm thời được tạo:

```text
GET /api/test-sync
GET /api/test-async
```

### Synchronous

```csharp
Thread.Sleep(3000);
```

Kết quả thực nghiệm:

```json
{
  "mode": "Synchronous",
  "threadBefore": 18,
  "threadAfter": 18,
  "elapsedMs": 3001
}
```

### Asynchronous

```csharp
await Task.Delay(3000);
```

Kết quả:

```json
{
  "mode": "Asynchronous",
  "threadBefore": 9,
  "threadAfter": 12,
  "elapsedMs": 3001
}
```

### Phân tích

Cả hai đều mất khoảng 3 giây.

Điều này cho thấy async không nhất thiết
giảm thời gian hoàn thành một operation.

Trong trường hợp async, continuation được
thực thi trên thread khác.

Tuy nhiên, await không bắt buộc phải chuyển thread.

Điểm khác biệt quan trọng nhất:

- Thread.Sleep() block thread.
- Task.Delay() không block thread trong lúc chờ.

---

## 9. Hands-on 2: Concurrent HTTP Requests

### Mục tiêu

Quan sát khả năng xử lý nhiều HTTP requests đồng thời.

Thực nghiệm:

Gửi 10 requests đồng thời đến mỗi endpoint.

### Kết quả

| Endpoint        | Requests | Tổng thời gian |
| --------------- | -------- | -------------- |
| /api/test-sync  | 10       | 4.042s         |
| /api/test-async | 10       | 3.028s         |

### Nhận xét

Async nhanh hơn khoảng 1.014 giây trong lần đo này.

Tuy nhiên, không thể kết luận rằng async luôn
nhanh hơn synchronous một tỷ lệ cố định.

### Tại sao 10 requests không mất 30 giây?

Vì các requests có thể được xử lý đồng thời.

Nếu có đủ worker threads, nhiều synchronous
requests có thể thực thi song song.

Tuy nhiên, các blocking operations vẫn giữ
worker threads trong suốt thời gian chờ.

### Kết luận

Async chủ yếu giúp cải thiện scalability,
không nhất thiết cải thiện latency của từng request.

---

## 10. Sync-over-Async Anti-pattern

Ví dụ:

```csharp
public List<Player> GetPlayers()
{
    return _repository.GetAllAsync().Result;
}
```

### Vấn đề

.Result block thread cho đến khi Task hoàn thành.

Điều này có thể:

- Làm giảm scalability.
- Gây Thread Pool starvation.
- Tăng thời gian chờ khi hệ thống chịu tải.
- Gây deadlock trong một số môi trường.

### Cách phù hợp

```csharp
public async Task<List<Player>> GetPlayersAsync()
{
    return await _repository.GetAllAsync();
}
```

### Nguyên tắc

Async All The Way.

Khi sử dụng asynchronous I/O, nên duy trì async
qua các tầng gọi thay vì chuyển về synchronous
bằng Result hoặc Wait().

---

## 11. Task.FromResult()

Task.FromResult() tạo một Task đã hoàn thành
thành công và chứa kết quả.

Ví dụ:

```csharp
public Task<List<Player>> GetAllAsync()
{
    var players = new List<Player>();

    return Task.FromResult(players);
}
```

### Khi nào sử dụng?

Khi kết quả đã có sẵn và không cần thực hiện
asynchronous I/O.

Trong FootballManagement, InMemoryPlayerRepository
sử dụng Task.FromResult() để đáp ứng interface
trả về Task<List<Player>>.

### Lưu ý

Task.FromResult() không tạo asynchronous I/O.

Nó cũng không tự động tạo thread mới.

---

## 12. Hands-on 3: Refactor FootballManagement

### 12.1. Repository Interface

Trước:

```csharp
List<Player> GetAll();
```

Sau:

```csharp
Task<List<Player>> GetAllAsync();
```

### 12.2. PlayerRepository

Trước:

```csharp
public List<Player> GetAll()
{
    return _context.Players
        .AsNoTracking()
        .ToList();
}
```

Sau:

```csharp
public async Task<List<Player>> GetAllAsync()
{
    return await _context.Players
        .AsNoTracking()
        .ToListAsync();
}
```

AsNoTracking() vẫn được giữ nguyên.

### 12.3. InMemoryPlayerRepository

Sử dụng:

```csharp
return Task.FromResult(players);
```

Không cần async/await vì dữ liệu có sẵn trong memory.

### 12.4. Service Interface

Trước:

```csharp
List<Player> GetPlayers();
```

Sau:

```csharp
Task<List<Player>> GetPlayersAsync();
```

### 12.5. PlayerService

Trước:

```csharp
public List<Player> GetPlayers()
{
    return _repository.GetAll();
}
```

Sau:

```csharp
public async Task<List<Player>> GetPlayersAsync()
{
    return await _repository.GetAllAsync();
}
```

### 12.6. Minimal API

Trước:

```csharp
app.MapGet("/api/players", (IPlayerService playerService) =>
{
    return Results.Ok(playerService.GetPlayers());
});
```

Sau:

```csharp
app.MapGet("/api/players", async (IPlayerService playerService) =>
{
    var players = await playerService.GetPlayersAsync();

    return Results.Ok(players);
});
```

### Kết quả

Người dùng đã xác nhận:

- Build thành công.
- GET /api/players trả HTTP 200.
- Dữ liệu Players chính xác.

Không thay đổi database schema.

Không cần tạo EF Core migration mới.

---

## 13. Interface Contract và Compiler Errors

Trong quá trình refactor, chúng ta gặp CS1061.

### Lỗi thứ nhất

```text
'IPlayerRepository' does not contain a definition for 'GetAll'
```

Nguyên nhân:

Repository interface đã đổi thành GetAllAsync(),
nhưng PlayerService vẫn gọi GetAll().

### Lỗi thứ hai

```text
'IPlayerService' does not contain a definition for 'GetPlayers'
```

Nguyên nhân:

Service interface đã đổi thành GetPlayersAsync(),
nhưng Program.cs vẫn gọi GetPlayers().

### Bài học

Khi thay đổi interface, cần kiểm tra:

1. Interface definition.
2. Các implementation.
3. Các component gọi interface.
4. Dependency Injection.
5. Build và regression test.

---

## 14. Exception Handling trong Async/Await

Giả sử:

```csharp
public async Task<List<Player>> GetAllAsync()
{
    return await _context.Players
        .AsNoTracking()
        .ToListAsync();
}
```

Nếu truy vấn database phát sinh exception:

1. Task có thể chuyển sang trạng thái Faulted.
2. await truyền exception đến caller.
3. Exception tiếp tục truyền qua Service.
4. Minimal API nhận exception nếu không được bắt.
5. Global Exception Handler có thể xử lý.

### Điều cần nhớ

async/await không tự động nuốt exception.

Không nên sử dụng catch để trả về danh sách rỗng
khi database thực sự gặp lỗi.

Ví dụ không phù hợp:

```csharp
catch (Exception)
{
    return new List<Player>();
}
```

Điều này có thể khiến API trả HTTP 200
thay vì thông báo lỗi server.

---

## 15. EF Core Async và SQLite

EF Core hỗ trợ:

```csharp
ToListAsync()
```

Tuy nhiên, SQLite provider có giới hạn về
asynchronous I/O.

Do đó, chuyển từ ToList() sang ToListAsync()
không đảm bảo cải thiện hiệu năng khi sử dụng SQLite.

Lợi ích hiện tại của refactor:

- Thực hành async/await.
- Hiểu Task<T>.
- Chuẩn hóa luồng async.
- Chuẩn bị cho các database providers có hỗ trợ
  asynchronous I/O thực sự.

---

## 16. Những hiểu lầm cần tránh

### Hiểu lầm 1

Async luôn nhanh hơn Sync.

Sai.

Async chủ yếu giúp cải thiện scalability
trong các workload phù hợp.

### Hiểu lầm 2

Mỗi Task tương ứng với một Thread.

Sai.

Task không nhất thiết sở hữu một thread.

### Hiểu lầm 3

await luôn tạo thread mới.

Sai.

await không tự động tạo thread mới.

### Hiểu lầm 4

Code sau await luôn chạy trên thread khác.

Sai.

Continuation có thể chạy trên cùng thread
hoặc thread khác.

### Hiểu lầm 5

Chỉ cần Repository sử dụng async là đủ.

Chưa đúng.

Các tầng gọi phía trên nên duy trì async
để tránh blocking bằng Result hoặc Wait().

### Hiểu lầm 6

Task.FromResult() biến synchronous code
thành asynchronous I/O.

Sai.

Task.FromResult() chỉ trả về một Task
đã hoàn thành chứa kết quả.

---

## 17. Tổng kết Day 8

### Kiến thức đã học

- Synchronous vs Asynchronous.
- Task và Task<T>.
- async và await.
- Thread Pool.
- Blocking vs Non-blocking.
- Thread.Sleep vs Task.Delay.
- I/O-bound vs CPU-bound.
- Async scalability.
- Task.FromResult.
- Sync-over-Async.
- Async All The Way.
- EF Core ToListAsync.
- Async exception propagation.

### Hands-on đã hoàn thành

1. Tạo synchronous test endpoint.
2. Tạo asynchronous test endpoint.
3. Quan sát Thread ID.
4. So sánh thời gian thực thi.
5. Gửi 10 HTTP requests đồng thời.
6. Phân tích kết quả scalability.
7. Refactor repository interface.
8. Refactor repository implementations.
9. Refactor service interface.
10. Refactor service implementation.
11. Refactor Minimal API endpoint.
12. Build thành công.
13. Kiểm tra HTTP 200 và dữ liệu Players.

### Công việc còn lại

- Xác nhận xóa hai endpoint thử nghiệm.
- Regression test sau cleanup.
- Review Git changes.
- Commit và push.
- Xử lý cảnh báo NU1903 trong buổi riêng.

---

## 18. Câu hỏi tự ôn tập

1. Task khác Thread như thế nào?
2. Tại sao Task.Delay() không block thread?
3. async có luôn làm API nhanh hơn không?
4. Tại sao .Result có thể gây Thread Pool starvation?
5. Khi nào nên sử dụng Task.FromResult()?
6. Tại sao nên áp dụng Async All The Way?
7. Exception truyền qua await như thế nào?
8. Vì sao ToListAsync() không đảm bảo cải thiện
   hiệu năng với SQLite?
9. Sự khác biệt giữa I/O-bound và CPU-bound là gì?
10. Tại sao thay đổi interface có thể gây CS1061?

---

## 19. Chuẩn bị Day 9

Chủ đề đề xuất:

CancellationToken và Request Cancellation.

Các câu hỏi cần tìm hiểu:

- Nếu client hủy HTTP request thì server có tiếp tục
  thực hiện database query không?
- CancellationToken hoạt động như thế nào?
- Làm sao truyền CancellationToken qua các tầng?
- EF Core hỗ trợ cancellation ra sao?
- OperationCanceledException có phải lúc nào cũng
  là lỗi HTTP 500 không?

Day 9 sẽ tiếp tục phát triển trực tiếp trên
luồng async vừa triển khai trong FootballManagement.
