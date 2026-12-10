/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Exceptions;

namespace Kindergarten.Tests.Domain;

/// <summary>
/// Test kiểm tra sức khỏe và cảnh báo sốt (BR04–BR05).
/// </summary>
public sealed class HealthTests
{
    private static Parent CreateParent()
        => new("PH001", "Nguyễn Văn A", "0912345678", "Hà Nội");

    private static ChildProfile CreateChild(Parent parent)
        => new("TR001", "Bé An", DateOnly.FromDateTime(DateTime.Today.AddMonths(-30)),
            Gender.Male, parent);

    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.Today);

    // --- BR04: phân loại trạng thái theo nhiệt độ ---

    [Fact]
    public void Temperature_37_4_IsNormal()
    {
        var check = new DailyHealthCheck("TR001", Today, 37.4, 12);
        Assert.Equal(HealthStatus.Normal, check.Status);
    }

    [Fact]
    public void Temperature_37_5_IsFever()
    {
        var check = new DailyHealthCheck("TR001", Today, 37.5, 12);
        Assert.Equal(HealthStatus.Fever, check.Status);
    }

    [Fact]
    public void Temperature_38_4_IsFever()
    {
        var check = new DailyHealthCheck("TR001", Today, 38.4, 12);
        Assert.Equal(HealthStatus.Fever, check.Status);
    }

    [Fact]
    public void Temperature_38_5_IsNeedPickup()
    {
        var check = new DailyHealthCheck("TR001", Today, 38.5, 12);
        Assert.Equal(HealthStatus.NeedPickup, check.Status);
    }

    // --- BR05: nhiệt độ và cân nặng ngoài khoảng ---

    [Fact]
    public void Temperature_33_9_ThrowsInvalidHealthData()
    {
        Assert.Throws<InvalidHealthDataException>(() =>
            new DailyHealthCheck("TR001", Today, 33.9, 12));
    }

    [Fact]
    public void Temperature_43_1_ThrowsInvalidHealthData()
    {
        Assert.Throws<InvalidHealthDataException>(() =>
            new DailyHealthCheck("TR001", Today, 43.1, 12));
    }

    [Fact]
    public void Weight_Zero_ThrowsInvalidHealthData()
    {
        Assert.Throws<InvalidHealthDataException>(() =>
            new DailyHealthCheck("TR001", Today, 36.5, 0));
    }

    // --- HealthMonitor: event chỉ phát khi sốt ---

    [Fact]
    public void Monitor_NormalTemperature_DoesNotFireEvent()
    {
        var monitor = new HealthMonitor();
        var parent = CreateParent();
        var child = CreateChild(parent);
        var fired = false;

        monitor.FeverDetected += (_, _) => fired = true;
        monitor.Record(child, Today, 36.8, 12);

        Assert.False(fired);
    }

    [Fact]
    public void Monitor_FeverTemperature_FiresEvent()
    {
        var monitor = new HealthMonitor();
        var parent = CreateParent();
        var child = CreateChild(parent);
        FeverDetectedEventArgs? received = null;

        monitor.FeverDetected += (_, args) => received = args;
        monitor.Record(child, Today, 38.0, 12);

        Assert.NotNull(received);
        Assert.Equal(child, received.Child);
        Assert.Equal(HealthStatus.Fever, received.Status);
    }

    [Fact]
    public void Monitor_OneHandlerThrows_OtherHandlerStillRuns()
    {
        var monitor = new HealthMonitor();
        var parent = CreateParent();
        var child = CreateChild(parent);
        var secondHandlerRan = false;

        monitor.FeverDetected += (_, _) => throw new Exception("Handler lỗi");
        monitor.FeverDetected += (_, _) => secondHandlerRan = true;
        monitor.Record(child, Today, 39.0, 12);

        Assert.True(secondHandlerRan);
    }
}
