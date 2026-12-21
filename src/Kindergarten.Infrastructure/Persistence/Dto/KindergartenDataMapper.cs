/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Application.Abstractions;
using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Tuition;

namespace Kindergarten.Infrastructure.Persistence.Dto;

/// <summary>
/// Chuyển đổi giữa entity và DTO, dùng chung cho kho JSON và kho SQLite.
/// </summary>
internal static class KindergartenDataMapper
{
    /// <summary>Nạp dữ liệu từ DTO vào kho.</summary>
    public static void Restore(KindergartenDataDto data, IKindergartenRepository repository)
    {
        // Thứ tự nạp: phụ huynh, trẻ, giáo viên, lớp, rồi tới các phần còn lại
        var parents = new Dictionary<string, Parent>();
        foreach (var p in data.Parents)
        {
            var parent = new Parent(p.Id, p.FullName, p.Phone, p.Address);
            parents.Add(parent.Id, parent);
            repository.AddParent(parent);
        }

        var children = new Dictionary<string, ChildProfile>();
        foreach (var c in data.Children)
        {
            var child = new ChildProfile(c.Id, c.FullName, c.DateOfBirth, c.Gender,
                parents[c.ParentId], c.IsPolicyBeneficiary);
            foreach (var allergy in c.Allergies)
                child.AddAllergy(allergy);
            children.Add(child.Id, child);
            repository.AddChild(child);
        }

        var teachers = new Dictionary<string, Teacher>();
        foreach (var t in data.Teachers ?? [])
        {
            var teacher = new Teacher(t.Id, t.FullName, t.Qualification, t.PhoneNumber);
            teachers.Add(teacher.Id, teacher);
            repository.AddTeacher(teacher);
        }

        foreach (var k in data.Classes)
        {
            var kindergartenClass = new KindergartenClass(k.Id, k.Name, k.Grade, k.TeacherName)
            {
                HomeroomTeacher = k.TeacherId is null ? null : teachers[k.TeacherId]
            };
            foreach (var childId in k.ChildIds)
                kindergartenClass.RestoreChild(children[childId]);
            repository.AddClass(kindergartenClass);
        }

        foreach (var h in data.HealthChecks)
            repository.AddHealthCheck(new DailyHealthCheck(h.ChildId, h.Date, h.Temperature, h.Weight, h.Note));

        foreach (var m in data.Menus)
        {
            var menu = new NutritionMenu(m.Date);
            foreach (var d in m.Dishes)
                menu.AddDish(d.Meal, new Dish(d.Name, d.Calories, d.Allergens));
            repository.AddOrReplaceMenu(menu);
        }

        foreach (var a in data.Attendance ?? [])
            repository.AddAttendance(new AttendanceRecord(a.ChildId, a.Date, a.IsPresent, a.Reason));

        foreach (var i in data.Invoices ?? [])
        {
            var invoice = new TuitionInvoice(i.ChildId, i.Month, i.Breakdown);
            if (i.IsPaid)
                invoice.MarkPaid();
            repository.AddInvoice(invoice);
        }
    }

    /// <summary>Lấy toàn bộ dữ liệu của kho ra DTO.</summary>
    public static KindergartenDataDto ToDto(IKindergartenRepository repository) => new(
        [.. repository.Parents.Select(p => new ParentDto(p.Id, p.FullName, p.Phone, p.Address.ToString()))],
        [.. repository.Children.Select(c => new ChildDto(c.Id, c.FullName, c.DateOfBirth, c.Gender,
            c.Parent.Id, c.IsPolicyBeneficiary, [.. c.Allergies]))],
        [.. repository.Classes.Select(k => new ClassDto(k.Id, k.Name, k.Grade, k.TeacherName,
            [.. k.Children.Select(c => c.Id)], k.HomeroomTeacher?.Id))],
        [.. repository.HealthChecks.Select(h => new HealthCheckDto(h.ChildId, h.Date, h.Temperature, h.Weight, h.Note))],
        [.. repository.Menus.Select(m => new MenuDto(m.Date,
            [.. Enum.GetValues<MealType>().SelectMany(meal => m.GetDishes(meal)
                .Select(d => new DishDto(meal, d.Name, d.Calories, [.. d.Allergens])))]))],
        [.. repository.Teachers.Select(t => new TeacherDto(t.Id, t.FullName, t.Qualification, t.PhoneNumber))],
        [.. repository.AttendanceRecords.Select(a => new AttendanceDto(a.ChildId, a.Date, a.IsPresent, a.Reason))],
        [.. repository.Invoices.Select(i => new InvoiceDto(i.ChildId, i.Month, i.IsPaid, i.Breakdown))]);
}
