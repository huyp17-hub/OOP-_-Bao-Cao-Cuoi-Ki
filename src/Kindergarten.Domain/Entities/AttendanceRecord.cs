/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Entities;

/// <summary>
/// Điểm danh một trẻ trong một ngày. Chỉ để theo dõi có mặt/vắng,
/// học phí vẫn đếm ngày đi học theo phiếu sức khỏe (BR07).
/// </summary>
public sealed class AttendanceRecord
{
    /// <summary>Mã trẻ.</summary>
    public string ChildId { get; }

    /// <summary>Ngày điểm danh.</summary>
    public DateOnly Date { get; }

    /// <summary>Trẻ có mặt hay không.</summary>
    public bool IsPresent { get; }

    /// <summary>Lý do vắng, null nếu có mặt hoặc không rõ lý do.</summary>
    public string? Reason { get; }

    /// <summary>
    /// Tạo bản ghi điểm danh. Trẻ có mặt thì bỏ qua lý do.
    /// </summary>
    public AttendanceRecord(string childId, DateOnly date, bool isPresent, string? reason = null)
    {
        if (string.IsNullOrWhiteSpace(childId))
            throw new ArgumentException("Mã trẻ không được để trống.", nameof(childId));

        ChildId = childId;
        Date = date;
        IsPresent = isPresent;
        Reason = isPresent || string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
    }
}
