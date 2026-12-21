/*************************************************
Mã sinh viên: 202418922
Họ tên:       Phạm Nam Kha
*************************************************/

using Kindergarten.Web.Services;

namespace Kindergarten.Tests.Web;

/// <summary>
/// Kiểm thử đơn vị cho <see cref="RoleState"/> (trạng thái vai trò trên giao diện web).
/// </summary>
public sealed class RoleStateTests
{
    /// <summary>Khi mới khởi tạo, vai trò mặc định phải là UserRole.None.</summary>
    [Fact]
    public void CurrentRole_Default_IsNone()
    {
        // Arrange & Act
        var roleState = new RoleState();

        // Assert
        Assert.Equal(UserRole.None, roleState.CurrentRole);
    }

    /// <summary>Gọi SetRole với vai trò mới thì CurrentRole đổi và sự kiện OnRoleChanged được gọi.</summary>
    [Fact]
    public void SetRole_NewRole_UpdatesCurrentRoleAndRaisesOnRoleChanged()
    {
        // Arrange
        var roleState = new RoleState();
        var notifyCount = 0;
        roleState.OnRoleChanged += () => notifyCount++;

        // Act
        roleState.SetRole(UserRole.Teacher);

        // Assert
        Assert.Equal(UserRole.Teacher, roleState.CurrentRole);
        Assert.Equal(1, notifyCount);
    }

    /// <summary>GetRoleDisplayName trả về đúng tên tiếng Việt cho từng vai trò.</summary>
    [Theory]
    [InlineData(UserRole.None, "Chưa chọn vai trò")]
    [InlineData(UserRole.Manager, "Quản lý")]
    [InlineData(UserRole.Teacher, "Giáo viên")]
    [InlineData(UserRole.Nutritionist, "Nhân viên dinh dưỡng")]
    [InlineData(UserRole.Accountant, "Kế toán")]
    [InlineData(UserRole.Parent, "Phụ huynh")]
    public void GetRoleDisplayName_ReturnsExpectedVietnameseName(UserRole role, string expectedName)
    {
        // Arrange
        var roleState = new RoleState();
        roleState.SetRole(role);

        // Act
        var displayName = roleState.GetRoleDisplayName();

        // Assert
        Assert.Equal(expectedName, displayName);
    }
}
