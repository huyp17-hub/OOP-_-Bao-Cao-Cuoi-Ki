/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Application.Abstractions;
using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;

namespace Kindergarten.Application.Services;

/// <summary>
/// Quản lý hồ sơ trẻ và phụ huynh (UC01, UC02).
/// [Pattern: Facade]
/// </summary>
public sealed class ChildService
{
    private readonly IKindergartenRepository _repository;

    /// <summary>Tạo service với kho dữ liệu.</summary>
    public ChildService(IKindergartenRepository repository) => _repository = repository;

    /// <summary>
    /// Lấy danh sách trẻ, có thể lọc theo tên hoặc mã (không phân biệt hoa thường).
    /// </summary>
    public IReadOnlyList<ChildProfile> GetChildren(string? keyword = null)
    {
        var children = _repository.Children;
        if (string.IsNullOrWhiteSpace(keyword))
            return children;

        var text = keyword.Trim();
        return [.. children.Where(c =>
            c.FullName.Contains(text, StringComparison.OrdinalIgnoreCase)
            || c.Id.Contains(text, StringComparison.OrdinalIgnoreCase))];
    }

    /// <summary>Lấy một trẻ theo mã.</summary>
    public ChildProfile GetChild(string id) => _repository.FindChild(id);

    /// <summary>Thêm hồ sơ trẻ, mã tự sinh.</summary>
    public ChildProfile AddChild(string fullName, DateOnly dateOfBirth, Gender gender, string parentId,
        bool isPolicyBeneficiary = false, IEnumerable<string>? allergies = null)
    {
        var parent = _repository.FindParent(parentId);
        var id = _repository.Children.Select(c => c.Id).NextId("TR", 3);
        var child = new ChildProfile(id, fullName, dateOfBirth, gender, parent, isPolicyBeneficiary);
        SetAllergies(child, allergies ?? []);

        _repository.AddChild(child);
        _repository.Save();
        return child;
    }

    /// <summary>
    /// Sửa hồ sơ trẻ. Ngày sinh, giới tính và phụ huynh không đổi được sau khi tạo.
    /// </summary>
    public void UpdateChild(string id, string fullName, bool isPolicyBeneficiary, IEnumerable<string> allergies)
    {
        var child = _repository.FindChild(id);
        child.FullName = fullName;
        child.IsPolicyBeneficiary = isPolicyBeneficiary;
        SetAllergies(child, allergies);
        _repository.Save();
    }

    /// <summary>Lấy danh sách phụ huynh.</summary>
    public IReadOnlyList<Parent> GetParents() => _repository.Parents;

    /// <summary>Thêm phụ huynh, mã tự sinh.</summary>
    public Parent AddParent(string fullName, string phone, string address)
    {
        var id = _repository.Parents.Select(p => p.Id).NextId("PH", 3);
        var parent = new Parent(id, fullName, phone, address);
        _repository.AddParent(parent);
        _repository.Save();
        return parent;
    }

    /// <summary>Sửa thông tin phụ huynh.</summary>
    public void UpdateParent(string id, string fullName, string phone, string address)
    {
        var parent = _repository.FindParent(id);

        // Tạo thử một đối tượng để kiểm tra hết dữ liệu trước, tránh sửa dở dang khi có một ô sai
        _ = new Parent(id, fullName, phone, address);

        parent.FullName = fullName;
        parent.Phone = phone;
        parent.Address = Address.Parse(address);
        _repository.Save();
    }

    private static void SetAllergies(ChildProfile child, IEnumerable<string> allergies)
    {
        // Chép ra trước, vì nơi gọi có thể truyền vào chính child.Allergies
        var newAllergies = allergies.ToList();
        foreach (var old in child.Allergies.ToList())
            child.RemoveAllergy(old);
        foreach (var allergy in newAllergies)
            child.AddAllergy(allergy);
    }
}
