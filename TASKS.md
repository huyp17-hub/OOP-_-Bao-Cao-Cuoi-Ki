# Task từng ngày – Hệ thống quản lý nhà trẻ/mẫu giáo

Repo: https://github.com/huyp17-hub/OOP-_-Bao-Cao-Cuoi-Ki · Hạn nộp: **thứ Năm 17/12/2026**\
Thư mục trên máy: `D:\lthdt\CK1` · .NET 10 · Blazor Server + MudBlazor · xUnit

Cách dùng: mỗi ngày làm hết các task của ngày đó theo thứ tự. Mỗi task có phần **Xong khi** và **Commit**. Nếu giao cho Claude Code thì gõ: `Đọc TASKS.md và làm Ngày 1`. Tài liệu nghiệp vụ gốc nằm ở `docs/analysis.md`.

**Hiện trạng (8/12):** đã có solution 4 tầng, MudBlazor đã gắn vào project Web, có `docs/analysis.md` và sơ đồ use case dạng `.puml`. Chưa có code Domain, Application, Infrastructure, chưa có test thật.

---

## 0. Quy tắc chung

### Code
- Mọi file `.cs` mở đầu bằng:
  ```csharp
  /*************************************************
  Mã sinh viên: 202418915
  Họ tên:       Phạm Quốc Huy
  *************************************************/
  ```
  File `.razor` ghi tương tự trong `@* ... *@` ở dòng đầu.
- Bật `<Nullable>enable</Nullable>` và `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` cho mọi project. Build phải 0 warning.
- Lớp, interface và thành viên public có comment `///` tiếng Việt. Chỗ nào áp dụng mẫu thiết kế thì ghi `[Pattern: ...]` trong comment của lớp.
- Một file một kiểu, tên file trùng tên kiểu, namespace theo thư mục. Lớp không cần kế thừa thì để `sealed`.
- Quy tắc nghiệp vụ **chỉ** nằm ở Domain. Trang `.razor` chỉ gọi service của Application.
- Lỗi vi phạm nghiệp vụ ném ngoại lệ kế thừa `DomainException`, thông báo bằng tiếng Việt và có mã quy tắc, ví dụ: `"[BR02] Lớp Mầm 1 đã đủ 25 trẻ."`

### Git
- Mỗi task xong: `dotnet build` và `dotnet test` đều phải đạt, rồi mới commit với nội dung đã ghi trong task. Cuối ngày `git push`.
- Không commit `bin/`, `obj/`, `data/*.json` sinh ra lúc chạy (thêm vào `.gitignore`). Không `push --force`. Không tải file qua giao diện web của GitHub.
- Có dùng AI thì ghi thêm một dòng vào `AI_USAGE.md` (ngày, đã hỏi gì, AI gợi ý gì, mình đã kiểm tra và sửa gì).

### Cuối mỗi ngày
Báo lại: đã làm task nào, kết quả `dotnet test` (số test đạt), danh sách commit trong ngày (`git log --oneline`), còn vướng gì.

---

## 1. Quy tắc nghiệp vụ (tham chiếu)

| Mã | Quy tắc |
|---|---|
| BR01 | Khối theo tuổi (tháng): Nhà trẻ 18–35, Mầm 36–47, Chồi 48–59, Lá 60–71. Ngoài khoảng 18–71 thì không xếp lớp được |
| BR02 | Sĩ số tối đa: Nhà trẻ 20, Mầm 25, Chồi 30, Lá 35. Mỗi trẻ chỉ thuộc một lớp |
| BR03 | Không xếp trẻ vào lớp sai khối hoặc lớp đã đủ sĩ số |
| BR04 | Nhiệt độ ≥ 37,5°C là sốt (báo phụ huynh); ≥ 38,5°C yêu cầu đón về |
| BR05 | Nhiệt độ hợp lệ 34–43°C; cân nặng > 0 và ≤ 50 kg |
| BR06 | Mỗi ngày 3 bữa (sáng, trưa, xế). Một bữa không có hai món trùng tên. Món chứa chất trẻ dị ứng phải được cảnh báo |
| BR07 | Học phí tháng = học phí cơ bản theo khối + 35.000đ × số ngày đi học (số ngày có phiếu kiểm tra sức khỏe trong tháng) |
| BR08 | Con thứ hai trở đi trong gia đình (xếp theo ngày sinh, lớn nhất là con thứ nhất): giảm 10% học phí cơ bản |
| BR09 | Diện chính sách: giảm 50% học phí cơ bản. Các khoản giảm cộng dồn, tối đa 70%. Giảm trừ chỉ áp dụng cho học phí cơ bản, không áp dụng cho tiền ăn |

Học phí cơ bản: Nhà trẻ 3.000.000đ · Mầm 2.800.000đ · Chồi 2.600.000đ · Lá 2.500.000đ.

---

## 2. Ngày 1 – Thứ Tư 9/12: Dọn repo, Domain phần 1

### Task 1.1 – Dọn repo
- Xóa `docsanalysis.md`, `docsdiagramsusecase.puml` (bản đúng đã nằm trong `docs/`).
- Xóa `Class1.cs` trong 3 project, `UnitTest1.cs`, các trang mẫu `Counter.razor`, `Weather.razor`. Trong `NavMenu.razor`, bỏ các link tới hai trang đó (giữ lại file, Ngày 4 sẽ thay).
- Bật `Nullable` và `TreatWarningsAsErrors` cho mọi `.csproj`. Thêm `data/` vào `.gitignore`.
- Trong `Kindergarten.Domain.csproj`, thêm `InternalsVisibleTo` cho `Kindergarten.Infrastructure` và `Kindergarten.Tests`. Infrastructure cần dùng các hàm `internal` để khôi phục dữ liệu đọc từ file.
- **Xong khi:** `dotnet build` 0 warning, `dotnet run --project src/Kindergarten.Web` vẫn mở được trang.
- **Commit:** `chore: dọn file mẫu, bật nullable và cảnh báo thành lỗi`

### Task 1.2 – Enum và ngoại lệ (`Domain/Enums`, `Domain/Exceptions`)
- `Gender { Male, Female }`, `Grade { NhaTre, Mam, Choi, La }`, `MealType { Breakfast, Lunch, Snack }`, `HealthStatus { Normal, Fever, NeedPickup }`.
- Thêm extension `ToVietnamese()` cho `Grade` (Nhà trẻ, Mầm, Chồi, Lá) và cho `MealType` (Sáng, Trưa, Xế), dùng khi hiển thị.
- `DomainException : Exception` (lớp cha, có property `RuleCode`) và các lớp con: `InvalidAgeForClassException`, `ClassFullException`, `ChildAlreadyEnrolledException`, `InvalidHealthDataException`, `DuplicateDishException`.
- **Commit:** `feat(domain): enum và các ngoại lệ nghiệp vụ`

### Task 1.3 – Person, Parent, ChildProfile (`Domain/Entities`)
- `Person` (abstract): `Id` (không rỗng), `FullName` (set có kiểm tra, cắt khoảng trắng hai đầu), `abstract string GetInfo()`, `ToString()` gọi `GetInfo()`.
- `Parent : Person`:
  - `Phone`: 10 chữ số, bắt đầu bằng 0; sai thì ném `ArgumentException`.
  - `Address`.
  - `IReadOnlyList<ChildProfile> Children`.
  - `internal void AddChild(ChildProfile)`.
  - `int GetSiblingOrder(ChildProfile)`: thứ tự theo ngày sinh, con lớn nhất là 1.
- `ChildProfile : Person`:
  - `DateOfBirth` (kiểu `DateOnly`, không ở tương lai), `Gender`, `Parent` (bắt buộc, tự gọi `parent.AddChild(this)`), `IsPolicyBeneficiary`.
  - Dị ứng: `IReadOnlyCollection<string> Allergies`, `AddAllergy(string)`, `RemoveAllergy(string)`. Tên chất được chuẩn hóa về chữ thường và không lưu trùng.
  - `string? ClassId { get; internal set; }`.
  - `int AgeInMonthsAt(DateOnly date)` và property `AgeInMonths` (tính đến hôm nay).
- **Test** (`tests/Domain/PersonTests.cs`, khoảng 8 test): tạo hợp lệ; tên rỗng; số điện thoại sai; ngày sinh ở tương lai; quan hệ cha mẹ – con hai chiều; tuổi theo tháng (kể cả trường hợp chưa tới ngày sinh trong tháng); dị ứng không trùng và không phân biệt hoa thường; thứ tự con theo ngày sinh.
- **Commit:** `feat(domain): Person, Parent, ChildProfile và test`

### Task 1.4 – Quy tắc khối lớp và lớp học
- `Domain/Rules/GradeRules` (static):
  - `Grade? GetGrade(int ageInMonths)`.
  - `int GetCapacity(Grade)`.
  - `decimal GetBaseTuition(Grade)`.
  - `const decimal MealFeePerDay = 35000`.
  - Các khoảng tuổi lưu thành hằng số, đúng theo BR01–BR02.
- `Domain/Entities/KindergartenClass`:
  - `Id`, `Name`, `Grade`, `TeacherName`, `Capacity` (lấy từ `GradeRules`), `IReadOnlyList<ChildProfile> Children`, `IsFull`.
  - `Enroll(ChildProfile child, DateOnly asOf)`. Kiểm tra theo thứ tự:
    1. Trẻ đã có lớp: ném `ChildAlreadyEnrolledException`.
    2. Khối theo tuổi khác khối của lớp: ném `InvalidAgeForClassException`.
    3. Lớp đã đủ sĩ số: ném `ClassFullException`.
    Hợp lệ thì thêm trẻ vào lớp và gán `child.ClassId`.
  - `Remove(ChildProfile)`: gỡ trẻ khỏi lớp và đặt lại `ClassId = null`.
  - `internal void RestoreChild(ChildProfile)`: dùng khi nạp lại dữ liệu từ file, không kiểm tra tuổi.
- **Test** (khoảng 10 test): biên khối tuổi 17/18/35/36/71/72 tháng; xếp lớp đúng; sai khối; đủ sĩ số (tạo đủ 20 trẻ cho lớp Nhà trẻ); trẻ đã có lớp; gỡ trẻ rồi xếp lại được.
- **Commit:** `feat(domain): khối lớp và xếp lớp theo BR01-BR03`

**Cuối ngày 1:** `git push`. Khoảng 18 test xanh.

---

## 3. Ngày 2 – Thứ Năm 10/12: Domain phần 2 (thực đơn, sức khỏe, học phí)

### Task 2.1 – Thực đơn và dị ứng
- `Dish`: `Name`, `Calories` (≥ 0), `IReadOnlyCollection<string> Allergens` (chữ thường), `bool ContainsAllergen(string)`.
- `NutritionMenu`:
  - `Date`, các món lưu nội bộ theo dạng `Dictionary<MealType, List<Dish>>`.
  - `AddDish(MealType, Dish)`: trùng tên trong cùng một bữa thì ném `DuplicateDishException`.
  - `RemoveDish(MealType, string name)`, `GetDishes(MealType)`.
  - `IReadOnlyList<AllergyWarning> FindAllergyWarnings(IEnumerable<ChildProfile> children)`.
- `record AllergyWarning(ChildProfile Child, Dish Dish, MealType Meal, string Allergen)`.
- **Test** (khoảng 6 test): thêm món; trùng tên cùng bữa thì lỗi, khác bữa thì được; phát hiện đúng trẻ dị ứng; không có cảnh báo khi không ai dị ứng; một trẻ dị ứng hai món.
- **Commit:** `feat(domain): thực đơn theo bữa và kiểm tra dị ứng (BR06)`

### Task 2.2 – Sức khỏe và cảnh báo (mẫu Observer)
- `DailyHealthCheck`:
  - `ChildId`, `Date`, `Temperature`, `Weight`, `Note`.
  - Constructor kiểm tra BR05, sai thì ném `InvalidHealthDataException`.
  - `HealthStatus Status` tính theo BR04.
- `FeverDetectedEventArgs : EventArgs`: `Child`, `Check`, `Status`.
- `HealthMonitor` (đánh dấu `[Pattern: Observer]`):
  - `event EventHandler<FeverDetectedEventArgs>? FeverDetected`.
  - `DailyHealthCheck Record(ChildProfile child, DateOnly date, double temperature, double weight, string? note)`: tạo phiếu; nếu `Status` khác `Normal` thì phát event.
  - Mỗi handler được gọi trong `try/catch` riêng, để một handler lỗi không chặn các handler khác.
- **Test** (khoảng 8 test): biên 37,4 / 37,5 / 38,4 / 38,5; nhiệt độ 33,9 và 43,1 bị lỗi; cân nặng 0 bị lỗi; event chỉ phát khi sốt; một handler lỗi thì handler khác vẫn chạy.
- **Commit:** `feat(domain): kiểm tra sức khỏe và cảnh báo sốt bằng event (BR04-BR05)`

### Task 2.3 – Học phí (mẫu Strategy)
- `record TuitionContext(ChildProfile Child, Grade Grade, int DaysAttended, int SiblingOrder)`.
- `IDiscountRule` (`[Pattern: Strategy]`): `string Name { get; }`, `decimal GetRate(TuitionContext ctx)` (trả 0 nếu không áp dụng).
- `SiblingDiscountRule` (thứ tự con ≥ 2 thì 0,10), `PolicyDiscountRule` (diện chính sách thì 0,50).
- `record DiscountLine(string Name, decimal Rate, decimal Amount)`.
- `record TuitionBreakdown(decimal BaseFee, decimal MealFee, IReadOnlyList<DiscountLine> Discounts, decimal TotalRate, decimal DiscountAmount, decimal Total)`.
- `TuitionFeeCalculator`:
  - Constructor nhận `IEnumerable<IDiscountRule>`.
  - `TuitionBreakdown Calculate(TuitionContext)`: tổng tỷ lệ giảm tối đa 0,70; giảm chỉ tính trên học phí cơ bản; số ngày đi học âm thì ném `ArgumentOutOfRangeException`.
- **Test**, tính tay rồi so kết quả, mỗi trường hợp ghi phép tính trong comment:
  | Trường hợp | Kỳ vọng |
  |---|---|
  | Chồi, 20 ngày, không giảm | 2.600.000 + 700.000 = **3.300.000** |
  | Mầm, 22 ngày, con thứ 2 | 2.800.000 × 0,9 + 770.000 = **3.290.000** |
  | Lá, 20 ngày, diện chính sách | 1.250.000 + 700.000 = **1.950.000** |
  | Nhà trẻ, 18 ngày, con thứ 2 và diện chính sách (60%) | 1.200.000 + 630.000 = **1.830.000** |
  | Thêm một luật giả 30%, tổng giảm 90% bị giới hạn còn 70% | Nhà trẻ 0 ngày: **900.000** |
- **Commit:** `feat(domain): tính học phí với các luật giảm trừ (BR07-BR09)`

**Cuối ngày 2:** `git push`. **Mốc: xong Domain.** Khoảng 37 test xanh.

---

## 4. Ngày 3 – Thứ Sáu 11/12: Application và Infrastructure

### Task 3.1 – Repository (mẫu Repository)
- `Application/Abstractions/IKindergartenRepository`:
  - Danh sách đọc: `Parents`, `Children`, `Classes`, `HealthChecks`, `Menus`.
  - Các hàm thêm, xóa: `AddParent`, `AddChild`, `AddClass`, `AddHealthCheck`, `AddOrReplaceMenu`, `RemoveChild`.
  - `void Save()`.
- `Infrastructure/Persistence/InMemoryKindergartenRepository`: giữ dữ liệu trong bộ nhớ, dùng cho test.
- `Infrastructure/Persistence/JsonKindergartenRepository`:
  - Lưu và đọc `data/kindergarten.json` bằng `System.Text.Json` (`WriteIndented`).
  - Dùng các lớp DTO riêng trong `Infrastructure/Persistence/Dto`, vì entity có quan hệ hai chiều, không serialize trực tiếp được.
  - Khi đọc: tạo phụ huynh trước, rồi trẻ, rồi lớp (gọi `RestoreChild`), rồi phiếu sức khỏe và thực đơn.
  - File chưa có thì nạp dữ liệu mẫu.
- `Infrastructure/Persistence/SeedData`:
  - 4 phụ huynh, 10 trẻ (có trẻ dị ứng tôm/sữa, 1 trẻ diện chính sách, 1 gia đình có 2 con), 4 lớp (mỗi khối 1 lớp).
  - Thực đơn 5 ngày của tuần hiện tại.
  - Phiếu sức khỏe 10 ngày gần nhất cho vài trẻ, trong đó có 1 phiếu sốt.
  - Ngày sinh tính lùi từ hôm nay để trẻ luôn đúng khối.
- **Test:** lưu ra file tạm rồi đọc lại phải ra đúng số lượng, đúng quan hệ cha mẹ – con, đúng lớp, đúng dị ứng.
- **Commit:** `feat(infrastructure): repository JSON, DTO và dữ liệu mẫu`

### Task 3.2 – Service (mẫu Facade), trong `Application/Services`
Mọi service nhận `IKindergartenRepository` qua constructor, gọi `Save()` sau mỗi thao tác ghi, và không bắt `DomainException` (để trang web hiển thị thông báo lỗi).

| Service | Phương thức |
|---|---|
| `ChildService` | `GetChildren(string? keyword)`, `GetChild(id)`, `AddChild(...)`, `UpdateChild(...)`, `GetParents()`, `AddParent(...)`, `UpdateParent(...)` |
| `EnrollmentService` | `GetClasses()`, `GetClass(id)`, `GetSuitableClasses(childId)`, `GetUnassignedChildren()`, `Enroll(childId, classId)`, `Unenroll(childId)` |
| `HealthService` | `Record(childId, date, temperature, weight, note)`, `GetChecks(classId, date)`, `GetHistory(childId, days)`, `GetFeverToday()`, event `FeverDetected` (chuyển tiếp từ `HealthMonitor`) |
| `MenuService` | `GetMenu(date)`, `AddDish(date, meal, name, calories, allergens)`, `RemoveDish(...)`, `GetAllergyWarnings(date, classId)` |
| `TuitionService` | `Calculate(childId, year, month)`: đếm số ngày có phiếu sức khỏe trong tháng, lấy thứ tự con, gọi `TuitionFeeCalculator` |
| `DashboardService` | `GetSummary()`: số trẻ, số lớp, số trẻ sốt hôm nay, số lớp đã đủ sĩ số |

- Mã mới tự sinh: trẻ `TR001`, phụ huynh `PH001`, lớp `L01`.
- **Test** (khoảng 8 test, dùng `InMemoryKindergartenRepository`): xếp lớp qua service; tính học phí qua service khớp với tay; event sốt được chuyển tiếp; tìm kiếm không phân biệt hoa thường; cảnh báo dị ứng theo lớp.
- **Commit:** `feat(application): các service và test`

### Task 3.3 – Đăng ký DI trong `Kindergarten.Web/Program.cs`
- `IKindergartenRepository` → `JsonKindergartenRepository`, đăng ký **Singleton**, đường dẫn file đặt ở `appsettings.json`.
- `HealthMonitor`, `TuitionFeeCalculator` (kèm 2 luật giảm) và 6 service đều là Singleton.
- **Xong khi:** web chạy, file `data/kindergarten.json` được tạo ra kèm dữ liệu mẫu.
- **Commit:** `feat(web): đăng ký dependency injection cho repository và service`

**Cuối ngày 3:** `git push`. **Mốc: xong tầng Application.** Khoảng 47 test xanh.

---

## 5. Ngày 4 – Thứ Bảy 12/12: Giao diện phần 1

### Task 4.1 – Layout và điều hướng
- `MainLayout`: `MudAppBar` (tên hệ thống, nút mở/đóng menu), `MudDrawer` chứa `MudNavMenu` gồm Trang chủ, Trẻ & Phụ huynh, Lớp học, Sức khỏe, Thực đơn, Học phí, Phụ huynh xem thông tin con. Mỗi mục có icon.
- Xóa `NavMenu.razor` cũ cùng file `.css` đi kèm.
- Có thể đặt theme màu riêng qua `MudThemeProvider` (không bắt buộc).
- **Commit:** `feat(web): layout và menu điều hướng`

### Task 4.2 – Trang Trẻ & Phụ huynh (`/children`, UC01–UC02)
- Dùng `MudTabs` với 2 tab.
- Tab Trẻ: `MudTable` (mã, họ tên, ngày sinh, tuổi theo tháng, khối phù hợp, lớp, dị ứng dạng `MudChip`, phụ huynh), ô tìm kiếm, nút Thêm và Sửa mở `MudDialog`.
- Form trong dialog dùng `MudForm` có kiểm tra dữ liệu. Lỗi từ service hiển thị bằng `ISnackbar`.
- Tab Phụ huynh: bảng, số con, thêm và sửa.
- **Commit:** `feat(web): trang quản lý trẻ và phụ huynh`

### Task 4.3 – Trang Lớp học (`/classes`, UC03)
- Danh sách lớp dạng thẻ: tên, khối, giáo viên, sĩ số / sức chứa (`MudProgressLinear`).
- Bấm vào một lớp thì hiện danh sách trẻ trong lớp, có nút gỡ trẻ.
- Nút "Xếp trẻ vào lớp" mở dialog: chọn trẻ chưa có lớp, rồi chọn lớp phù hợp.
- Vi phạm BR01–BR03 thì hiện Snackbar đỏ kèm thông báo của ngoại lệ.
- **Commit:** `feat(web): trang lớp học và xếp lớp`

**Cuối ngày 4:** `git push`.

---

## 6. Ngày 5 – Chủ nhật 13/12: Giao diện phần 2

### Task 5.1 – Trang Sức khỏe (`/health`, UC04–UC05)
- Chọn lớp và ngày (`MudDatePicker`), hiện bảng trẻ của lớp. Mỗi dòng có ô nhiệt độ, cân nặng, ghi chú và nút Lưu.
- Trang `@implements IDisposable`: đăng ký `HealthService.FeverDetected` trong `OnInitialized` và hủy đăng ký trong `Dispose`. Handler gọi `InvokeAsync(StateHasChanged)`.
- Dòng sốt tô vàng, dòng cần đón về tô đỏ. Phía trên bảng hiện `MudAlert` liệt kê trẻ cần báo phụ huynh hoặc cần đón về.
- Có nút xem lịch sử 7 ngày gần nhất của một trẻ.
- **Commit:** `feat(web): trang kiểm tra sức khỏe và cảnh báo sốt`

### Task 5.2 – Trang Thực đơn (`/menu`, UC06–UC07)
- Chọn ngày; chia 3 cột theo bữa. Mỗi món là một thẻ hiện tên, năng lượng và các chất dị ứng (dạng chip), có nút xóa.
- Thêm món bằng dialog: chọn bữa, nhập tên, năng lượng, các chất dị ứng (phân cách bằng dấu phẩy).
- Chọn lớp thì hiện bảng cảnh báo dị ứng: trẻ, món, bữa, chất gây dị ứng.
- **Commit:** `feat(web): trang thực đơn và cảnh báo dị ứng`

### Task 5.3 – Trang Học phí (`/tuition`, UC08)
- Chọn tháng và năm, hiện bảng toàn bộ trẻ: khối, số ngày đi học, học phí cơ bản, tiền ăn, các khoản giảm, tổng tiền (định dạng `N0` kèm chữ "đ").
- Bấm vào một dòng thì hiện chi tiết `TuitionBreakdown` trong dialog.
- Dòng cuối bảng là tổng thu của toàn trường.
- **Commit:** `feat(web): trang tính học phí`

**Cuối ngày 5:** `git push`.

---

## 7. Ngày 6 – Thứ Hai 14/12: Hoàn thiện và chốt code

### Task 6.1 – Trang chủ và trang Phụ huynh
- Trang chủ (`/`): 4 thẻ số liệu từ `DashboardService`, danh sách trẻ sốt hôm nay, các lớp đã gần đủ sĩ số.
- Trang Phụ huynh (`/parent`, UC09): chọn phụ huynh, chọn con; hiện hồ sơ, lớp, lịch sử sức khỏe 7 ngày, học phí tháng này. Chỉ đọc, không sửa được gì.
- **Commit:** `feat(web): trang chủ tổng quan và trang phụ huynh`

### Task 6.2 – Kiểm thử và sửa lỗi
- Chạy tay lần lượt UC01–UC09 trên web, ghi lỗi gặp được vào `docs/manual-test.md` (bảng gồm: use case, các bước, kết quả, đạt hay không) rồi sửa.
- Bổ sung test còn thiếu, tổng cộng **từ 45 test trở lên**.
- Thử cố tình làm sai một quy tắc (ví dụ đổi mức sốt 37,5 thành 38,0), chạy test thấy test báo sai thì trả code về như cũ. Ghi lại kết quả lần thử để đưa vào báo cáo, **không commit** bản bị sửa.
- Lưu kết quả `dotnet test --logger "console;verbosity=normal"` vào `docs/test-output.txt`.
- **Commit:** `test: bổ sung test, kiểm thử thủ công UC01-UC09`

### Task 6.3 – Chốt code
- Kiểm tra mọi file `.cs` và `.razor` đều có header sinh viên: `grep -rL "Mã sinh viên" --include=*.cs --include=*.razor src tests`.
- Build 0 warning, toàn bộ test xanh, push.
- **Commit:** `chore: chốt mã nguồn`
- **Từ sau mốc này chỉ sửa lỗi, không thêm tính năng.**

---

## 8. Ngày 7 – Thứ Ba 15/12: Sơ đồ và README

### Task 7.1 – Sơ đồ (`docs/diagrams/`)
- `usecase.puml` → xuất ra `usecase.png` (dùng plantuml.com).
- `class-domain.mmd`: sơ đồ lớp tầng Domain, có đủ thuộc tính, phương thức và quan hệ (kế thừa `Person`, Parent 1–n Child, Class 1–n Child, `IDiscountRule` và các luật, `HealthMonitor` và event).
- `class-overview.mmd`: sơ đồ tổng quan 4 tầng, mỗi lớp chỉ ghi tên và quan hệ.
- `layers.mmd`: sơ đồ tầng và chiều phụ thuộc.
- 3 sơ đồ tuần tự: `seq-enroll.mmd` (UC03), `seq-health.mmd` (UC04–05, có event), `seq-tuition.mmd` (UC08, có Strategy).
- Xuất PNG: `npx -y @mermaid-js/mermaid-cli -i <file>.mmd -o <file>.png -w 2400`. Mở từng ảnh kiểm tra, sửa chỗ chồng chéo.
- **Commit:** `docs: sơ đồ use case, lớp, tầng và tuần tự`

### Task 7.2 – Ảnh chụp và README
- Chụp ảnh từng trang web, lưu vào `docs/screenshots/` (có ảnh cảnh báo sốt, ảnh lỗi xếp lớp, ảnh chi tiết học phí).
- README gồm: giới thiệu; công nghệ; cách cài đặt và chạy; cấu trúc thư mục; kiến trúc 4 tầng; các mẫu thiết kế (ở đâu, giải quyết gì); bảng quy tắc BR; ảnh giao diện; cách chạy test và số test hiện có.
- Giọng văn sinh viên tự viết, xưng "em", câu ngắn và tự nhiên.
- **Commit:** `docs: README, ảnh chụp giao diện`

---

## 9. Ngày 8 – Thứ Tư 16/12: Báo cáo

### Task 8.1 – Báo cáo Word và PDF (`docs/report/`)
Nội dung theo yêu cầu của đề:
1. **Phân tích:** mô tả nghiệp vụ, actor, use case (có sơ đồ), đặc tả UC03/UC04/UC08, entity, quy tắc BR01–BR09.
2. **Thiết kế:** kiến trúc 4 tầng (sơ đồ và lý do), sơ đồ lớp, 3 sơ đồ tuần tự, các mẫu thiết kế (Strategy, Observer, Repository, Facade): ở đâu, giải quyết vấn đề gì, đoạn code minh họa.
3. **Nguyên lý OOP và ứng dụng:** đóng gói, kế thừa, đa hình, trừu tượng, và 5 nguyên lý SOLID. Mỗi nguyên lý có một ví dụ cụ thể trong code (tên lớp, đoạn code ngắn).
4. **Đóng gói:** tổ chức mã nguồn, chương trình, dữ liệu JSON, test case (bảng test, kết quả chạy, lần thử làm sai quy tắc), cách cài đặt và chạy.
5. **Công cụ:** lịch sử git (ảnh `git log --oneline --graph`, nhận xét quá trình làm), việc sử dụng AI (tóm tắt từ `AI_USAGE.md`).
6. Ảnh giao diện, kết luận, hạn chế và hướng phát triển.

- Trang đầu có họ tên, mã sinh viên, link GitHub.
- Viết `docs/report/report.md` rồi chuyển sang Word bằng `pandoc`, chỉnh lại trong Word, rồi Save As PDF.
- **Commit:** `docs: báo cáo cuối kỳ`

---

## 10. Ngày 9 – Thứ Năm 17/12: Kiểm tra cuối và nộp
- Clone repo về một thư mục mới, chạy `dotnet build`, `dotnet test`, `dotnet run --project src/Kindergarten.Web`. Xóa file `data/` để thử chạy lần đầu với dữ liệu mẫu.
- Mở báo cáo PDF: link GitHub đúng, ảnh rõ, không còn chỗ trống chưa điền.
- `AI_USAGE.md` đầy đủ.
- Nộp bài.

---

## 11. Theo dõi tiến độ

| Ngày | Mốc | Đạt khi | ✔ |
|---|---|---|---|
| 9/12 | Domain phần 1 | Khoảng 18 test xanh | |
| 10/12 | **Xong Domain** | Khoảng 37 test xanh | |
| 11/12 | **Xong Application và Infrastructure** | Web nạp được dữ liệu mẫu, khoảng 47 test | |
| 12/12 | Giao diện phần 1 | Quản lý trẻ, xếp lớp được trên web | |
| 13/12 | Giao diện phần 2 | Sức khỏe, thực đơn, học phí chạy được | |
| 14/12 | **Chốt code** | Đủ UC01–UC09, từ 45 test trở lên | |
| 15/12 | Tài liệu | Đủ sơ đồ, README | |
| 16/12 | Báo cáo | Có file Word và PDF | |
| 17/12 | Nộp | | |

**Nếu bị chậm**, cắt theo thứ tự sau: trang Phụ huynh (UC09) → trang chủ tổng quan → phần lịch sử 7 ngày ở trang Sức khỏe → dialog chi tiết học phí. **Không cắt:** test, sơ đồ, báo cáo, lịch sử git.

**Nếu có thành viên B**, giao cho B: Task 4.1, 4.2, 5.1, 5.2, 6.1 (giao diện) và 7.2 (README, ảnh chụp). B làm trên nhánh `feature/...` và mở Pull Request. Phần Domain, Application, Infrastructure, trang Lớp học, trang Học phí, sơ đồ và báo cáo vẫn do A làm.
