/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Application.Services;
using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Tuition;
using Kindergarten.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;

namespace Kindergarten.Tests.Infrastructure;

/// <summary>
/// Test lưu và đọc lại dữ liệu bằng database SQLite.
/// </summary>
public sealed class SqliteRepositoryTests : IDisposable
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.Today);
    private readonly string _folder = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

    private string FilePath => Path.Combine(_folder, "kindergarten.db");

    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }

    private long Count(string sql)
    {
        using var connection = new SqliteConnection($"Data Source={FilePath};Pooling=False");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return (long)command.ExecuteScalar()!;
    }

    private void Run(string sql)
    {
        using var connection = new SqliteConnection($"Data Source={FilePath};Pooling=False");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    [Fact]
    public void NewDatabase_CreatesTablesWithSeedData()
    {
        _ = new SqliteKindergartenRepository(FilePath);

        Assert.Equal(4, Count("SELECT COUNT(*) FROM Parents"));
        Assert.Equal(10, Count("SELECT COUNT(*) FROM Children"));
        Assert.Equal(1, Count("SELECT COUNT(*) FROM Children WHERE ClassId IS NULL"));
        Assert.Equal(50, Count("SELECT COUNT(*) FROM HealthChecks"));
        Assert.Equal(5, Count("SELECT COUNT(*) FROM Menus"));
    }

    [Fact]
    public void Reload_KeepsAllChildData()
    {
        var before = new SqliteKindergartenRepository(FilePath);
        var after = new SqliteKindergartenRepository(FilePath);

        Assert.Equal(before.Children.Count, after.Children.Count);
        foreach (var (a, b) in before.Children.Zip(after.Children))
        {
            Assert.Equal((a.Id, a.FullName, a.DateOfBirth, a.Gender, a.IsPolicyBeneficiary, a.ClassId, a.Parent.Id),
                (b.Id, b.FullName, b.DateOfBirth, b.Gender, b.IsPolicyBeneficiary, b.ClassId, b.Parent.Id));
            Assert.Equal(a.Allergies.Order(), b.Allergies.Order());
            Assert.Contains(b, b.Parent.Children);
        }
        foreach (var (a, b) in before.Classes.Zip(after.Classes))
            Assert.Equal(a.Children.Select(c => c.Id).Order(), b.Children.Select(c => c.Id).Order());
    }

    [Fact]
    public void Reload_KeepsMenuAndHealthCheckDetails()
    {
        var repo = new SqliteKindergartenRepository(FilePath);
        new MenuService(repo).AddDish(Today, MealType.Snack, "Bánh tôm", 123.5, ["tôm", "bột mì"]);
        new HealthService(repo, new HealthMonitor()).Record("TR008", Today, 36.9, 11.3, "Hơi ho");

        var reloaded = new SqliteKindergartenRepository(FilePath);

        var dish = reloaded.Menus.Single(m => m.Date == Today).GetDishes(MealType.Snack).Single(d => d.Name == "Bánh tôm");
        Assert.Equal(123.5, dish.Calories);
        Assert.Equal(["bột mì", "tôm"], dish.Allergens.Order());
        var check = reloaded.HealthChecks.Single(c => c.ChildId == "TR008");
        Assert.Equal((Today, 36.9, 11.3, "Hơi ho"), (check.Date, check.Temperature, check.Weight, check.Note));
    }

    [Fact]
    public void Reload_KeepsTeacherAttendanceAndInvoice()
    {
        var repo = new SqliteKindergartenRepository(FilePath);
        new EnrollmentService(repo).AssignTeacher("L01", "GV005");
        new AttendanceService(repo).Mark("TR008", Today, isPresent: false, "Ốm");
        var tuition = new TuitionService(repo, new TuitionFeeCalculator([new SiblingDiscountRule(), new PolicyDiscountRule()]));
        var paid = tuition.Pay("TR002", Today.Year, Today.Month).Breakdown;

        var reloaded = new SqliteKindergartenRepository(FilePath);

        Assert.Equal("Ngô Thị Yến", reloaded.Classes.Single(c => c.Id == "L01").HomeroomTeacher?.FullName);
        Assert.Equal("Ốm", reloaded.AttendanceRecords.Single(a => a.ChildId == "TR008").Reason);
        var invoice = Assert.Single(reloaded.Invoices);
        Assert.True(invoice.IsPaid);
        Assert.NotEmpty(paid.Discounts);
        Assert.Equal(paid.Discounts, invoice.Breakdown.Discounts);
        Assert.Equal(paid with { Discounts = [] }, invoice.Breakdown with { Discounts = [] });
    }

    [Fact]
    public void OldVersion1Database_IsUpgradedAndKeepsData()
    {
        // Dựng lại cấu trúc bản 1: Classes chưa có TeacherId, chưa có 4 bảng mới
        _ = new SqliteKindergartenRepository(FilePath);
        Run("""
            PRAGMA foreign_keys = OFF;
            CREATE TABLE OldClasses (Id TEXT PRIMARY KEY, Name TEXT NOT NULL, Grade TEXT NOT NULL, TeacherName TEXT NOT NULL);
            INSERT INTO OldClasses SELECT Id, Name, Grade, TeacherName FROM Classes;
            DROP TABLE Classes;
            ALTER TABLE OldClasses RENAME TO Classes;
            DROP TABLE InvoiceDiscounts;
            DROP TABLE Invoices;
            DROP TABLE Attendance;
            DROP TABLE Teachers;
            PRAGMA user_version = 1;
            """);

        var upgraded = new SqliteKindergartenRepository(FilePath);
        new EnrollmentService(upgraded).AddTeacher("Hoàng Thu Hà", "Đại học", "0934111222");
        new EnrollmentService(upgraded).AssignTeacher("L01", "GV001");

        var reloaded = new SqliteKindergartenRepository(FilePath);
        Assert.Equal(2, Count("PRAGMA user_version"));
        Assert.Equal(10, reloaded.Children.Count);
        Assert.Equal(50, reloaded.HealthChecks.Count);
        Assert.Equal("GV001", reloaded.Classes.Single(c => c.Id == "L01").HomeroomTeacher?.Id);
        Assert.Null(reloaded.Classes.Single(c => c.Id == "L02").HomeroomTeacher);
    }

    [Fact]
    public void Enroll_IsStillThereAfterReload()
    {
        var repo = new SqliteKindergartenRepository(FilePath);
        new EnrollmentService(repo).Enroll("TR008", "L01");

        var reloaded = new SqliteKindergartenRepository(FilePath);

        Assert.Contains(reloaded.Classes.Single(c => c.Id == "L01").Children, c => c.Id == "TR008");
    }

    [Fact]
    public void RemoveChild_DeletesRelatedRows()
    {
        var repo = new SqliteKindergartenRepository(FilePath);
        repo.RemoveChild(repo.Children.Single(c => c.Id == "TR001"));
        repo.Save();

        Assert.Equal(0, Count("SELECT COUNT(*) FROM Children WHERE Id = 'TR001'"));
        Assert.Equal(0, Count("SELECT COUNT(*) FROM ChildAllergies WHERE ChildId = 'TR001'"));
        Assert.Equal(0, Count("SELECT COUNT(*) FROM HealthChecks WHERE ChildId = 'TR001'"));
        Assert.Equal(0, Count("SELECT COUNT(*) FROM Attendance WHERE ChildId = 'TR001'"));
    }

    [Fact]
    public void Save_ForeignKeyViolation_KeepsOldData()
    {
        var repo = new SqliteKindergartenRepository(FilePath);
        repo.AddHealthCheck(new DailyHealthCheck("KHONG_CO", Today, 36.8, 15));

        Assert.Throws<SqliteException>(repo.Save);

        Assert.Equal(10, Count("SELECT COUNT(*) FROM Children"));
        Assert.Equal(50, Count("SELECT COUNT(*) FROM HealthChecks"));
    }

    [Fact]
    public void Save_TextWithSqlCharacters_IsStoredAsIs()
    {
        const string name = "Lan'); DROP TABLE Parents;--";
        new ChildService(new SqliteKindergartenRepository(FilePath)).AddParent(name, "0912345678", "Hà Nội");

        Assert.Contains(new SqliteKindergartenRepository(FilePath).Parents, p => p.FullName == name);
    }
}
