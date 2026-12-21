/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Infrastructure.Persistence.Dto;

/// <summary>Bản ghi điểm danh trong file JSON.</summary>
public sealed record AttendanceDto(string ChildId, DateOnly Date, bool IsPresent, string? Reason);
