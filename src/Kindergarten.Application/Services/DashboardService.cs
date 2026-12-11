/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Application.Abstractions;

namespace Kindergarten.Application.Services;

/// <summary>
/// Tổng hợp số liệu cho trang chủ.
/// [Pattern: Facade]
/// </summary>
public sealed class DashboardService
{
    private readonly IKindergartenRepository _repository;
    private readonly HealthService _healthService;

    /// <summary>Tạo service với kho dữ liệu và service sức khỏe.</summary>
    public DashboardService(IKindergartenRepository repository, HealthService healthService)
    {
        _repository = repository;
        _healthService = healthService;
    }

    /// <summary>Lấy số liệu tổng quan.</summary>
    public DashboardSummary GetSummary()
    {
        var classes = _repository.Classes;
        return new DashboardSummary(
            _repository.Children.Count,
            classes.Count,
            _healthService.GetFeverToday().Count,
            classes.Count(c => c.IsFull));
    }
}
