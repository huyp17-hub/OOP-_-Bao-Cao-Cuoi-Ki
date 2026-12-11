/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Application.Abstractions;
using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;

namespace Kindergarten.Application.Services;

/// <summary>
/// Lập thực đơn và kiểm tra dị ứng (UC06, UC07).
/// [Pattern: Facade]
/// </summary>
public sealed class MenuService
{
    private readonly IKindergartenRepository _repository;

    /// <summary>Tạo service với kho dữ liệu.</summary>
    public MenuService(IKindergartenRepository repository) => _repository = repository;

    /// <summary>Lấy thực đơn của ngày, chưa có thì trả về thực đơn rỗng.</summary>
    public NutritionMenu GetMenu(DateOnly date)
        => _repository.Menus.FirstOrDefault(m => m.Date == date) ?? new NutritionMenu(date);

    /// <summary>Thêm món vào một bữa.</summary>
    public void AddDish(DateOnly date, MealType meal, string name, double calories, IEnumerable<string>? allergens = null)
    {
        var menu = GetMenu(date);
        menu.AddDish(meal, new Dish(name, calories, allergens));
        _repository.AddOrReplaceMenu(menu);
        _repository.Save();
    }

    /// <summary>Xóa món khỏi một bữa.</summary>
    public void RemoveDish(DateOnly date, MealType meal, string name)
    {
        GetMenu(date).RemoveDish(meal, name);
        _repository.Save();
    }

    /// <summary>Cảnh báo dị ứng của thực đơn một ngày đối với một lớp.</summary>
    public IReadOnlyList<AllergyWarning> GetAllergyWarnings(DateOnly date, string classId)
        => GetMenu(date).FindAllergyWarnings(_repository.FindClass(classId).Children);
}
