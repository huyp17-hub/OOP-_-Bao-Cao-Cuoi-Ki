/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Exceptions;
using Kindergarten.Domain.Tuition;

namespace Kindergarten.Tests.Domain;

/// <summary>
/// Test giáo viên, địa chỉ, điểm danh và hóa đơn học phí (BR10).
/// </summary>
public sealed class SchoolRecordTests
{
    private static readonly DateOnly Day = new(2026, 12, 21);
    private static readonly TuitionBreakdown Breakdown = new(2_800_000m, 35_000m, [], 0m, 0m, 2_835_000m);

    [Fact]
    public void Teacher_GetInfo_IsPolymorphic()
    {
        Person teacher = new Teacher("GV001", "Hoàng Thu Hà", "Đại học", "0934111222");

        Assert.Equal("Hoàng Thu Hà - Đại học - SĐT: 0934111222", teacher.ToString());
    }

    [Theory]
    [InlineData("", "0934111222")]
    [InlineData("Đại học", "12345")]
    public void Teacher_InvalidData_Throws(string qualification, string phone)
        => Assert.Throws<ArgumentException>(() => new Teacher("GV001", "Hà", qualification, phone));

    [Fact]
    public void HomeroomTeacher_IsNullByDefault_ThenUpdatesTeacherName()
    {
        var kindergartenClass = new KindergartenClass("L01", "Mầm 1", Grade.Mam, "Cô Lan");
        Assert.Null(kindergartenClass.HomeroomTeacher);

        kindergartenClass.HomeroomTeacher = new Teacher("GV001", "Hoàng Thu Hà", "Đại học", "0934111222");

        Assert.Equal("Hoàng Thu Hà", kindergartenClass.TeacherName);
    }

    [Theory]
    [InlineData("12 Trần Đại Nghĩa, Hà Nội", "12 Trần Đại Nghĩa", "Hà Nội")]
    [InlineData("Số 5, ngõ 3, Hà Nội", "Số 5, ngõ 3", "Hà Nội")]
    [InlineData("Hà Nội", "", "Hà Nội")]
    [InlineData("", "", "")]
    public void Address_Parse_SplitsCityAndKeepsText(string text, string detail, string city)
    {
        var address = Address.Parse(text);

        Assert.Equal(new Address(detail, city), address);
        Assert.Equal(text, address.ToString());
    }

    [Fact]
    public void Attendance_Present_IgnoresReason()
    {
        Assert.Null(new AttendanceRecord("TR001", Day, isPresent: true, "Ốm").Reason);
        Assert.Equal("Ốm", new AttendanceRecord("TR001", Day, isPresent: false, " Ốm ").Reason);
    }

    [Fact]
    public void Invoice_MonthIsFirstDay_AndStartsUnpaid()
    {
        var invoice = new TuitionInvoice("TR001", Day, Breakdown);

        Assert.Equal(new DateOnly(2026, 12, 1), invoice.Month);
        Assert.False(invoice.IsPaid);
    }

    [Fact]
    public void Invoice_MarkPaidTwice_ThrowsBR10()
    {
        var invoice = new TuitionInvoice("TR001", Day, Breakdown);
        invoice.MarkPaid();

        var ex = Assert.Throws<InvoiceAlreadyPaidException>(invoice.MarkPaid);

        Assert.Equal("BR10", ex.RuleCode);
        Assert.True(invoice.IsPaid);
    }
}
