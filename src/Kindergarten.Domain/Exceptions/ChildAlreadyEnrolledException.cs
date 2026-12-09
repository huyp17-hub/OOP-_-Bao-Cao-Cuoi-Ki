/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Exceptions;

/// <summary>
/// Trẻ đã được xếp vào một lớp rồi.
/// </summary>
public sealed class ChildAlreadyEnrolledException : DomainException
{
    /// <summary>
    /// Tạo ngoại lệ khi trẻ đã có lớp.
    /// </summary>
    public ChildAlreadyEnrolledException(string childName)
        : base("BR03", $"Trẻ {childName} đã được xếp lớp.")
    {
    }
}
