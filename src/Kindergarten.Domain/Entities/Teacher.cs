/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Rules;

namespace Kindergarten.Domain.Entities;

/// <summary>
/// Giáo viên của trường.
/// </summary>
public sealed class Teacher : Person
{
    /// <summary>Trình độ chuyên môn, ví dụ "Đại học Sư phạm Mầm non".</summary>
    public string Qualification { get; }

    /// <summary>Số điện thoại (10 chữ số, bắt đầu bằng 0).</summary>
    public string PhoneNumber { get; }

    /// <summary>
    /// Tạo giáo viên.
    /// </summary>
    public Teacher(string id, string fullName, string qualification, string phoneNumber)
        : base(id, fullName)
    {
        if (string.IsNullOrWhiteSpace(qualification))
            throw new ArgumentException("Trình độ không được để trống.", nameof(qualification));

        Qualification = qualification.Trim();
        PhoneNumber = PhoneRules.Check(phoneNumber);
    }

    /// <inheritdoc />
    public override string GetInfo() => $"{FullName} - {Qualification} - SĐT: {PhoneNumber}";
}
