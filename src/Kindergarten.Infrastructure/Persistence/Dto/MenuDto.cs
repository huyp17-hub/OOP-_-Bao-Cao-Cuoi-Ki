/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Infrastructure.Persistence.Dto;

/// <summary>Thực đơn một ngày trong file JSON.</summary>
public sealed record MenuDto(DateOnly Date, List<DishDto> Dishes);
