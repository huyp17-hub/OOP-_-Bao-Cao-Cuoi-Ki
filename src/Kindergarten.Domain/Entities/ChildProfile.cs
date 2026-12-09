/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Enums;

namespace Kindergarten.Domain.Entities;

/// <summary>
/// Hồ sơ trẻ em trong nhà trẻ/mẫu giáo.
/// </summary>
public sealed class ChildProfile : Person
{
    private readonly HashSet<string> _allergies = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Ngày sinh của trẻ.
    /// </summary>
    public DateOnly DateOfBirth { get; }

    /// <summary>
    /// Giới tính.
    /// </summary>
    public Gender Gender { get; }

    /// <summary>
    /// Phụ huynh của trẻ.
    /// </summary>
    public Parent Parent { get; }

    /// <summary>
    /// Trẻ thuộc diện chính sách hay không.
    /// </summary>
    public bool IsPolicyBeneficiary { get; set; }

    /// <summary>
    /// Danh sách chất gây dị ứng (chữ thường, không trùng).
    /// </summary>
    public IReadOnlyCollection<string> Allergies => _allergies;

    /// <summary>
    /// Mã lớp mà trẻ đang theo học (null nếu chưa xếp lớp).
    /// </summary>
    public string? ClassId { get; internal set; }

    /// <summary>
    /// Tạo hồ sơ trẻ.
    /// </summary>
    public ChildProfile(string id, string fullName, DateOnly dateOfBirth, Gender gender, Parent parent, bool isPolicyBeneficiary = false)
        : base(id, fullName)
    {
        if (dateOfBirth > DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("Ngày sinh không được ở tương lai.", nameof(dateOfBirth));

        DateOfBirth = dateOfBirth;
        Gender = gender;
        Parent = parent ?? throw new ArgumentNullException(nameof(parent));
        IsPolicyBeneficiary = isPolicyBeneficiary;
        parent.AddChild(this);
    }

    /// <summary>
    /// Thêm chất gây dị ứng (chuẩn hóa về chữ thường).
    /// </summary>
    public void AddAllergy(string allergen)
    {
        if (!string.IsNullOrWhiteSpace(allergen))
            _allergies.Add(allergen.Trim().ToLowerInvariant());
    }

    /// <summary>
    /// Xóa chất gây dị ứng.
    /// </summary>
    public void RemoveAllergy(string allergen)
    {
        if (!string.IsNullOrWhiteSpace(allergen))
            _allergies.Remove(allergen.Trim().ToLowerInvariant());
    }

    /// <summary>
    /// Tính tuổi theo tháng tại một ngày nhất định.
    /// </summary>
    public int AgeInMonthsAt(DateOnly date)
    {
        int months = (date.Year - DateOfBirth.Year) * 12 + (date.Month - DateOfBirth.Month);
        if (date.Day < DateOfBirth.Day)
            months--;
        return months;
    }

    /// <summary>
    /// Tuổi theo tháng tính đến hôm nay.
    /// </summary>
    public int AgeInMonths => AgeInMonthsAt(DateOnly.FromDateTime(DateTime.Today));

    /// <inheritdoc />
    public override string GetInfo() => $"{FullName} - {DateOfBirth:dd/MM/yyyy} - {Gender}";
}
