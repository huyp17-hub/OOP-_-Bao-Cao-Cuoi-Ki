# Bảng đối chiếu checklist chấm điểm (nhóm 2 người)

Số trang tính theo số thứ tự trang của `docs/report/report.pdf`. Báo cáo sửa lại thì phải dò lại số trang.

Nhóm soạn bảng này khi chưa có file `Checklist_BTL_LTHDT_v2.xlsx` trong repo:

- Cột "Yêu cầu" của các dòng 2, 7, 12, 17, 18 ghi theo phần đã trích từ checklist.
- Các dòng 1, 5, 9, 19, 20 ghi theo nội dung công việc liên quan, **cần đối chiếu lại câu chữ với Excel**.
- Các dòng 3, 4, 6, 8, 10, 11, 13–16 **chưa có nội dung tiêu chí**. Chép câu chữ từ Excel vào, rồi lấy minh chứng phù hợp ở mục 3.

## 1. Bảng 20 tiêu chí

| # | Yêu cầu | Minh chứng trong báo cáo | Minh chứng trong code | Người phụ trách |
|---|---|---|---|---|
| 1 | Phân tích use case, có phân công cho từng thành viên (đối chiếu lại) | Mục 1.2, trang 3–4; Mục 1.3, trang 4–6 | `docs/analysis.md`, `docs/diagrams/usecase.puml` | Huy: UC03, UC08. Kha: UC01, UC02, UC04–UC07, UC09 |
| 2 | ≥ 15 lớp thực thể | Mục 1.4, trang 6–7 | **Đạt, 15 lớp** trong `Kindergarten.Domain`: `Person`, `Parent`, `ChildProfile`, `Teacher`, `Address`, `KindergartenClass`, `AttendanceRecord`, `DailyHealthCheck`, `FeverDetectedEventArgs`, `NutritionMenu`, `Dish`, `AllergyWarning`, `TuitionContext`, `TuitionBreakdown`, `TuitionInvoice` | Huy |
| 3 | *Chưa có nội dung tiêu chí* | | | |
| 4 | *Chưa có nội dung tiêu chí* | | | |
| 5 | Sơ đồ lớp tổng thể ≥ 16 lớp, khớp code (đối chiếu lại) | Mục 2.2, trang 9–11 | **Đạt**: `docs/diagrams/class-domain.mmd` có 28 lớp, `docs/diagrams/class-overview.mmd` | Huy |
| 6 | *Chưa có nội dung tiêu chí* | | | |
| 7 | ≥ 4 sơ đồ tuần tự, mỗi người 2 | Mục 2.3, trang 11–13 | **Chưa đạt**: mới có 3 sơ đồ `seq-enroll`, `seq-tuition` (Huy), `seq-health` (Kha phụ trách). Còn thiếu `seq-menu` và `seq-parent` | Huy, Kha |
| 8 | *Chưa có nội dung tiêu chí* | | | |
| 9 | Mẫu thiết kế, người phụ trách và đánh giá hiệu quả (đối chiếu lại) | Mục 2.4, trang 14–16 | Strategy: `IDiscountRule`, `TuitionFeeCalculator`. Repository: `IKindergartenRepository`. Observer: `HealthMonitor.FeverDetected`, `Health.razor`. Facade: `Application/Services` | Huy: Strategy, Repository, phía phát của Observer. Kha: phía nghe của Observer, phía gọi Facade |
| 10 | *Chưa có nội dung tiêu chí* | | | |
| 11 | *Chưa có nội dung tiêu chí* | | | |
| 12 | Cả 2 thành viên thực hành mở rộng thêm chức năng/lớp mới ngay trên code | Mục 2.4, trang 14–16 (Đánh giá hiệu quả) | **Đã có bài và lời giải, hai người cần tự gõ lại**: `docs/mo-rong.md`. Bài 1 `TeacherChildDiscountRule`, bài 2 `FeverLogListener` | Huy: bài 1. Kha: bài 2 |
| 13 | *Chưa có nội dung tiêu chí* | | | |
| 14 | *Chưa có nội dung tiêu chí* | | | |
| 15 | *Chưa có nội dung tiêu chí* | | | |
| 16 | *Chưa có nội dung tiêu chí* | | | |
| 17 | 1 tệp thực thi hoàn chỉnh, đường dẫn tương đối chạy được trên máy khác | Mục 4.5, trang 21 | **Đạt ở mức đã thử**: `publish.ps1`, `Program.cs`, `appsettings.json`. Đã chạy ở thư mục khác trên cùng máy, chưa thử trên máy thứ hai. Cần đăng file zip lên GitHub Releases | Huy |
| 18 | ≥ 20 test case chia đều 2 thành viên | Mục 4.3, trang 19–20 | **Chưa đạt phần chia đều**: có 98 test nhưng đều do Huy viết. Còn thiếu test của Kha cho `MenuService`, `HealthService`, `RoleState` | Huy, Kha |
| 19 | Kết quả kiểm thử và bản chạy được (đối chiếu lại) | Mục 4.3, trang 19–20; Mục 4.4, trang 20–21; Mục 4.5, trang 21 | 98/98 test đạt, `docs/test-output.txt`, `docs/manual-test.md` | Huy, Kha |
| 20 | Cả 2 thành viên cùng đóng góp và hiểu code (đối chiếu lại) | Mục 5.1, trang 22; Mục 5.2, trang 22–23 | Nhánh `main` ngày 21/12/2026: Huy 40 commit, Kha 10 commit. `AI_USAGE.md`, `TRAO_DOI.md`. Phần hiểu code phải tự ôn trước buổi chấm | Huy, Kha |

## 2. Mô tả chi tiết thiết kế & code

| Thành phần | Mô tả thiết kế | Cài đặt trong code | Chú giải |
|---|---|---|---|
| Module 1.0: Domain cơ sở | Entity tự kiểm tra dữ liệu của mình, quy tắc BR01–BR10 không phụ thuộc giao diện hay database | `Entities/`, `Rules/GradeRules.cs`, `Rules/PhoneRules.cs`, `Tuition/` trong `Kindergarten.Domain` | Đóng gói: `ChildProfile.ClassId` là `internal set`, danh sách trả ra dạng chỉ đọc |
| Module 1.1: Kế thừa và đa hình | `Person` trừu tượng là lớp cha của `Parent`, `ChildProfile`, `Teacher`. `DomainException` là lớp cha của các ngoại lệ nghiệp vụ | `Person.GetInfo()` là `abstract`, ba lớp con `override`; 6 ngoại lệ trong `Exceptions/` | `ToString()` ở lớp cha gọi `GetInfo()` của lớp con. Giao diện chỉ cần bắt `DomainException` |
| Design Pattern 1: Strategy | Mỗi luật giảm học phí là một lớp, bộ tính nhận danh sách luật | `IDiscountRule`, `SiblingDiscountRule`, `PolicyDiscountRule`, `TuitionFeeCalculator.Calculate` | Thêm luật bằng lớp mới và một dòng đăng ký, xem bài 1 trong `mo-rong.md` |
| Design Pattern 2: Observer | Nơi ghi phiếu phát sự kiện khi trẻ sốt, nơi cần thì đăng ký nghe | `HealthMonitor.FeverDetected`, `HealthService.FeverDetected`, `Health.razor` (`HandleFeverDetected`, `Dispose`) | Handler lỗi không chặn handler khác. Trang dùng `InvokeAsync` vì sự kiện có thể đến từ phiên khác |
| Design Pattern 3: Repository | Service chỉ biết interface, không biết dữ liệu lưu ở đâu | `IKindergartenRepository`; `InMemoryKindergartenRepository` là lớp cha của bản SQLite và bản JSON | Test dùng bản trong bộ nhớ, web dùng SQLite |
| Facade | Mỗi nhóm chức năng có một service, trang chỉ gọi một hàm | `ChildService`, `EnrollmentService`, `AttendanceService`, `HealthService`, `MenuService`, `TuitionService`, `DashboardService` | Ví dụ `EnrollmentService.Enroll(childId, classId)` gồm tìm trẻ, tìm lớp, kiểm tra BR01–BR03 và lưu |
| Kiến trúc đóng gói | 4 tầng, phụ thuộc hướng vào Domain; cấu hình tách khỏi code | 4 project trong `src/`, DI trong `Program.cs`, `appsettings.json`, `publish.ps1`, `tests/Kindergarten.Tests` | Domain không tham chiếu project nào. Đường dẫn database là đường dẫn tương đối |

## 3. Minh chứng có sẵn theo chủ đề

Dùng để điền các dòng còn trống ở mục 1.

| Chủ đề | Báo cáo | Code |
|---|---|---|
| Mô tả bài toán | Mục 1.1, trang 3 | `docs/analysis.md` |
| Quy tắc nghiệp vụ | Mục 1.5, trang 7 | `Kindergarten.Domain` |
| Kiến trúc tầng | Mục 2.1, trang 8–9 | `docs/diagrams/layers.mmd` |
| Đóng gói | Mục 3.1, trang 17 | `Person.FullName`, `KindergartenClass.Enroll` |
| Kế thừa | Mục 3.2, trang 17 | `Person`, `DomainException`, `InMemoryKindergartenRepository` |
| Đa hình | Mục 3.3, trang 17 | `Person.GetInfo()`, `IDiscountRule.GetRate()`, `Save()` |
| Trừu tượng | Mục 3.4, trang 18 | `Person`, `IDiscountRule`, `IKindergartenRepository` |
| SOLID | Mục 3.5, trang 18 | Bảng trong báo cáo |
| Tổ chức mã nguồn, quy ước | Mục 4.1, trang 19 | `src/`, `tests/` |
| Lưu trữ dữ liệu | Mục 4.2, trang 19 | `SqliteKindergartenRepository`, `schema.sql` |
| Xử lý ngoại lệ | Mục 3.2, trang 17 | `Exceptions/`, khối `try/catch` trong `Program.cs` và các trang |
| Giao diện | Mục 6, trang 24–28 | `Components/Pages/` |
| Kết quả, hạn chế, hướng phát triển | Mục 7, trang 29 | – |
