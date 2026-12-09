/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;

namespace Kindergarten.Tests.Domain;

/// <summary>
/// Kiểm thử Person, Parent, ChildProfile.
/// </summary>
public sealed class PersonTests
{
    private static Parent CreateParent(string id = "PH001") =>
        new(id, "Nguyễn Văn A", "0912345678", "Hà Nội");

    private static ChildProfile CreateChild(
        Parent? parent = null,
        string id = "TR001",
        DateOnly? dob = null,
        bool isPolicyBeneficiary = false)
    {
        parent ??= CreateParent();
        dob ??= DateOnly.FromDateTime(DateTime.Today).AddMonths(-36);
        return new ChildProfile(id, "Nguyễn Văn B", dob.Value, Gender.Male, parent, isPolicyBeneficiary);
    }

    [Fact]
    public void Parent_ValidData_CreatesSuccessfully()
    {
        var parent = CreateParent();
        Assert.Equal("Nguyễn Văn A", parent.FullName);
        Assert.Equal("0912345678", parent.Phone);
    }

    [Fact]
    public void Person_EmptyName_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Parent("PH001", "  ", "0912345678", "HN"));
    }

    [Theory]
    [InlineData("123456789")]
    [InlineData("1234567890")]
    [InlineData("091234567a")]
    [InlineData("")]
    public void Parent_InvalidPhone_ThrowsArgumentException(string phone)
    {
        Assert.Throws<ArgumentException>(() => new Parent("PH001", "Tên", phone, "HN"));
    }

    [Fact]
    public void Child_FutureDateOfBirth_ThrowsArgumentException()
    {
        var parent = CreateParent();
        var futureDob = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
        Assert.Throws<ArgumentException>(() =>
            new ChildProfile("TR001", "Trẻ", futureDob, Gender.Female, parent));
    }

    [Fact]
    public void Child_Parent_BidirectionalRelationship()
    {
        var parent = CreateParent();
        var child = CreateChild(parent);
        Assert.Contains(child, parent.Children);
        Assert.Equal(parent, child.Parent);
    }

    [Fact]
    public void Child_AgeInMonths_CalculatesCorrectly()
    {
        var parent = CreateParent();
        var dob = new DateOnly(2024, 3, 15);
        var child = new ChildProfile("TR001", "Trẻ", dob, Gender.Male, parent);

        // Ngày 14/6/2024: chưa tới ngày 15 → 2 tháng
        Assert.Equal(2, child.AgeInMonthsAt(new DateOnly(2024, 6, 14)));
        // Ngày 15/6/2024: đúng ngày sinh → 3 tháng
        Assert.Equal(3, child.AgeInMonthsAt(new DateOnly(2024, 6, 15)));
    }

    [Fact]
    public void Child_Allergies_NoDuplicatesCaseInsensitive()
    {
        var child = CreateChild();
        child.AddAllergy("Sữa");
        child.AddAllergy("sữa");
        child.AddAllergy("SỮA");
        Assert.Single(child.Allergies);
        Assert.Contains("sữa", child.Allergies);

        child.RemoveAllergy("SỮA");
        Assert.Empty(child.Allergies);
    }

    [Fact]
    public void Parent_SiblingOrder_SortedByDateOfBirth()
    {
        var parent = CreateParent();
        var older = new ChildProfile("TR001", "Anh", new DateOnly(2022, 1, 1), Gender.Male, parent);
        var younger = new ChildProfile("TR002", "Em", new DateOnly(2023, 6, 1), Gender.Female, parent);

        Assert.Equal(1, parent.GetSiblingOrder(older));
        Assert.Equal(2, parent.GetSiblingOrder(younger));
    }

    [Fact]
    public void Person_FullName_TrimsWhitespace()
    {
        var parent = new Parent("PH001", "  Nguyễn Văn A  ", "0912345678", "HN");
        Assert.Equal("Nguyễn Văn A", parent.FullName);
    }
}
