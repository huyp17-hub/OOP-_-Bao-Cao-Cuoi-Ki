/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Tuition;

namespace Kindergarten.Application.Abstractions;

/// <summary>
/// Kho dữ liệu của nhà trường. Tầng Application chỉ biết interface này,
/// không cần biết dữ liệu nằm trong bộ nhớ hay trong file.
/// [Pattern: Repository]
/// </summary>
public interface IKindergartenRepository
{
    /// <summary>Danh sách phụ huynh.</summary>
    IReadOnlyList<Parent> Parents { get; }

    /// <summary>Danh sách trẻ.</summary>
    IReadOnlyList<ChildProfile> Children { get; }

    /// <summary>Danh sách lớp học.</summary>
    IReadOnlyList<KindergartenClass> Classes { get; }

    /// <summary>Danh sách phiếu kiểm tra sức khỏe.</summary>
    IReadOnlyList<DailyHealthCheck> HealthChecks { get; }

    /// <summary>Danh sách thực đơn theo ngày.</summary>
    IReadOnlyList<NutritionMenu> Menus { get; }

    /// <summary>Danh sách giáo viên.</summary>
    IReadOnlyList<Teacher> Teachers { get; }

    /// <summary>Danh sách bản ghi điểm danh.</summary>
    IReadOnlyList<AttendanceRecord> AttendanceRecords { get; }

    /// <summary>Danh sách hóa đơn học phí.</summary>
    IReadOnlyList<TuitionInvoice> Invoices { get; }

    /// <summary>Thêm phụ huynh.</summary>
    void AddParent(Parent parent);

    /// <summary>Thêm trẻ.</summary>
    void AddChild(ChildProfile child);

    /// <summary>Thêm lớp học.</summary>
    void AddClass(KindergartenClass kindergartenClass);

    /// <summary>
    /// Thêm phiếu sức khỏe. Mỗi trẻ mỗi ngày chỉ có một phiếu, ghi lại thì thay phiếu cũ.
    /// </summary>
    void AddHealthCheck(DailyHealthCheck check);

    /// <summary>Thêm thực đơn, nếu ngày đó đã có thực đơn thì thay thế.</summary>
    void AddOrReplaceMenu(NutritionMenu menu);

    /// <summary>Thêm giáo viên.</summary>
    void AddTeacher(Teacher teacher);

    /// <summary>Thêm bản ghi điểm danh, trẻ đã điểm danh trong ngày đó thì thay bản cũ.</summary>
    void AddAttendance(AttendanceRecord record);

    /// <summary>Thêm hóa đơn, trẻ đã có hóa đơn của tháng đó thì thay bản cũ.</summary>
    void AddInvoice(TuitionInvoice invoice);

    /// <summary>Xóa trẻ, đồng thời gỡ khỏi lớp, khỏi phụ huynh và xóa phiếu sức khỏe, điểm danh, hóa đơn.</summary>
    void RemoveChild(ChildProfile child);

    /// <summary>Lưu lại toàn bộ thay đổi.</summary>
    void Save();
}
