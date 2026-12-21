# FIX_CHECKLIST.md – Bổ sung dự án theo checklist chấm điểm (bản nhóm 2 người)

File này dành cho AI agent (Claude Code hoặc tương tự) làm việc trong repo
`https://github.com/huyp17-hub/OOP-_-Bao-Cao-Cuoi-Ki`.
Mục tiêu: lấp các chỗ còn thiếu so với checklist chấm điểm `Checklist_BTL_LTHDT_v2.xlsx`, sheet **"Nhóm 02 người"**.

---

## 0. Đọc trước khi làm

### 0.1. Bối cảnh dự án
- Đề tài: Hệ thống quản lý nhà trẻ/mẫu giáo. C# .NET 10, Blazor Server + MudBlazor, SQLite.
- 4 project trong `src/`:
  - `Kindergarten.Domain`: entity, quy tắc, ngoại lệ, `Tuition/` (Strategy).
  - `Kindergarten.Application`: `IKindergartenRepository` và 6 service.
  - `Kindergarten.Infrastructure`: các repository SQLite, JSON và InMemory, cùng `SeedData`.
  - `Kindergarten.Web`: các trang, `RoleState`, `Program.cs` (DI).
- Test: `tests/Kindergarten.Tests` (xUnit), khoảng 81 test, đang đạt hết.
- Thành viên:
  - **Huy** (MSSV 202418915), git user `huyp17-hub`: Domain, Application, Infrastructure, trang Lớp học và Học phí.
  - **Kha** (MSSV 202418922), git user `Pham Nam Kha`: layout, vai trò, các trang Trẻ, Sức khỏe, Thực đơn, Phụ huynh, Tổng quan.

### 0.2. Quy tắc bắt buộc
1. **Header đầu mỗi file `.cs` mới** ghi đúng người phụ trách task:
   ```
   /*************************************************
   Mã sinh viên: 202418922
   Họ tên:       Phạm Nam Kha
   *************************************************/
   ```
   Task của Huy dùng `202418915 / Phạm Quốc Huy`.
2. **Task gắn nhãn `[KHA]` chỉ được làm trên máy của Kha.** Trước khi commit, chạy `git config user.name`. Nếu kết quả không phải tài khoản của Kha thì **dừng lại và báo**, không commit. Không dùng `--author` để giả danh người khác.
3. Comment và thông báo lỗi viết bằng tiếng Việt, theo phong cách code hiện có: XML doc `/// <summary>`, đặt tên PascalCase.
4. **Không sửa logic nghiệp vụ đang chạy đúng.** Chỉ thêm mới, trừ các chỗ sửa ghi rõ trong task.
5. Sau mỗi task: `dotnet build` không lỗi, `dotnet test` đạt hết. Mỗi task commit riêng theo quy ước `feat/fix/test/docs(phạm vi): mô tả`.
6. Làm trên nhánh riêng, tên nhánh ghi trong từng task. Xong thì mở PR vào `main`; người còn lại review rồi mới merge.
7. Mỗi task xong thì **thêm một dòng vào `AI_USAGE.md`** ghi cụ thể: ngày, ai, nhờ AI làm gì, đã tự kiểm tra bằng cách nào.
8. Agent giải thích ngắn gọn cho người phụ trách từng file đã tạo, vì **cả 2 người phải hiểu code** (tiêu chí 20).

---

## 1. Danh sách việc

| # | Task | Người | Tiêu chí checklist | Ưu tiên |
|---|---|---|---|---|
| T1 | Test cho phần của Kha (≥ 12 test) | KHA | 18, 19 | Cao |
| T2 | Thêm 2 sơ đồ tuần tự | KHA | 7 | Cao |
| T3 | Đường dẫn dữ liệu và đóng gói exe | HUY | 17, 19 | Cao |
| T4 | Tài liệu bài tập mở rộng tại chỗ | HUY + KHA | 12 | Cao |
| T5 | Bổ sung lớp thực thể (tùy chọn) | HUY | 2, 5 | Trung bình |
| T6 | Cập nhật báo cáo, README, bảng minh chứng | HUY + KHA | 1, 9, 20 | Cao |

Làm theo thứ tự T3 → T1 → T2 → T5 → T4 → T6. T6 làm cuối vì cần số trang của báo cáo sau khi đã sửa xong.

---

## T1 [KHA] – Test cho phần của Kha

**Nhánh:** `test/kha-services`
**Vì sao:** Tiêu chí 18 yêu cầu "≥ 20 test case chia đều 2 thành viên", nhưng hiện tất cả test đều do Huy commit.

**Việc cần làm:** tạo các file sau trong `tests/Kindergarten.Tests/`, viết theo cấu trúc Arrange–Act–Assert, dùng `InMemoryKindergartenRepository` cùng `SeedData` hoặc dữ liệu tự dựng như `ServiceTests.cs` đang làm.

1. `Application/MenuServiceTests.cs`, tối thiểu 5 test:
   - Thêm món vào bữa trưa thì `GetMenu(date)` có món đó.
   - Thêm trùng tên món trong cùng bữa thì ném `DuplicateDishException`.
   - Xóa món thì món biến mất.
   - Món có chất gây dị ứng mà một trẻ trong lớp bị dị ứng thì `GetAllergyWarnings` trả về cảnh báo đúng tên trẻ và đúng món.
   - Không có trẻ dị ứng thì danh sách cảnh báo rỗng.
2. `Application/HealthServiceTests.cs`, tối thiểu 4 test:
   - `Record` với 38,6 độ thì sự kiện `FeverDetected` được gọi đúng 1 lần.
   - `Record` với 36,8 độ thì không phát sự kiện.
   - Nhiệt độ ngoài khoảng hợp lệ, ví dụ 50, thì ném `InvalidHealthDataException`.
   - `GetHistory(childId, 7)` chỉ trả về các phiếu trong 7 ngày gần nhất.
3. Web: `RoleState` nằm ở project Web mà test project chưa tham chiếu.
   - Thêm `<ProjectReference>` tới `src/Kindergarten.Web/Kindergarten.Web.csproj` vào `Kindergarten.Tests.csproj`. Nếu tham chiếu được (cùng target framework) thì tạo `Web/RoleStateTests.cs`, tối thiểu 3 test:
     - Vai trò mặc định đúng như code hiện có.
     - `SetRole` thì `CurrentRole` đổi và `OnRoleChanged` được gọi.
     - `GetRoleDisplayName` trả đúng tên tiếng Việt cho từng vai trò (dùng `[Theory]`).
   - Nếu tham chiếu Web gây lỗi build thì bỏ mục 3, thay bằng thêm 3 test cho `DashboardService` hoặc `ChildService`.

**Tiêu chí xong:**
- Có ≥ 12 test mới, `dotnet test` đạt hết.
- Thêm dòng "Test của Kha: N test (MenuService, HealthService, RoleState)" vào `docs/test-output.txt`.
- Commit bằng tài khoản Kha, chia 2–3 commit (mỗi file test một commit).

---

## T2 [KHA] – Thêm 2 sơ đồ tuần tự

**Nhánh:** `docs/kha-sequence`
**Vì sao:** Tiêu chí 7 yêu cầu ≥ 4 sơ đồ, mỗi người 2. Hiện có 3 sơ đồ là `seq-enroll`, `seq-health` và `seq-tuition`. Quy ước: Huy phụ trách xếp lớp và học phí, Kha phụ trách sức khỏe và 2 sơ đồ mới dưới đây.

1. `docs/diagrams/seq-menu.mmd` và `.png`: **Lập thực đơn và cảnh báo dị ứng.**
   Luồng: `Menu.razor` → `MenuService.AddDish` → repository → `NutritionMenu` → lưu; sau đó `MenuService.GetAllergyWarnings` → duyệt trẻ trong lớp → tạo `AllergyWarning`. Có khối `alt` cho trường hợp món trùng thì ném `DuplicateDishException`.
2. `docs/diagrams/seq-parent.mmd` và `.png`: **Phụ huynh xem thông tin con.**
   Luồng: `ParentPortal.razor` → `ChildService` lấy danh sách con theo phụ huynh → `HealthService.GetHistory(childId, 7)` → `TuitionService` lấy học phí tháng.

**Yêu cầu:**
- **Tên hàm trong sơ đồ phải khớp đúng tên hàm thật trong code.** Đọc code trước rồi mới vẽ.
- Xuất PNG bằng `mmdc` (mermaid-cli). Nếu máy không có thì dùng cùng công cụ đã xuất các PNG hiện có.

**Tiêu chí xong:** có 2 file `.mmd` và 2 file `.png`, mở ra đọc được; commit bằng tài khoản Kha.

---

## T3 [HUY] – Đường dẫn dữ liệu và đóng gói exe

**Nhánh:** `fix/publish-path`
**Vì sao:** Tiêu chí 17 yêu cầu "1 tệp thực thi hoàn chỉnh, đường dẫn tương đối chạy được trên máy khác". Hiện `appsettings.json` có `"DataFile": "../../data/kindergarten.db"`, tính từ `ContentRootPath`. Khi publish, đường dẫn này trỏ ra ngoài thư mục chương trình.

**Việc cần làm:**
1. Sửa `src/Kindergarten.Web/appsettings.json` thành `"DataFile": "data/kindergarten.db"`.
2. Trong `Program.cs`, trước khi tạo repository:
   - Tính `dataFile` theo `AppContext.BaseDirectory` khi chạy bản publish, và theo `ContentRootPath` khi chạy `dotnet run`. Cách đơn giản: nếu `builder.Environment.IsDevelopment()` thì dùng `ContentRootPath`, ngược lại dùng `AppContext.BaseDirectory`.
   - Gọi `Directory.CreateDirectory(Path.GetDirectoryName(dataFile)!)` để thư mục `data/` tự được tạo.
   - Bọc việc mở database trong `try-catch`: lỗi thì ghi log rõ ràng bằng tiếng Việt kèm đường dẫn, rồi thoát.
   - Giữ nguyên comment hiện có; thêm comment giải thích vì sao tách hai trường hợp.
3. Kiểm tra `SqliteKindergartenRepository` hoặc `SeedData`: **database chưa tồn tại thì tự tạo và nạp dữ liệu mẫu.** Nếu chưa làm vậy thì bổ sung.
4. Tạo script `publish.ps1` (Windows) và `publish.sh` ở thư mục gốc:
   ```
   dotnet publish src/Kindergarten.Web -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish/win-x64
   ```
   Sau khi publish, copy kèm file `appsettings.json` nếu nó không được đóng vào exe.
5. Thêm `publish/` vào `.gitignore`.
6. Chạy thử: xóa thư mục `data`, chạy file exe trong `publish/win-x64` từ **một thư mục khác** (ví dụ copy sang `D:\test`), mở `http://localhost:5000`, kiểm tra có dữ liệu mẫu.
7. Trong README, thêm mục **"Chạy bản đóng gói"**: tải file zip, giải nén, chạy `Kindergarten.Web.exe`, mở trình duyệt ở địa chỉ nào.

**Tiêu chí xong:**
- `dotnet run` vẫn chạy như cũ.
- Bản publish chạy được khi đặt ở thư mục khác; database tạo cạnh file exe.
- Test vẫn đạt.
- File `KindergartenApp_win-x64.zip` được đính vào GitHub Release, hoặc để sẵn cho người dùng tự upload. **Không commit file exe vào repo.**

---

## T4 [HUY + KHA] – Tài liệu bài tập mở rộng tại chỗ

**Nhánh:** `docs/mo-rong`
**Vì sao:** Tiêu chí 12 yêu cầu "cả 2 thành viên thực hành mở rộng thêm chức năng/lớp mới ngay trên code". Giảng viên có thể yêu cầu làm ngay lúc chấm.

**Việc cần làm:** tạo `docs/mo-rong.md` gồm 2 bài. **Không commit code của bài vào `main`**, vì đây là bài để tự tập gõ lại. Mỗi bài cần có:
- đề bài;
- các file cần tạo hoặc sửa, và số dòng ước lượng;
- code mẫu đầy đủ;
- test đi kèm;
- giải thích vì sao **không phải sửa code cũ** (OCP), và mẫu thiết kế nào giúp điều đó.

**Bài của Huy (Strategy):** thêm luật `TeacherChildDiscountRule`, giảm 20% cho con của giáo viên.
- Cần thêm thuộc tính `IsTeacherChild` trên `ChildProfile` hoặc dùng một cờ trong `TuitionContext`. Chọn cách ít sửa nhất và ghi rõ là đã sửa gì.
- Cài `IDiscountRule`, đăng ký một dòng trong `Program.cs`.
- Thêm 2 test: trẻ là con giáo viên thì giảm 20%; cộng dồn với luật chính sách mà vượt 70% thì bị chặn ở 70%.

**Bài của Kha (Observer):** thêm lớp `FeverLogListener`, nghe sự kiện `HealthMonitor.FeverDetected` và ghi dòng `[giờ] Trẻ X sốt Y độ` vào `ILogger` hoặc file `data/fever-log.txt`.
- Đăng ký trong `Program.cs`; **không sửa `HealthMonitor`**.
- Thêm 1 test: gọi `Record` với 38,6 độ thì listener nhận được sự kiện.

Agent phải tự làm thử cả 2 bài trên một nhánh nháp, xác nhận build và test đạt, rồi **xóa nhánh nháp**, chỉ giữ lại tài liệu.

**Tiêu chí xong:** `docs/mo-rong.md` đủ để mỗi người tự gõ lại trong khoảng 10 phút.

---

## T5 [HUY] – Bổ sung lớp thực thể (tùy chọn, làm nếu còn thời gian)

**Nhánh:** `feat/attendance`
**Vì sao:** Tiêu chí 2 yêu cầu ≥ 15 lớp thực thể. Domain hiện có khoảng 11 lớp mang dữ liệu nghiệp vụ: Person, Parent, ChildProfile, KindergartenClass, Dish, NutritionMenu, AllergyWarning, DailyHealthCheck, TuitionBreakdown, TuitionContext, FeverDetectedEventArgs. Các lớp còn lại là ngoại lệ, luật và dịch vụ.

**Cách làm ít rủi ro nhất:** thêm các lớp thực thể **thật sự được dùng**. Không thêm lớp rỗng chỉ để đủ số.
1. `Teacher : Person` gồm `Qualification` và `PhoneNumber`. `KindergartenClass` có thuộc tính `HomeroomTeacher` (giáo viên chủ nhiệm, có thể null). Ghi đè `GetDisplayInfo()` hoặc phương thức tương đương ở `Person` nếu có, để thể hiện đa hình.
2. `AttendanceRecord` gồm `ChildId`, `Date`, `IsPresent`, `Reason`. Có thể đơn giản hóa bằng cách để `TuitionService` đếm số ngày đi học từ bản ghi này thay vì nhập tay. **Nếu việc đổi này làm ảnh hưởng logic học phí thì không đổi**, chỉ lưu và hiển thị.
3. `Address` dạng value object (`record`), dùng cho `Parent`.
4. `TuitionInvoice` gồm `ChildId`, `Month`, `Breakdown`, `IsPaid`, phương thức `MarkPaid()` và quy tắc không thanh toán hai lần (thêm BR10 cùng ngoại lệ tương ứng).

Với mỗi lớp mới:
- thêm vào schema SQLite, mapper DTO và `SeedData` nếu cần lưu;
- thêm ít nhất 1 test;
- cập nhật `class-domain.mmd` và `.png`.

**Tiêu chí xong:** có ≥ 15 lớp thực thể; build và test đạt; sơ đồ lớp tổng thể có ≥ 16 lớp và khớp với code.

---

## T6 [HUY + KHA] – Cập nhật báo cáo, README và bảng minh chứng

**Nhánh:** `docs/checklist`

1. **Báo cáo `docs/report/report.md`**:
   - Mục 1.2: thêm bảng **"Phân công use case"**. Huy: UC03, UC08 và phần nghiệp vụ phía sau. Kha: UC01, UC02, UC04, UC05, UC06, UC07, UC09 ở phần giao diện. Kiểm tra lại mã UC theo đúng báo cáo hiện có.
   - Mục 2.3: thêm 2 sơ đồ mới của T2, mỗi sơ đồ ghi rõ người phụ trách.
   - Mục 2.4: mỗi mẫu thiết kế ghi người phụ trách. Huy: Strategy, Repository. Kha: Observer (phía đăng ký nghe ở `Health.razor`), Facade (các trang chỉ gọi service). Thêm đoạn **"Đánh giá hiệu quả"**: nhờ mẫu nào mà thêm tính năng gì không phải sửa code cũ, dẫn sang `docs/mo-rong.md`.
   - Mục 4.3: cập nhật số test và bảng chia test theo người.
   - Mục 4.5: thêm cách chạy bản đóng gói (từ T3).
   - Mục 5.1: cập nhật số commit theo `git shortlog -sn` mới nhất.
   - Mục 5.2: khớp với `AI_USAGE.md`.
   - Xuất lại `report.docx` và `report.pdf` bằng đúng công cụ đã dùng trước đó (xem lịch sử commit của `docs/report/`). Nếu không xác định được công cụ thì dùng `pandoc` và báo lại cho người dùng.
2. **`docs/CHECKLIST.md`**: bảng 20 dòng theo đúng 20 tiêu chí của sheet "Nhóm 02 người". Các cột:
   `# | Yêu cầu | Minh chứng trong báo cáo (Mục, Trang X–Y theo report.pdf mới) | Minh chứng trong code (file / lớp / hàm) | Người phụ trách`.
   - Số trang lấy từ `report.pdf` sau khi xuất lại (dùng `pdftotext` để dò tiêu đề mục).
   - **Chỉ ghi những gì thật sự có.** Tiêu chí nào chưa đạt thì ghi "Chưa đạt" kèm lý do. Không bịa.
   - Thêm bảng thứ hai **"Mô tả chi tiết thiết kế & code"**, theo cột bên phải của checklist: `Thành phần | Mô tả thiết kế | Cài đặt trong code | Chú giải`. Các dòng: Module 1.0 (Domain cơ sở), Module 1.1 (kế thừa và đa hình: Person/Parent/ChildProfile/Teacher, DomainException), Design Pattern 1 (Strategy), Design Pattern 2 (Observer), Design Pattern 3 (Repository), Facade, Kiến trúc đóng gói (4 tầng, appsettings, bộ test).
3. **README.md**: thêm mục "Phân công", "Chạy bản đóng gói", "Chạy test", và đường dẫn tới `docs/CHECKLIST.md`.

**Tiêu chí xong:** người dùng có thể chép thẳng nội dung `docs/CHECKLIST.md` sang file Excel checklist.

---

## 2. Kiểm tra cuối cùng (agent làm và báo cáo)

- [ ] `dotnet build` báo 0 lỗi; `dotnet test` đạt hết và có ghi số lượng.
- [ ] `git shortlog -sn` có ghi số commit mỗi người. **Không tạo commit rỗng hay commit vụn chỉ để đủ số.**
- [ ] Bản publish chạy được ở thư mục khác.
- [ ] Có ≥ 4 sơ đồ tuần tự, tên hàm khớp với code.
- [ ] Mỗi file `.cs` mới có header đúng người.
- [ ] `AI_USAGE.md` đã cập nhật cho từng task.
- [ ] Danh sách file mới hoặc đã sửa, kèm một câu giải thích mỗi file, để Huy và Kha đọc hiểu trước buổi chấm.
