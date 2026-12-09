/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Exceptions;

/// <summary>
/// Dữ liệu sức khỏe không hợp lệ (nhiệt độ hoặc cân nặng ngoài khoảng cho phép).
/// </summary>
public sealed class InvalidHealthDataException : DomainException
{
    /// <summary>
    /// Tạo ngoại lệ khi dữ liệu sức khỏe không hợp lệ.
    /// </summary>
    public InvalidHealthDataException(string message)
        : base("BR05", message)
    {
    }
}
