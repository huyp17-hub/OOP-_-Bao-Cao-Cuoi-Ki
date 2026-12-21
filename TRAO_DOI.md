# Trao đổi công việc: Huy và Kha

File này ghi những phần cần sửa và câu hỏi giữa hai người.

**Cách dùng**
- Trước khi đọc hoặc sửa: `git checkout main && git pull`.
- Làm xong việc nào thì đổi `[ ]` thành `[x]`, ghi thêm ngày và mã commit ở cuối dòng.
- Muốn hỏi hoặc nhờ sửa thì thêm dòng vào mục 3.
- Riêng file này được commit thẳng lên `main`, để hai người thấy ngay: `git commit -m "docs: cập nhật trao đổi"`.

---

## 1. Việc của Kha (hạn: tối 13/12)

Giao diện đã merge vào `main` ngày 11/12. Việc còn lại là thay dữ liệu giả bằng dữ liệu thật từ service.

Tạo nhánh mới từ `main`: `git checkout -b feature/noi-service`. Nên làm theo thứ tự dưới đây.

**Áp dụng cho cả 5 trang**
- Thêm `@using Kindergarten.Application.Services` và `@inject` service cần dùng.
- Xóa dữ liệu mẫu và dòng thông báo "đang hiển thị dữ liệu mẫu".
- Không tự tính nghiệp vụ trong trang.
- Khi lưu, bắt `DomainException` (trong `Kindergarten.Domain.Exceptions`) và `ArgumentException`, rồi hiện `ex.Message` bằng Snackbar.

### 1.1. Trẻ & Phụ huynh: `Children.razor`
Dùng `ChildService`.
- [X] Danh sách và tìm kiếm dùng `GetChildren(keyword)`; thêm, sửa dùng `AddChild`, `UpdateChild`
- [X] Bỏ ô nhập mã, hệ thống tự sinh `TR001`
- [X] Chọn phụ huynh có sẵn từ `GetParents()`. Hiện mỗi lần thêm trẻ lại tạo phụ huynh mới, nên anh chị em không được giảm học phí (**sai BR08**)
- [X] Khi sửa trẻ, khóa ô ngày sinh, giới tính và phụ huynh (Domain không cho đổi)
- [X] Thêm tab Phụ huynh: bảng, số con, thêm và sửa (UC02)
- [X] Thêm cột ngày sinh và lớp vào bảng trẻ

### 1.2. Sức khỏe: `Health.razor`
Dùng `HealthService`, `EnrollmentService`.
- [X] Chọn lớp (`GetClasses()`) và ngày, hiện các trẻ trong lớp để nhập
- [X]  Lưu bằng `Record(...)`, đọc bằng `GetChecks(classId, date)`
- [X] Xóa `ClassifyPreviewStatus`, dùng `check.Status`. Hiện nhập 50°C vẫn lưu được (**sai BR05**)
- [X] Nhiệt độ và cân nặng đổi từ `decimal` sang `double`
- [X] Đăng ký `FeverDetected` trong `OnInitialized`, hủy trong `Dispose`; handler gọi `InvokeAsync(StateHasChanged)`
- [X] Tô vàng trẻ sốt, tô đỏ trẻ cần đón về
- [X] Xem lịch sử 7 ngày bằng `GetHistory(childId, 7)`

### 1.3. Thực đơn: `Menu.razor`
Dùng `MenuService`, `EnrollmentService`.
- [X] Đổi ngày thì tải lại bằng `GetMenu(date)`
- [X] Thêm, xóa món bằng `AddDish`, `RemoveDish`. Hiện thêm được món trùng tên trong một bữa (**sai BR06**)
- [X] Thêm ô năng lượng (kcal)
- [X] Thêm ô chọn lớp, cảnh báo lấy từ `GetAllergyWarnings(date, classId)`

### 1.4. Phụ huynh: `ParentPortal.razor`
Dùng `ChildService`, `EnrollmentService`, `HealthService`, `TuitionService`.
- [X] Chọn phụ huynh trước, rồi chọn con
- [X] Học phí dùng `Calculate(childId, year, month)`, xóa công thức tự viết. Hiện đang giảm cả tiền ăn (**sai BR09**)
- [X] Lịch sử sức khỏe dùng `GetHistory(childId, 7)`

### 1.5. Tổng quan: `Dashboard.razor`
Dùng `DashboardService`, `HealthService`, `EnrollmentService`.
- [X] 4 thẻ số liệu từ `GetSummary()`, đổi thẻ "Thực đơn hôm nay" thành "Lớp đã đủ sĩ số"
- [X] Trẻ sốt hôm nay từ `GetFeverToday()`
- [X] Bảng sĩ số lớp từ `GetClasses()`, dùng `Capacity` và `IsFull` có sẵn

### 1.6. Sửa nhỏ
- [X] Tách `UserRole` ra file riêng, đổi header trong `RoleState.cs` theo mẫu chung
- [X] Xóa `NavMenu.razor.css` vì không còn dùng

**Xong khi:** `dotnet build` không cảnh báo, `dotnet test` đạt, đã thử nhập sai, đã mở Pull Request vào `main`.

---

## 2. Việc của Huy

- [x] Repository JSON, 6 service, đăng ký DI (11/12)
- [x] Merge nhánh của Kha, đăng ký `RoleState` trong `Program.cs` (11/12)
- [x] Trang Lớp học `Classes.razor` (13/12, a1f216e)
- [x] Trang Học phí `Tuition.razor` (13/12, 4f3d837)
- [x] Bổ sung nội dung `docs/analysis.md` và `usecase.puml` (13/12, 2290313)
- [x] Chuyển lưu trữ sang database SQLite, theme chung cho giao diện (11/12, 024f893, 0468624)
- [x] Xem và merge nhánh `feature/noi-service` của Kha (14/12, d981bb4)
- [x] Sửa sau review: cảnh báo sốt khi mở nhiều trình duyệt, ô sức khỏe để trống, thông báo lỗi bỏ đuôi `(Parameter ...)` (14/12, 7b6a936, 24e8e57)
- [x] Kiểm thử thủ công UC01–UC09, ảnh chụp, kết quả test (14/12, `docs/manual-test.md`)
- [x] Sơ đồ lớp, tầng, 3 sơ đồ tuần tự, xuất PNG (14/12, `docs/diagrams/`)
- [x] README và báo cáo bản nháp (14/12, `docs/report/`)

Để tránh xung đột, Kha không sửa `Classes.razor`, `Tuition.razor`, `Program.cs` và các tầng Domain, Application, Infrastructure. Cần đổi gì ở đó thì ghi vào mục 3.

---

## 3. Hỏi đáp và nhờ sửa

Thêm dòng mới ở cuối bảng. Trạng thái: `Chờ` hoặc `Xong`.

| Ngày | Từ → Đến | Nội dung | Trả lời | Trạng thái |
|---|---|---|---|---|
| 11/12 | Huy → Kha | Xem mục 1, thấy chỗ nào chưa rõ hoặc không kịp thì ghi vào đây | | Xong |
| 14/12 | Kha → Huy | Đã hoàn thành toàn bộ mục 1 trên nhánh `feature/noi-service` (commit `ad5ccea`), build/test đạt và đã mở PR vào `main` | Đã xem và gộp vào `feature/database` rồi gộp vào `main`. Có sửa thêm 3 chỗ, xem mục 2 | Xong |
| 14/12 | Huy → Kha | Sơ đồ tuần tự, README, ảnh chụp đã làm luôn cho kịp. Nhờ Kha đọc soát `docs/report/report.docx`, nhất là mục 4.4 và 6 (giao diện), kiểm tra lại ảnh, ghi chỗ cần sửa vào đây trước tối 16/12 | | Chờ |
| 21/12 | Huy → Kha | Đã thêm giáo viên, điểm danh, hóa đơn (BR10), đóng gói exe, `docs/CHECKLIST.md`, `docs/mo-rong.md`. `Parent.Address` giờ là kiểu `Address`, có sửa một dòng ở `Children.razor`. Còn 2 việc phải do Kha tự commit: (1) ít nhất 12 test cho `MenuService`, `HealthService`, `RoleState`; (2) sơ đồ tuần tự `seq-menu` và `seq-parent`. Xong thì cập nhật mục 2.3, 4.3 của báo cáo và dòng 7, 18 của checklist | | Chờ |
