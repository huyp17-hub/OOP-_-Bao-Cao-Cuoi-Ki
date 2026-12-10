/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Enums;

namespace Kindergarten.Domain.Entities;

/// <summary>
/// Dữ liệu sự kiện khi phát hiện trẻ sốt.
/// </summary>
public sealed class FeverDetectedEventArgs : EventArgs
{
    /// <summary>Trẻ bị sốt.</summary>
    public ChildProfile Child { get; }

    /// <summary>Phiếu kiểm tra.</summary>
    public DailyHealthCheck Check { get; }

    /// <summary>Trạng thái (Fever hoặc NeedPickup).</summary>
    public HealthStatus Status { get; }

    /// <summary>
    /// Tạo dữ liệu sự kiện.
    /// </summary>
    public FeverDetectedEventArgs(ChildProfile child, DailyHealthCheck check, HealthStatus status)
    {
        Child = child;
        Check = check;
        Status = status;
    }
}
