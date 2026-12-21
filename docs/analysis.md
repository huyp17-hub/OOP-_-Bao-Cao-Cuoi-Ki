# Phân tích nghiệp vụ – Hệ thống quản lý nhà trẻ/mẫu giáo

## 1. Mô tả bài toán

Nhà trường nhận trẻ từ 18 đến 71 tháng tuổi, chia thành 4 khối: Nhà trẻ, Mầm, Chồi, Lá. Hằng ngày giáo viên đo nhiệt độ và cân nặng của trẻ khi đến lớp, bếp ăn lên thực đơn 3 bữa, cuối tháng kế toán tính học phí cho từng trẻ.

Trước đây các việc này ghi sổ tay và bảng tính rời nhau nên hay gặp lỗi:
- Xếp trẻ vào lớp sai độ tuổi hoặc lớp đã quá sĩ số.
- Trẻ sốt nhưng không báo kịp cho phụ huynh.
- Món ăn có chất trẻ bị dị ứng mà bếp không biết.
- Tính sai học phí khi gia đình có nhiều con hoặc thuộc diện chính sách.

Hệ thống gom các việc trên vào một chỗ và tự kiểm tra các quy tắc nghiệp vụ.

## 2. Tác nhân (actor)

| Tác nhân | Mô tả | Use case |
|---|---|---|
| Quản lý | Ban giám hiệu, văn phòng | UC01, UC02, UC03 |
| Giáo viên | Giáo viên phụ trách lớp | UC04, UC05 |
| Nhân viên dinh dưỡng | Bếp ăn | UC06, UC07 |
| Kế toán | Thu học phí | UC08 |
| Phụ huynh | Gia đình của trẻ | UC09 |

## 3. Danh sách use case

Sơ đồ: `docs/diagrams/usecase.puml`.

| Mã | Tên | Tác nhân | Mô tả ngắn | Quy tắc |
|---|---|---|---|---|
| UC01 | Quản lý hồ sơ trẻ | Quản lý | Thêm, sửa, tìm kiếm trẻ; ghi dị ứng, diện chính sách | – |
| UC02 | Quản lý phụ huynh | Quản lý | Thêm, sửa phụ huynh; xem số con | – |
| UC03 | Xếp lớp | Quản lý | Xếp trẻ chưa có lớp vào lớp, gỡ trẻ khỏi lớp, thêm lớp; thêm và phân công giáo viên, điểm danh | BR01–BR03 |
| UC04 | Kiểm tra sức khỏe hằng ngày | Giáo viên | Nhập nhiệt độ, cân nặng, ghi chú cho trẻ trong lớp | BR05 |
| UC05 | Cảnh báo sốt | Giáo viên (hệ thống tự báo) | Trẻ sốt thì hiện cảnh báo, sốt cao thì yêu cầu đón về | BR04 |
| UC06 | Lập thực đơn | Nhân viên dinh dưỡng | Thêm, xóa món theo ngày và bữa | BR06 |
| UC07 | Kiểm tra dị ứng | Nhân viên dinh dưỡng | Liệt kê trẻ trong lớp bị dị ứng với món trong ngày | BR06 |
| UC08 | Tính học phí | Kế toán | Tính học phí tháng cho từng trẻ, xem chi tiết giảm trừ, thu tiền | BR07–BR10 |
| UC09 | Xem thông tin con | Phụ huynh | Xem hồ sơ, lớp, sức khỏe 7 ngày, học phí tháng của con | – |

## 4. Đặc tả use case chính

### UC03 – Xếp lớp

| Mục | Nội dung |
|---|---|
| Tác nhân | Quản lý |
| Điều kiện trước | Đã có hồ sơ trẻ chưa thuộc lớp nào và đã có lớp |
| Điều kiện sau | Trẻ thuộc lớp đã chọn, sĩ số lớp tăng 1, dữ liệu được lưu |

**Luồng chính**
1. Quản lý mở trang Lớp học, bấm "Xếp trẻ vào lớp".
2. Hệ thống hiện danh sách trẻ chưa có lớp, kèm tuổi theo tháng và khối phù hợp.
3. Quản lý chọn một trẻ.
4. Hệ thống hiện các lớp đúng khối tuổi của trẻ và còn chỗ.
5. Quản lý chọn lớp và bấm "Xếp lớp".
6. Hệ thống kiểm tra BR01–BR03, xếp trẻ vào lớp, lưu dữ liệu và báo thành công.

**Luồng ngoại lệ**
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

**Luồng chính**
1. Giáo viên mở trang Sức khỏe, chọn lớp và ngày.
2. Hệ thống hiện danh sách trẻ trong lớp, kèm phiếu đã nhập (nếu có).
3. Giáo viên nhập nhiệt độ, cân nặng, ghi chú cho một trẻ và bấm Lưu.
4. Hệ thống kiểm tra BR05, tạo phiếu, xếp loại theo BR04 và lưu.
5. Nếu trẻ sốt hoặc cần đón về, hệ thống phát sự kiện cảnh báo (UC05): dòng của trẻ được tô màu và tên trẻ hiện ở khung cảnh báo phía trên bảng.

**Luồng ngoại lệ**
- 4a. Nhiệt độ ngoài 34–43°C hoặc cân nặng không thuộc (0; 50] kg: báo lỗi `[BR05]`, không lưu.

### UC08 – Tính học phí

| Mục | Nội dung |
|---|---|
| Tác nhân | Kế toán |
| Điều kiện trước | Trẻ có hồ sơ; có phiếu sức khỏe trong tháng để đếm ngày đi học |
| Điều kiện sau | Kế toán biết học phí của từng trẻ và tổng thu của trường |

**Luồng chính**
1. Kế toán mở trang Học phí, chọn tháng và năm.
2. Hệ thống đếm số ngày đi học của từng trẻ (số ngày có phiếu sức khỏe trong tháng).
3. Hệ thống xác định khối (theo lớp, hoặc theo tuổi nếu chưa có lớp), thứ tự con trong gia đình và diện chính sách.
4. Hệ thống tính học phí theo BR07–BR09 và hiện bảng, dòng cuối là tổng thu.
5. Kế toán bấm vào một trẻ để xem chi tiết: học phí cơ bản, từng khoản giảm, tiền ăn, tổng tiền.

**Luồng ngoại lệ**
- 3a. Trẻ chưa có lớp và tuổi nằm ngoài 18–71 tháng: dòng đó báo lỗi `[BR01]`, các trẻ khác vẫn tính bình thường.

## 5. Thực thể

| Thực thể | Thuộc tính chính | Quan hệ |
|---|---|---|
| `Person` (trừu tượng) | Mã, họ tên | Lớp cha của `Parent`, `ChildProfile` và `Teacher` |
| `Parent` | Số điện thoại (10 số, bắt đầu bằng 0), địa chỉ | Có nhiều `ChildProfile` |
| `ChildProfile` | Ngày sinh, giới tính, diện chính sách, danh sách chất dị ứng, mã lớp | Thuộc một `Parent`, thuộc tối đa một lớp |
| `KindergartenClass` | Mã, tên, khối, giáo viên, sức chứa | Có nhiều `ChildProfile`, có tối đa một `Teacher` chủ nhiệm |
| `DailyHealthCheck` | Mã trẻ, ngày, nhiệt độ, cân nặng, ghi chú, tình trạng | Thuộc một trẻ |
| `NutritionMenu` | Ngày, các món theo bữa | Có nhiều `Dish` |
| `Dish` | Tên, năng lượng (kcal), các chất gây dị ứng | Thuộc một bữa của thực đơn |
| `Teacher` | Trình độ, số điện thoại | Kế thừa `Person`, chủ nhiệm nhiều `KindergartenClass` |
| `Address` | Địa chỉ chi tiết, tỉnh/thành phố | Value object, thuộc `Parent` |
| `AttendanceRecord` | Mã trẻ, ngày, có mặt/vắng, lý do | Thuộc một trẻ |
| `TuitionInvoice` | Mã trẻ, tháng, bảng tính, đã thu hay chưa | Thuộc một trẻ, gồm một `TuitionBreakdown` |

Điểm danh chỉ để theo dõi có mặt/vắng. Số ngày tính tiền ăn vẫn đếm theo phiếu sức khỏe (BR07).

Ngoài ra có các lớp xử lý nghiệp vụ: `HealthMonitor` (phát cảnh báo sốt), `TuitionFeeCalculator` cùng các luật giảm `IDiscountRule` (giảm con thứ hai, giảm diện chính sách).

## 6. Quy tắc nghiệp vụ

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
| BR10 | Học phí mỗi tháng của một trẻ chỉ thu một lần. Đã thu thì giữ nguyên số tiền trên hóa đơn |

Học phí cơ bản: Nhà trẻ 3.000.000đ · Mầm 2.800.000đ · Chồi 2.600.000đ · Lá 2.500.000đ.

Ví dụ: trẻ khối Mầm, là con thứ hai, đi học 22 ngày: 2.800.000 × 0,9 + 22 × 35.000 = 2.520.000 + 770.000 = **3.290.000đ**.
