# Bài tập mở rộng tại chỗ

Hai bài để tự gõ lại trước buổi chấm, mỗi bài khoảng 10 phút. Code dưới đây đã được làm thử, build không cảnh báo và mọi test đều đạt. **Không commit code của bài vào `main`.**

Cách tập:

```bash
git checkout main
git checkout -b tap/mo-rong     # nhánh nháp trên máy, không push
# gõ code theo bài
dotnet test
git checkout -f main && git branch -D tap/mo-rong
```

File mới chưa `git add` thì lệnh trên không xóa. Xem bằng `git status` rồi tự xóa file của bài tập.

---

## Bài 1 (Huy) – Strategy: giảm 20% cho con giáo viên

**Đề bài.** Trẻ là con của giáo viên trong trường được giảm 20% học phí cơ bản, cộng dồn với các khoản giảm khác, tổng vẫn không quá 70% (BR09).

| File | Việc | Số dòng |
|---|---|---|
| `src/Kindergarten.Domain/Entities/ChildProfile.cs` | Thêm thuộc tính `IsTeacherChild` | 5 |
| `src/Kindergarten.Domain/Tuition/TeacherChildDiscountRule.cs` | Tạo mới | 20 |
| `src/Kindergarten.Web/Program.cs` | Đăng ký luật | 1 |
| `tests/Kindergarten.Tests/Domain/TeacherChildDiscountTests.cs` | Tạo mới, 2 test | 51 |

**Bước 1.** Trong `ChildProfile`, thêm ngay dưới `IsPolicyBeneficiary`:

```csharp
    /// <summary>
    /// Trẻ là con của giáo viên trong trường hay không.
    /// </summary>
    public bool IsTeacherChild { get; set; }
```

Chọn cách này vì ít sửa nhất: `TuitionContext` đã có sẵn `Child`, nên không phải đổi `TuitionContext` hay `TuitionService`.

**Bước 2.** Tạo `TeacherChildDiscountRule.cs`:

```csharp
/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Tuition;

/// <summary>
/// Giảm 20% học phí cơ bản cho con của giáo viên.
/// [Pattern: Strategy]
/// </summary>
public sealed class TeacherChildDiscountRule : IDiscountRule
{
    /// <inheritdoc />
    public string Name => "Con giáo viên";

    /// <inheritdoc />
    public decimal GetRate(TuitionContext context)
        => context.Child.IsTeacherChild ? 0.20m : 0m;
}
```

**Bước 3.** Trong `Program.cs`, thêm một dòng dưới hai luật đang có:

```csharp
builder.Services.AddSingleton<IDiscountRule, TeacherChildDiscountRule>();
```

**Bước 4.** Tạo `TeacherChildDiscountTests.cs`:

```csharp
/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Tuition;

namespace Kindergarten.Tests.Domain;

/// <summary>
/// Test luật giảm học phí cho con giáo viên.
/// </summary>
public sealed class TeacherChildDiscountTests
{
    private readonly TuitionFeeCalculator _calculator = new(
        [new SiblingDiscountRule(), new PolicyDiscountRule(), new TeacherChildDiscountRule()]);

    private static ChildProfile CreateTeacherChild(bool isPolicy)
    {
        var parent = new Parent("PH001", "Nguyễn Văn A", "0912345678", "Hà Nội");
        var birthday = DateOnly.FromDateTime(DateTime.Today.AddMonths(-40));
        return new ChildProfile("TR001", "An", birthday, Gender.Male, parent, isPolicy) { IsTeacherChild = true };
    }

    // Mầm, 0 ngày: 2.800.000 × 0,8 = 2.240.000
    [Fact]
    public void TeacherChild_Gets20Percent()
    {
        var context = new TuitionContext(CreateTeacherChild(isPolicy: false), Grade.Mam, DaysAttended: 0, SiblingOrder: 1);

        var result = _calculator.Calculate(context);

        Assert.Equal(0.20m, result.TotalRate);
        Assert.Equal(2_240_000m, result.Total);
    }

    // Con thứ hai 10% + chính sách 50% + con giáo viên 20% = 80%, chặn ở 70%: 2.800.000 × 0,3 = 840.000
    [Fact]
    public void TeacherChild_WithOtherDiscounts_IsCappedAt70Percent()
    {
        var context = new TuitionContext(CreateTeacherChild(isPolicy: true), Grade.Mam, DaysAttended: 0, SiblingOrder: 2);

        var result = _calculator.Calculate(context);

        Assert.Equal(3, result.Discounts.Count);
        Assert.Equal(0.70m, result.TotalRate);
        Assert.Equal(840_000m, result.Total);
    }
}
```

Chính sách 50% cộng con giáo viên 20% mới đúng bằng 70%, chưa vượt. Vì vậy test thứ hai có thêm luật con thứ hai 10% để tổng thành 80% và bị chặn.

**Vì sao không phải sửa code cũ (OCP).** `TuitionFeeCalculator` chỉ biết interface `IDiscountRule` và chạy lần lượt mọi luật được truyền vào. DI gom tất cả `IDiscountRule` đã đăng ký thành danh sách, nên luật mới tự được tính. Công thức, trần 70% và hai luật cũ giữ nguyên. Đó là tác dụng của mẫu **Strategy**. Chỗ duy nhất phải thêm ở lớp cũ là dữ liệu mới (`IsTeacherChild`), không phải sửa cách tính.

**Có thể bị hỏi thêm.** Bài này chưa lưu `IsTeacherChild` xuống database và chưa có ô chọn trên giao diện, nên chạy web sẽ chưa thấy giảm. Muốn làm đủ thì thêm cột vào `schema.sql`, `ChildDto`, `KindergartenDataMapper`, `SqliteKindergartenRepository` (kèm bước nâng cấp database cũ), tham số ở `ChildService` và ô chọn ở `Children.razor`.

---

## Bài 2 (Kha) – Observer: ghi nhật ký trẻ sốt

**Đề bài.** Mỗi khi có trẻ sốt, ghi thêm một dòng `[giờ] Trẻ X sốt Y độ` vào file `data/fever-log.txt`. Không được sửa `HealthMonitor`.

| File | Việc | Số dòng |
|---|---|---|
| `src/Kindergarten.Infrastructure/FeverLogListener.cs` | Tạo mới | 40 |
| `src/Kindergarten.Web/Program.cs` | Đăng ký và tạo listener | 7 |
| `tests/Kindergarten.Tests/Infrastructure/FeverLogListenerTests.cs` | Tạo mới, 1 test | 44 |

**Bước 1.** Tạo `FeverLogListener.cs`. Đặt ở tầng `Infrastructure` vì lớp này thực hiện thao tác ghi file:

```csharp
/*************************************************
Mã sinh viên: 202418922
Họ tên:       Phạm Nam Kha
*************************************************/

using Kindergarten.Domain.Entities;

namespace Kindergarten.Infrastructure;

/// <summary>
/// Nghe sự kiện trẻ sốt và ghi thêm một dòng vào file nhật ký.
/// [Pattern: Observer]
/// </summary>
public sealed class FeverLogListener : IDisposable
{
    private readonly Lock _lock = new();
    private readonly HealthMonitor _monitor;
    private readonly string _filePath;

    /// <summary>Bắt đầu nghe sự kiện, ghi vào file ở đường dẫn cho trước.</summary>
    public FeverLogListener(HealthMonitor monitor, string filePath)
    {
        ArgumentNullException.ThrowIfNull(monitor);
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        _monitor = monitor;
        _filePath = filePath;
        _monitor.FeverDetected += OnFeverDetected;
    }

    /// <summary>Ngừng nghe sự kiện.</summary>
    public void Dispose() => _monitor.FeverDetected -= OnFeverDetected;

    private void OnFeverDetected(object? sender, FeverDetectedEventArgs e)
    {
        var line = $"[{DateTime.Now:HH:mm}] Trẻ {e.Child.FullName} sốt {e.Check.Temperature:0.0} độ";
        lock (_lock)
            File.AppendAllText(_filePath, line + Environment.NewLine);
    }
}
```

**Bước 2.** Trong `Program.cs`, thêm `using Kindergarten.Infrastructure;` ở đầu file, rồi thêm phía trên dòng `// Các service cho giao diện`:

```csharp
// Ghi nhật ký trẻ sốt vào file cạnh database
builder.Services.AddSingleton(services => new FeverLogListener(
    services.GetRequiredService<HealthMonitor>(),
    Path.Combine(Path.GetDirectoryName(dataFile)!, "fever-log.txt")));
```

**Bước 3.** Vẫn trong `Program.cs`, trong khối `try`, ngay dưới dòng mở kho dữ liệu:

```csharp
    app.Services.GetRequiredService<FeverLogListener>(); // tạo ngay để bắt đầu nghe sự kiện
```

Cần dòng này vì singleton chỉ được tạo khi có nơi dùng tới. Không ai gọi `FeverLogListener`, nên nếu bỏ dòng này thì nó không bao giờ đăng ký nghe.

**Bước 4.** Tạo `FeverLogListenerTests.cs` (theo cấu trúc Arrange–Act–Assert):

```csharp
/*************************************************
Mã sinh viên: 202418922
Họ tên:       Phạm Nam Kha
*************************************************/

using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;
using Kindergarten.Infrastructure;

namespace Kindergarten.Tests.Infrastructure;

/// <summary>
/// Kiểm thử ghi nhật ký khi trẻ sốt qua sự kiện FeverDetected.
/// </summary>
public sealed class FeverLogListenerTests : IDisposable
{
    private readonly string _filePath = Path.GetTempFileName();

    /// <summary>Xóa file tạm sau khi chạy xong test.</summary>
    public void Dispose()
    {
        if (File.Exists(_filePath))
            File.Delete(_filePath);
    }

    [Fact]
    public void Record_Fever_WritesOneLine()
    {
        // Arrange
        var today = DateOnly.FromDateTime(DateTime.Today);
        var parent = new Parent("PH001", "Nguyễn Văn A", "0912345678", "Hà Nội");
        var child = new ChildProfile("TR001", "Minh An", today.AddMonths(-40), Gender.Male, parent);
        var monitor = new HealthMonitor();
        using var listener = new FeverLogListener(monitor, _filePath);

        // Act
        monitor.Record(child, today, 36.8, 15); // không sốt, không ghi
        monitor.Record(child, today, 38.6, 15);

        // Assert
        var line = Assert.Single(File.ReadAllLines(_filePath));
        Assert.Contains("Trẻ Minh An sốt", line);
        Assert.Contains("38", line);
    }
}
```

**Thử trên web.** Chạy chương trình, vào trang Sức khỏe, nhập 38,6 cho một trẻ rồi mở `data/fever-log.txt`.

**Vì sao không phải sửa code cũ (OCP).** `HealthMonitor` chỉ phát event `FeverDetected`, không biết ai đang nghe. Trang Sức khỏe (`Health.razor`) là một nơi nghe, `FeverLogListener` là nơi nghe thứ hai, đăng ký bằng `+=` từ bên ngoài. `HealthMonitor`, `HealthService` và `Health.razor` không đổi dòng nào. Đó là tác dụng của mẫu **Observer**.

**Có thể bị hỏi thêm.** `HealthMonitor` gọi từng handler trong `try/catch`, nên nếu ghi file lỗi (ví dụ hết quyền ghi) thì cảnh báo trên web vẫn hiện bình thường. `Dispose` hủy đăng ký bằng `-=` để đối tượng không bị giữ lại trong bộ nhớ; còn `Lock` giúp ghi file an toàn nếu nhiều giáo viên nhập phiếu sốt cùng lúc.
