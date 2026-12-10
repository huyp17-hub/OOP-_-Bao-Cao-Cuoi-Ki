/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Exceptions;

namespace Kindergarten.Tests.Domain;

/// <summary>
/// Test thực đơn và kiểm tra dị ứng (BR06).
/// </summary>
public sealed class MenuTests
{
    private static Parent CreateParent()
        => new("PH001", "Nguyễn Văn A", "0912345678", "Hà Nội");

    private static ChildProfile CreateChild(string id, string name, Parent parent, params string[] allergies)
    {
        var child = new ChildProfile(id, name, DateOnly.FromDateTime(DateTime.Today.AddMonths(-30)),
            Gender.Male, parent);
        foreach (var a in allergies)
            child.AddAllergy(a);
        return child;
    }

    [Fact]
    public void AddDish_ValidDish_Success()
    {
        var menu = new NutritionMenu(DateOnly.FromDateTime(DateTime.Today));
        var dish = new Dish("Cháo gà", 250);

        menu.AddDish(MealType.Breakfast, dish);

        Assert.Single(menu.GetDishes(MealType.Breakfast));
        Assert.Equal("Cháo gà", menu.GetDishes(MealType.Breakfast)[0].Name);
    }

    [Fact]
    public void AddDish_DuplicateNameSameMeal_ThrowsDuplicateDishException()
    {
        var menu = new NutritionMenu(DateOnly.FromDateTime(DateTime.Today));
        menu.AddDish(MealType.Lunch, new Dish("Cơm chiên", 400));

        Assert.Throws<DuplicateDishException>(() =>
            menu.AddDish(MealType.Lunch, new Dish("Cơm chiên", 350)));
    }

    [Fact]
    public void AddDish_SameNameDifferentMeal_Success()
    {
        var menu = new NutritionMenu(DateOnly.FromDateTime(DateTime.Today));
        menu.AddDish(MealType.Breakfast, new Dish("Sữa tươi", 120));
        menu.AddDish(MealType.Snack, new Dish("Sữa tươi", 120));

        Assert.Single(menu.GetDishes(MealType.Breakfast));
        Assert.Single(menu.GetDishes(MealType.Snack));
    }

    [Fact]
    public void FindAllergyWarnings_ChildAllergic_ReturnsWarning()
    {
        var parent = CreateParent();
        var child = CreateChild("TR001", "Bé An", parent, "tôm");

        var menu = new NutritionMenu(DateOnly.FromDateTime(DateTime.Today));
        menu.AddDish(MealType.Lunch, new Dish("Canh tôm", 200, ["tôm"]));

        var warnings = menu.FindAllergyWarnings([child]);

        Assert.Single(warnings);
        Assert.Equal("tôm", warnings[0].Allergen);
        Assert.Equal(child, warnings[0].Child);
        Assert.Equal(MealType.Lunch, warnings[0].Meal);
    }

    [Fact]
    public void FindAllergyWarnings_NoAllergy_ReturnsEmpty()
    {
        var parent = CreateParent();
        var child = CreateChild("TR001", "Bé Bình", parent);

        var menu = new NutritionMenu(DateOnly.FromDateTime(DateTime.Today));
        menu.AddDish(MealType.Lunch, new Dish("Canh tôm", 200, ["tôm"]));

        var warnings = menu.FindAllergyWarnings([child]);

        Assert.Empty(warnings);
    }

    [Fact]
    public void FindAllergyWarnings_ChildAllergicToTwoDishes_ReturnsTwoWarnings()
    {
        var parent = CreateParent();
        var child = CreateChild("TR001", "Bé Chi", parent, "sữa");

        var menu = new NutritionMenu(DateOnly.FromDateTime(DateTime.Today));
        menu.AddDish(MealType.Breakfast, new Dish("Sữa tươi", 120, ["sữa"]));
        menu.AddDish(MealType.Snack, new Dish("Bánh flan", 150, ["sữa", "trứng"]));

        var warnings = menu.FindAllergyWarnings([child]);

        Assert.Equal(2, warnings.Count);
        Assert.All(warnings, w => Assert.Equal("sữa", w.Allergen));
    }
}
