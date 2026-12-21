/*************************************************
Mã sinh viên: 202418922
Họ tên:       Phạm Nam Kha
*************************************************/

using Kindergarten.Application.Services;
using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Exceptions;
using Kindergarten.Infrastructure.Persistence;

namespace Kindergarten.Tests.Application;

/// <summary>
/// Kiểm thử đơn vị cho <see cref="MenuService"/> (lập thực đơn và cảnh báo dị ứng).
/// </summary>
public sealed class MenuServiceTests
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.Today);

    private readonly InMemoryKindergartenRepository _repo = new();
    private readonly ChildService _childService;
    private readonly EnrollmentService _enrollmentService;
    private readonly MenuService _menuService;
    private readonly Parent _parent;

    /// <summary>Khởi tạo kho dữ liệu trong bộ nhớ và các service cần thiết.</summary>
    public MenuServiceTests()
    {
        _childService = new ChildService(_repo);
        _enrollmentService = new EnrollmentService(_repo);
        _menuService = new MenuService(_repo);
        _parent = _childService.AddParent("Phạm Thị Mai", "0912345678", "Hà Nội");
    }

    /// <summary>Thêm món vào bữa trưa thì GetMenu(date) có đúng món đó.</summary>
    [Fact]
    public void AddDish_ToLunch_AppearsInGetMenu()
    {
        // Arrange
        var date = Today;

        // Act
        _menuService.AddDish(date, MealType.Lunch, "Cơm gà xé", 380, ["trứng"]);
        var menu = _menuService.GetMenu(date);

        // Assert
        var dish = Assert.Single(menu.GetDishes(MealType.Lunch));
        Assert.Equal("Cơm gà xé", dish.Name);
        Assert.Equal(380, dish.Calories);
    }

    /// <summary>Thêm trùng tên món trong cùng bữa thì ném DuplicateDishException.</summary>
    [Fact]
    public void AddDish_DuplicateNameInSameMeal_ThrowsDuplicateDishException()
    {
        // Arrange
        _menuService.AddDish(Today, MealType.Lunch, "Canh bí đỏ", 90);

        // Act & Assert
        Assert.Throws<DuplicateDishException>(() =>
            _menuService.AddDish(Today, MealType.Lunch, "canh bí đỏ", 95));
    }

    /// <summary>Xóa món đã thêm thì món biến mất khỏi bữa ăn tương ứng.</summary>
    [Fact]
    public void RemoveDish_ExistingDish_RemovesFromMenu()
    {
        // Arrange
        _menuService.AddDish(Today, MealType.Breakfast, "Cháo thịt bằm", 250);
        _menuService.AddDish(Today, MealType.Breakfast, "Sữa tươi", 120, ["sữa"]);

        // Act
        _menuService.RemoveDish(Today, MealType.Breakfast, "Cháo thịt bằm");
        var dishes = _menuService.GetMenu(Today).GetDishes(MealType.Breakfast);

        // Assert
        var remaining = Assert.Single(dishes);
        Assert.Equal("Sữa tươi", remaining.Name);
    }

    /// <summary>Món chứa chất gây dị ứng của trẻ trong lớp thì GetAllergyWarnings trả về đúng tên trẻ và đúng món.</summary>
    [Fact]
    public void GetAllergyWarnings_ChildAllergicToDish_ReturnsMatchingChildAndDish()
    {
        // Arrange
        var child = _childService.AddChild(
            "Nguyễn Minh Khang",
            Today.AddMonths(-42),
            Gender.Male,
            _parent.Id,
            allergies: ["tôm"]);
        var kindergartenClass = _enrollmentService.AddClass("Mầm 1", Grade.Mam, "Cô Hoa");
        _enrollmentService.Enroll(child.Id, kindergartenClass.Id);
        _menuService.AddDish(Today, MealType.Lunch, "Cháo tôm bí đỏ", 310, ["Tôm"]);

        // Act
        var warnings = _menuService.GetAllergyWarnings(Today, kindergartenClass.Id);

        // Assert
        var warning = Assert.Single(warnings);
        Assert.Equal("Nguyễn Minh Khang", warning.Child.FullName);
        Assert.Equal("Cháo tôm bí đỏ", warning.Dish.Name);
        Assert.Equal(MealType.Lunch, warning.Meal);
        Assert.Equal("tôm", warning.Allergen);
    }

    /// <summary>Không có trẻ nào dị ứng với các món trong thực đơn thì danh sách cảnh báo rỗng.</summary>
    [Fact]
    public void GetAllergyWarnings_NoAllergicChild_ReturnsEmpty()
    {
        // Arrange
        var child = _childService.AddChild(
            "Trần Bảo Anh",
            Today.AddMonths(-40),
            Gender.Female,
            _parent.Id,
            allergies: ["đậu phộng"]);
        var kindergartenClass = _enrollmentService.AddClass("Mầm 2", Grade.Mam, "Cô Lan");
        _enrollmentService.Enroll(child.Id, kindergartenClass.Id);
        _menuService.AddDish(Today, MealType.Lunch, "Cơm sườn non", 400);
        _menuService.AddDish(Today, MealType.Snack, "Sữa chua", 110, ["sữa"]);

        // Act
        var warnings = _menuService.GetAllergyWarnings(Today, kindergartenClass.Id);

        // Assert
        Assert.Empty(warnings);
    }
}
