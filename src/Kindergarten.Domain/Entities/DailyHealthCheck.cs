/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Exceptions;

namespace Kindergarten.Domain.Entities;

/// <summary>
/// Phiếu kiểm tra sức khỏe hằng ngày của một trẻ (BR04–BR05).
/// </summary>
public sealed class DailyHealthCheck
{
    /// <summary>Mã trẻ.</summary>
    public string ChildId { get; }

    /// <summary>Ngày kiểm tra.</summary>
    public DateOnly Date { get; }

    /// <summary>Nhiệt độ cơ thể (°C).</summary>
    public double Temperature { get; }

    /// <summary>Cân nặng (kg).</summary>
    public double Weight { get; }

    /// <summary>Ghi chú.</summary>
    public string? Note { get; }

    /// <summary>
    /// Trạng thái sức khỏe, tính theo BR04.
    /// </summary>
    public HealthStatus Status { get; }

    /// <summary>
    /// Tạo phiếu kiểm tra. Kiểm tra BR05: nhiệt độ 34–43°C, cân nặng &gt; 0 và ≤ 50 kg.
    /// </summary>
    public DailyHealthCheck(string childId, DateOnly date, double temperature, double weight, string? note = null)
    {
        if (string.IsNullOrWhiteSpace(childId))
            throw new ArgumentException("Mã trẻ không được để trống.", nameof(childId));
        if (temperature < 34 || temperature > 43)
            throw new InvalidHealthDataException($"Nhiệt độ {temperature}°C nằm ngoài khoảng hợp lệ 34–43°C.");
        if (weight <= 0 || weight > 50)
            throw new InvalidHealthDataException($"Cân nặng {weight} kg không hợp lệ (phải > 0 và ≤ 50 kg).");

        ChildId = childId;
        Date = date;
        Temperature = temperature;
        Weight = weight;
        Note = note;

        Status = temperature switch
        {
            >= 38.5 => HealthStatus.NeedPickup,
            >= 37.5 => HealthStatus.Fever,
            _ => HealthStatus.Normal
        };
    }
}
