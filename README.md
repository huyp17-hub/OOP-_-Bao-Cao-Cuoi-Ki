# Hệ thống quản lý nhà trẻ/mẫu giáo

Đồ án cuối kỳ học phần Lập trình hướng đối tượng.

| Mã sinh viên | Họ tên |
|---|---|
| 202418915 | Phạm Quốc Huy |
| 202418922 | Phạm Nam Kha |

Repo: https://github.com/huyp17-hub/OOP-_-Bao-Cao-Cuoi-Ki

## Phân công

| Thành viên | Phần phụ trách |
|---|---|
| Phạm Quốc Huy | Domain, Application, Infrastructure, trang Lớp học (UC03) và Học phí (UC08), đóng gói chương trình |
| Phạm Nam Kha | Layout, chọn vai trò, các trang Trẻ & Phụ huynh (UC01, UC02), Sức khỏe (UC04, UC05), Thực đơn (UC06, UC07), Phụ huynh (UC09), Tổng quan |

Bảng đối chiếu với checklist chấm điểm: [docs/CHECKLIST.md](docs/CHECKLIST.md). Bài tập mở rộng tại chỗ: [docs/mo-rong.md](docs/mo-rong.md).

## Giới thiệu

Trường mầm non thường quản lý trẻ bằng sổ sách nên hay sai: xếp trẻ vào lớp không đúng tuổi, quên báo phụ huynh khi trẻ sốt, cho trẻ ăn món bị dị ứng, tính sai học phí khi có giảm trừ.

Bọn em làm một ứng dụng web để nhà trường quản lý hồ sơ trẻ, lớp học, sức khỏe hằng ngày, thực đơn và học phí ở một chỗ. Các quy tắc nghiệp vụ (BR01–BR10) do hệ thống tự kiểm tra.

Ứng dụng không có đăng nhập thật. Ở trang đầu, người dùng chọn một trong 5 vai trò: Quản lý, Giáo viên, Nhân viên dinh dưỡng, Kế toán, Phụ huynh. Mỗi vai trò chỉ thấy menu của mình.

## Công nghệ

- .NET 10, C#
- Blazor Server (Interactive Server) và MudBlazor 9
- SQLite qua `Microsoft.Data.Sqlite`
- xUnit để viết test

## Cài đặt và chạy

Cần cài [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/huyp17-hub/OOP-_-Bao-Cao-Cuoi-Ki.git
cd OOP-_-Bao-Cao-Cuoi-Ki
dotnet build
dotnet run --project src/Kindergarten.Web
```

Mở trình duyệt ở địa chỉ hiện trong cửa sổ lệnh (mặc định `http://localhost:5194`).

Lần chạy đầu, chương trình tự tạo file `data/kindergarten.db` và nạp dữ liệu mẫu: 4 phụ huynh, 10 trẻ, 4 lớp (Nhà trẻ 1, Mầm 1, Chồi 1, Lá 1), 5 giáo viên, phiếu sức khỏe, điểm danh và thực đơn. Database của bản cũ được tự nâng cấp, giữ nguyên dữ liệu. Muốn quay về dữ liệu mẫu thì xóa thư mục `data/` rồi chạy lại.

## Chạy bản đóng gói

Dùng cho máy Windows 64-bit, không cần cài .NET.

1. Tải `KindergartenApp_win-x64.zip` ở mục [Releases](https://github.com/huyp17-hub/OOP-_-Bao-Cao-Cuoi-Ki/releases) của repo.
2. Giải nén ra một thư mục có quyền ghi (không để trong `Program Files`).
3. Chạy `Kindergarten.Web.exe`, giữ cửa sổ lệnh mở.
4. Mở trình duyệt ở `http://localhost:5000`.

Database nằm ở `data/kindergarten.db` cạnh file exe, lần chạy đầu tự tạo kèm dữ liệu mẫu. Nếu cổng 5000 đang bận thì chạy `Kindergarten.Web.exe --urls http://localhost:5050`.

Tự đóng gói từ mã nguồn: chạy `./publish.ps1` (Windows) hoặc `./publish.sh`. Kết quả nằm ở `publish/win-x64`, file zip ở `publish/KindergartenApp_win-x64.zip`.

## Cấu trúc thư mục

```
├── src/
│   ├── Kindergarten.Domain/          Entity, quy tắc nghiệp vụ, ngoại lệ
│   ├── Kindergarten.Application/     Service và interface kho dữ liệu
│   ├── Kindergarten.Infrastructure/  Lưu dữ liệu bằng SQLite (và JSON), dữ liệu mẫu
│   └── Kindergarten.Web/             Giao diện Blazor + MudBlazor
├── tests/Kindergarten.Tests/         Test xUnit
└── docs/
    ├── analysis.md                   Phân tích nghiệp vụ, đặc tả use case
    ├── CHECKLIST.md                  Đối chiếu với checklist chấm điểm
    ├── mo-rong.md                    Hai bài tập mở rộng (Strategy, Observer)
    ├── manual-test.md                Kiểm thử thủ công UC01–UC09
    ├── test-output.txt               Kết quả chạy test
    ├── diagrams/                     Sơ đồ use case, lớp, tầng, tuần tự, database
    └── screenshots/                  Ảnh chụp giao diện
```

## Kiến trúc 4 tầng

![Sơ đồ tầng](docs/diagrams/layers.png)

- **Domain**: các lớp nghiệp vụ như `ChildProfile`, `KindergartenClass`, `DailyHealthCheck`, `NutritionMenu`, `TuitionFeeCalculator`. Toàn bộ quy tắc BR01–BR10 nằm ở đây. Tầng này không phụ thuộc tầng nào khác.
- **Application**: 7 service (`ChildService`, `EnrollmentService`, `AttendanceService`, `HealthService`, `MenuService`, `TuitionService`, `DashboardService`) để giao diện gọi, và interface `IKindergartenRepository`.
- **Infrastructure**: cài đặt `IKindergartenRepository` bằng SQLite (`SqliteKindergartenRepository`), có thêm bản lưu file JSON.
- **Web**: các trang `.razor`. Trang chỉ gọi service, không tự tính nghiệp vụ. Lỗi nghiệp vụ được bắt và hiện bằng Snackbar.

Sơ đồ lớp: [Domain](docs/diagrams/class-domain.png), [tổng quan](docs/diagrams/class-overview.png). Sơ đồ database: [database.png](docs/diagrams/database.png).

## Mẫu thiết kế

| Mẫu | Ở đâu | Giải quyết gì |
|---|---|---|
| Strategy | `IDiscountRule`, `SiblingDiscountRule`, `PolicyDiscountRule`, dùng trong `TuitionFeeCalculator` | Mỗi luật giảm học phí là một lớp riêng. Thêm luật mới chỉ cần viết lớp mới và đăng ký trong `Program.cs`, không phải sửa bộ tính học phí |
| Observer | Event `FeverDetected` của `HealthMonitor` | Khi ghi phiếu sức khỏe có sốt, các trang đang mở tự nhận cảnh báo mà `HealthMonitor` không cần biết ai đang nghe |
| Repository | `IKindergartenRepository` và các lớp cài đặt ở Infrastructure | Service không biết dữ liệu lưu ở đâu. Em đã đổi từ JSON sang SQLite mà không sửa service nào |
| Facade | 7 service ở Application | Giao diện chỉ gọi một hàm, ví dụ `EnrollmentService.Enroll(childId, classId)`. Việc tìm trẻ, kiểm tra quy tắc và lưu nằm bên trong |

Sơ đồ tuần tự: [xếp lớp](docs/diagrams/seq-enroll.png), [sức khỏe và cảnh báo sốt](docs/diagrams/seq-health.png), [học phí](docs/diagrams/seq-tuition.png).

## Quy tắc nghiệp vụ

| Mã | Quy tắc |
|---|---|
| BR01 | Khối theo tuổi (tháng): Nhà trẻ 18–35, Mầm 36–47, Chồi 48–59, Lá 60–71 |
| BR02 | Sĩ số tối đa: Nhà trẻ 20, Mầm 25, Chồi 30, Lá 35. Mỗi trẻ chỉ thuộc một lớp |
| BR03 | Không xếp trẻ vào lớp sai khối hoặc lớp đã đủ sĩ số |
| BR04 | Từ 37,5°C là sốt, báo phụ huynh. Từ 38,5°C yêu cầu đón về |
| BR05 | Nhiệt độ hợp lệ 34–43°C, cân nặng lớn hơn 0 và không quá 50 kg |
| BR06 | Mỗi ngày 3 bữa (sáng, trưa, xế). Một bữa không có hai món trùng tên. Món có chất trẻ dị ứng phải được cảnh báo |
| BR07 | Học phí tháng = học phí cơ bản theo khối + 35.000đ × số ngày đi học |
| BR08 | Con thứ hai trở đi trong gia đình được giảm 10% học phí cơ bản |
| BR09 | Diện chính sách được giảm 50% học phí cơ bản. Tổng giảm tối đa 70%, không giảm tiền ăn |
| BR10 | Học phí mỗi tháng của một trẻ chỉ thu một lần. Đã thu thì giữ nguyên số tiền trên hóa đơn |

Học phí cơ bản: Nhà trẻ 3.000.000đ, Mầm 2.800.000đ, Chồi 2.600.000đ, Lá 2.500.000đ.

## Giao diện

| | |
|---|---|
| Chọn vai trò ![](docs/screenshots/01-chon-vai-tro.png) | Hồ sơ trẻ ![](docs/screenshots/02-tre-tim-kiem.png) |
| Báo lỗi xếp lớp sai khối ![](docs/screenshots/04-loi-xep-lop.png) | Lớp học ![](docs/screenshots/05-lop-hoc.png) |
| Cảnh báo sốt ![](docs/screenshots/06-canh-bao-sot.png) | Thực đơn và cảnh báo dị ứng ![](docs/screenshots/07-thuc-don-di-ung.png) |
| Học phí tháng ![](docs/screenshots/08-hoc-phi.png) | Cổng phụ huynh ![](docs/screenshots/09-cong-phu-huynh.png) |
| Trang tổng quan ![](docs/screenshots/10-tong-quan.png) | Phụ huynh ![](docs/screenshots/03-phu-huynh.png) |

## Chạy test

```bash
dotnet test
```

Hiện có **98 test**, chia theo tầng: Domain (người, lớp, sức khỏe, thực đơn, học phí, hóa đơn), Application (service) và Infrastructure (lưu và đọc lại bằng JSON, SQLite). Tất cả đều đạt, kết quả lưu ở `docs/test-output.txt`.

Phần kiểm thử bằng tay trên giao diện cho UC01–UC09 ghi ở `docs/manual-test.md`.
