/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Enums;

namespace Kindergarten.Infrastructure.Persistence.Dto;

/// <summary>Lớp học trong file JSON, chỉ giữ mã các trẻ và mã giáo viên chủ nhiệm.</summary>
public sealed record ClassDto(
    string Id,
    string Name,
    Grade Grade,
    string TeacherName,
    List<string> ChildIds,
    string? TeacherId = null);
