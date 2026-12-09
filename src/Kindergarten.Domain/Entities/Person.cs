/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Entities;

/// <summary>
/// Lớp trừu tượng đại diện cho một người (phụ huynh hoặc trẻ).
/// </summary>
public abstract class Person
{
    private string _fullName = null!;

    /// <summary>
    /// Mã định danh, không được rỗng.
    /// </summary>
    public string Id { get; }

    /// <summary>
    /// Họ và tên, tự động cắt khoảng trắng hai đầu.
    /// </summary>
    public string FullName
    {
        get => _fullName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Họ tên không được để trống.", nameof(value));
            _fullName = value.Trim();
        }
    }

    /// <summary>
    /// Tạo đối tượng Person.
    /// </summary>
    protected Person(string id, string fullName)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Mã định danh không được để trống.", nameof(id));
        Id = id;
        FullName = fullName;
    }

    /// <summary>
    /// Trả về thông tin mô tả của người này.
    /// </summary>
    public abstract string GetInfo();

    /// <inheritdoc />
    public override string ToString() => GetInfo();
}
