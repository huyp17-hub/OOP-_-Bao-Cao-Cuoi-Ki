---
title: "BÁO CÁO ĐỒ ÁN CUỐI KỲ – LẬP TRÌNH HƯỚNG ĐỐI TƯỢNG"
subtitle: "Hệ thống quản lý nhà trẻ/mẫu giáo"
lang: vi
---

| Mã sinh viên | Họ tên | Phụ trách chính |
|---|---|---|
| 202418915 | Phạm Quốc Huy | Phân tích, Domain, Application, Infrastructure, trang Lớp học và Học phí, test, sơ đồ, báo cáo |
| 202418922 | Phạm Nam Kha | Layout, chọn vai trò, 5 trang giao diện (Trẻ & Phụ huynh, Sức khỏe, Thực đơn, Tổng quan, Phụ huynh) và nối service |

Link GitHub: <https://github.com/huyp17-hub/OOP-_-Bao-Cao-Cuoi-Ki>

\newpage

# 1. Phân tích

## 1.1. Mô tả nghiệp vụ

Nhà trường nhận trẻ từ 18 đến 71 tháng tuổi, chia thành 4 khối: Nhà trẻ, Mầm, Chồi, Lá. Hằng ngày giáo viên đo nhiệt độ và cân nặng của trẻ khi đến lớp, bếp ăn lên thực đơn 3 bữa, cuối tháng kế toán tính học phí cho từng trẻ.

Trước đây các việc này ghi sổ tay và bảng tính rời nhau nên hay gặp lỗi:

- Xếp trẻ vào lớp sai độ tuổi hoặc lớp đã quá sĩ số.
- Trẻ sốt nhưng không báo kịp cho phụ huynh.
- Món ăn có chất trẻ bị dị ứng mà bếp không biết.
- Tính sai học phí khi gia đình có nhiều con hoặc thuộc diện chính sách.

Nhóm em làm một ứng dụng web gom các việc trên vào một chỗ, các quy tắc nghiệp vụ do hệ thống tự kiểm tra.

## 1.2. Tác nhân và use case

| Tác nhân | Mô tả | Use case |
|---|---|---|
| Quản lý | Ban giám hiệu, văn phòng | UC01, UC02, UC03 |
| Giáo viên | Giáo viên phụ trách lớp | UC04, UC05 |
| Nhân viên dinh dưỡng | Bếp ăn | UC06, UC07 |
| Kế toán | Thu học phí | UC08 |
| Phụ huynh | Gia đình của trẻ | UC09 |

| Mã | Use case | Quy tắc liên quan |
|---|---|---|
| UC01 | Thêm, sửa, tìm hồ sơ trẻ | BR01 |
| UC02 | Quản lý thông tin phụ huynh | BR08 |
| UC03 | Tạo lớp và xếp trẻ vào lớp | BR01–BR03 |
| UC04 | Ghi nhận kiểm tra sức khỏe hằng ngày | BR05 |
| UC05 | Cảnh báo khi trẻ sốt | BR04 |
| UC06 | Lập thực đơn theo ngày | BR06 |
| UC07 | Kiểm tra dị ứng của thực đơn với một lớp | BR06 |
| UC08 | Tính và thu học phí tháng | BR07–BR10 |
| UC09 | Phụ huynh xem thông tin của con | |

Phân công use case:

| Thành viên | Use case | Phần việc |
|---|---|---|
| Phạm Quốc Huy | UC03, UC08 | Giao diện và nghiệp vụ; đồng thời làm phần nghiệp vụ và lưu trữ phía sau của mọi use case |
| Phạm Nam Kha | UC01, UC02, UC04, UC05, UC06, UC07, UC09 | Giao diện và nối với service |

![Sơ đồ use case](../diagrams/usecase.png){width=85%}

## 1.3. Đặc tả use case chính

### UC03 – Xếp lớp

| Mục | Nội dung |
|---|---|
| Tác nhân | Quản lý |
| Điều kiện trước | Đã có hồ sơ trẻ chưa thuộc lớp nào và đã có lớp |
| Điều kiện sau | Trẻ thuộc lớp đã chọn, sĩ số lớp tăng 1, dữ liệu được lưu |

Luồng chính:

1. Quản lý mở trang Lớp học, bấm "Xếp trẻ vào lớp".
2. Hệ thống hiện danh sách trẻ chưa có lớp, kèm tuổi theo tháng và khối phù hợp.
3. Quản lý chọn một trẻ.
4. Hệ thống hiện các lớp đúng khối tuổi của trẻ và còn chỗ.
5. Quản lý chọn lớp và bấm "Xếp lớp".
6. Hệ thống kiểm tra BR01–BR03, xếp trẻ vào lớp, lưu dữ liệu và báo thành công.

Luồng ngoại lệ:

- 6a. Trẻ đã có lớp: báo lỗi `[BR03]`, không xếp.
- 6b. Tuổi của trẻ không thuộc khối của lớp: báo lỗi `[BR03]`, không xếp.
- 6c. Lớp đã đủ sĩ số: báo lỗi `[BR02]`, không xếp.
- 4a. Không có lớp phù hợp còn chỗ: hệ thống báo "Không có lớp phù hợp còn chỗ".

### UC04 – Kiểm tra sức khỏe hằng ngày (kèm UC05)

| Mục | Nội dung |
|---|---|
| Tác nhân | Giáo viên |
| Điều kiện trước | Lớp đã có trẻ |
| Điều kiện sau | Có phiếu kiểm tra sức khỏe của trẻ trong ngày; nếu trẻ sốt thì có cảnh báo |

Luồng chính:

1. Giáo viên mở trang Sức khỏe, chọn lớp và ngày.
2. Hệ thống hiện danh sách trẻ trong lớp, kèm phiếu đã nhập (nếu có).
3. Giáo viên nhập nhiệt độ, cân nặng, ghi chú cho một trẻ và bấm Lưu.
4. Hệ thống kiểm tra BR05, tạo phiếu, xếp loại theo BR04 và lưu.
5. Nếu trẻ sốt hoặc cần đón về, hệ thống phát sự kiện cảnh báo (UC05): dòng của trẻ được tô màu và tên trẻ hiện ở khung cảnh báo phía trên bảng.

Luồng ngoại lệ:

- 3a. Chưa nhập nhiệt độ hoặc cân nặng: nhắc nhập, không lưu.
- 4a. Nhiệt độ ngoài 34–43°C hoặc cân nặng không thuộc (0; 50] kg: báo lỗi `[BR05]`, không lưu.

### UC08 – Tính học phí

| Mục | Nội dung |
|---|---|
| Tác nhân | Kế toán |
| Điều kiện trước | Trẻ có hồ sơ; có phiếu sức khỏe trong tháng để đếm ngày đi học |
| Điều kiện sau | Kế toán biết học phí của từng trẻ và tổng thu của trường |

Luồng chính:

1. Kế toán mở trang Học phí, chọn tháng và năm.
2. Hệ thống đếm số ngày đi học của từng trẻ (số ngày có phiếu sức khỏe trong tháng).
3. Hệ thống xác định khối (theo lớp, hoặc theo tuổi nếu chưa có lớp), thứ tự con trong gia đình và diện chính sách.
4. Hệ thống tính học phí theo BR07–BR09 và hiện bảng, dòng cuối là tổng thu.
5. Kế toán bấm vào một trẻ để xem chi tiết: học phí cơ bản, từng khoản giảm, tiền ăn, tổng tiền.
6. Kế toán bấm "Thu tiền", hệ thống lập hóa đơn và đánh dấu đã nộp.

Luồng ngoại lệ:

- 3a. Trẻ chưa có lớp và tuổi nằm ngoài 18–71 tháng: dòng đó báo lỗi `[BR01]`, các trẻ khác vẫn tính bình thường.
- 6a. Học phí tháng đó đã thu (ví dụ thu ở một trình duyệt khác): báo lỗi `[BR10]`, không thu lần hai.

## 1.4. Thực thể

| Thực thể | Thuộc tính chính | Quan hệ |
|---|---|---|
| `Person` (trừu tượng) | Mã, họ tên | Lớp cha của `Parent`, `ChildProfile` và `Teacher` |
| `Parent` | Số điện thoại (10 số, bắt đầu bằng 0), địa chỉ | Có nhiều `ChildProfile` |
| `ChildProfile` | Ngày sinh, giới tính, diện chính sách, chất dị ứng, mã lớp | Thuộc một `Parent`, thuộc tối đa một lớp |
| `KindergartenClass` | Mã, tên, khối, giáo viên, sức chứa | Có nhiều `ChildProfile`, có tối đa một `Teacher` chủ nhiệm |
| `DailyHealthCheck` | Mã trẻ, ngày, nhiệt độ, cân nặng, ghi chú, tình trạng | Thuộc một trẻ |
| `NutritionMenu` | Ngày, các món theo bữa | Có nhiều `Dish` |
| `Dish` | Tên, năng lượng (kcal), các chất gây dị ứng | Thuộc một bữa của thực đơn |
| `Teacher` | Trình độ, số điện thoại | Kế thừa `Person`, chủ nhiệm nhiều `KindergartenClass` |
| `Address` | Địa chỉ chi tiết, tỉnh/thành phố | Value object, thuộc `Parent` |
| `AttendanceRecord` | Mã trẻ, ngày, có mặt/vắng, lý do | Thuộc một trẻ |
| `TuitionInvoice` | Mã trẻ, tháng, bảng tính, đã thu hay chưa | Thuộc một trẻ, gồm một `TuitionBreakdown` |

Các lớp còn lại mang dữ liệu nghiệp vụ: `AllergyWarning` (cảnh báo dị ứng), `FeverDetectedEventArgs` (dữ liệu sự kiện sốt), `TuitionContext` (đầu vào tính học phí), `TuitionBreakdown` (bảng tính). Tổng cộng 15 lớp.

Điểm danh chỉ để theo dõi có mặt/vắng. Số ngày tính tiền ăn vẫn đếm theo phiếu sức khỏe (BR07).

## 1.5. Quy tắc nghiệp vụ

| Mã | Quy tắc |
|---|---|
| BR01 | Khối theo tuổi (tháng): Nhà trẻ 18–35, Mầm 36–47, Chồi 48–59, Lá 60–71. Ngoài khoảng 18–71 thì không xếp lớp được |
| BR02 | Sĩ số tối đa: Nhà trẻ 20, Mầm 25, Chồi 30, Lá 35. Mỗi trẻ chỉ thuộc một lớp |
| BR03 | Không xếp trẻ vào lớp sai khối hoặc lớp đã đủ sĩ số |
| BR04 | Nhiệt độ ≥ 37,5°C là sốt (báo phụ huynh); ≥ 38,5°C yêu cầu đón về |
| BR05 | Nhiệt độ hợp lệ 34–43°C; cân nặng > 0 và ≤ 50 kg |
| BR06 | Mỗi ngày 3 bữa (sáng, trưa, xế). Một bữa không có hai món trùng tên. Món chứa chất trẻ dị ứng phải được cảnh báo |
| BR07 | Học phí tháng = học phí cơ bản theo khối + 35.000đ × số ngày đi học |
| BR08 | Con thứ hai trở đi trong gia đình (xếp theo ngày sinh): giảm 10% học phí cơ bản |
| BR09 | Diện chính sách: giảm 50% học phí cơ bản. Các khoản giảm cộng dồn, tối đa 70%, không giảm tiền ăn |
| BR10 | Học phí mỗi tháng của một trẻ chỉ thu một lần. Đã thu thì giữ nguyên số tiền trên hóa đơn |

Học phí cơ bản: Nhà trẻ 3.000.000đ, Mầm 2.800.000đ, Chồi 2.600.000đ, Lá 2.500.000đ.

\newpage

# 2. Thiết kế

## 2.1. Kiến trúc 4 tầng

![Sơ đồ tầng](../diagrams/layers.png){width=80%}

| Tầng | Nội dung | Phụ thuộc vào |
|---|---|---|
| Domain | Entity, quy tắc BR01–BR10, ngoại lệ nghiệp vụ | Không phụ thuộc tầng nào |
| Application | 7 service, interface `IKindergartenRepository` | Domain |
| Infrastructure | Lưu dữ liệu bằng SQLite và JSON, dữ liệu mẫu | Application, Domain |
| Web | Trang Blazor, `RoleState`, đăng ký DI | Application (và Infrastructure chỉ để đăng ký DI) |

Lý do chọn cách chia này:

- Quy tắc nghiệp vụ nằm hết ở Domain nên test được mà không cần giao diện hay database. 98 test của nhóm chạy trong khoảng 2 giây.
- Application chỉ biết interface `IKindergartenRepository`, không biết dữ liệu lưu ở đâu. Giữa chừng nhóm em đổi từ file JSON sang SQLite mà không sửa service hay trang nào, chỉ đổi một dòng đăng ký trong `Program.cs`.
- Trang `.razor` chỉ gọi service. Khi Kha nối giao diện, các lỗi tính sai trước đó (giảm cả tiền ăn, cho nhập 50°C) tự hết vì phần tính đã nằm ở Domain.

## 2.2. Sơ đồ lớp

Sơ đồ lớp tầng Domain:

![Sơ đồ lớp Domain](../diagrams/class-domain.png)

Sơ đồ tổng quan các tầng:

![Sơ đồ lớp tổng quan](../diagrams/class-overview.png)

Sơ đồ database SQLite:

![Sơ đồ database](../diagrams/database.png){width=80%}

## 2.3. Sơ đồ tuần tự

Xếp trẻ vào lớp (UC03), Huy phụ trách:

![Tuần tự xếp lớp](../diagrams/seq-enroll.png)

Kiểm tra sức khỏe và cảnh báo sốt (UC04–UC05), có event, Kha phụ trách:

![Tuần tự kiểm tra sức khỏe](../diagrams/seq-health.png)

Tính học phí (UC08), có Strategy, Huy phụ trách:

![Tuần tự tính học phí](../diagrams/seq-tuition.png)

## 2.4. Mẫu thiết kế

| Mẫu | Người phụ trách | Ở đâu |
|---|---|---|
| Strategy | Huy | `IDiscountRule` và các luật giảm học phí |
| Repository | Huy | `IKindergartenRepository` và ba lớp cài đặt |
| Observer | Kha (phía nghe, `Health.razor`), Huy (phía phát, `HealthMonitor`) | Event `FeverDetected` |
| Facade | Kha (phía gọi, các trang), Huy (các service) | 7 service ở Application |

### Strategy – các luật giảm học phí

Vấn đề: học phí có nhiều kiểu giảm (con thứ hai, diện chính sách), sau này có thể thêm kiểu mới. Nếu viết bằng `if/else` trong một hàm thì mỗi lần thêm luật phải sửa hàm đó.

Cách làm: mỗi luật là một lớp cài đặt `IDiscountRule`. `TuitionFeeCalculator` nhận danh sách luật qua constructor và chạy lần lượt.

```csharp
public interface IDiscountRule
{
    string Name { get; }
    decimal GetRate(TuitionContext context);
}

public sealed class SiblingDiscountRule : IDiscountRule
{
    public string Name => "Con thứ hai trở đi";

    public decimal GetRate(TuitionContext context)
        => context.SiblingOrder >= 2 ? 0.10m : 0m;
}
```

```csharp
foreach (var rule in _rules)
{
    var rate = rule.GetRate(context);
    if (rate > 0)
    {
        discounts.Add(new DiscountLine(rule.Name, rate, baseFee * rate));
        totalRate += rate;
    }
}

// Tổng giảm tối đa 70% (BR09)
if (totalRate > 0.70m)
    totalRate = 0.70m;
```

Các luật được đăng ký trong `Program.cs`. Muốn thêm luật mới chỉ cần viết lớp mới và thêm một dòng:

```csharp
builder.Services.AddSingleton<IDiscountRule, SiblingDiscountRule>();
builder.Services.AddSingleton<IDiscountRule, PolicyDiscountRule>();
```

### Observer – cảnh báo trẻ sốt

Vấn đề: khi ghi phiếu sức khỏe có sốt, nhiều nơi cần biết (trang Sức khỏe đang mở, sau này có thể là gửi tin cho phụ huynh). Nơi ghi phiếu không nên phải biết hết những nơi đó.

Cách làm: `HealthMonitor` có event `FeverDetected`. Nơi nào cần thì đăng ký. Mỗi handler được gọi riêng trong `try/catch` để một handler lỗi không chặn các handler khác.

```csharp
public DailyHealthCheck Record(ChildProfile child, DateOnly date,
    double temperature, double weight, string? note = null)
{
    var check = new DailyHealthCheck(child.Id, date, temperature, weight, note);

    if (check.Status != HealthStatus.Normal)
        OnFeverDetected(new FeverDetectedEventArgs(child, check, check.Status));

    return check;
}
```

Trang Sức khỏe đăng ký trong `OnInitialized` và hủy trong `Dispose`. Vì service dùng chung cho mọi người dùng, event có thể đến từ phiên khác, nên phần xử lý được đưa về luồng giao diện của trang bằng `InvokeAsync`.

### Repository – kho dữ liệu

Vấn đề: service cần đọc, ghi dữ liệu nhưng không nên phụ thuộc cách lưu cụ thể.

Cách làm: interface `IKindergartenRepository` đặt ở Application. Infrastructure có `InMemoryKindergartenRepository` (lớp cha), `JsonKindergartenRepository` và `SqliteKindergartenRepository` kế thừa lớp cha và chỉ cài đặt phần đọc, ghi. Test service dùng bản trong bộ nhớ, chương trình thật dùng SQLite.

### Facade – các service

Vấn đề: một thao tác trên giao diện, ví dụ xếp lớp, cần nhiều bước: tìm trẻ, tìm lớp, kiểm tra quy tắc, lưu.

Cách làm: mỗi nhóm chức năng có một service. Trang chỉ gọi một hàm:

```csharp
public void Enroll(string childId, string classId)
{
    var child = _repository.FindChild(childId);
    _repository.FindClass(classId).Enroll(child, DateOnly.FromDateTime(DateTime.Today));
    _repository.Save();
}
```

### Đánh giá hiệu quả

| Mẫu | Đã giúp được gì | Phải sửa gì ở code cũ |
|---|---|---|
| Strategy | Thêm luật giảm 20% cho con giáo viên (bài tập 1 trong `docs/mo-rong.md`) | Không sửa `TuitionFeeCalculator` và hai luật cũ, chỉ thêm một thuộc tính ở `ChildProfile` và một dòng đăng ký |
| Observer | Ghi nhật ký trẻ sốt ra file (bài tập 2 trong `docs/mo-rong.md`) | Không sửa `HealthMonitor`, `HealthService`, `Health.razor`, chỉ đăng ký thêm trong `Program.cs` |
| Repository | Đổi cách lưu từ JSON sang SQLite | Không sửa service và trang, chỉ đổi một dòng đăng ký |
| Facade | Trang chỉ gọi một hàm cho mỗi thao tác, quy tắc không bị viết lại ở giao diện | – |

Mẫu không giúp được mọi trường hợp: khi thêm loại dữ liệu mới (giáo viên, điểm danh, hóa đơn), nhóm vẫn phải bổ sung `IKindergartenRepository`, các lớp cài đặt và cấu trúc database.

\newpage

# 3. Nguyên lý OOP và ứng dụng

## 3.1. Đóng gói

Dữ liệu của đối tượng chỉ được sửa qua phương thức có kiểm tra. Ví dụ `Person.FullName` không cho gán chuỗi rỗng, `ChildProfile.ClassId` chỉ có `internal set` nên chỉ `KindergartenClass` trong Domain mới đổi được, danh sách trẻ trong lớp chỉ trả ra dạng `IReadOnlyList`:

```csharp
public string FullName
{
    get => _fullName;
    set
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Họ tên không được để trống.", nameof(value));
        _fullName = value.Trim();
    }
}
```

Muốn thêm trẻ vào lớp thì bắt buộc gọi `KindergartenClass.Enroll`, hàm này kiểm tra đủ BR01–BR03 trước khi thêm. Không có cách nào thêm trẻ vào lớp mà bỏ qua kiểm tra.

## 3.2. Kế thừa

`Parent`, `ChildProfile` và `Teacher` cùng kế thừa `Person` để dùng chung mã và họ tên. Các ngoại lệ nghiệp vụ (`ClassFullException`, `InvalidAgeForClassException`, `DuplicateDishException`...) kế thừa `DomainException`, nên ở giao diện chỉ cần bắt `DomainException` là bắt được tất cả. `SqliteKindergartenRepository` và `JsonKindergartenRepository` kế thừa `InMemoryKindergartenRepository`, chỉ viết lại phần lưu.

## 3.3. Đa hình

`Person.GetInfo()` là phương thức trừu tượng, mỗi lớp con trả về thông tin khác nhau; `ToString()` ở lớp cha gọi `GetInfo()`:

```csharp
// Parent
public override string GetInfo() => $"{FullName} - SĐT: {Phone}";
// ChildProfile
public override string GetInfo() => $"{FullName} - {DateOfBirth:dd/MM/yyyy} - {Gender}";
// Teacher
public override string GetInfo() => $"{FullName} - {Qualification} - SĐT: {PhoneNumber}";
```

`TuitionFeeCalculator` gọi `rule.GetRate(context)` trên từng `IDiscountRule` mà không cần biết đó là luật nào. `InMemoryKindergartenRepository.Save()` là phương thức `virtual`, bản SQLite và bản JSON ghi theo cách riêng.

## 3.4. Trừu tượng

`Person` là lớp trừu tượng, không tạo trực tiếp được. `IDiscountRule` và `IKindergartenRepository` là interface: nơi dùng chỉ biết "luật giảm cho ra tỷ lệ" và "kho có thể tìm, thêm, lưu", không cần biết chi tiết bên trong.

## 3.5. SOLID

| Nguyên lý | Ví dụ trong code |
|---|---|
| S – Đơn trách nhiệm | `DailyHealthCheck` chỉ kiểm tra và xếp loại phiếu; `HealthMonitor` chỉ phát cảnh báo; `HealthService` chỉ điều phối và lưu. `GradeRules` chỉ giữ bảng khối tuổi, sĩ số, học phí |
| O – Mở để mở rộng, đóng để sửa đổi | Thêm luật giảm học phí bằng lớp mới cài `IDiscountRule`, không sửa `TuitionFeeCalculator` |
| L – Thay thế Liskov | Ở mọi chỗ dùng `IKindergartenRepository`, thay bản trong bộ nhớ, JSON hay SQLite đều chạy đúng. Test service dùng bản trong bộ nhớ, web dùng bản SQLite |
| I – Tách interface | `IDiscountRule` chỉ có `Name` và `GetRate`. Trang giao diện không phụ thuộc repository mà chỉ phụ thuộc service nó cần |
| D – Đảo ngược phụ thuộc | Service ở Application phụ thuộc interface `IKindergartenRepository`; Infrastructure cài đặt interface đó. `TuitionFeeCalculator` nhận `IEnumerable<IDiscountRule>` qua constructor, do DI trong `Program.cs` truyền vào |

\newpage

# 4. Đóng gói chương trình và kiểm thử

## 4.1. Tổ chức mã nguồn

```
src/Kindergarten.Domain/           Entities, Enums, Exceptions, Rules, Tuition
src/Kindergarten.Application/      Abstractions (IKindergartenRepository), Services
src/Kindergarten.Infrastructure/   Persistence: InMemory, Json, Sqlite, Dto, SeedData
src/Kindergarten.Web/              Components (Layout, Pages), Services (RoleState), Program.cs
tests/Kindergarten.Tests/          Domain, Application, Infrastructure
docs/                              Phân tích, sơ đồ, kiểm thử, ảnh, báo cáo
```

Mỗi file một kiểu, tên file trùng tên kiểu, namespace theo thư mục. Mọi file `.cs` và `.razor` có header mã sinh viên, họ tên. Lớp và thành viên public có comment `///` tiếng Việt. Các project bật `Nullable` và coi cảnh báo là lỗi, build hiện có 0 cảnh báo.

## 4.2. Dữ liệu

Dữ liệu lưu trong file SQLite `data/kindergarten.db` (đường dẫn cấu hình ở `appsettings.json`). Có 12 bảng: Parents, Children, ChildAllergies, Teachers, Classes, HealthChecks, Attendance, Invoices, InvoiceDiscounts, Menus, Dishes, DishAllergens (xem sơ đồ database ở mục 2.2). Mỗi lần lưu, chương trình ghi lại toàn bộ trong một transaction. Lần chạy đầu, nếu chưa có file thì nạp dữ liệu mẫu: 4 phụ huynh, 10 trẻ, 5 giáo viên, 4 lớp, phiếu sức khỏe 10 ngày gần nhất của 5 trẻ, điểm danh hôm nay và thực đơn. Database của bản trước (8 bảng) được tự nâng cấp khi mở, dữ liệu cũ giữ nguyên.

## 4.3. Test tự động

Nhóm em dùng xUnit, hiện có **98 test, tất cả đạt**.

| Lớp test | Số test | Nội dung |
|---|---|---|
| `PersonTests` | 12 | Tạo người hợp lệ, tên rỗng, số điện thoại sai, ngày sinh tương lai, quan hệ cha mẹ – con, tuổi theo tháng, dị ứng không trùng, thứ tự con |
| `GradeAndClassTests` | 18 | Biên khối tuổi 17/18/35/36/71/72 tháng, xếp lớp đúng, sai khối, đủ sĩ số, trẻ đã có lớp, gỡ rồi xếp lại |
| `HealthTests` | 10 | Biên 37,4/37,5/38,4/38,5°C, nhiệt độ và cân nặng sai, event chỉ phát khi sốt, handler lỗi không chặn handler khác |
| `MenuTests` | 6 | Thêm món, trùng tên cùng bữa, cảnh báo dị ứng |
| `TuitionTests` | 6 | Các trường hợp học phí tính tay, giảm cộng dồn, trần 70%, không giảm tiền ăn |
| `SchoolRecordTests` | 11 | Giáo viên, địa chỉ, điểm danh, hóa đơn không thu hai lần (BR10) |
| `ServiceTests` | 19 | Các service ở Application với kho trong bộ nhớ |
| `JsonRepositoryTests` | 7 | Lưu rồi đọc lại bằng file JSON |
| `SqliteRepositoryTests` | 9 | Lưu rồi đọc lại bằng SQLite, nâng cấp database bản cũ |

Chia theo người viết:

| Thành viên | Số test | Phạm vi |
|---|---|---|
| Phạm Quốc Huy | 98 | Toàn bộ các lớp test ở bảng trên |
| Phạm Nam Kha | 0 | Chưa có, phần test cho `MenuService`, `HealthService` và `RoleState` đang chờ bổ sung |

Các test học phí đều tính tay trước rồi mới so, ví dụ:

```csharp
// Mầm, 22 ngày, con thứ 2 → giảm 10%
// 2.800.000 × 0,9 + 35.000 × 22 = 2.520.000 + 770.000 = 3.290.000
[Fact]
public void Mam_22Days_Sibling2_Total3_290_000()
```

Kết quả chạy `dotnet test --logger "console;verbosity=normal"` lưu ở `docs/test-output.txt`.

**Thử cố tình làm sai quy tắc** (ngày 14/12, khi có 81 test). Em đổi mức sốt trong `DailyHealthCheck` từ `>= 37.5` thành `>= 38.0` (sai BR04) rồi chạy test: test `HealthTests.Temperature_37_5_IsFever` báo không đạt, 80 test còn lại đạt. Như vậy bộ test phát hiện được lỗi này. Sau đó em trả code về như cũ, chạy lại thì 81/81 đạt; bản sửa sai không commit.

## 4.4. Kiểm thử trên giao diện

Nhóm chạy web với database mới và thử lần lượt UC01–UC09, gồm cả các trường hợp nhập sai. Các thao tác được chạy bằng script Playwright điều khiển trình duyệt Edge. Kết quả: **19/19 bước đạt**. Ngày 21/12 nhóm thử thêm 8 bước cho phần giáo viên, điểm danh, thu học phí và nâng cấp database, cả 8 bước đều đạt. Chi tiết từng bước ở `docs/manual-test.md`. Một số bước tiêu biểu:

| Use case | Thao tác | Kết quả |
|---|---|---|
| UC01 | Lưu hồ sơ khi bỏ trống họ tên | "Họ tên không được để trống." |
| UC02 | Thêm phụ huynh với SĐT "12345" | "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0." |
| UC03 | Xếp trẻ 36 tháng vào lớp Lá 1 | "[BR03] Trẻ Lê Minh Khang không đúng khối tuổi của lớp Lá 1." |
| UC04 | Nhập nhiệt độ 50°C | "[BR05] Nhiệt độ 50°C nằm ngoài khoảng hợp lệ 34–43°C." |
| UC05 | Nhập 38,6°C | Hiện cảnh báo "Cần đón về", dòng tô đỏ |
| UC06 | Thêm món trùng tên trong bữa Sáng | "[BR06] Bữa Sáng đã có món Cháo thịt băm." |
| UC07 | Thêm "Tôm rim" (có tôm), chọn lớp Lá 1 | Cảnh báo trẻ TR001 dị ứng tôm |

Khi kiểm thử, nhóm phát hiện và sửa 3 lỗi: thông báo lỗi có đuôi "(Parameter 'value')"; mở trang Sức khỏe ở hai trình duyệt thì cảnh báo sốt chạy sai luồng; bấm Lưu khi chưa nhập vẫn lưu phiếu với số mặc định.

## 4.5. Cài đặt và chạy

Cần .NET 10 SDK.

```bash
git clone https://github.com/huyp17-hub/OOP-_-Bao-Cao-Cuoi-Ki.git
cd OOP-_-Bao-Cao-Cuoi-Ki
dotnet build
dotnet test
dotnet run --project src/Kindergarten.Web
```

Mở trình duyệt ở địa chỉ hiện ra (mặc định `http://localhost:5194`), chọn vai trò để bắt đầu. Xóa thư mục `data/` để quay về dữ liệu mẫu.

**Bản đóng gói.** Máy Windows 64-bit không cần cài .NET: giải nén `KindergartenApp_win-x64.zip`, chạy `Kindergarten.Web.exe` rồi mở `http://localhost:5000`. Database tự tạo ở `data/kindergarten.db` cạnh file exe.

Bản này tạo bằng script `publish.ps1` (hoặc `publish.sh`), gộp chương trình và .NET vào một file exe; thư mục `wwwroot`, `appsettings.json` và thư viện SQLite nằm cạnh file đó. Đường dẫn trong `appsettings.json` là đường dẫn tương đối, tính từ thư mục chứa exe. Nhóm đã chép sang thư mục khác, mở từ một thư mục khác nữa và chương trình vẫn chạy đúng. Nếu không mở được database, chương trình ghi lỗi kèm đường dẫn file rồi thoát.

\newpage

# 5. Công cụ

## 5.1. Lịch sử git

Tính đến 21/12/2026, nhánh `main` có 50 commit (theo `git shortlog -sn`): Huy 40, Kha 10. Mỗi người làm trên nhánh riêng (`feature/layout-role-selection`, `feature/pages-ui-draft`, `feature/database`, `feature/noi-service`) rồi gộp lại. Hai người trao đổi việc cần làm và câu hỏi qua file `TRAO_DOI.md` trong repo.

```
* 46213a8 test: kiểm thử thủ công UC01-UC09, kết quả test và ảnh chụp
* 80c9d10 chore: thêm header sinh viên cho các file mẫu
* 24e8e57 fix(web): thông báo lỗi không còn đuôi (Parameter ...)
* 7b6a936 fix(web): cảnh báo sốt khi mở nhiều phiên, ô sức khỏe để trống, ...
*   0ffb63c Merge branch 'main' vào feature/database
|\
| * c3ddbe0 docs: cập nhật trao đổi
* |   d981bb4 Merge branch 'feature/noi-service': nối service cho 5 trang
|\ \
| * | ad5ccea feat(web): noi service thuc cho cac trang va tach UserRole
| |/
* | 4f3d837 feat(web): trang tính học phí
* | a1f216e feat(web): trang lớp học và xếp lớp
* | 024f893 feat(infrastructure): lưu dữ liệu bằng database SQLite
|/
* a533792 docs: thêm file trao đổi công việc giữa hai người
*   ac8f76a Merge branch 'feature/pages-ui-draft': giao diện chọn vai trò ...
```

Nhận xét: phần Domain được làm trước và có test ngay, nên khi làm giao diện và đổi cách lưu dữ liệu, chỉ cần chạy lại test là biết có làm hỏng gì không. Chỗ chưa tốt: lúc đầu giao diện dùng dữ liệu giả và tự tính học phí trong trang, dẫn tới vài lỗi nghiệp vụ; sau khi nối với service thì các lỗi đó hết. Một vài commit đầu của nhóm chưa theo đúng quy ước đặt tên.

## 5.2. Sử dụng AI

Nhóm ghi lại việc dùng AI trong `AI_USAGE.md`. Tóm tắt:

- Hỏi cách viết regex kiểm tra số điện thoại, tự viết phần còn lại.
- Hỏi cách thiết kế `RoleState` và bố cục MudBlazor cho các trang, tự kiểm thử và sửa lỗi thuộc tính.
- Dùng Claude Code để viết repository, service, trang Lớp học, Học phí, nối service cho các trang, sơ đồ và kịch bản kiểm thử.
- Dùng Claude Code để sửa đường dẫn và đóng gói exe, thêm giáo viên, điểm danh, hóa đơn học phí, soạn bài tập mở rộng và cập nhật báo cáo.

Mọi phần AI viết đều được nhóm chạy build, chạy test và thử trên trình duyệt trước khi commit. Khi kiểm thử, nhóm vẫn phát hiện lỗi trong code do AI viết (ví dụ cảnh báo sốt chạy sai luồng khi mở hai trình duyệt), nên không thể dùng mà không kiểm tra.

\newpage

# 6. Giao diện

![Chọn vai trò](../screenshots/01-chon-vai-tro.png){width=90%}

![Hồ sơ trẻ, tìm kiếm](../screenshots/02-tre-tim-kiem.png){width=90%}

![Quản lý phụ huynh](../screenshots/03-phu-huynh.png){width=90%}

![Báo lỗi xếp lớp sai khối](../screenshots/04-loi-xep-lop.png){width=90%}

![Lớp học](../screenshots/05-lop-hoc.png){width=90%}

![Cảnh báo sốt](../screenshots/06-canh-bao-sot.png){width=90%}

![Thực đơn và cảnh báo dị ứng](../screenshots/07-thuc-don-di-ung.png){width=90%}

![Học phí tháng](../screenshots/08-hoc-phi.png){width=90%}

![Cổng thông tin phụ huynh](../screenshots/09-cong-phu-huynh.png){width=90%}

![Trang tổng quan](../screenshots/10-tong-quan.png){width=90%}

# 7. Kết luận

## 7.1. Kết quả

- Làm đủ 9 use case UC01–UC09 trên giao diện web, 5 vai trò với menu riêng.
- Toàn bộ 10 quy tắc BR01–BR10 nằm ở Domain và có test, 98 test đều đạt.
- Đóng gói được thành bản chạy trên máy Windows không cần cài .NET.
- Áp dụng 4 mẫu thiết kế: Strategy, Observer, Repository, Facade.
- Dữ liệu lưu bằng SQLite, đổi cách lưu không phải sửa service.

## 7.2. Hạn chế

- Chưa có đăng nhập thật, ai cũng chọn được mọi vai trò. Phụ huynh xem được thông tin con của phụ huynh khác.
- Điểm danh và phiếu sức khỏe nhập riêng, hệ thống chưa kiểm tra hai bên có khớp nhau không. Học phí chưa hoàn lại hay sửa được sau khi thu.
- Cảnh báo sốt chỉ hiện trên web, chưa gửi tin nhắn hay email cho phụ huynh.
- Mỗi lần lưu ghi lại toàn bộ database, chỉ phù hợp với trường quy mô nhỏ.
- Chưa có test tự động cho giao diện; phần giao diện mới được kiểm thử theo kịch bản.

## 7.3. Hướng phát triển

- Thêm đăng nhập và phân quyền theo tài khoản, phụ huynh chỉ xem được con mình.
- Thêm một handler cho event `FeverDetected` để gửi SMS hoặc email, không phải sửa `HealthMonitor`.
- Lưu từng thay đổi thay vì ghi lại toàn bộ, hoặc chuyển sang Entity Framework Core.
- Thêm báo cáo theo tháng: biểu đồ cân nặng, số ngày nghỉ, tổng thu học phí.
