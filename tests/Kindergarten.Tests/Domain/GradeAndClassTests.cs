/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Exceptions;
using Kindergarten.Domain.Rules;

namespace Kindergarten.Tests.Domain;

/// <summary>
/// Kiểm thử GradeRules và KindergartenClass.
/// </summary>
public sealed class GradeAndClassTests
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.Today);

    private static Parent CreateParent(string id = "PH001") =>
        new(id, "Phụ huynh", "0912345678", "HN");

    private static ChildProfile CreateChild(int ageInMonths, Parent? parent = null, string id = "TR001")
    {
        parent ??= CreateParent();
        var dob = Today.AddMonths(-ageInMonths);
        return new ChildProfile(id, $"Trẻ {id}", dob, Gender.Male, parent);
    }

    // --- GradeRules biên tuổi ---

    [Theory]
    [InlineData(17, null)]
    [InlineData(18, Grade.NhaTre)]
    [InlineData(35, Grade.NhaTre)]
    [InlineData(36, Grade.Mam)]
    [InlineData(47, Grade.Mam)]
    [InlineData(48, Grade.Choi)]
    [InlineData(59, Grade.Choi)]
    [InlineData(60, Grade.La)]
    [InlineData(71, Grade.La)]
    [InlineData(72, null)]
    public void GetGrade_AgeBoundaries_ReturnsCorrectGrade(int ageMonths, Grade? expected)
    {
        Assert.Equal(expected, GradeRules.GetGrade(ageMonths));
    }

    // --- Xếp lớp ---

    [Fact]
    public void Enroll_ValidChild_AddsToClass()
    {
        var klass = new KindergartenClass("L01", "Mầm 1", Grade.Mam, "Cô A");
        var child = CreateChild(36);
        klass.Enroll(child, Today);

        Assert.Single(klass.Children);
        Assert.Equal("L01", child.ClassId);
    }

    [Fact]
    public void Enroll_WrongGrade_ThrowsInvalidAgeForClassException()
    {
        var klass = new KindergartenClass("L01", "Mầm 1", Grade.Mam, "Cô A");
        var child = CreateChild(50); // Chồi

        Assert.Throws<InvalidAgeForClassException>(() => klass.Enroll(child, Today));
    }

    [Fact]
    public void Enroll_ClassFull_ThrowsClassFullException()
    {
        var klass = new KindergartenClass("L01", "Nhà trẻ 1", Grade.NhaTre, "Cô A");
        for (int i = 1; i <= 20; i++)
        {
            var p = CreateParent($"PH{i:D3}");
            var c = CreateChild(20, p, $"TR{i:D3}");
            klass.Enroll(c, Today);
        }

        Assert.True(klass.IsFull);
        var extraParent = CreateParent("PH999");
        var extraChild = CreateChild(20, extraParent, "TR999");
        Assert.Throws<ClassFullException>(() => klass.Enroll(extraChild, Today));
    }

    [Fact]
    public void Enroll_ChildAlreadyEnrolled_ThrowsChildAlreadyEnrolledException()
    {
        var klass1 = new KindergartenClass("L01", "Mầm 1", Grade.Mam, "Cô A");
        var klass2 = new KindergartenClass("L02", "Mầm 2", Grade.Mam, "Cô B");
        var child = CreateChild(36);
        klass1.Enroll(child, Today);

        Assert.Throws<ChildAlreadyEnrolledException>(() => klass2.Enroll(child, Today));
    }

    [Fact]
    public void Remove_ThenReenroll_Works()
    {
        var klass = new KindergartenClass("L01", "Mầm 1", Grade.Mam, "Cô A");
        var child = CreateChild(36);
        klass.Enroll(child, Today);
        klass.Remove(child);

        Assert.Empty(klass.Children);
        Assert.Null(child.ClassId);

        klass.Enroll(child, Today);
        Assert.Single(klass.Children);
    }

    [Fact]
    public void Capacity_NhaTre20_Mam25_Choi30_La35()
    {
        Assert.Equal(20, GradeRules.GetCapacity(Grade.NhaTre));
        Assert.Equal(25, GradeRules.GetCapacity(Grade.Mam));
        Assert.Equal(30, GradeRules.GetCapacity(Grade.Choi));
        Assert.Equal(35, GradeRules.GetCapacity(Grade.La));
    }

    [Fact]
    public void BaseTuition_MatchesSpec()
    {
        Assert.Equal(3_000_000m, GradeRules.GetBaseTuition(Grade.NhaTre));
        Assert.Equal(2_800_000m, GradeRules.GetBaseTuition(Grade.Mam));
        Assert.Equal(2_600_000m, GradeRules.GetBaseTuition(Grade.Choi));
        Assert.Equal(2_500_000m, GradeRules.GetBaseTuition(Grade.La));
    }

    [Fact]
    public void RestoreChild_SkipsValidation()
    {
        var klass = new KindergartenClass("L01", "Lá 1", Grade.La, "Cô A");
        // Trẻ 20 tháng tuổi – sai khối Lá – nhưng RestoreChild không kiểm tra
        var child = CreateChild(20);
        klass.RestoreChild(child);

        Assert.Single(klass.Children);
        Assert.Equal("L01", child.ClassId);
    }
}
