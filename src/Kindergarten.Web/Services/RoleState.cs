/**
Mã sinh viên: 202418922
Họ tên: Phạm Nam Kha
*/
namespace Kindergarten.Web.Services;

/// <summary>
/// Các vai trò người dùng trong hệ thống quản lý nhà trẻ/mẫu giáo.
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Chưa chọn vai trò.
    /// </summary>
    None,

    /// <summary>
    /// Quản lý nhà trường.
    /// </summary>
    Manager,

    /// <summary>
    /// Giáo viên phụ trách lớp.
    /// </summary>
    Teacher,

    /// <summary>
    /// Nhân viên dinh dưỡng.
    /// </summary>
    Nutritionist,

    /// <summary>
    /// Kế toán nhà trường.
    /// </summary>
    Accountant,

    /// <summary>
    /// Phụ huynh học sinh.
    /// </summary>
    Parent
}

/// <summary>
/// Lưu trữ trạng thái vai trò hiện tại của phiên làm việc trên giao diện web.
/// </summary>
public class RoleState
{
    private UserRole _currentRole = UserRole.None;

    /// <summary>
    /// Vai trò đang được chọn hiện tại.
    /// </summary>
    public UserRole CurrentRole => _currentRole;

    /// <summary>
    /// Sự kiện phát sinh khi người dùng thay đổi vai trò.
    /// </summary>
    public event Action? OnRoleChanged;

    /// <summary>
    /// Cập nhật vai trò hiện tại và thông báo cho các thành phần giao diện.
    /// </summary>
    /// <param name="role">Vai trò mới được chọn.</param>
    public void SetRole(UserRole role)
    {
        if (_currentRole == role)
        {
            return;
        }

        _currentRole = role;
        OnRoleChanged?.Invoke();
    }

    /// <summary>
    /// Lấy tên hiển thị tiếng Việt của vai trò hiện tại.
    /// </summary>
    /// <returns>Tên vai trò bằng tiếng Việt.</returns>
    public string GetRoleDisplayName() => _currentRole switch
    {
        UserRole.Manager => "Quản lý",
        UserRole.Teacher => "Giáo viên",
        UserRole.Nutritionist => "Nhân viên dinh dưỡng",
        UserRole.Accountant => "Kế toán",
        UserRole.Parent => "Phụ huynh",
        _ => "Chưa chọn vai trò"
    };
}
