/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Entities;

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

    /// <summary>Xóa trẻ, đồng thời gỡ khỏi lớp, khỏi phụ huynh và xóa các phiếu sức khỏe.</summary>
    void RemoveChild(ChildProfile child);

    /// <summary>Lưu lại toàn bộ thay đổi.</summary>
    void Save();
}
