/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Exceptions;

/// <summary>
/// Bữa ăn đã có món trùng tên.
/// </summary>
public sealed class DuplicateDishException : DomainException
{
    /// <summary>
    /// Tạo ngoại lệ khi thêm món trùng tên trong cùng bữa.
    /// </summary>
    public DuplicateDishException(string dishName, string mealName)
        : base("BR06", $"Bữa {mealName} đã có món {dishName}.")
    {
    }
}
