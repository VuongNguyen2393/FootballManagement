# Day 7 - Dependency Injection Lifetimes

**Ngày học:** 28/12/2026

**Dự án:** FootballManagement

**Trạng thái:** Completed ✅

---

# 1. Mục tiêu bài học

Hiểu cách ASP.NET Core quản lý vòng đời của các service thông qua Dependency Injection.

Sau bài học, cần nắm được:

1. Transient là gì?
2. Scoped là gì?
3. Singleton là gì?
4. Sự khác nhau giữa ba lifetime.
5. Tại sao EF Core DbContext thường sử dụng Scoped?
6. Captive Dependency là gì?
7. Tại sao Singleton không nên phụ thuộc trực tiếp vào Scoped DbContext?
8. Tại sao Transient không có nghĩa là một instance cho mỗi HTTP request?

---

# 2. Dependency Injection Lifetime là gì?

Trong ASP.NET Core, Dependency Injection Container chịu trách nhiệm:

- Tạo object.
- Cung cấp dependency cho các service.
- Quản lý vòng đời của service.
- Dispose các service do container quản lý khi thích hợp.

Lifetime quyết định khi nào DI Container tạo mới hoặc tái sử dụng một service instance.

ASP.NET Core cung cấp ba lifetime chính:

- Transient
- Scoped
- Singleton

---

# 3. Transient Lifetime

## 3.1. Khái niệm

Transient tạo một instance mới mỗi lần service được resolve.

Đăng ký:

```csharp
builder.Services.AddTransient<LifetimeTracker>();
```

Giả sử:

```csharp
public class LifetimeTracker
{
    public Guid InstanceId { get; } = Guid.NewGuid();
}
```

Khi resolve:

```csharp
var first = provider.GetRequiredService<LifetimeTracker>();

var second = provider.GetRequiredService<LifetimeTracker>();
```

Kết quả:

```text
FirstInstance  = A
SecondInstance = B

SameInstance = false
```

Mỗi lần resolve tạo một object mới.

## 3.2. Điều cần nhớ

Transient không có nghĩa là mỗi HTTP request tạo một instance.

Ví dụ:

Trong cùng một request, nếu resolve ba lần:

```text
Resolve 1 -> Instance A
Resolve 2 -> Instance B
Resolve 3 -> Instance C
```

Có ba instances được tạo.

Ngược lại, nếu không có yêu cầu resolve thì không có instance mới được tạo.

## 3.3. Khi nào sử dụng?

Transient phù hợp với các service:

- Nhẹ.
- Không cần chia sẻ trạng thái giữa các lần resolve.
- Không cần duy trì cùng một instance trong request.

Ví dụ:

Một service xử lý định dạng chuỗi đơn giản, không lưu trạng thái.

Lưu ý:

Không phải mọi stateless service đều bắt buộc phải dùng Transient.

Việc lựa chọn lifetime còn phụ thuộc vào dependency chain và thiết kế ứng dụng.

---

# 4. Scoped Lifetime

## 4.1. Khái niệm

Scoped tạo một instance cho mỗi Dependency Injection Scope.

Trong ASP.NET Core Web API, mỗi HTTP request thông thường có một scope riêng.

Đăng ký:

```csharp
builder.Services.AddScoped<LifetimeTracker>();
```

## 4.2. Ví dụ

HTTP Request 1:

```text
Resolve 1 -> Instance A
Resolve 2 -> Instance A
```

HTTP Request 2:

```text
Resolve 1 -> Instance B
Resolve 2 -> Instance B
```

Trong cùng request, instance được tái sử dụng.

Giữa hai request, instance khác nhau.

## 4.3. Khi nào sử dụng?

Scoped thường phù hợp với:

- Database repositories.
- Application services làm việc theo request.
- EF Core DbContext.
- Các service cần chia sẻ trạng thái trong cùng một unit of work.

## 4.4. Liên hệ FootballManagement

Hiện tại:

```csharp
builder.Services.AddScoped<IPlayerService, PlayerService>();

builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();
```

Khi request gọi:

```http
GET /api/players
```

ASP.NET Core resolve PlayerService.

PlayerService phụ thuộc vào PlayerRepository.

PlayerRepository phụ thuộc vào FootballDbContext.

Các service Scoped được quản lý trong HTTP request scope.

Khi scope kết thúc, DI container thực hiện cleanup và dispose các service cần thiết.

---

# 5. Singleton Lifetime

## 5.1. Khái niệm

Singleton tạo một instance và tái sử dụng instance đó trong suốt vòng đời của DI Container.

Đăng ký:

```csharp
builder.Services.AddSingleton<LifetimeTracker>();
```

## 5.2. Ví dụ

HTTP Request 1:

```text
Instance A
```

HTTP Request 2:

```text
Instance A
```

HTTP Request 3:

```text
Instance A
```

Tất cả sử dụng cùng một instance.

## 5.3. Khi nào sử dụng?

Singleton phù hợp với những service:

- Có thể chia sẻ an toàn giữa nhiều requests.
- Không phụ thuộc trực tiếp vào Scoped service.
- Có thiết kế thread-safe khi cần.
- Không giữ trạng thái riêng của từng HTTP request.

Ví dụ:

Một service cung cấp dữ liệu cấu hình bất biến được sử dụng chung trong ứng dụng.

## 5.4. Lưu ý

Singleton không tự động thread-safe.

Nếu nhiều requests cùng thay đổi dữ liệu bên trong Singleton, có thể xảy ra race condition.

Không nên lựa chọn Singleton chỉ vì nghĩ rằng tạo ít object hơn sẽ luôn tăng performance.

---

# 6. So sánh ba Lifetime

| Tiêu chí          | Transient       | Scoped        | Singleton             |
| ----------------- | --------------- | ------------- | --------------------- |
| Tạo instance      | Mỗi lần resolve | Mỗi scope     | Một lần cho container |
| Cùng HTTP request | Có thể khác     | Giống nhau    | Giống nhau            |
| Khác HTTP request | Thường khác     | Khác nhau     | Giống nhau            |
| Chia sẻ state     | Không mặc định  | Trong scope   | Toàn ứng dụng         |
| Thread safety     | Tùy cách dùng   | Tùy cách dùng | Đặc biệt quan trọng   |

Lưu ý:

Transient vẫn có thể bị giữ lại bởi service có lifetime dài hơn.

---

# 7. EF Core DbContext Lifetime

## 7.1. Cấu hình hiện tại

FootballManagement sử dụng:

```csharp
builder.Services.AddDbContext<FootballDbContext>(
    options => options.UseSqlite(
        builder.Configuration.GetConnectionString(
            "DefaultConnection"
        )
    )
);
```

Mặc định AddDbContext đăng ký DbContext với Scoped lifetime.

## 7.2. Tại sao Scoped phù hợp?

DbContext quản lý:

- Database operations.
- Entity tracking.
- Change detection.
- SaveChanges.
- Database connection usage.

DbContext thường được sử dụng cho một unit of work.

Trong Web API, một HTTP request thường tương ứng với một unit of work.

Vì vậy Scoped là lựa chọn mặc định phù hợp.

## 7.3. Tại sao không nên dùng Singleton DbContext?

DbContext không thread-safe.

Nếu nhiều HTTP requests sử dụng chung một DbContext:

- Có thể xảy ra concurrent operations.
- Change Tracker có thể giữ state không mong muốn.
- Các request có thể ảnh hưởng lẫn nhau.
- Resource lifetime trở nên khó kiểm soát.

Quan trọng:

Scoped không có nghĩa DbContext tự động thread-safe.

Không được thực hiện các thao tác song song không an toàn trên cùng một DbContext.

---

# 8. Captive Dependency

## 8.1. Khái niệm

Captive Dependency xảy ra khi một service có lifetime dài giữ một dependency có lifetime ngắn hơn dự kiến.

Ví dụ:

```text
Singleton
    |
    v
Scoped
```

## 8.2. Ví dụ FootballManagement

Cấu hình ban đầu:

```csharp
builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();
```

Thay thành:

```csharp
builder.Services.AddSingleton<IPlayerRepository, PlayerRepository>();
```

Trong khi:

```csharp
public class PlayerRepository : IPlayerRepository
{
    private readonly FootballDbContext _context;

    public PlayerRepository(FootballDbContext context)
    {
        _context = context;
    }
}
```

FootballDbContext có Scoped lifetime.

Kết quả:

```text
Singleton PlayerRepository
           |
           v
Scoped FootballDbContext
```

Đây là dependency lifetime không hợp lệ khi scope validation được bật.

## 8.3. Kết quả thực nghiệm

Trong Day 7:

1. Đổi PlayerRepository từ Scoped sang Singleton.
2. Chạy ứng dụng.
3. Gặp lỗi trong quá trình build/startup.
4. Khôi phục PlayerRepository về Scoped.
5. Kiểm tra lại API thành công.

Thông báo lỗi chính xác chưa được lưu lại.

Một lỗi thường gặp có dạng:

```text
Cannot consume scoped service
'FootballDbContext'
from singleton 'IPlayerRepository'.
```

Tên đầy đủ của service có thể khác tùy thông báo thực tế.

## 8.4. Bài học

Không nên inject trực tiếp Scoped DbContext vào Singleton.

Khi thiết kế DI, cần kiểm tra toàn bộ dependency chain.

Không chỉ xem lifetime của service đang đăng ký.

---

# 9. Singleton phụ thuộc vào Transient

Đây là một kiến thức quan trọng của Day 7.

Giả sử:

```csharp
builder.Services.AddSingleton<PlayerService>();

builder.Services.AddTransient<PlayerRepository>();
```

PlayerService:

```csharp
public class PlayerService
{
    private readonly PlayerRepository _repository;

    public PlayerService(PlayerRepository repository)
    {
        _repository = repository;
    }
}
```

Khi PlayerService được tạo:

1. DI container tạo PlayerRepository.
2. Inject PlayerRepository vào PlayerService.
3. PlayerService giữ tham chiếu đến repository.
4. PlayerService tồn tại dưới dạng Singleton.

Khi có 100 HTTP requests:

```text
Request 1   -> PlayerService A -> Repository A
Request 2   -> PlayerService A -> Repository A
Request 3   -> PlayerService A -> Repository A
...
Request 100 -> PlayerService A -> Repository A
```

Kết quả:

- Một PlayerService instance.
- Một PlayerRepository instance được tạo thông qua constructor của PlayerService.

Mặc dù PlayerRepository được đăng ký Transient!

## 9.1. Tại sao?

Vì Transient tạo object mới mỗi lần được resolve.

Nhưng PlayerService chỉ được tạo một lần.

Do đó constructor của PlayerService cũng chỉ chạy một lần.

Repository không được resolve lại cho mỗi request.

## 9.2. Bài học

Transient không đảm bảo object có vòng đời ngắn.

Một Transient có thể bị giữ lâu bởi Singleton.

Cần phân biệt:

- Lifetime khi resolve.
- Lifetime thực tế của object sau khi được inject.

---

# 10. Thực nghiệm 100 HTTP Requests

## Trường hợp 1

```csharp
builder.Services.AddSingleton<PlayerService>();

builder.Services.AddTransient<PlayerRepository>();
```

Giả sử mỗi request sử dụng cùng Singleton PlayerService.

Kết quả:

```text
PlayerService instances = 1

PlayerRepository instances = 1
```

## Trường hợp 2

```csharp
builder.Services.AddTransient<PlayerService>();

builder.Services.AddTransient<PlayerRepository>();
```

Giả sử:

- Có 100 HTTP requests.
- Mỗi request resolve PlayerService đúng một lần.
- Mỗi PlayerService cần một PlayerRepository.
- Không có resolution bổ sung.

Kết quả:

```text
PlayerService instances = 100

PlayerRepository instances = 100
```

Lý do:

Mỗi lần resolve PlayerService sẽ tạo một instance mới.

Mỗi PlayerService mới cần một PlayerRepository mới.

---

# 11. Những lỗi cần tránh

## Lỗi 1: Nghĩ rằng Transient tạo một instance mỗi request

Sai:

```text
Transient = 1 instance / HTTP request
```

Đúng:

```text
Transient = 1 instance / resolution
```

## Lỗi 2: Nghĩ rằng Singleton luôn tốt hơn về performance

Singleton có thể tiết kiệm chi phí khởi tạo object.

Nhưng cũng có thể gây:

- Shared mutable state.
- Race conditions.
- Captive Dependencies.
- Resource lifetime problems.

Cần lựa chọn dựa trên thiết kế thực tế.

## Lỗi 3: Inject Scoped DbContext vào Singleton

Ví dụ không phù hợp:

```csharp
builder.Services.AddSingleton<IPlayerRepository, PlayerRepository>();
```

Khi repository phụ thuộc vào Scoped DbContext.

Giải pháp phù hợp với kiến trúc hiện tại:

```csharp
builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();
```

## Lỗi 4: Nghĩ rằng Transient luôn tồn tại trong thời gian ngắn

Transient có thể bị Singleton giữ lại.

Do đó cần xem xét cả object references.

## Lỗi 5: Nghĩ rằng Scoped luôn tương đương HTTP request

Scoped thực chất là một DI scope.

Trong ASP.NET Core Web API, mỗi HTTP request thường có một scope riêng.

Nhưng trong background services hoặc các tác vụ khác, scope có thể được tạo thủ công.

---

# 12. Kết quả Hands-on Day 7

Đã hoàn thành:

- Tạo LifetimeTracker.
- Sử dụng Guid để phân biệt instances.
- Tạo endpoint kiểm tra lifetime.
- Thực nghiệm Transient.
- Thực nghiệm Scoped.
- Thực nghiệm Singleton.
- Quan sát ReferenceEquals().
- Thực nghiệm Captive Dependency.
- Quan sát lỗi khi Singleton phụ thuộc vào Scoped DbContext.
- Khôi phục DI registrations.
- Kiểm tra lại GET /api/players.
- Dọn dẹp code thực nghiệm.

Không thay đổi:

- Domain entities.
- Application interfaces.
- Database schema.
- EF Core migrations.

---

# 13. Cấu hình cuối cùng

FootballManagement tiếp tục sử dụng:

```csharp
builder.Services.AddDbContext<FootballDbContext>(
    options => options.UseSqlite(
        builder.Configuration.GetConnectionString(
            "DefaultConnection"
        )
    )
);

builder.Services.AddScoped<IPlayerService, PlayerService>();

builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();
```

Cấu hình này phù hợp với dependency chain hiện tại:

```text
PlayerService
    |
    v
PlayerRepository
    |
    v
FootballDbContext
    |
    v
SQLite
```

---

# 14. Tổng kết kiến thức

Năm điều quan trọng nhất cần nhớ:

1. **Transient:** Tạo instance mới mỗi lần resolve.
2. **Scoped:** Tái sử dụng instance trong cùng một DI scope.
3. **Singleton:** Tái sử dụng instance trong suốt vòng đời DI container.
4. **Captive Dependency:** Service lifetime dài có thể giữ dependency lifetime ngắn ngoài dự kiến.
5. **DbContext:** Mặc định Scoped, không thread-safe và không nên bị giữ trực tiếp bởi Singleton.

Điểm quan trọng nhất của Day 7:

> Khi thiết kế Dependency Injection, không chỉ quan tâm service được đăng ký bằng AddTransient, AddScoped hay AddSingleton, mà phải xem xét toàn bộ dependency chain và vòng đời thực tế của các object.

---

# 15. Chuẩn bị Day 8

Chủ đề tiếp theo:

**Asynchronous Programming in .NET**

Nội dung:

- Synchronous vs Asynchronous
- Task và Task<T>
- async / await
- I/O-bound operations
- Thread Pool
- EF Core asynchronous queries
- ToListAsync()
- Async Repository Pattern

Mục tiêu:

Hiểu cách sử dụng asynchronous programming để cải thiện khả năng xử lý đồng thời của ASP.NET Core API.

Trước khi thay đổi interfaces hiện tại, cần đánh giá tác động và thống nhất phương án triển khai.
