/*************************************************
Mã sinh viên: 202418922
Họ tên:       Phạm Nam Kha
*************************************************/

namespace Kindergarten.Web.Services;

/// <summary>
/// Các vai trò người dùng trong hệ thống quản lý nhà trẻ/mẫu giáo.
/// </summary>
public enum UserRole
{
    /// <summary>Chưa chọn vai trò.</summary>
    None,

    /// <summary>Quản lý nhà trường.</summary>
    Manager,

    /// <summary>Giáo viên phụ trách lớp.</summary>
    Teacher,

    /// <summary>Nhân viên dinh dưỡng.</summary>
    Nutritionist,

    /// <summary>Kế toán nhà trường.</summary>
    Accountant,

    /// <summary>Phụ huynh học sinh.</summary>
    Parent
}