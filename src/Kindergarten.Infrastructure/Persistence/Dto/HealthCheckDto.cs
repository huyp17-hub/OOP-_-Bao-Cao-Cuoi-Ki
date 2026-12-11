/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Infrastructure.Persistence.Dto;

/// <summary>Phiếu kiểm tra sức khỏe trong file JSON.</summary>
public sealed record HealthCheckDto(string ChildId, DateOnly Date, double Temperature, double Weight, string? Note);
