/*************************************************
Mã sinh viên: 202418922
Họ tên:       Phạm Nam Kha
*************************************************/

using Kindergarten.Application.Services;
using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Exceptions;
using Kindergarten.Infrastructure.Persistence;

namespace Kindergarten.Tests.Application;

/// <summary>
/// Kiểm thử đơn vị cho <see cref="HealthService"/> (theo dõi sức khỏe và sự kiện cảnh báo sốt).
/// </summary>
public sealed class HealthServiceTests
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.Today);

    private readonly InMemoryKindergartenRepository _repo = new();
    private readonly ChildService _childService;
    private readonly HealthService _healthService;
    private readonly ChildProfile _child;

    /// <summary>Khởi tạo dữ liệu mẫu với một phụ huynh và một trẻ.</summary>
    public HealthServiceTests()
    {
        _childService = new ChildService(_repo);
        _healthService = new HealthService(_repo, new HealthMonitor());
        var parent = _childService.AddParent("Lê Văn Hùng", "0987654321", "Hà Nội");
        _child = _childService.AddChild("Lê Gia Bảo", Today.AddMonths(-45), Gender.Male, parent.Id);
    }

    /// <summary>Ghi nhận nhiệt độ 38,6°C thì sự kiện FeverDetected được phát đúng 1 lần.</summary>
    [Fact]
    public void Record_Temperature38Point6_RaisesFeverDetectedOnce()
    {
        // Arrange
        var callCount = 0;
        FeverDetectedEventArgs? receivedArgs = null;
        _healthService.FeverDetected += (_, args) =>
        {
            callCount++;
            receivedArgs = args;
        };

        // Act
        _healthService.Record(_child.Id, Today, 38.6, 15.5, "Trẻ mệt");

        // Assert
        Assert.Equal(1, callCount);
        Assert.NotNull(receivedArgs);
        Assert.Equal(_child.Id, receivedArgs.Child.Id);
        Assert.Equal(HealthStatus.NeedPickup, receivedArgs.Status);
    }

    /// <summary>Ghi nhận nhiệt độ bình thường 36,8°C thì không phát sự kiện FeverDetected.</summary>
    [Fact]
    public void Record_Temperature36Point8_DoesNotRaiseFeverDetected()
    {
        // Arrange
        var callCount = 0;
        _healthService.FeverDetected += (_, _) => callCount++;

        // Act
        var check = _healthService.Record(_child.Id, Today, 36.8, 15.2);

        // Assert
        Assert.Equal(0, callCount);
        Assert.Equal(HealthStatus.Normal, check.Status);
    }

    /// <summary>Nhiệt độ nằm ngoài khoảng hợp lệ (ví dụ 50°C) thì ném InvalidHealthDataException.</summary>
    [Fact]
    public void Record_TemperatureOutOfRange_ThrowsInvalidHealthDataException()
    {
        // Arrange
        const double invalidTemperature = 50.0;

        // Act & Assert
        Assert.Throws<InvalidHealthDataException>(() =>
            _healthService.Record(_child.Id, Today, invalidTemperature, 15.0));
    }

    /// <summary>GetHistory(childId, 7) chỉ trả về các phiếu trong 7 ngày gần nhất.</summary>
    [Fact]
    public void GetHistory_Last7Days_ReturnsOnlyChecksWithin7Days()
    {
        // Arrange
        _healthService.Record(_child.Id, Today.AddDays(-10), 36.6, 15.0);
        _healthService.Record(_child.Id, Today.AddDays(-7), 36.7, 15.0);
        _healthService.Record(_child.Id, Today.AddDays(-6), 36.8, 15.1);
        _healthService.Record(_child.Id, Today.AddDays(-2), 37.0, 15.2);
        _healthService.Record(_child.Id, Today, 36.9, 15.3);

        // Act
        var history = _healthService.GetHistory(_child.Id, 7);

        // Assert
        Assert.Equal(
            [Today, Today.AddDays(-2), Today.AddDays(-6)],
            history.Select(c => c.Date));
    }
}
