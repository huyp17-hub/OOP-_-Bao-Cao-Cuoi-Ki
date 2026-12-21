/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Tuition;
using Kindergarten.Infrastructure.Persistence.Dto;
using Microsoft.Data.Sqlite;

namespace Kindergarten.Infrastructure.Persistence;

/// <summary>
/// Kho dữ liệu lưu vào database SQLite. Lúc mở thì đọc hết vào bộ nhớ,
/// mỗi lần <see cref="Save"/> thì ghi lại toàn bộ trong một transaction.
/// Database chưa có thì tạo bảng và nạp dữ liệu mẫu.
/// [Pattern: Repository]
/// </summary>
public sealed class SqliteKindergartenRepository : InMemoryKindergartenRepository
{
    // Xóa bảng con trước, bảng cha sau, để không vi phạm khóa ngoại
    private const string DeleteAllSql = """
        DELETE FROM DishAllergens;
        DELETE FROM Dishes;
        DELETE FROM Menus;
        DELETE FROM InvoiceDiscounts;
        DELETE FROM Invoices;
        DELETE FROM Attendance;
        DELETE FROM HealthChecks;
        DELETE FROM ChildAllergies;
        DELETE FROM Children;
        DELETE FROM Classes;
        DELETE FROM Teachers;
        DELETE FROM Parents;
        """;

    private readonly Lock _saveLock = new();
    private readonly string _connectionString;

    /// <summary>
    /// Mở database theo đường dẫn file.
    /// </summary>
    public SqliteKindergartenRepository(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        var fullPath = Path.GetFullPath(filePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = fullPath,
            ForeignKeys = true,
            Pooling = false
        }.ToString();

        // user_version bằng 0 nghĩa là database mới, chưa khởi tạo xong.
        // Bản 1 chưa có giáo viên, điểm danh, hóa đơn; bản 2 là hiện tại
        using var connection = Open();
        var version = Convert.ToInt32(Scalar(connection, "PRAGMA user_version"));
        if (version == 1)
            UpgradeToVersion2(connection);

        if (version == 0)
        {
            Execute(connection, null, ReadSchema());
            SeedData.Fill(this, DateOnly.FromDateTime(DateTime.Today));
            Save();
            Execute(connection, null, "PRAGMA user_version = 2");
        }
        else
        {
            KindergartenDataMapper.Restore(ReadAll(connection), this);
        }
    }

    /// <summary>
    /// Ghi toàn bộ dữ liệu vào database. Có lỗi giữa chừng thì dữ liệu cũ vẫn nguyên.
    /// </summary>
    public override void Save()
    {
        lock (_saveLock)
        {
            var data = KindergartenDataMapper.ToDto(this);
            using var connection = Open();
            using var transaction = connection.BeginTransaction();
            Execute(connection, transaction, DeleteAllSql);
            WriteAll(connection, transaction, data);
            transaction.Commit();
        }
    }

    /// <summary>
    /// Nâng cấp database bản 1: thêm bảng mới và cột TeacherId, giữ nguyên dữ liệu cũ.
    /// </summary>
    private static void UpgradeToVersion2(SqliteConnection connection)
    {
        using var transaction = connection.BeginTransaction();
        Execute(connection, transaction, ReadSchema());
        Execute(connection, transaction, "ALTER TABLE Classes ADD COLUMN TeacherId TEXT REFERENCES Teachers (Id)");
        Execute(connection, transaction, "PRAGMA user_version = 2");
        transaction.Commit();
    }

    private static void WriteAll(SqliteConnection connection, SqliteTransaction transaction, KindergartenDataDto data)
    {
        // Luôn truyền dữ liệu qua tham số, không ghép chuỗi, để tránh SQL injection
        void Insert(string table, params object?[] values)
        {
            var names = Enumerable.Range(0, values.Length).Select(i => $"$p{i}");
            Execute(connection, transaction, $"INSERT INTO {table} VALUES ({string.Join(", ", names)})", values);
        }

        foreach (var p in data.Parents)
            Insert("Parents (Id, FullName, Phone, Address)", p.Id, p.FullName, p.Phone, p.Address);

        foreach (var t in data.Teachers ?? [])
            Insert("Teachers (Id, FullName, Qualification, PhoneNumber)", t.Id, t.FullName, t.Qualification, t.PhoneNumber);

        foreach (var k in data.Classes)
            Insert("Classes (Id, Name, Grade, TeacherName, TeacherId)", k.Id, k.Name, k.Grade.ToString(), k.TeacherName, k.TeacherId);

        var classIds = data.Classes
            .SelectMany(k => k.ChildIds.Select(childId => (childId, k.Id)))
            .ToDictionary(x => x.childId, x => x.Id);

        foreach (var c in data.Children)
        {
            Insert("Children (Id, FullName, DateOfBirth, Gender, IsPolicyBeneficiary, ParentId, ClassId)",
                c.Id, c.FullName, c.DateOfBirth, c.Gender.ToString(), c.IsPolicyBeneficiary, c.ParentId,
                classIds.GetValueOrDefault(c.Id));
            foreach (var allergen in c.Allergies)
                Insert("ChildAllergies (ChildId, Allergen)", c.Id, allergen);
        }

        foreach (var h in data.HealthChecks)
            Insert("HealthChecks (ChildId, Date, Temperature, Weight, Note)", h.ChildId, h.Date, h.Temperature, h.Weight, h.Note);

        foreach (var a in data.Attendance ?? [])
            Insert("Attendance (ChildId, Date, IsPresent, Reason)", a.ChildId, a.Date, a.IsPresent, a.Reason);

        foreach (var i in data.Invoices ?? [])
        {
            var b = i.Breakdown;
            Insert("Invoices (ChildId, Month, IsPaid, BaseFee, MealFee, TotalRate, DiscountAmount, Total)",
                i.ChildId, i.Month, i.IsPaid, b.BaseFee, b.MealFee, b.TotalRate, b.DiscountAmount, b.Total);
            foreach (var line in b.Discounts)
                Insert("InvoiceDiscounts (ChildId, Month, Name, Rate, Amount)", i.ChildId, i.Month, line.Name, line.Rate, line.Amount);
        }

        foreach (var m in data.Menus)
        {
            Insert("Menus (Date)", m.Date);
            foreach (var d in m.Dishes)
            {
                Insert("Dishes (MenuDate, Meal, Name, Calories)", m.Date, d.Meal.ToString(), d.Name, d.Calories);
                foreach (var allergen in d.Allergens)
                    Insert("DishAllergens (MenuDate, Meal, DishName, Allergen)", m.Date, d.Meal.ToString(), d.Name, allergen);
            }
        }
    }

    private static KindergartenDataDto ReadAll(SqliteConnection connection)
    {
        var childAllergies = Query(connection, "SELECT ChildId, Allergen FROM ChildAllergies",
                r => (ChildId: r.GetString(0), Allergen: r.GetString(1)))
            .ToLookup(x => x.ChildId, x => x.Allergen);

        var childrenOfClass = Query(connection, "SELECT ClassId, Id FROM Children WHERE ClassId IS NOT NULL ORDER BY rowid",
                r => (ClassId: r.GetString(0), ChildId: r.GetString(1)))
            .ToLookup(x => x.ClassId, x => x.ChildId);

        var dishAllergens = Query(connection, "SELECT MenuDate, Meal, DishName, Allergen FROM DishAllergens",
                r => (Key: (r.GetString(0), r.GetString(1), r.GetString(2)), Allergen: r.GetString(3)))
            .ToLookup(x => x.Key, x => x.Allergen);

        var dishes = Query(connection, "SELECT MenuDate, Meal, Name, Calories FROM Dishes ORDER BY rowid",
                r => (Date: r.GetFieldValue<DateOnly>(0), Dish: new DishDto(
                    Enum.Parse<MealType>(r.GetString(1)), r.GetString(2), r.GetDouble(3),
                    [.. dishAllergens[(r.GetString(0), r.GetString(1), r.GetString(2))]])))
            .ToLookup(x => x.Date, x => x.Dish);

        var invoiceDiscounts = Query(connection, "SELECT ChildId, Month, Name, Rate, Amount FROM InvoiceDiscounts ORDER BY rowid",
                r => (Key: (r.GetString(0), r.GetString(1)), Line: new DiscountLine(r.GetString(2), r.GetDecimal(3), r.GetDecimal(4))))
            .ToLookup(x => x.Key, x => x.Line);

        return new KindergartenDataDto(
            Query(connection, "SELECT Id, FullName, Phone, Address FROM Parents ORDER BY rowid",
                r => new ParentDto(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3))),
            Query(connection, "SELECT Id, FullName, DateOfBirth, Gender, ParentId, IsPolicyBeneficiary FROM Children ORDER BY rowid",
                r => new ChildDto(r.GetString(0), r.GetString(1), r.GetFieldValue<DateOnly>(2),
                    Enum.Parse<Gender>(r.GetString(3)), r.GetString(4), r.GetBoolean(5), [.. childAllergies[r.GetString(0)]])),
            Query(connection, "SELECT Id, Name, Grade, TeacherName, TeacherId FROM Classes ORDER BY rowid",
                r => new ClassDto(r.GetString(0), r.GetString(1), Enum.Parse<Grade>(r.GetString(2)), r.GetString(3),
                    [.. childrenOfClass[r.GetString(0)]], r.IsDBNull(4) ? null : r.GetString(4))),
            Query(connection, "SELECT ChildId, Date, Temperature, Weight, Note FROM HealthChecks ORDER BY rowid",
                r => new HealthCheckDto(r.GetString(0), r.GetFieldValue<DateOnly>(1), r.GetDouble(2), r.GetDouble(3),
                    r.IsDBNull(4) ? null : r.GetString(4))),
            Query(connection, "SELECT Date FROM Menus ORDER BY rowid",
                r => r.GetFieldValue<DateOnly>(0)).ConvertAll(date => new MenuDto(date, [.. dishes[date]])),
            Query(connection, "SELECT Id, FullName, Qualification, PhoneNumber FROM Teachers ORDER BY rowid",
                r => new TeacherDto(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3))),
            Query(connection, "SELECT ChildId, Date, IsPresent, Reason FROM Attendance ORDER BY rowid",
                r => new AttendanceDto(r.GetString(0), r.GetFieldValue<DateOnly>(1), r.GetBoolean(2),
                    r.IsDBNull(3) ? null : r.GetString(3))),
            Query(connection, """
                SELECT ChildId, Month, IsPaid, BaseFee, MealFee, TotalRate, DiscountAmount, Total
                FROM Invoices ORDER BY rowid
                """,
                r => new InvoiceDto(r.GetString(0), r.GetFieldValue<DateOnly>(1), r.GetBoolean(2),
                    new TuitionBreakdown(r.GetDecimal(3), r.GetDecimal(4),
                        [.. invoiceDiscounts[(r.GetString(0), r.GetString(1))]],
                        r.GetDecimal(5), r.GetDecimal(6), r.GetDecimal(7)))));
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    private static string ReadSchema()
    {
        using var stream = typeof(SqliteKindergartenRepository).Assembly.GetManifestResourceStream("schema.sql")
            ?? throw new InvalidOperationException("Không tìm thấy schema.sql.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static void Execute(SqliteConnection connection, SqliteTransaction? transaction, string sql, params object?[] values)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        for (var i = 0; i < values.Length; i++)
            command.Parameters.AddWithValue($"$p{i}", values[i] ?? DBNull.Value);
        command.ExecuteNonQuery();
    }

    private static object? Scalar(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return command.ExecuteScalar();
    }

    private static List<T> Query<T>(SqliteConnection connection, string sql, Func<SqliteDataReader, T> map)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();
        var rows = new List<T>();
        while (reader.Read())
            rows.Add(map(reader));
        return rows;
    }
}
