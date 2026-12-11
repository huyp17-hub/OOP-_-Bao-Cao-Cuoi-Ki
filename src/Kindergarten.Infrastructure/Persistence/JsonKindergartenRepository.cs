/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;
using Kindergarten.Infrastructure.Persistence.Dto;

namespace Kindergarten.Infrastructure.Persistence;

/// <summary>
/// Kho dữ liệu lưu vào một file JSON. File chưa có thì nạp dữ liệu mẫu.
/// [Pattern: Repository]
/// </summary>
public sealed class JsonKindergartenRepository : InMemoryKindergartenRepository
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        // Giữ nguyên chữ tiếng Việt có dấu trong file
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly Lock _fileLock = new();
    private readonly string _filePath;

    /// <summary>
    /// Mở kho dữ liệu từ đường dẫn file.
    /// </summary>
    public JsonKindergartenRepository(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        _filePath = Path.GetFullPath(filePath);

        if (File.Exists(_filePath))
        {
            Load();
        }
        else
        {
            SeedData.Fill(this, DateOnly.FromDateTime(DateTime.Today));
            Save();
        }
    }

    /// <summary>
    /// Ghi toàn bộ dữ liệu ra file.
    /// </summary>
    public override void Save()
    {
        lock (_fileLock)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

            // Ghi ra file tạm rồi mới thay file thật, để lỗi giữa chừng không làm hỏng dữ liệu cũ
            var tempPath = _filePath + ".tmp";
            File.WriteAllText(tempPath, JsonSerializer.Serialize(ToDto(), Options));
            File.Move(tempPath, _filePath, overwrite: true);
        }
    }

    private void Load()
    {
        var data = JsonSerializer.Deserialize<KindergartenDataDto>(File.ReadAllText(_filePath), Options)
            ?? throw new InvalidDataException($"File dữ liệu {_filePath} không có nội dung.");

        // Thứ tự nạp: phụ huynh, trẻ, lớp, rồi tới phiếu sức khỏe và thực đơn
        var parents = new Dictionary<string, Parent>();
        foreach (var p in data.Parents)
        {
            var parent = new Parent(p.Id, p.FullName, p.Phone, p.Address);
            parents.Add(parent.Id, parent);
            AddParent(parent);
        }

        var children = new Dictionary<string, ChildProfile>();
        foreach (var c in data.Children)
        {
            var child = new ChildProfile(c.Id, c.FullName, c.DateOfBirth, c.Gender,
                parents[c.ParentId], c.IsPolicyBeneficiary);
            foreach (var allergy in c.Allergies)
                child.AddAllergy(allergy);
            children.Add(child.Id, child);
            AddChild(child);
        }

        foreach (var k in data.Classes)
        {
            var kindergartenClass = new KindergartenClass(k.Id, k.Name, k.Grade, k.TeacherName);
            foreach (var childId in k.ChildIds)
                kindergartenClass.RestoreChild(children[childId]);
            AddClass(kindergartenClass);
        }

        foreach (var h in data.HealthChecks)
            AddHealthCheck(new DailyHealthCheck(h.ChildId, h.Date, h.Temperature, h.Weight, h.Note));

        foreach (var m in data.Menus)
        {
            var menu = new NutritionMenu(m.Date);
            foreach (var d in m.Dishes)
                menu.AddDish(d.Meal, new Dish(d.Name, d.Calories, d.Allergens));
            AddOrReplaceMenu(menu);
        }
    }

    private KindergartenDataDto ToDto() => new(
        [.. Parents.Select(p => new ParentDto(p.Id, p.FullName, p.Phone, p.Address))],
        [.. Children.Select(c => new ChildDto(c.Id, c.FullName, c.DateOfBirth, c.Gender,
            c.Parent.Id, c.IsPolicyBeneficiary, [.. c.Allergies]))],
        [.. Classes.Select(k => new ClassDto(k.Id, k.Name, k.Grade, k.TeacherName,
            [.. k.Children.Select(c => c.Id)]))],
        [.. HealthChecks.Select(h => new HealthCheckDto(h.ChildId, h.Date, h.Temperature, h.Weight, h.Note))],
        [.. Menus.Select(m => new MenuDto(m.Date,
            [.. Enum.GetValues<MealType>().SelectMany(meal => m.GetDishes(meal)
                .Select(d => new DishDto(meal, d.Name, d.Calories, [.. d.Allergens])))]))]);
}
