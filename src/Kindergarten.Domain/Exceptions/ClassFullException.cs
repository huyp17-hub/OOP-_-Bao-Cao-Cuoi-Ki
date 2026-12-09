/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Exceptions;

/// <summary>
/// Lớp đã đạt sĩ số tối đa.
/// </summary>
public sealed class ClassFullException : DomainException
{
    /// <summary>
    /// Tạo ngoại lệ khi lớp đã đủ sĩ số.
    /// </summary>
    public ClassFullException(string className, int capacity)
        : base("BR02", $"Lớp {className} đã đủ {capacity} trẻ.")
    {
    }
}
