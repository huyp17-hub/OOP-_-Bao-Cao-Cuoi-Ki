/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Entities;

/// <summary>
/// Địa chỉ gồm phần chi tiết (số nhà, đường) và tỉnh/thành phố.
/// Là value object: không đổi được sau khi tạo, hai địa chỉ giống nội dung thì bằng nhau.
/// </summary>
public sealed record Address(string Detail, string City)
{
    /// <summary>
    /// Tách địa chỉ từ một dòng chữ, phần sau dấu phẩy cuối cùng là tỉnh/thành phố.
    /// </summary>
    public static Address Parse(string? text)
    {
        var value = (text ?? "").Trim();
        var comma = value.LastIndexOf(',');
        return comma < 0
            ? new Address("", value)
            : new Address(value[..comma].Trim(), value[(comma + 1)..].Trim());
    }

    /// <summary>Địa chỉ viết trên một dòng.</summary>
    public override string ToString()
        => string.Join(", ", new[] { Detail, City }.Where(part => part.Length > 0));
}
