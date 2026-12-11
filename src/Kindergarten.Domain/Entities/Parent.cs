/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using System.Text.RegularExpressions;

namespace Kindergarten.Domain.Entities;

/// <summary>
/// Phụ huynh của trẻ.
/// </summary>
public sealed partial class Parent : Person
{
    private readonly List<ChildProfile> _children = [];
    private string _phone = null!;

    /// <summary>
    /// Số điện thoại (10 chữ số, bắt đầu bằng 0).
    /// </summary>
    public string Phone
    {
        get => _phone;
        set
        {
            if (!PhoneRegex().IsMatch(value))
                throw new ArgumentException("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.", nameof(value));
            _phone = value;
        }
    }

    /// <summary>
    /// Địa chỉ.
    /// </summary>
    public string Address { get; set; }

    /// <summary>
    /// Danh sách con của phụ huynh.
    /// </summary>
    public IReadOnlyList<ChildProfile> Children => _children.AsReadOnly();

    /// <summary>
    /// Tạo phụ huynh mới.
    /// </summary>
    public Parent(string id, string fullName, string phone, string address)
        : base(id, fullName)
    {
        Phone = phone;
        Address = address;
    }

    /// <summary>
    /// Thêm trẻ vào danh sách con (gọi nội bộ từ ChildProfile).
    /// </summary>
    internal void AddChild(ChildProfile child)
    {
        if (!_children.Contains(child))
            _children.Add(child);
    }

    /// <summary>
    /// Gỡ trẻ khỏi danh sách con (dùng khi xóa hồ sơ trẻ).
    /// </summary>
    internal void RemoveChild(ChildProfile child) => _children.Remove(child);

    /// <summary>
    /// Trả về thứ tự con theo ngày sinh (con lớn nhất là 1).
    /// </summary>
    public int GetSiblingOrder(ChildProfile child)
    {
        var sorted = _children.OrderBy(c => c.DateOfBirth).ToList();
        var index = sorted.IndexOf(child);
        return index < 0
            ? throw new ArgumentException("Trẻ không phải con của phụ huynh này.", nameof(child))
            : index + 1;
    }

    /// <inheritdoc />
    public override string GetInfo() => $"{FullName} - SĐT: {Phone}";

    [GeneratedRegex(@"^0\d{9}$")]
    private static partial Regex PhoneRegex();
}
