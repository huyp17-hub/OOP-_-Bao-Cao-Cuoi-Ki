/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Infrastructure.Persistence.Dto;

/// <summary>Giáo viên trong file JSON.</summary>
public sealed record TeacherDto(string Id, string FullName, string Qualification, string PhoneNumber);
