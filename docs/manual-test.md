# Kiểm thử thủ công UC01–UC09

Ngày chạy: 14/12/2026. Chạy web với database mới (dữ liệu mẫu ban đầu), lần lượt đóng vai từng actor. Các thao tác được chạy bằng script Playwright điều khiển trình duyệt Edge, giống người dùng bấm và nhập. Kết quả ghi lại nguyên văn thông báo trên màn hình.

Kết quả: **19/19 bước đạt**.

| # | Use case | Thao tác | Kết quả mong đợi | Kết quả thực tế | Đánh giá |
|---|---|---|---|---|---|
| 1 | UC01 | Lưu hồ sơ khi bỏ trống họ tên | Báo lỗi, không lưu | Họ tên không được để trống. | Đạt |
| 2 | UC01 | Thêm trẻ "Lê Minh Khang", 3 tuổi, dị ứng trứng | Thêm thành công, mã tự sinh TRxxx | Đã thêm hồ sơ trẻ Lê Minh Khang (TR011). | Đạt |
| 3 | UC01 | Tìm kiếm "khang" | Bảng còn 1 trẻ | 1 dòng | Đạt |
| 4 | UC01 | Sửa trẻ: ô ngày sinh bị khóa | Ô ngày sinh không sửa được | bị khóa | Đạt |
| 5 | UC02 | Thêm phụ huynh với SĐT "12345" | Báo lỗi số điện thoại | Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0. | Đạt |
| 6 | UC02 | Thêm phụ huynh với SĐT "0911222333" | Thêm thành công, mã tự sinh PHxxx | Đã thêm phụ huynh Đặng Thu Trang (PH005). | Đạt |
| 7 | UC03 | Xếp trẻ 36 tháng vào lớp Lá 1 | Báo lỗi BR01/BR03 sai khối | [BR03] Trẻ Lê Minh Khang không đúng khối tuổi của lớp Lá 1. | Đạt |
| 8 | UC03 | Xếp trẻ 36 tháng vào lớp Mầm 1 | Xếp lớp thành công | Đã xếp trẻ vào lớp. | Đạt |
| 9 | UC04 | Nhập nhiệt độ 50°C | Báo lỗi BR05 | [BR05] Nhiệt độ 50°C nằm ngoài khoảng hợp lệ 34–43°C. | Đạt |
| 10 | UC04 | Bấm Lưu khi chưa nhập nhiệt độ | Nhắc nhập, không lưu | Vui lòng nhập nhiệt độ và cân nặng cho Nguyễn Gia Bảo. | Đạt |
| 11 | UC05 | Nhập 38,6°C cho TR003 | Hiện cảnh báo "Cần đón về", dòng tô đỏ | Cảnh báo phát hiện trẻ sốt! • Nguyễn Gia Bảo (38.6 °C): Cần đón về | Đạt |
| 12 | UC04 | Xem lịch sử 7 ngày của TR003 | Hiện bảng lịch sử | có bảng lịch sử | Đạt |
| 13 | UC06 | Thêm "Cháo thịt băm" lần nữa vào bữa Sáng | Báo lỗi BR06 trùng món | [BR06] Bữa Sáng đã có món Cháo thịt băm. | Đạt |
| 14 | UC06 | Thêm "Tôm rim" (dị ứng: tôm) vào bữa Trưa | Thêm thành công | Đã thêm món ăn vào thực đơn. | Đạt |
| 15 | UC07 | Kiểm tra dị ứng lớp Lá 1 | Cảnh báo TR001 dị ứng tôm | Cảnh báo dị ứng cho lớp Lá 1 (1 trường hợp): • Bữa Trưa — Món Tôm rim chứa tôm (ảnh hưởng trẻ: Nguyễn Minh An - TR001). | Đạt |
| 16 | UC08 | Xem học phí tháng 12/2026 | Con thứ hai được giảm 10% | có dòng giảm con thứ hai | Đạt |
| 17 | UC09 | Phụ huynh PH001 xem con đầu tiên | Hiện hồ sơ, học phí, lịch sử 7 ngày | đủ 3 phần | Đạt |
| 18 | Tổng quan | Trang chủ sau khi có trẻ sốt | Danh sách trẻ sốt có TR003 | có TR003 | Đạt |
| 19 | UC05 | Mở trang Sức khỏe ở 2 trình duyệt, lưu 37,8°C cho TR005 ở trình duyệt thứ nhất | Trình duyệt thứ hai cũng hiện cảnh báo, không lỗi | Trình duyệt thứ hai hiện "Trần Đức Duy (37.8 °C): Sốt", server không báo lỗi | Đạt |

### Bổ sung ngày 21/12/2026: giáo viên, điểm danh, thu học phí

Chạy trên database mới, bằng script điều khiển trình duyệt Edge. Kết quả: **8/8 bước đạt**.

| # | Use case | Thao tác | Kết quả thực tế | Đánh giá |
|---|---|---|---|---|
| 20 | UC03 | Thêm giáo viên với SĐT "123" | Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0. | Đạt |
| 21 | UC03 | Sửa SĐT thành "0911222333" rồi lưu | Đã thêm giáo viên. | Đạt |
| 22 | UC03 | Ghi trẻ đầu tiên của lớp Nhà trẻ 1 vắng, lý do "Bị ốm" | Hiện "Vắng: Bị ốm" | Đạt |
| 23 | UC03 | Điểm danh lại trẻ đó là có mặt | Hiện "Có mặt", thay bản ghi cũ | Đạt |
| 24 | UC03 | Phân công Ngô Thị Yến chủ nhiệm lớp Nhà trẻ 1 | Đã phân công giáo viên chủ nhiệm. | Đạt |
| 25 | UC08 | Bấm "Thu tiền" ở TR002 | Dòng chuyển thành "Đã nộp", không còn nút thu | Đạt |
| 26 | UC08 | Tải lại trang Học phí | Vẫn hiện "Đã nộp 1 trẻ" | Đạt |
| 27 | – | Mở database bản cũ (chưa có bảng giáo viên) | Tự nâng cấp, đủ 10 trẻ và 50 phiếu sức khỏe | Đạt |

## Lỗi phát hiện khi kiểm thử và đã sửa

| Lỗi | Nguyên nhân | Cách sửa |
|---|---|---|
| Thông báo lỗi có đuôi "(Parameter 'value')", ví dụ "Họ tên không được để trống. (Parameter 'value')" | .NET tự thêm tên tham số vào `ArgumentException.Message` | Thêm `ExceptionMessageExtensions.ToUserMessage()` ở tầng Web, các trang dùng hàm này khi hiện Snackbar |
| Mở trang Sức khỏe ở hai trình duyệt, lưu phiếu sốt ở trình duyệt này thì trình duyệt kia có thể lỗi "not associated with the Dispatcher" | `HealthService` dùng chung (Singleton), event chạy trên luồng của phiên khác | Toàn bộ xử lý event đặt trong `InvokeAsync`, chỉ hiện cảnh báo của lớp và ngày đang xem |
| Bấm "Lưu" khi chưa nhập gì vẫn lưu phiếu 36,5°C, 15 kg | Ô nhập có sẵn giá trị mặc định | Ô nhiệt độ, cân nặng để trống; chưa nhập thì nhắc, không lưu |

Ảnh chụp các bước nằm trong `docs/screenshots/`.

## Thử cố tình làm sai quy tắc

Mục đích: xem bộ test có phát hiện được khi code nghiệp vụ bị sửa sai hay không.

- Sửa trong `DailyHealthCheck.cs`: đổi mức sốt `>= 37.5` thành `>= 38.0` (sai BR04).
- Chạy `dotnet test`: **1 test không đạt** là `HealthTests.Temperature_37_5_IsFever`, 80 test còn lại đạt.
- Trả code về như cũ, chạy lại: 81/81 đạt. Bản sửa sai không được commit.

Kết quả chạy test đầy đủ lưu ở `docs/test-output.txt`.
