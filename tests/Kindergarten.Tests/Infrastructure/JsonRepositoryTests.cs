/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Application.Services;
using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Tuition;
using Kindergarten.Infrastructure.Persistence;

namespace Kindergarten.Tests.Infrastructure;

/// <summary>
/// Test lưu và đọc lại dữ liệu JSON, dữ liệu mẫu.
/// </summary>
public sealed class JsonRepositoryTests : IDisposable
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.Today);
    private readonly string _folder = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

    private string FilePath => Path.Combine(_folder, "kindergarten.json");

    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public void NewFile_IsCreatedWithSeedData()
    {
        var repo = new JsonKindergartenRepository(FilePath);

        Assert.True(File.Exists(FilePath));
        Assert.Equal(4, repo.Parents.Count);
        Assert.Equal(10, repo.Children.Count);
        Assert.Equal(4, repo.Classes.Count);
        Assert.Equal(5, repo.Menus.Count);
        Assert.Single(repo.HealthChecks, c => c.Status != HealthStatus.Normal);
    }

    [Fact]
    public void Reload_KeepsCountsAndRelations()
    {
        var before = new JsonKindergartenRepository(FilePath);
        var after = new JsonKindergartenRepository(FilePath);

        Assert.Equal(before.Parents.Count, after.Parents.Count);
        Assert.Equal(before.HealthChecks.Count, after.HealthChecks.Count);
        Assert.Equal(before.Children.Count, after.Children.Count);
        foreach (var (a, b) in before.Children.Zip(after.Children))
        {
            Assert.Equal(a.Id, b.Id);
            Assert.Equal(a.FullName, b.FullName);
            Assert.Equal(a.DateOfBirth, b.DateOfBirth);
            Assert.Equal(a.Gender, b.Gender);
            Assert.Equal(a.IsPolicyBeneficiary, b.IsPolicyBeneficiary);
            Assert.Equal(a.ClassId, b.ClassId);
            Assert.Equal(a.Parent.Id, b.Parent.Id);
            Assert.Contains(b, b.Parent.Children);
            Assert.Equal(a.Allergies.Order(), b.Allergies.Order());
        }
        foreach (var (a, b) in before.Classes.Zip(after.Classes))
            Assert.Equal(a.Children.Select(c => c.Id), b.Children.Select(c => c.Id));
    }

    [Fact]
    public void Reload_KeepsMenuAndHealthCheckDetails()
    {
        var repo = new JsonKindergartenRepository(FilePath);
        var menu = new NutritionMenu(Today);
        menu.AddDish(MealType.Snack, new Dish("Bánh tôm", 123.5, ["tôm", "bột mì"]));
        repo.AddOrReplaceMenu(menu);
        repo.AddHealthCheck(new DailyHealthCheck("TR008", Today, 36.9, 11.3, "Hơi ho"));
        repo.Save();

        var reloaded = new JsonKindergartenRepository(FilePath);

        var dish = Assert.Single(reloaded.Menus.Single(m => m.Date == Today).GetDishes(MealType.Snack));
        Assert.Equal("Bánh tôm", dish.Name);
        Assert.Equal(123.5, dish.Calories);
        Assert.True(dish.ContainsAllergen("bột mì"));
        var check = reloaded.HealthChecks.Single(c => c.ChildId == "TR008");
        Assert.Equal((36.9, 11.3, "Hơi ho"), (check.Temperature, check.Weight, check.Note));
    }

    [Fact]
    public void Reload_ChildOlderThanClassGrade_StillStaysInClass()
    {
        // Trẻ lớn lên vượt tuổi của khối thì khi đọc file vẫn phải còn trong lớp
        var repo = new JsonKindergartenRepository(FilePath);
        var child = new ChildProfile("TR999", "Trẻ lớn", Today.AddMonths(-40), Gender.Male, repo.Parents[0]);
        repo.AddChild(child);
        var nhaTre = repo.Classes.Single(c => c.Grade == Grade.NhaTre);
        nhaTre.Enroll(child, Today.AddMonths(-10)); // lúc xếp lớp mới 30 tháng
        repo.Save();

        var reloaded = new JsonKindergartenRepository(FilePath);

        Assert.Equal(nhaTre.Id, reloaded.Children.Single(c => c.Id == "TR999").ClassId);
    }

    [Fact]
    public void Reload_KeepsTeacherAttendanceAndInvoice()
    {
        var repo = new JsonKindergartenRepository(FilePath);
        new EnrollmentService(repo).AssignTeacher("L01", "GV005");
        new AttendanceService(repo).Mark("TR008", Today, isPresent: false, "Ốm");
        var tuition = new TuitionService(repo, new TuitionFeeCalculator([new SiblingDiscountRule(), new PolicyDiscountRule()]));
        var paid = tuition.Pay("TR002", Today.Year, Today.Month).Breakdown;

        var reloaded = new JsonKindergartenRepository(FilePath);

        Assert.Equal("Ngô Thị Yến", reloaded.Classes.Single(c => c.Id == "L01").HomeroomTeacher?.FullName);
        Assert.Equal("Ốm", reloaded.AttendanceRecords.Single(a => a.ChildId == "TR008").Reason);
        var invoice = Assert.Single(reloaded.Invoices);
        Assert.True(invoice.IsPaid);
        Assert.NotEmpty(paid.Discounts);
        Assert.Equal(paid.Discounts, invoice.Breakdown.Discounts);
        Assert.Equal(paid with { Discounts = [] }, invoice.Breakdown with { Discounts = [] });
    }

    [Fact]
    public void AddHealthCheck_SameChildSameDay_ReplacesOld()
    {
        var repo = new InMemoryKindergartenRepository();
        repo.AddHealthCheck(new DailyHealthCheck("TR001", Today, 38, 15));
        repo.AddHealthCheck(new DailyHealthCheck("TR001", Today, 36.8, 15));

        Assert.Equal(36.8, Assert.Single(repo.HealthChecks).Temperature);
    }

    [Fact]
    public void RemoveChild_RemovesFromClassParentAndHealthChecks()
    {
        var repo = new InMemoryKindergartenRepository();
        SeedData.Fill(repo, Today);
        var child = repo.Children.Single(c => c.Id == "TR001");

        repo.RemoveChild(child);

        Assert.DoesNotContain(child, repo.Children);
        Assert.DoesNotContain(child, child.Parent.Children);
        Assert.DoesNotContain(repo.Classes, c => c.Children.Contains(child));
        Assert.DoesNotContain(repo.HealthChecks, c => c.ChildId == "TR001");
        Assert.Null(child.ClassId);
    }
}
