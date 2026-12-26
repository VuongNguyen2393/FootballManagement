# ⚽ Football Management - Lesson And Learn

> Nhật ký học tập trong hành trình 90 ngày chinh phục .NET, System Design và AWS.
>
> Mục tiêu: Ghi lại kiến thức đã học, những gì đã thực hành và các bài học kinh nghiệm để dễ dàng ôn tập.

---

# 📅 DAY 5 - LINQ & EF CORE QUERY OPTIMIZATION

**Ngày học:** 26/12/2026  
**Chủ đề:** LINQ, Deferred Execution, Change Tracking và tối ưu truy vấn EF Core  
**Trạng thái:** ✅ Hoàn thành

## 🎯 1. Mục tiêu bài học

Sau Day 5, cần hiểu được:

1. Sự khác biệt giữa `IQueryable` và `IEnumerable`.
2. Cơ chế Deferred Execution trong LINQ.
3. Cách EF Core chuyển LINQ thành SQL.
4. Cách sử dụng `ToQueryString()` để kiểm tra SQL.
5. Change Tracking hoạt động như thế nào.
6. Khi nào nên sử dụng `AsNoTracking()`.
7. Identity Resolution trong EF Core.
8. Cách DbContext quản lý entities trong memory.

---

## 📚 2. IQueryable vs IEnumerable

### 2.1. IQueryable là gì?

`IQueryable<T>` cho phép xây dựng biểu thức truy vấn.

Khi sử dụng với EF Core, các biểu thức LINQ được hỗ trợ có thể được chuyển thành SQL để database thực thi.

Ví dụ:

```csharp
var players = _context.Players
    .Where(p => p.Position == "Forward")
    .ToList();
```

SQL tương đương:

```sql
SELECT *
FROM Players
WHERE Position = 'Forward';
```

**Ưu điểm:**

- Database thực hiện lọc dữ liệu.
- Giảm lượng dữ liệu truyền từ database về application.
- Hạn chế việc tải dữ liệu không cần thiết vào memory.

### 2.2. IEnumerable là gì?

`IEnumerable<T>` là interface cho phép duyệt tuần tự các phần tử.

Ví dụ:

```csharp
var players = _context.Players
    .AsEnumerable()
    .Where(p => p.Position == "Forward")
    .ToList();
```

Trong trường hợp này:

1. `AsEnumerable()` chuyển các phép LINQ tiếp theo sang xử lý phía application.
2. Khi `ToList()` được gọi, EF Core bắt đầu truy vấn database.
3. Điều kiện `Where` được thực hiện trong application thay vì SQLite.

**Lưu ý quan trọng:**

`AsEnumerable()` không lập tức tải toàn bộ dữ liệu vào memory.

Việc thực thi truy vấn xảy ra khi dữ liệu được duyệt.

### 2.3. So sánh

| Tiêu chí                 | IQueryable                  | IEnumerable                             |
| ------------------------ | --------------------------- | --------------------------------------- |
| Mục đích                 | Xây dựng biểu thức truy vấn | Duyệt dữ liệu                           |
| LINQ Where với EF Core   | Có thể chuyển thành SQL     | Xử lý phía application sau AsEnumerable |
| Deferred Execution       | Có                          | Có thể có                               |
| Tối ưu truy vấn database | Phù hợp                     | Cần cân nhắc                            |

### 💡 Bài học rút ra

Khi truy vấn dữ liệu bằng EF Core, nên giữ các điều kiện lọc trên `IQueryable` trước khi gọi `ToList()`.

Ví dụ:

```csharp
// Nên sử dụng
_context.Players
    .Where(p => p.Position == "Forward")
    .Take(10)
    .ToList();
```

Thay vì:

```csharp
// Không tối ưu cho trường hợp này
_context.Players
    .AsEnumerable()
    .Where(p => p.Position == "Forward")
    .Take(10)
    .ToList();
```

---

## 📚 3. Deferred Execution

### 3.1. Khái niệm

Deferred Execution có nghĩa là truy vấn chưa được thực thi ngay tại thời điểm xây dựng biểu thức.

Ví dụ:

```csharp
var query = _context.Players
    .Where(p => p.Position == "Forward");
```

Tại đây:

- EF Core xây dựng biểu thức truy vấn.
- Chưa gửi SQL xuống database.
- Chưa lấy dữ liệu về application.

Khi thực hiện:

```csharp
var players = query.ToList();
```

EF Core mới thực thi truy vấn.

### 3.2. Những thao tác có thể kích hoạt truy vấn

Ví dụ:

```csharp
query.ToList();
query.First();
query.Count();
```

Ngoài ra, việc duyệt kết quả bằng `foreach` cũng có thể kích hoạt truy vấn.

### 💡 Bài học rút ra

Cần phân biệt:

- **Query Construction:** Xây dựng truy vấn.
- **Query Execution:** Thực thi truy vấn.

Hiểu Deferred Execution giúp tránh thực thi SQL quá sớm và tải dữ liệu không cần thiết.

---

## 🛠️ 4. Hands-on: Kiểm tra SQL bằng ToQueryString()

### 4.1. Code thực hành

Trong `PlayerRepository.GetAll()`, đã thử nghiệm:

```csharp
var query = _context.Players
    .Where(p => p.Position == "Forward");

Console.WriteLine(query.ToQueryString());

return query.ToList();
```

### 4.2. SQL thực tế thu được

```sql
SELECT "p"."Id", "p"."Name", "p"."Position"
FROM "Players" AS "p"
WHERE "p"."Position" = 'Forward'
```

### 4.3. Phân tích

| Thành phần | Ý nghĩa                |
| ---------- | ---------------------- |
| SELECT     | Chọn các cột cần lấy   |
| FROM       | Xác định bảng Players  |
| AS "p"     | Alias của bảng         |
| WHERE      | Điều kiện lọc Position |

### 💡 Bài học rút ra

`ToQueryString()` giúp kiểm tra SQL do EF Core tạo ra mà không cần thực thi truy vấn.

Có thể sử dụng khi:

- Debug truy vấn LINQ.
- Kiểm tra điều kiện WHERE.
- Kiểm tra JOIN.
- Phân tích truy vấn trước khi tối ưu performance.

**Lưu ý:** `ToQueryString()` chỉ cho biết SQL được tạo ra, không chứng minh truy vấn đã thực thi thành công.

---

## 📚 5. Change Tracking trong EF Core

### 5.1. Change Tracking là gì?

Change Tracking là cơ chế giúp EF Core theo dõi trạng thái của các entity.

Ví dụ:

```csharp
var player = _context.Players.First();

player.Name = "Messi";

_context.SaveChanges();
```

Quá trình:

1. EF Core truy vấn Player.
2. DbContext bắt đầu tracking entity.
3. Application thay đổi thuộc tính Name.
4. EF Core phát hiện thay đổi.
5. `SaveChanges()` lưu thay đổi xuống database.

### 5.2. AsNoTracking() là gì?

`AsNoTracking()` yêu cầu EF Core không tracking các entity được trả về từ truy vấn.

Ví dụ:

```csharp
var players = _context.Players
    .AsNoTracking()
    .ToList();
```

Ưu điểm:

- Giảm chi phí Change Tracking.
- Có thể giảm lượng memory sử dụng.
- Phù hợp với các truy vấn chỉ đọc dữ liệu.

### 5.3. Khi nào nên sử dụng?

**Nên sử dụng:**

```csharp
public List<Player> GetAll()
{
    return _context.Players
        .AsNoTracking()
        .ToList();
}
```

Vì phương thức chỉ đọc dữ liệu.

**Cân nhắc không sử dụng:**

```csharp
var player = _context.Players.First();

player.Name = "Messi";

_context.SaveChanges();
```

Vì chúng ta muốn EF Core tự động phát hiện thay đổi.

### 5.4. AsNoTracking có ngăn việc Update không?

Không hoàn toàn.

Ví dụ:

```csharp
var player = _context.Players
    .AsNoTracking()
    .First();

player.Name = "Messi";

_context.Players.Update(player);

_context.SaveChanges();
```

Database vẫn có thể được cập nhật.

Nguyên nhân là `Update()` yêu cầu EF Core tracking entity và đánh dấu trạng thái Modified.

**Lưu ý:** Update có thể đánh dấu nhiều thuộc tính là Modified, vì vậy cần sử dụng cẩn thận.

### 💡 Bài học rút ra

- GET API chỉ đọc: Ưu tiên `AsNoTracking()`.
- Đọc rồi sửa entity: Thường sử dụng Tracking.
- Không nên bật hoặc tắt tracking một cách máy móc cho mọi truy vấn.

---

## 🛠️ 6. Hands-on: Kiểm tra ChangeTracker

### 6.1. Code kiểm tra

```csharp
Console.WriteLine(
    _context.ChangeTracker.Entries().Count()
);
```

### 6.2. Kết quả thực tế

| Trường hợp              | Tracked Entities |
| ----------------------- | ---------------: |
| Có AsNoTracking()       |                0 |
| Không có AsNoTracking() |                1 |

Tại thời điểm thực hành, bảng Players có 1 record.

### 6.3. ChangeTracker.Entries().Count() đếm gì?

Câu lệnh này đếm số entity instances đang được tracking bởi DbContext hiện tại.

**Không phải tổng số records trong database.**

Ví dụ giả định:

Database có:

- 1.000 Players.
- 100 Teams.
- 500 Matches.

Nếu DbContext chỉ truy vấn và tracking 10 Players thì:

```csharp
_context.ChangeTracker.Entries().Count()
```

Kết quả có thể là:

```text
10
```

Không phải 1.600.

### 💡 Bài học rút ra

ChangeTracker chỉ quản lý những entity đang được tracking trong DbContext hiện tại.

Không tự động tracking toàn bộ database.

---

## 📚 7. Identity Resolution

### 7.1. Identity Resolution là gì?

Identity Resolution là cơ chế giúp EF Core sử dụng cùng một entity instance khi một entity có cùng Primary Key đã được tracking.

Ví dụ:

```csharp
var players1 = _context.Players
    .Take(10)
    .ToList();

var players2 = _context.Players
    .Take(10)
    .ToList();
```

Giả sử cả hai truy vấn trả về cùng 10 cầu thủ.

Kết quả:

```csharp
_context.ChangeTracker.Entries().Count();
```

Là:

```text
10
```

Không phải 20.

### 7.2. Kiểm tra bằng ReferenceEquals

```csharp
ReferenceEquals(players1[0], players2[0]);
```

Nếu cả hai phần tử tương ứng cùng một entity đang được tracking:

```text
True
```

Điều này có nghĩa chúng đang tham chiếu đến cùng một object trong memory.

### 7.3. Identity Resolution có phải SQL Cache không?

Không.

Hai truy vấn vẫn có thể thực thi SQL riêng biệt.

Identity Resolution chỉ giúp EF Core tránh tracking nhiều instances của cùng một entity trong một DbContext.

---

## 📚 8. DbContext Lifetime

Trong FootballManagement:

```csharp
builder.Services.AddDbContext<FootballDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));
```

Mặc định, `AddDbContext()` đăng ký DbContext với Scoped Lifetime.

Trong ASP.NET Core, mỗi HTTP request thông thường có một dependency injection scope riêng.

Ví dụ:

```text
HTTP Request 1
    |
    +-- FootballDbContext A

HTTP Request 2
    |
    +-- FootballDbContext B

HTTP Request 3
    |
    +-- FootballDbContext C
```

Vì vậy:

- Các request thông thường không chia sẻ cùng một DbContext.
- ChangeTracker không tự động tích lũy entity qua các request.
- Khi request kết thúc, scoped DbContext được dispose.

---

## ✅ 9. Thay đổi source code trong Day 5

### File được cập nhật

`FootballManagement.Infrastructure/Repositories/PlayerRepository.cs`

### Code sau khi tối ưu

```csharp
public List<Player> GetAll()
{
    return _context.Players
        .AsNoTracking()
        .ToList();
}
```

### Những thành phần được giữ nguyên

- `IPlayerRepository`
- `IPlayerService`
- `PlayerService`
- Dependency Injection
- Clean Architecture
- Database schema

### Kết quả kiểm tra

✅ API `GET /api/players` trả dữ liệu chính xác.

✅ Không cần tạo EF Core Migration.

✅ Không thay đổi interface hiện tại.

✅ Hoàn thành tối ưu truy vấn chỉ đọc bằng `AsNoTracking()`.

---

## 🧠 10. Câu hỏi ôn tập

### Câu 1

Sự khác biệt giữa `IQueryable` và `IEnumerable` khi truy vấn database bằng EF Core là gì?

### Câu 2

`AsEnumerable()` có lập tức tải toàn bộ records từ database vào memory không?

### Câu 3

Deferred Execution là gì? Khi nào SQL thực sự được thực thi?

### Câu 4

`ToQueryString()` có thực thi SQL xuống database không?

### Câu 5

Tại sao nên sử dụng `AsNoTracking()` trong GET API chỉ đọc?

### Câu 6

`ChangeTracker.Entries().Count()` có trả về tổng số records trong database không?

### Câu 7

Identity Resolution giúp EF Core giải quyết vấn đề gì?

### Câu 8

Tại sao không nên sử dụng `AsNoTracking()` một cách mặc định cho mọi truy vấn Update?

---

## 🎯 11. Tổng kết Day 5

### Kiến thức quan trọng nhất

1. **IQueryable:** Giúp EF Core chuyển các biểu thức LINQ được hỗ trợ thành SQL.
2. **Deferred Execution:** Truy vấn chỉ thực thi khi dữ liệu được yêu cầu.
3. **ToQueryString():** Kiểm tra SQL do EF Core tạo ra.
4. **Change Tracking:** Theo dõi trạng thái và thay đổi của entities.
5. **AsNoTracking():** Tối ưu các truy vấn chỉ đọc.
6. **Identity Resolution:** Tránh tracking nhiều instances của cùng một entity.
7. **DbContext Scoped:** Giúp quản lý vòng đời DbContext theo request thông thường.

### Thành quả thực tế

Đã tối ưu `PlayerRepository.GetAll()` bằng `AsNoTracking()` và xác nhận API vẫn hoạt động chính xác.

**Trạng thái: DAY 5 COMPLETED ✅**

---

## 🚀 DAY 6 - Dự kiến

**Chủ đề:** ASP.NET Core Error Handling & HTTP Status Codes

Nội dung dự kiến:

1. HTTP Status Codes: 200, 201, 400, 404, 500.
2. Exception Handling.
3. Global Exception Handling.
4. Xây dựng API trả lỗi nhất quán.
5. Hands-on trên FootballManagement.

**Nguyên tắc:** Giữ nguyên kiến trúc và interfaces đã triển khai. Chỉ bổ sung code sau khi kiểm tra source hiện tại.
