/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Application.Abstractions;
using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;

namespace Kindergarten.Infrastructure.Persistence;

/// <summary>
/// Dữ liệu mẫu cho lần chạy đầu tiên. Ngày tháng tính theo hôm nay để trẻ luôn đúng khối.
/// </summary>
public static class SeedData
{
    /// <summary>
    /// Nạp dữ liệu mẫu vào kho.
    /// </summary>
    public static void Fill(IKindergartenRepository repository, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(repository);

        var children = AddFamilies(repository, today);
        AddClasses(repository, children, today);
        AddHealthChecks(repository, children, today);
        AddAttendance(repository, children, today);
        AddMenus(repository, today);
    }

    private static List<ChildProfile> AddFamilies(IKindergartenRepository repository, DateOnly today)
    {
        var lan = new Parent("PH001", "Nguyễn Thị Lan", "0912345678", "12 Trần Đại Nghĩa, Hà Nội");
        var hung = new Parent("PH002", "Trần Văn Hùng", "0987654321", "45 Giải Phóng, Hà Nội");
        var mai = new Parent("PH003", "Lê Thị Mai", "0903112233", "8 Bạch Mai, Hà Nội");
        var tuan = new Parent("PH004", "Phạm Anh Tuấn", "0977889900", "101 Minh Khai, Hà Nội");
        foreach (var parent in new[] { lan, hung, mai, tuan })
            repository.AddParent(parent);

        ChildProfile Add(string id, string name, int ageInMonths, Gender gender, Parent parent, bool isPolicy = false)
        {
            var child = new ChildProfile(id, name, today.AddMonths(-ageInMonths), gender, parent, isPolicy);
            repository.AddChild(child);
            return child;
        }

        List<ChildProfile> children =
        [
            Add("TR001", "Nguyễn Minh An", 64, Gender.Male, lan),
            Add("TR002", "Nguyễn Bảo Ngọc", 45, Gender.Female, lan),
            Add("TR003", "Nguyễn Gia Bảo", 20, Gender.Male, lan),
            Add("TR004", "Trần Khánh Linh", 52, Gender.Female, hung),
            Add("TR005", "Trần Đức Duy", 30, Gender.Male, hung),
            Add("TR006", "Lê Hà My", 66, Gender.Female, mai),
            Add("TR007", "Lê Quang Vinh", 50, Gender.Male, mai),
            Add("TR008", "Lê Thảo Vy", 24, Gender.Female, mai),
            Add("TR009", "Phạm Tuấn Kiệt", 62, Gender.Male, tuan),
            Add("TR010", "Phạm Ngọc Diệp", 42, Gender.Female, tuan, isPolicy: true)
        ];

        children[0].AddAllergy("tôm");
        children[3].AddAllergy("sữa");
        children[6].AddAllergy("tôm");
        children[6].AddAllergy("đậu phộng");
        return children;
    }

    private static void AddClasses(IKindergartenRepository repository, List<ChildProfile> children, DateOnly today)
    {
        Teacher[] teachers =
        [
            new("GV001", "Hoàng Thu Hà", "Cao đẳng Sư phạm Mầm non", "0934111222"),
            new("GV002", "Vũ Thanh Hương", "Đại học Sư phạm Mầm non", "0934222333"),
            new("GV003", "Đỗ Minh Nguyệt", "Đại học Sư phạm Mầm non", "0934333444"),
            new("GV004", "Bùi Phương Thảo", "Thạc sĩ Giáo dục Mầm non", "0934444555"),
            new("GV005", "Ngô Thị Yến", "Cao đẳng Sư phạm Mầm non", "0934555666")
        ];
        foreach (var teacher in teachers)
            repository.AddTeacher(teacher);

        var nhaTre = new KindergartenClass("L01", "Nhà trẻ 1", Grade.NhaTre, teachers[0].FullName);
        var mam = new KindergartenClass("L02", "Mầm 1", Grade.Mam, teachers[1].FullName);
        var choi = new KindergartenClass("L03", "Chồi 1", Grade.Choi, teachers[2].FullName);
        var la = new KindergartenClass("L04", "Lá 1", Grade.La, teachers[3].FullName);

        // Giáo viên GV005 chưa chủ nhiệm lớp nào, để thử chức năng phân công
        KindergartenClass[] classes = [nhaTre, mam, choi, la];
        for (var i = 0; i < classes.Length; i++)
            classes[i].HomeroomTeacher = teachers[i];

        // Trẻ TR008 chưa xếp lớp, để thử chức năng xếp lớp
        (KindergartenClass Class, int[] Indexes)[] enrollments =
        [
            (nhaTre, [2, 4]),
            (mam, [1, 9]),
            (choi, [3, 6]),
            (la, [0, 5, 8])
        ];

        foreach (var (kindergartenClass, indexes) in enrollments)
        {
            foreach (var index in indexes)
                kindergartenClass.Enroll(children[index], today);
            repository.AddClass(kindergartenClass);
        }
    }

    private static void AddHealthChecks(IKindergartenRepository repository, List<ChildProfile> children, DateOnly today)
    {
        (int Index, double Weight)[] samples = [(0, 19.5), (1, 15.2), (3, 16.8), (4, 12.6), (9, 14.7)];

        foreach (var (index, weight) in samples)
        {
            for (var daysAgo = 9; daysAgo >= 0; daysAgo--)
            {
                // Một phiếu sốt duy nhất: TR004 hôm nay
                var isFever = index == 3 && daysAgo == 0;
                var temperature = isFever ? 38.2 : Math.Round(36.5 + (index + daysAgo) % 5 * 0.1, 1);
                repository.AddHealthCheck(new DailyHealthCheck(children[index].Id, today.AddDays(-daysAgo),
                    temperature, weight, isFever ? "Mệt, ăn ít" : null));
            }
        }
    }

    private static void AddAttendance(IKindergartenRepository repository, List<ChildProfile> children, DateOnly today)
    {
        // Khớp với phiếu sức khỏe hôm nay; các trẻ còn lại chưa điểm danh
        foreach (var index in new[] { 0, 1, 3, 4, 9 })
            repository.AddAttendance(new AttendanceRecord(children[index].Id, today, isPresent: true));
        repository.AddAttendance(new AttendanceRecord(children[6].Id, today, isPresent: false, "Về quê"));
    }

    private static void AddMenus(IKindergartenRepository repository, DateOnly today)
    {
        var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));

        (Dish Breakfast, Dish[] Lunch, Dish Snack)[] week =
        [
            (new("Cháo thịt băm", 220), [new("Cơm gà kho", 380), new("Canh bí đỏ", 80)], new("Sữa tươi", 120, ["sữa"])),
            (new("Phở bò", 280), [new("Cơm tôm rim", 360, ["tôm"]), new("Canh rau ngót", 70)], new("Chuối", 90)),
            (new("Bún mọc", 260), [new("Cơm thịt viên sốt cà", 390), new("Canh cải", 60)], new("Sữa chua", 110, ["sữa"])),
            (new("Xôi đậu phộng", 300, ["đậu phộng"]), [new("Cơm cá sốt", 370), new("Canh mồng tơi", 65)], new("Dưa hấu", 60)),
            (new("Súp gà ngô", 210), [new("Cơm trứng rán", 350, ["trứng"]), new("Canh bầu nấu tôm", 95, ["tôm"])], new("Bánh flan", 150, ["sữa", "trứng"]))
        ];

        for (var i = 0; i < week.Length; i++)
        {
            var menu = new NutritionMenu(monday.AddDays(i));
            menu.AddDish(MealType.Breakfast, week[i].Breakfast);
            foreach (var dish in week[i].Lunch)
                menu.AddDish(MealType.Lunch, dish);
            menu.AddDish(MealType.Snack, week[i].Snack);
            repository.AddOrReplaceMenu(menu);
        }
    }
}
