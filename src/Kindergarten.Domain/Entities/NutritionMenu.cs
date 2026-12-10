/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Exceptions;

namespace Kindergarten.Domain.Entities;

/// <summary>
/// Thực đơn theo ngày, chia theo 3 bữa (BR06).
/// </summary>
public sealed class NutritionMenu
{
    private readonly Dictionary<MealType, List<Dish>> _meals = new()
    {
        [MealType.Breakfast] = [],
        [MealType.Lunch] = [],
        [MealType.Snack] = []
    };

    /// <summary>
    /// Ngày của thực đơn.
    /// </summary>
    public DateOnly Date { get; }

    /// <summary>
    /// Tạo thực đơn cho một ngày.
    /// </summary>
    public NutritionMenu(DateOnly date)
    {
        Date = date;
    }

    /// <summary>
    /// Thêm món vào bữa. Trùng tên trong cùng bữa thì ném <see cref="DuplicateDishException"/>.
    /// </summary>
    public void AddDish(MealType meal, Dish dish)
    {
        ArgumentNullException.ThrowIfNull(dish);

        var dishes = _meals[meal];

        if (dishes.Any(d => string.Equals(d.Name, dish.Name, StringComparison.OrdinalIgnoreCase)))
            throw new DuplicateDishException(dish.Name, meal.ToVietnamese());

        dishes.Add(dish);
    }

    /// <summary>
    /// Xóa món theo tên khỏi bữa.
    /// </summary>
    public void RemoveDish(MealType meal, string name)
    {
        var dishes = _meals[meal];
        var found = dishes.FindIndex(d => string.Equals(d.Name, name, StringComparison.OrdinalIgnoreCase));
        if (found >= 0)
            dishes.RemoveAt(found);
    }

    /// <summary>
    /// Lấy danh sách món của một bữa.
    /// </summary>
    public IReadOnlyList<Dish> GetDishes(MealType meal) => _meals[meal].AsReadOnly();

    /// <summary>
    /// Kiểm tra dị ứng: so danh sách trẻ với toàn bộ món trong ngày.
    /// </summary>
    public IReadOnlyList<AllergyWarning> FindAllergyWarnings(IEnumerable<ChildProfile> children)
    {
        var warnings = new List<AllergyWarning>();

        foreach (var (meal, dishes) in _meals)
        {
            foreach (var dish in dishes)
            {
                foreach (var child in children)
                {
                    foreach (var allergen in child.Allergies)
                    {
                        if (dish.ContainsAllergen(allergen))
                            warnings.Add(new AllergyWarning(child, dish, meal, allergen));
                    }
                }
            }
        }

        return warnings;
    }
}
