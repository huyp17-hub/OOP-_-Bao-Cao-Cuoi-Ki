/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Exceptions;
using Kindergarten.Domain.Rules;

namespace Kindergarten.Domain.Entities;

/// <summary>
/// Lớp học trong trường mầm non.
/// </summary>
public sealed class KindergartenClass
{
    private readonly List<ChildProfile> _children = [];
    private Teacher? _homeroomTeacher;

    /// <summary>Mã lớp.</summary>
    public string Id { get; }

    /// <summary>Tên lớp.</summary>
    public string Name { get; set; }

    /// <summary>Khối.</summary>
    public Grade Grade { get; }

    /// <summary>Tên giáo viên chủ nhiệm.</summary>
    public string TeacherName { get; set; }

    /// <summary>
    /// Giáo viên chủ nhiệm, null nếu chưa phân công. Phân công thì <see cref="TeacherName"/> đổi theo.
    /// </summary>
    public Teacher? HomeroomTeacher
    {
        get => _homeroomTeacher;
        set
        {
            _homeroomTeacher = value;
            if (value is not null)
                TeacherName = value.FullName;
        }
    }

    /// <summary>Sĩ số tối đa theo quy định của khối.</summary>
    public int Capacity { get; }

    /// <summary>Danh sách trẻ trong lớp.</summary>
    public IReadOnlyList<ChildProfile> Children => _children.AsReadOnly();

    /// <summary>Lớp đã đủ sĩ số chưa.</summary>
    public bool IsFull => _children.Count >= Capacity;

    /// <summary>
    /// Tạo lớp học.
    /// </summary>
    public KindergartenClass(string id, string name, Grade grade, string teacherName)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Mã lớp không được để trống.", nameof(id));
        Id = id;
        Name = name;
        Grade = grade;
        TeacherName = teacherName;
        Capacity = GradeRules.GetCapacity(grade);
    }

    /// <summary>
    /// Xếp trẻ vào lớp. Kiểm tra BR01–BR03.
    /// </summary>
    public void Enroll(ChildProfile child, DateOnly asOf)
    {
        ArgumentNullException.ThrowIfNull(child);

        if (child.ClassId is not null)
            throw new ChildAlreadyEnrolledException(child.FullName);

        var childGrade = GradeRules.GetGrade(child.AgeInMonthsAt(asOf));
        if (childGrade != Grade)
            throw new InvalidAgeForClassException(child.FullName, Name);

        if (IsFull)
            throw new ClassFullException(Name, Capacity);

        _children.Add(child);
        child.ClassId = Id;
    }

    /// <summary>
    /// Gỡ trẻ khỏi lớp.
    /// </summary>
    public void Remove(ChildProfile child)
    {
        if (_children.Remove(child))
            child.ClassId = null;
    }

    /// <summary>
    /// Khôi phục trẻ vào lớp khi nạp dữ liệu từ file (không kiểm tra tuổi).
    /// </summary>
    internal void RestoreChild(ChildProfile child)
    {
        if (!_children.Contains(child))
        {
            _children.Add(child);
            child.ClassId = Id;
        }
    }
}
