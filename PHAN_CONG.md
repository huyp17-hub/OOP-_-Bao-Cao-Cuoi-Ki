# Phân công công việc – Hệ thống quản lý nhà trẻ/mẫu giáo

Đồ án học phần Lập trình hướng đối tượng · Hạn nộp: **thứ Năm 17/12/2026**\
Repo: https://github.com/huyp17-hub/OOP-_-Bao-Cao-Cuoi-Ki

Tài liệu này dành cho thành viên mới tham gia. Đọc hết mục 1–4 trước khi viết dòng code đầu tiên.

- **Thành viên A** (trưởng nhóm, chủ repo): đã làm phần phân tích và tầng Domain.
- **Thành viên B** (thành viên mới): phụ trách phần lớn giao diện web và một phần tài liệu.

---

## 1. Dự án làm gì

### 1.1. Bài toán
Trường mầm non đang quản lý trẻ bằng sổ sách nên hay sai sót: xếp trẻ vào lớp không đúng độ tuổi, quên báo phụ huynh khi trẻ sốt, cho trẻ ăn món bị dị ứng, tính sai học phí khi có giảm trừ. Nhóm xây dựng một ứng dụng web giúp nhà trường quản lý tập trung hồ sơ trẻ, lớp học, sức khỏe, thực đơn và học phí. Các quy tắc nghiệp vụ được hệ thống tự kiểm tra.

### 1.2. Người dùng (actor)
| Actor | Làm gì trong hệ thống |
|---|---|
| Quản lý | Quản lý hồ sơ trẻ, phụ huynh, lớp học, xếp lớp |
| Giáo viên | Ghi nhận kiểm tra sức khỏe hằng ngày (cũng là điểm danh) |
| Nhân viên dinh dưỡng | Lập thực đơn, kiểm tra dị ứng |
| Kế toán | Tính học phí tháng |
| Phụ huynh | Xem hồ sơ, sức khỏe, học phí của con |

Không có đăng nhập thật. Người dùng chọn vai trò ở trang đầu, và mỗi vai trò chỉ thấy menu của mình.

### 1.3. Chức năng (use case)
| Mã | Use case | Actor |
|---|---|---|
| UC01 | Thêm, sửa, tìm hồ sơ trẻ | Quản lý |
| UC02 | Quản lý thông tin phụ huynh | Quản lý |
| UC03 | Tạo lớp và xếp trẻ vào lớp | Quản lý |
| UC04 | Ghi nhận kiểm tra sức khỏe hằng ngày | Giáo viên |
| UC05 | Cảnh báo khi trẻ sốt | Hệ thống → Phụ huynh, Giáo viên |
| UC06 | Lập thực đơn theo ngày | Nhân viên dinh dưỡng |
| UC07 | Kiểm tra dị ứng của thực đơn với một lớp | Nhân viên dinh dưỡng |
| UC08 | Tính học phí tháng | Kế toán |
| UC09 | Xem thông tin của con | Phụ huynh |

### 1.4. Quy tắc nghiệp vụ
Code ở mọi tầng phải tuân theo đúng các quy tắc này. Khi viết test hoặc báo lỗi trên giao diện, ghi kèm mã quy tắc (BRxx).

| Mã | Quy tắc |
|---|---|
| BR01 | Khối theo tuổi: Nhà trẻ 18–35 tháng, Mầm 36–47, Chồi 48–59, Lá 60–71 |
| BR02 | Sĩ số tối đa: Nhà trẻ 20, Mầm 25, Chồi 30, Lá 35. Mỗi trẻ chỉ thuộc một lớp |
| BR03 | Không xếp trẻ vào lớp sai độ tuổi hoặc lớp đã đủ sĩ số |
| BR04 | Nhiệt độ từ 37,5°C là sốt: báo phụ huynh. Từ 38,5°C: yêu cầu đón về |
| BR05 | Nhiệt độ hợp lệ 34–43°C; cân nặng lớn hơn 0 |
| BR06 | Mỗi ngày 3 bữa (sáng, trưa, xế). Món chứa chất trẻ dị ứng phải được cảnh báo |
| BR07 | Học phí tháng = học phí cơ bản theo khối + tiền ăn/ngày × số ngày đi học |
| BR08 | Con thứ hai trở đi trong cùng gia đình: giảm 10% học phí cơ bản |
| BR09 | Diện chính sách: giảm 50% học phí cơ bản; tổng các khoản giảm tối đa 70% |

Bảng giá: học phí cơ bản Nhà trẻ 3.000.000đ, Mầm 2.800.000đ, Chồi 2.600.000đ, Lá 2.500.000đ; tiền ăn 35.000đ/ngày.

Chi tiết hơn (đặc tả use case, entity) xem ở `docs/analysis.md`.

---

## 2. Kỹ thuật

### 2.1. Công nghệ
| Thành phần | Lựa chọn |
|---|---|
| Ngôn ngữ | C#, .NET 10 |
| Giao diện | Blazor Server (chế độ Interactive Server cho toàn bộ trang) + thư viện MudBlazor |
| Lưu dữ liệu | File JSON (`System.Text.Json`), thư mục `data/` |
| Kiểm thử | xUnit |
| Quản lý mã nguồn | Git, GitHub |

### 2.2. Kiến trúc 4 tầng
```
src/Kindergarten.Domain          entity, enum, ngoại lệ, quy tắc nghiệp vụ     (đã xong)
src/Kindergarten.Application     service, interface repository                   (A làm)
src/Kindergarten.Infrastructure  lưu và đọc file JSON                            (A làm)
src/Kindergarten.Web             giao diện Blazor + MudBlazor                    (B làm phần lớn)
tests/Kindergarten.Tests         test xUnit                                      (cả hai)
docs/                            phân tích, sơ đồ, ảnh chụp                      (cả hai)
```

Quy tắc phụ thuộc giữa các tầng (**không được phá**):
- Domain không tham chiếu tầng nào.
- Application chỉ tham chiếu Domain.
- Infrastructure tham chiếu Application và Domain.
- Web tham chiếu cả ba tầng, nhưng **trang `.razor` chỉ gọi service** của Application, không tự viết quy tắc nghiệp vụ, không đọc ghi file JSON trực tiếp.

Ví dụ đúng và sai trong trang xếp lớp:
```csharp
// SAI: tự kiểm tra tuổi và sĩ số ngay trong trang
if (child.AgeInMonths < 36 || cls.Children.Count >= 25) { ... }

// ĐÚNG: gọi service; service gọi Domain; vi phạm thì Domain ném ngoại lệ riêng
try
{
    EnrollmentService.Enroll(childId, classId);
    Snackbar.Add("Đã xếp lớp", Severity.Success);
}
catch (DomainException ex)          // ngoại lệ nghiệp vụ, có thông báo kèm mã BR
{
    Snackbar.Add(ex.Message, Severity.Error);
}
```

### 2.3. Mẫu thiết kế đang dùng
| Mẫu | Ở đâu | Ghi chú cho người làm giao diện |
|---|---|---|
| Strategy | `IDiscountRule` và các luật giảm học phí | Trang Học phí chỉ hiển thị kết quả `TuitionBreakdown` do service trả về |
| Observer | Event cảnh báo khi trẻ sốt | Trang Sức khỏe **đăng ký event** để hiện cảnh báo đỏ; nhớ hủy đăng ký trong `Dispose` |
| Repository | `IRepository<T>`, `JsonRepository<T>` | Giao diện không dùng trực tiếp |
| Facade | Các service ở tầng Application | Đây là thứ duy nhất trang web được gọi |

### 2.4. Các service sẽ có (A chốt và push trước **tối 2/12**)
Đây là "hợp đồng" giữa hai người. Tên và tham số dưới đây là **bản dự kiến**; khi A push lên, B làm theo đúng bản trong code. Muốn đổi thì trao đổi trước, không tự sửa.

| Service | Phương thức chính (dự kiến) | Trang dùng |
|---|---|---|
| `ChildService` | `GetAll()`, `Search(keyword)`, `GetById(id)`, `Add(...)`, `Update(...)`; tương tự cho phụ huynh | Trẻ & Phụ huynh, Phụ huynh |
| `EnrollmentService` | `GetClasses()`, `GetSuitableClasses(childId)`, `Enroll(childId, classId)`, `Remove(childId)` | Lớp học |
| `HealthService` | `Record(childId, date, temperature, weight, note)`, `GetByClass(classId, date)`, `GetHistory(childId)`, event `FeverDetected` | Sức khỏe, Phụ huynh |
| `MenuService` | `GetMenu(date)`, `AddDish(date, mealType, dish)`, `GetAllergyWarnings(date, classId)` | Thực đơn |
| `TuitionService` | `Calculate(childId, year, month)` trả về `TuitionBreakdown` | Học phí, Phụ huynh |
| `DashboardService` | Số trẻ, số lớp, số trẻ sốt hôm nay | Trang chủ |

Các service được đăng ký **Singleton** trong `Program.cs` của project Web, nên dữ liệu dùng chung cho mọi trang. File `Program.cs` do A quản lý.

---

## 3. Bắt đầu làm việc (dành cho B)

### 3.1. Cài đặt
1. Cài **Git**, **.NET 10 SDK** (dotnet.microsoft.com), và **Visual Studio Community bản mới nhất** (tick workload *ASP.NET and web development*) hoặc **VS Code** cài extension C# Dev Kit.
2. Kiểm tra: `dotnet --version` phải ra `10.x`.
3. Gửi tài khoản GitHub cho A để được thêm làm **Collaborator** của repo.

### 3.2. Lấy code về và chạy thử
```bash
git clone https://github.com/huyp17-hub/OOP-_-Bao-Cao-Cuoi-Ki.git
cd OOP-_-Bao-Cao-Cuoi-Ki
dotnet build
dotnet test
dotnet run --project src/Kindergarten.Web
```
Mở link `http://localhost:xxxx` hiện ra trong terminal. Thấy giao diện MudBlazor là được.

> Hiện code mới chỉ nằm trên máy A. A sẽ push đầy đủ trước **tối 1/12**. Trong lúc chờ, B đọc tài liệu này, đọc `docs/analysis.md`, và xem các ví dụ `MudTable`, `MudDialog`, `MudForm` trên trang mudblazor.com.

### 3.3. Đọc trước khi code
1. `docs/analysis.md`: hiểu nghiệp vụ.
2. `src/Kindergarten.Domain`: biết entity nào có thuộc tính gì (`ChildProfile`, `Parent`, `KindergartenClass`, `DailyHealthCheck`, `NutritionMenu`, `Dish`...).
3. `src/Kindergarten.Application`: các service mà trang sẽ gọi.
4. `tests/`: xem test để hiểu từng quy tắc chạy ra sao.

---

## 4. Quy ước làm việc chung

### 4.1. Git
- **Không commit thẳng vào `main`.** Mỗi việc làm trên một nhánh riêng:
  ```bash
  git checkout main
  git pull
  git checkout -b feature/trang-suc-khoe
  # ... code, commit nhiều lần ...
  git push -u origin feature/trang-suc-khoe
  ```
  Sau đó mở **Pull Request** vào `main` trên GitHub, người kia xem rồi bấm Merge.
- Tên nhánh: `feature/...`, `fix/...`, `docs/...`, `test/...`.
- Nội dung commit theo mẫu `loại(phạm vi): mô tả`, ví dụ `feat(web): trang sức khỏe hiển thị cảnh báo sốt`. Loại gồm `feat`, `fix`, `test`, `docs`, `refactor`, `chore`.
- Commit nhỏ và thường xuyên, **mỗi ngày làm việc ít nhất 1 commit**. Lịch sử commit của từng người được chấm.
- Trước khi push: `dotnet build` không lỗi, `dotnet test` xanh.
- **Không dùng `git push --force`** trên nhánh `main`. Không tải file lên qua giao diện web của GitHub.
- Mỗi sáng trước khi làm: `git checkout main && git pull`, rồi cập nhật nhánh mình đang làm (`git merge main`).

### 4.2. Code
- Mọi file `.cs` mở đầu bằng khối thông tin của **người viết file đó**:
  ```csharp
  /*************************************************
  Mã sinh viên: <MSSV>
  Họ tên:       <Họ tên>
  *************************************************/
  ```
  File `.razor` thì ghi tương tự trong comment `@* ... *@` ở dòng đầu.
- Đặt tên theo chuẩn C#: lớp, phương thức, property viết `PascalCase`; biến cục bộ, tham số viết `camelCase`; field private viết `_camelCase`.
- Lớp và phương thức public có comment `///` bằng tiếng Việt.
- Trang `.razor` chỉ chứa giao diện và lời gọi service. Logic hiển thị dài thì tách vào phần `@code` hoặc một component con.
- Thông báo thành công hay lỗi dùng `ISnackbar`; xác nhận xóa dùng `MudDialog`, **không dùng** `alert()` hay `confirm()` của JavaScript.

### 4.3. Phân chia file để không đụng nhau
| File / thư mục | Người sở hữu | Người kia muốn sửa thì |
|---|---|---|
| `src/Kindergarten.Domain/**` | A | Mở issue hoặc nhắn A |
| `src/Kindergarten.Application/**` | A | Nhắn A, A sửa |
| `src/Kindergarten.Infrastructure/**` | A | Nhắn A |
| `src/Kindergarten.Web/Program.cs` | A | Nhắn A |
| `src/Kindergarten.Web/Components/Layout/**` | B | Nhắn B |
| `src/Kindergarten.Web/Components/Pages/**` | Theo trang, xem mục 5 | Nhắn người sở hữu trang |
| `tests/**` | Mỗi người test phần mình viết | |
| `README.md`, báo cáo | Theo mục 5 | |

### 4.4. Ghi nhận việc dùng AI
Nếu dùng công cụ AI (ChatGPT, Claude, Gemini, Copilot...), mỗi lần dùng thêm một dòng vào `AI_USAGE.md`. Bảng có thêm cột **Người dùng**: ngày, người dùng, đã hỏi gì, AI gợi ý gì, mình đã kiểm tra và sửa gì. Mọi đoạn code đưa vào repo, người commit phải đọc hiểu được và giải thích được khi giảng viên hỏi.

---

## 5. Chia việc

### 5.1. Tổng quan
| Hạng mục | A | B |
|---|---|---|
| Domain và test Domain | ✔ đã xong, sửa theo review | |
| Repository JSON, dữ liệu mẫu | ✔ | |
| Service tầng Application, đăng ký DI, test service | ✔ | |
| Layout, menu trái, chọn vai trò | | ✔ |
| Trang Trẻ & Phụ huynh (UC01–02) | | ✔ |
| Trang Lớp học (UC03) | ✔ | |
| Trang Sức khỏe (UC04–05) | | ✔ |
| Trang Thực đơn (UC06–07) | | ✔ |
| Trang Học phí (UC08) | ✔ | |
| Trang Phụ huynh (UC09), Trang chủ | | ✔ |
| Sơ đồ lớp, sơ đồ tầng | ✔ | |
| Sơ đồ tuần tự (3 sơ đồ), cập nhật sơ đồ use case | | ✔ |
| README, ảnh chụp giao diện | | ✔ |
| Báo cáo: phân tích, thiết kế, OOP, mẫu thiết kế | ✔ | |
| Báo cáo: giao diện, kiểm thử, hướng dẫn cài đặt | | ✔ |
| Gộp báo cáo, nộp bài | ✔ | |

### 5.2. Lịch theo ngày
| Ngày | Thành viên A | Thành viên B |
|---|---|---|
| T2 30/11 – T3 1/12 | Push toàn bộ code lên GitHub; sửa Domain theo review; thêm B làm collaborator | Cài đặt, đọc tài liệu và code Domain, làm quen MudBlazor |
| T4 2/12 | `IRepository<T>`, `JsonRepository<T>`, dữ liệu mẫu. **Push interface các service** | Layout: `MudDrawer` + `MudNavMenu`, trang chọn vai trò, khung các trang (chưa có dữ liệu) |
| T5 3/12 | Cài đặt các service, đăng ký DI, test service. **Mốc: tầng Application xong** | Trang Trẻ & Phụ huynh: bảng, tìm kiếm |
| T6 4/12 | Trang Lớp học: danh sách lớp, xếp trẻ, báo lỗi BR01–03 | Trang Trẻ & Phụ huynh: hộp thoại thêm/sửa, kiểm tra dữ liệu nhập |
| T7 5/12 – CN 6/12 | Trang Học phí: chọn tháng, bảng chi tiết, các khoản giảm | Trang Sức khỏe: nhập nhiệt độ theo lớp, đăng ký event, cảnh báo đỏ BR04 |
| T2 7/12 | Review và merge PR của B; sửa lỗi tích hợp | Trang Thực đơn: món theo bữa, danh sách trẻ dị ứng (BR06) |
| T3 8/12 | Test bổ sung cho service (trường hợp biên) | Trang chủ tổng quan; ẩn hiện menu theo vai trò |
| T4 9/12 | Sửa lỗi; rà soát code của cả nhóm (đặt tên, comment, header) | Trang Phụ huynh (UC09): chọn con, xem sức khỏe và học phí |
| T5 10/12 | Chạy thử toàn bộ UC01–UC09, ghi lại lỗi | Sửa lỗi giao diện theo danh sách của A |
| T6 11/12 | **Chốt code** (sau mốc này chỉ sửa lỗi) | **Chốt code** |
| T7 12/12 – CN 13/12 | Sơ đồ lớp, sơ đồ tầng | 3 sơ đồ tuần tự, cập nhật sơ đồ use case; chụp ảnh giao diện; README |
| T2 14/12 – T3 15/12 | Báo cáo: phân tích, thiết kế, nguyên lý OOP, mẫu thiết kế | Báo cáo: giao diện, kiểm thử, hướng dẫn cài đặt |
| T4 16/12 | Gộp báo cáo, clone repo về thư mục mới và chạy lại từ đầu, xuất PDF | Đọc soát báo cáo, kiểm tra lại các ảnh chụp |
| T5 17/12 | Nộp bài | |

### 5.3. Mốc kiểm tra chung
| Mốc | Ngày | Điều kiện |
|---|---|---|
| M1 | 1/12 | Code đầy đủ trên GitHub, B chạy được trên máy mình |
| M2 | 3/12 | Tầng Application và Infrastructure xong, có test |
| M3 | 9/12 | Đủ UC01–UC09 trên giao diện |
| M4 | 11/12 | Chốt code, toàn bộ test xanh |
| M5 | 15/12 | Đủ sơ đồ, README, bản nháp báo cáo |
| M6 | 17/12 | Nộp bài |

---

## 6. Mô tả chi tiết các trang của B

Mọi trang đều dùng MudBlazor, gọi service qua `@inject`, và có thông báo lỗi dễ hiểu bằng tiếng Việt.

**Layout và chọn vai trò**
- `MudDrawer` bên trái chứa `MudNavMenu`; `MudAppBar` hiện tên hệ thống và vai trò đang chọn.
- Trang `/` (khi chưa chọn vai trò): 5 thẻ vai trò, bấm vào một thẻ thì lưu vai trò (dùng một service nhỏ `RoleState`, đăng ký Scoped) rồi chuyển tới trang chính của vai trò đó.
- Menu theo vai trò: Quản lý thấy Trẻ, Phụ huynh, Lớp học; Giáo viên thấy Sức khỏe; Dinh dưỡng thấy Thực đơn; Kế toán thấy Học phí; Phụ huynh thấy Thông tin của con.

**Trang Trẻ & Phụ huynh (UC01–02)**
- Bảng trẻ có các cột: mã, họ tên, ngày sinh, tuổi (tháng), khối phù hợp, lớp hiện tại, dị ứng (hiện bằng `MudChip`), phụ huynh.
- Ô tìm kiếm theo tên hoặc mã; nút Thêm và Sửa mở `MudDialog` có form.
- Form kiểm tra trước khi gửi: không để trống tên, ngày sinh không ở tương lai, bắt buộc chọn phụ huynh.
- Tab Phụ huynh: bảng phụ huynh, số con, nút thêm/sửa.

**Trang Sức khỏe (UC04–05)**
- Chọn lớp và ngày, hiện danh sách trẻ trong lớp; mỗi dòng có ô nhập nhiệt độ, cân nặng, ghi chú và nút Lưu.
- Nhập ngoài khoảng hợp lệ (BR05) thì hiện lỗi của service.
- Đăng ký event `FeverDetected` khi trang mở và **hủy đăng ký khi trang đóng** (`@implements IDisposable`). Khi có event: tô màu dòng (vàng nếu từ 37,5°C, đỏ nếu từ 38,5°C), hiện `MudAlert` "Báo phụ huynh" hoặc "Yêu cầu đón về".
- Cập nhật giao diện từ event phải gọi `InvokeAsync(StateHasChanged)`.

**Trang Thực đơn (UC06–07)**
- Chọn ngày; 3 cột theo bữa (Sáng, Trưa, Xế), mỗi món hiện tên, năng lượng và các chất gây dị ứng.
- Thêm món vào một bữa bằng hộp thoại.
- Chọn lớp để xem danh sách cảnh báo dị ứng dạng "Trẻ X dị ứng tôm – món Y (bữa trưa)".

**Trang chủ tổng quan**
- Các thẻ số liệu: số trẻ, số lớp, số trẻ sốt hôm nay, số lớp đã đủ sĩ số.
- Danh sách trẻ sốt hôm nay (lấy từ `HealthService`).

**Trang Phụ huynh (UC09)**
- Chọn phụ huynh (vì không có đăng nhập), rồi chọn con.
- Hiện hồ sơ con, lịch sử sức khỏe 7 ngày gần nhất, học phí tháng hiện tại (bảng chi tiết lấy từ `TuitionService`).

**Sơ đồ tuần tự (12–13/12)**: vẽ bằng Mermaid (`docs/diagrams/*.mmd`), xuất PNG bằng `npx @mermaid-js/mermaid-cli`.
1. UC03 xếp lớp: Trang → `EnrollmentService` → Repository → `KindergartenClass.Enroll` → (ngoại lệ nếu vi phạm).
2. UC04–05 kiểm tra sức khỏe: Trang → `HealthService` → `DailyHealthCheck` → event → trang hiện cảnh báo.
3. UC08 học phí: Trang → `TuitionService` → `TuitionFeeCalculator` → các `IDiscountRule`.

---

## 7. Thế nào là "xong" một việc
- [ ] Chạy được trên máy, `dotnet build` không lỗi, không cảnh báo
- [ ] `dotnet test` xanh toàn bộ
- [ ] Có header MSSV/họ tên và comment `///`
- [ ] Trang `.razor` không chứa quy tắc nghiệp vụ
- [ ] Đã tự chạy thử cả trường hợp nhập sai
- [ ] Đã push lên nhánh riêng và mở Pull Request, người kia đã xem
- [ ] Đã ghi `AI_USAGE.md` nếu có dùng AI

## 8. Liên lạc
- Vướng quá 30 phút ở một chỗ: nhắn ngay cho người kia, đừng ngồi một mình.
- Mỗi tối nhắn ngắn trong nhóm: hôm nay làm gì, đã push chưa, mai làm gì, đang vướng gì.
- Cần đổi service hay đổi quy tắc: thống nhất trước rồi mới sửa code.
