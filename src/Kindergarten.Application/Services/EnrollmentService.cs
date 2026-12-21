/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Application.Abstractions;
using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Rules;

namespace Kindergarten.Application.Services;

/// <summary>
/// Quản lý lớp học và xếp lớp (UC03).
/// [Pattern: Facade]
/// </summary>
public sealed class EnrollmentService
{
    private readonly IKindergartenRepository _repository;

    /// <summary>Tạo service với kho dữ liệu.</summary>
    public EnrollmentService(IKindergartenRepository repository) => _repository = repository;

    /// <summary>Lấy danh sách lớp.</summary>
    public IReadOnlyList<KindergartenClass> GetClasses() => _repository.Classes;

    /// <summary>Lấy một lớp theo mã.</summary>
    public KindergartenClass GetClass(string id) => _repository.FindClass(id);

    /// <summary>Tạo lớp mới, mã tự sinh.</summary>
    public KindergartenClass AddClass(string name, Grade grade, string teacherName)
    {
        var id = _repository.Classes.Select(c => c.Id).NextId("L", 2);
        var kindergartenClass = new KindergartenClass(id, name, grade, teacherName);
        _repository.AddClass(kindergartenClass);
        _repository.Save();
        return kindergartenClass;
    }

    /// <summary>Lấy danh sách giáo viên.</summary>
    public IReadOnlyList<Teacher> GetTeachers() => _repository.Teachers;

    /// <summary>Thêm giáo viên, mã tự sinh.</summary>
    public Teacher AddTeacher(string fullName, string qualification, string phoneNumber)
    {
        var id = _repository.Teachers.Select(t => t.Id).NextId("GV", 3);
        var teacher = new Teacher(id, fullName, qualification, phoneNumber);
        _repository.AddTeacher(teacher);
        _repository.Save();
        return teacher;
    }

    /// <summary>Phân công giáo viên chủ nhiệm cho lớp.</summary>
    public void AssignTeacher(string classId, string teacherId)
    {
        _repository.FindClass(classId).HomeroomTeacher = _repository.FindTeacher(teacherId);
        _repository.Save();
    }

    /// <summary>Các lớp đúng khối tuổi của trẻ và còn chỗ.</summary>
    public IReadOnlyList<KindergartenClass> GetSuitableClasses(string childId)
    {
        var grade = GradeRules.GetGrade(_repository.FindChild(childId).AgeInMonths);
        return [.. _repository.Classes.Where(c => c.Grade == grade && !c.IsFull)];
    }

    /// <summary>Các trẻ chưa có lớp.</summary>
    public IReadOnlyList<ChildProfile> GetUnassignedChildren()
        => [.. _repository.Children.Where(c => c.ClassId is null)];

    /// <summary>
    /// Xếp trẻ vào lớp. Vi phạm BR01–BR03 thì Domain ném ngoại lệ nghiệp vụ.
    /// </summary>
    public void Enroll(string childId, string classId)
    {
        var child = _repository.FindChild(childId);
        _repository.FindClass(classId).Enroll(child, DateOnly.FromDateTime(DateTime.Today));
        _repository.Save();
    }

    /// <summary>Gỡ trẻ khỏi lớp đang học, nếu trẻ chưa có lớp thì không làm gì.</summary>
    public void Unenroll(string childId)
    {
        var child = _repository.FindChild(childId);
        if (child.ClassId is null)
            return;

        _repository.FindClass(child.ClassId).Remove(child);
        _repository.Save();
    }
}
