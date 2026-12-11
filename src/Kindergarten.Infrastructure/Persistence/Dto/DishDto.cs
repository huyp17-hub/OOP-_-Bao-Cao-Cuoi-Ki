/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Enums;

namespace Kindergarten.Infrastructure.Persistence.Dto;

/// <summary>Món ăn kèm bữa trong file JSON.</summary>
public sealed record DishDto(MealType Meal, string Name, double Calories, List<string> Allergens);
