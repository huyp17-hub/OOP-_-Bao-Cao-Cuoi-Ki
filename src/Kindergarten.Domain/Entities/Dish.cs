/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Entities;

/// <summary>
/// Món ăn trong thực đơn.
/// </summary>
public sealed class Dish
{
    private readonly HashSet<string> _allergens = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Tên món ăn.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Năng lượng (kcal), không âm.
    /// </summary>
    public double Calories { get; }

    /// <summary>
    /// Danh sách chất gây dị ứng (chữ thường).
    /// </summary>
    public IReadOnlyCollection<string> Allergens => _allergens;

    /// <summary>
    /// Tạo món ăn.
    /// </summary>
    public Dish(string name, double calories, IEnumerable<string>? allergens = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên món không được để trống.", nameof(name));
        if (calories < 0)
            throw new ArgumentException("Năng lượng không được âm.", nameof(calories));

        Name = name.Trim();
        Calories = calories;

        if (allergens is not null)
        {
            foreach (var a in allergens)
            {
                if (!string.IsNullOrWhiteSpace(a))
                    _allergens.Add(a.Trim().ToLowerInvariant());
            }
        }
    }

    /// <summary>
    /// Kiểm tra món có chứa chất gây dị ứng này không.
    /// </summary>
    public bool ContainsAllergen(string allergen)
        => !string.IsNullOrWhiteSpace(allergen) && _allergens.Contains(allergen.Trim());
}
