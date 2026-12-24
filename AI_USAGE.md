# Nhật ký sử dụng AI

| Ngày | Đã hỏi AI gì | AI gợi ý gì | Đã kiểm tra và sửa gì |
|---|---|---|---|
| 09/12/2026 | Hỏi cách viết regex validate số điện thoại trong C# | Gợi ý dùng `GeneratedRegex` với pattern `^0\d{9}$` | Đã thử và dùng được, tự viết phần còn lại |
| 10/12/2026 | Hỏi cách thiết kế `RoleState`, `MainLayout`, `NavMenu` phân quyền 5 vai trò và giao diện MudBlazor cho 5 trang (`Children`, `Health`, `Menu`, `Dashboard`, `ParentPortal`) | Gợi ý lưu vai trò bằng Scoped service `RoleState` và bố cục biểu mẫu, bảng dữ liệu, thẻ thống kê dùng thực thể `Kindergarten.Domain` | Đã kiểm thử chọn vai trò trên trình duyệt, sửa lỗi thuộc tính `MudGrid`, biên dịch `0 Error(s)` và thêm header sinh viên |
| 11/12/2026 | Nhờ Claude Code viết repository, service và DI (Ngày 3) | Code và test | Đã chạy build và test |
| 13/12/2026 | Nhờ Claude Code viết trang Lớp học, Học phí và tài liệu phân tích | Code và nội dung | Đã chạy build, test và mở thử trang |
| 14/12/2026 | Hỏi cách nối 5 trang giao diện MudBlazor (`Children`, `Health`, `Menu`, `ParentPortal`, `Dashboard`) với các service tầng `Application` (`ChildService`, `EnrollmentService`, `HealthService`, `MenuService`, `TuitionService`, `DashboardService`) và tách `UserRole` | Gợi ý cách gọi service, đăng ký/hủy sự kiện `FeverDetected`, xử lý ngoại lệ `DomainException` bằng `Snackbar`, và cập nhật thuộc tính `MudTabs` | Đã chạy build, test |
| 14/12/2026 | Nhờ Claude Code review và gộp nhánh của Kha, viết kịch bản kiểm thử, sơ đồ, README và bản nháp báo cáo | Code, sơ đồ và nội dung | Đã chạy build, test, kiểm thử trên trình duyệt và đọc lại báo cáo |
| 21/12/2026 | Huy nhờ Claude Code sửa đường dẫn dữ liệu và viết script đóng gói exe (T3) | Sửa `Program.cs`, `appsettings`, `publish.ps1`, `publish.sh` | Chạy 81 test, chạy exe ở thư mục khác, thử database hỏng |
| 21/12/2026 | Huy nhờ Claude Code thêm giáo viên, điểm danh, địa chỉ, hóa đơn học phí BR10 (T5) | Code Domain, service, SQLite, trang Lớp học và Học phí, 17 test, sơ đồ | Chạy 98 test, thử trên trình duyệt, thử nâng cấp bản sao database cũ |
| 21/12/2026 | Huy nhờ Claude Code soạn 2 bài tập mở rộng `docs/mo-rong.md` (T4) | Đề bài, code mẫu, 3 test | Làm thử trên nhánh nháp, 101 test đạt, đã xóa nhánh nháp |
| 21/12/2026 | Huy nhờ Claude Code cập nhật báo cáo, README và bảng minh chứng `docs/CHECKLIST.md` (T6) | Nội dung, số trang, xuất lại Word và PDF | Đối chiếu số test, số commit và tên lớp với code; cần đọc lại trước khi nộp |
| 21/12/2026 | Kha nhờ AI viết bộ unit test cho phần của Kha: `MenuService`, `HealthService`, `RoleState` (T1) | Thêm tham chiếu `Kindergarten.Web` vào `Kindergarten.Tests.csproj`, tạo `MenuServiceTests.cs` (5 test), `HealthServiceTests.cs` (4 test), `RoleStateTests.cs` (8 test case / 3 phương thức), cập nhật `docs/test-output.txt` | Đã tự kiểm tra bằng `dotnet build` (0 cảnh báo, 0 lỗi) và `dotnet test` (115/115 đạt), đọc lại từng test theo cấu trúc Arrange–Act–Assert |
