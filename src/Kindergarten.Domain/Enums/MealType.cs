/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Enums;

/// <summary>
/// Loại bữa ăn trong ngày.
/// </summary>
public enum MealType
{
    /// <summary>Bữa sáng.</summary>
    Breakfast,
    /// <summary>Bữa trưa.</summary>
    Lunch,
    /// <summary>Bữa xế.</summary>
    Snack
}

/// <summary>
/// Phương thức mở rộng cho <see cref="MealType"/>.
/// </summary>
public static class MealTypeExtensions
{
    /// <summary>
    /// Trả về tên tiếng Việt của bữa ăn.
    /// </summary>
    public static string ToVietnamese(this MealType meal) => meal switch
    {
        MealType.Breakfast => "Sáng",
        MealType.Lunch => "Trưa",
        MealType.Snack => "Xế",
        _ => meal.ToString()
    };
}
