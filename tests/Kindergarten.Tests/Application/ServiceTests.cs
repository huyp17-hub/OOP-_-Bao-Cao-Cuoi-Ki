/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Application.Services;
using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Exceptions;
using Kindergarten.Domain.Tuition;
using Kindergarten.Infrastructure.Persistence;

namespace Kindergarten.Tests.Application;

/// <summary>
/// Test các service của tầng Application, dùng kho dữ liệu trong bộ nhớ.
/// </summary>
public sealed class ServiceTests
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.Today);

    private readonly InMemoryKindergartenRepository _repo = new();
    private readonly ChildService _children;
    private readonly EnrollmentService _enrollment;
    private readonly HealthService _health;
    private readonly MenuService _menu;
    private readonly TuitionService _tuition;
    private readonly DashboardService _dashboard;
    private readonly Parent _parent;

    public ServiceTests()
    {
        _children = new ChildService(_repo);
        _enrollment = new EnrollmentService(_repo);
        _health = new HealthService(_repo, new HealthMonitor());
        _menu = new MenuService(_repo);
        _tuition = new TuitionService(_repo,
            new TuitionFeeCalculator([new SiblingDiscountRule(), new PolicyDiscountRule()]));
        _dashboard = new DashboardService(_repo, _health);
        _parent = _children.AddParent("Nguyễn Thị Lan", "0912345678", "Hà Nội");
    }

    private ChildProfile AddChild(string name, int ageInMonths, bool isPolicy = false, string[]? allergies = null)
        => _children.AddChild(name, Today.AddMonths(-ageInMonths), Gender.Male, _parent.Id, isPolicy, allergies);

    [Fact]
    public void Add_GeneratesSequentialIds()
    {
        Assert.Equal("PH001", _parent.Id);
        Assert.Equal("TR001", AddChild("An", 40).Id);
        Assert.Equal("TR002", AddChild("Bình", 52).Id);
        Assert.Equal("L01", _enrollment.AddClass("Mầm 1", Grade.Mam, "Cô Hà").Id);
    }

    [Theory]
    [InlineData("MINH", 1)]
    [InlineData("tr002", 1)]
    [InlineData("bảo NGỌC", 1)]
    [InlineData("không có", 0)]
    [InlineData(null, 2)]
    public void GetChildren_KeywordIgnoresCase(string? keyword, int expected)
    {
        AddChild("Nguyễn Minh An", 40);
        AddChild("Nguyễn Bảo Ngọc", 52);

        Assert.Equal(expected, _children.GetChildren(keyword).Count);
    }

    [Fact]
    public void AssignTeacher_SetsHomeroomTeacher()
    {
        var kindergartenClass = _enrollment.AddClass("Mầm 1", Grade.Mam, "Cô Lan");
        var teacher = _enrollment.AddTeacher("Hoàng Thu Hà", "Đại học", "0934111222");

        _enrollment.AssignTeacher(kindergartenClass.Id, teacher.Id);

        Assert.Equal("GV001", teacher.Id);
        Assert.Same(teacher, kindergartenClass.HomeroomTeacher);
    }

    [Fact]
    public void MarkAttendance_SameDay_ReplacesOldAndDoesNotChangeTuition()
    {
        var child = AddChild("An", 40);
        var kindergartenClass = _enrollment.AddClass("Mầm 1", Grade.Mam, "Cô Lan");
        _enrollment.Enroll(child.Id, kindergartenClass.Id);
        var attendance = new AttendanceService(_repo);

        attendance.Mark(child.Id, Today, isPresent: true);
        attendance.Mark(child.Id, Today, isPresent: false, "Ốm");

        var record = Assert.Single(attendance.GetRecords(kindergartenClass.Id, Today));
        Assert.Equal((false, "Ốm"), (record.IsPresent, record.Reason));
        Assert.Equal(0, _tuition.CountDaysAttended(child.Id, Today.Year, Today.Month));
    }

    [Fact]
    public void Pay_KeepsBreakdownAndRejectsSecondPayment()
    {
        var child = AddChild("An", 40);
        var invoice = _tuition.Pay(child.Id, Today.Year, Today.Month);

        // Thêm một ngày đi học sau khi đã nộp thì hóa đơn vẫn giữ số cũ
        _health.Record(child.Id, Today, 36.8, 15);

        Assert.True(invoice.IsPaid);
        Assert.Equal(2_800_000m, _tuition.FindInvoice(child.Id, Today.Year, Today.Month)!.Breakdown.Total);
        Assert.Throws<InvoiceAlreadyPaidException>(() => _tuition.Pay(child.Id, Today.Year, Today.Month));
    }

    [Fact]
    public void UpdateChild_ReplacesAllergies()
    {
        var child = AddChild("An", 40, allergies: ["tôm", "sữa"]);

        _children.UpdateChild(child.Id, "Minh An", isPolicyBeneficiary: true, ["Trứng"]);

        Assert.Equal("Minh An", child.FullName);
        Assert.True(child.IsPolicyBeneficiary);
        Assert.Equal(["trứng"], child.Allergies);
    }

    [Fact]
    public void UpdateParent_InvalidPhone_ChangesNothing()
    {
        Assert.Throws<ArgumentException>(() => _children.UpdateParent(_parent.Id, "Tên mới", "123", "Huế"));

        Assert.Equal("Nguyễn Thị Lan", _parent.FullName);
        Assert.Equal("Hà Nội", _parent.Address.ToString());
    }

    [Fact]
    public void Enroll_SuitableClass_ThenUnenroll()
    {
        var child = AddChild("An", 40);
        var mam = _enrollment.AddClass("Mầm 1", Grade.Mam, "Cô Hà");
        _enrollment.AddClass("Lá 1", Grade.La, "Cô Thảo");

        Assert.Equal([mam], _enrollment.GetSuitableClasses(child.Id));
        _enrollment.Enroll(child.Id, mam.Id);
        Assert.Equal(mam.Id, child.ClassId);
        Assert.Empty(_enrollment.GetUnassignedChildren());

        _enrollment.Unenroll(child.Id);
        Assert.Empty(mam.Children);
        Assert.Equal([child], _enrollment.GetUnassignedChildren());
    }

    [Fact]
    public void Enroll_WrongGrade_ThrowsDomainException()
    {
        var child = AddChild("An", 40);
        var la = _enrollment.AddClass("Lá 1", Grade.La, "Cô Thảo");

        Assert.Throws<InvalidAgeForClassException>(() => _enrollment.Enroll(child.Id, la.Id));
        Assert.Null(child.ClassId);
    }

    [Fact]
    public void Record_Fever_ForwardsEventAndAppearsInSummary()
    {
        var child = AddChild("An", 40);
        var events = new List<FeverDetectedEventArgs>();
        EventHandler<FeverDetectedEventArgs> handler = (_, e) => events.Add(e);
        _health.FeverDetected += handler;

        _health.Record(child.Id, Today, 38.6, 15);

        Assert.Equal(HealthStatus.NeedPickup, Assert.Single(events).Status);
        Assert.Same(child, Assert.Single(_health.GetFeverToday()).Child);
        Assert.Equal(new DashboardSummary(1, 0, 1, 0), _dashboard.GetSummary());

        // Hủy đăng ký rồi thì không nhận event nữa
        _health.FeverDetected -= handler;
        _health.Record(child.Id, Today, 39, 15);
        Assert.Single(events);
    }

    [Fact]
    public void GetHistory_ReturnsRecentDaysNewestFirst()
    {
        var child = AddChild("An", 40);
        foreach (var daysAgo in new[] { 7, 6, 0 })
            _health.Record(child.Id, Today.AddDays(-daysAgo), 36.8, 15);

        Assert.Equal([Today, Today.AddDays(-6)], _health.GetHistory(child.Id, 7).Select(c => c.Date));
    }

    [Fact]
    public void GetAllergyWarnings_OnlyChildrenInClass()
    {
        var inClass = AddChild("An", 40, allergies: ["tôm"]);
        AddChild("Bình", 41, allergies: ["tôm"]); // cùng dị ứng nhưng không học lớp này
        var mam = _enrollment.AddClass("Mầm 1", Grade.Mam, "Cô Hà");
        _enrollment.Enroll(inClass.Id, mam.Id);
        _menu.AddDish(Today, MealType.Lunch, "Cơm tôm rim", 360, ["Tôm"]);
        _menu.AddDish(Today, MealType.Lunch, "Canh cải", 60);

        var warning = Assert.Single(_menu.GetAllergyWarnings(Today, mam.Id));

        Assert.Same(inClass, warning.Child);
        Assert.Equal("Cơm tôm rim", warning.Dish.Name);

        _menu.RemoveDish(Today, MealType.Lunch, "Cơm tôm rim");
        Assert.Empty(_menu.GetAllergyWarnings(Today, mam.Id));
    }

    // Mầm, con thứ 2, đi học 3 ngày trong tháng 3/2026
    // 2.800.000 × 0,9 + 35.000 × 3 = 2.520.000 + 105.000 = 2.625.000
    [Fact]
    public void Calculate_CountsDaysInMonthAndSiblingOrder()
    {
        AddChild("Anh cả", 64);
        var second = AddChild("Em", 40);
        var mam = _enrollment.AddClass("Mầm 1", Grade.Mam, "Cô Hà");
        _enrollment.Enroll(second.Id, mam.Id);
        foreach (var day in new[] { 2, 3, 31, 3 }) // ngày 3 ghi hai lần chỉ tính một
            _health.Record(second.Id, new DateOnly(2026, 3, day), 36.8, 15);
        _health.Record(second.Id, new DateOnly(2026, 4, 1), 36.8, 15); // tháng khác
        _health.Record(second.Id, new DateOnly(2025, 3, 2), 36.8, 15); // năm khác

        var result = _tuition.Calculate(second.Id, 2026, 3);

        Assert.Equal(105_000m, result.MealFee);
        Assert.Equal(2_625_000m, result.Total);
    }

    [Fact]
    public void Calculate_UnassignedChildOutsideAgeRange_ThrowsBR01()
    {
        var child = AddChild("Bé", 6);

        var ex = Assert.Throws<DomainException>(() => _tuition.Calculate(child.Id, Today.Year, Today.Month));
        Assert.Equal("BR01", ex.RuleCode);
    }

    [Fact]
    public void UnknownId_ThrowsKeyNotFound()
        => Assert.Throws<KeyNotFoundException>(() => _children.GetChild("TR999"));
}
