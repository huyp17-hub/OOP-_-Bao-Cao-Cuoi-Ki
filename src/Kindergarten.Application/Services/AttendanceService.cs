/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Application.Abstractions;
using Kindergarten.Domain.Entities;

namespace Kindergarten.Application.Services;

/// <summary>
/// Điểm danh hằng ngày. Không ảnh hưởng tới học phí.
/// [Pattern: Facade]
/// </summary>
public sealed class AttendanceService
{
    private readonly IKindergartenRepository _repository;

    /// <summary>Tạo service với kho dữ liệu.</summary>
    public AttendanceService(IKindergartenRepository repository) => _repository = repository;

    /// <summary>Điểm danh một trẻ. Trong ngày điểm danh lại thì thay bản cũ.</summary>
    public AttendanceRecord Mark(string childId, DateOnly date, bool isPresent, string? reason = null)
    {
        var record = new AttendanceRecord(_repository.FindChild(childId).Id, date, isPresent, reason);
        _repository.AddAttendance(record);
        _repository.Save();
        return record;
    }

    /// <summary>Các bản ghi điểm danh của một lớp trong một ngày.</summary>
    public IReadOnlyList<AttendanceRecord> GetRecords(string classId, DateOnly date)
    {
        var childIds = _repository.FindClass(classId).Children.Select(c => c.Id).ToHashSet();
        return [.. _repository.AttendanceRecords.Where(r => r.Date == date && childIds.Contains(r.ChildId))];
    }
}
