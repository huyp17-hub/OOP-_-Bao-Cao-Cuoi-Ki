/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Enums;

namespace Kindergarten.Domain.Entities;

/// <summary>
/// Cảnh báo dị ứng: trẻ nào, món nào, bữa nào, chất gì.
/// </summary>
public record AllergyWarning(ChildProfile Child, Dish Dish, MealType Meal, string Allergen);
