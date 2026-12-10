/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Enums;

namespace Kindergarten.Domain.Entities;

/// <summary>
/// Theo dõi sức khỏe và phát sự kiện khi trẻ sốt.
/// [Pattern: Observer]
/// </summary>
public sealed class HealthMonitor
{
    /// <summary>
    /// Sự kiện phát ra khi phát hiện trẻ sốt.
    /// </summary>
    public event EventHandler<FeverDetectedEventArgs>? FeverDetected;

    /// <summary>
    /// Ghi nhận kết quả kiểm tra sức khỏe. Nếu trẻ sốt thì phát sự kiện <see cref="FeverDetected"/>.
    /// </summary>
    public DailyHealthCheck Record(ChildProfile child, DateOnly date, double temperature, double weight, string? note = null)
    {
        ArgumentNullException.ThrowIfNull(child);

        var check = new DailyHealthCheck(child.Id, date, temperature, weight, note);

        if (check.Status != HealthStatus.Normal)
            OnFeverDetected(new FeverDetectedEventArgs(child, check, check.Status));

        return check;
    }

    private void OnFeverDetected(FeverDetectedEventArgs args)
    {
        var handler = FeverDetected;
        if (handler is null)
            return;

        foreach (var d in handler.GetInvocationList())
        {
            try
            {
                d.DynamicInvoke(this, args);
            }
            catch
            {
                // Một handler lỗi không chặn các handler khác
            }
        }
    }
}
