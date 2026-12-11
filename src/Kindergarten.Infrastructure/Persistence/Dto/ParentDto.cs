/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Infrastructure.Persistence.Dto;

/// <summary>Phụ huynh trong file JSON.</summary>
public sealed record ParentDto(string Id, string FullName, string Phone, string Address);
