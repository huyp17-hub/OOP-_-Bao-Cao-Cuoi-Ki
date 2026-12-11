/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Application.Abstractions;
using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;

namespace Kindergarten.Application.Services;

/// <summary>
/// Kiểm tra sức khỏe hằng ngày và cảnh báo sốt (UC04, UC05).
/// [Pattern: Facade, Observer]
/// </summary>
public sealed class HealthService
{
    private readonly IKindergartenRepository _repository;
    private readonly HealthMonitor _monitor;

    /// <summary>Tạo service với kho dữ liệu và bộ theo dõi sức khỏe.</summary>
    public HealthService(IKindergartenRepository repository, HealthMonitor monitor)
    {
        _repository = repository;
        _monitor = monitor;
    }

    /// <summary>
    /// Event báo trẻ sốt, chuyển tiếp từ <see cref="HealthMonitor"/>.
    /// Event phát trước khi phiếu được lưu, nên nơi nhận lấy phiếu từ tham số của event.
    /// </summary>
    public event EventHandler<FeverDetectedEventArgs>? FeverDetected
    {
        add => _monitor.FeverDetected += value;
        remove => _monitor.FeverDetected -= value;
    }

    /// <summary>Ghi phiếu sức khỏe. Trong ngày ghi lại lần nữa thì thay phiếu cũ.</summary>
    public DailyHealthCheck Record(string childId, DateOnly date, double temperature, double weight, string? note = null)
    {
        var check = _monitor.Record(_repository.FindChild(childId), date, temperature, weight, note);
        _repository.AddHealthCheck(check);
        _repository.Save();
        return check;
    }

    /// <summary>Các phiếu của một lớp trong một ngày.</summary>
    public IReadOnlyList<DailyHealthCheck> GetChecks(string classId, DateOnly date)
    {
        var childIds = _repository.FindClass(classId).Children.Select(c => c.Id).ToHashSet();
        return [.. _repository.HealthChecks.Where(c => c.Date == date && childIds.Contains(c.ChildId))];
    }

    /// <summary>Lịch sử của một trẻ trong số ngày gần nhất (tính cả hôm nay), mới nhất ở đầu.</summary>
    public IReadOnlyList<DailyHealthCheck> GetHistory(string childId, int days)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return [.. _repository.HealthChecks
            .Where(c => c.ChildId == childId && c.Date <= today && c.Date > today.AddDays(-days))
            .OrderByDescending(c => c.Date)];
    }

    /// <summary>Các trẻ bị sốt hôm nay.</summary>
    public IReadOnlyList<FeverCase> GetFeverToday()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return [.. _repository.HealthChecks
            .Where(c => c.Date == today && c.Status != HealthStatus.Normal)
            .Select(c => new FeverCase(_repository.FindChild(c.ChildId), c))];
    }
}
