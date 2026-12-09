/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Exceptions;

/// <summary>
/// Trẻ không đúng độ tuổi của khối lớp.
/// </summary>
public sealed class InvalidAgeForClassException : DomainException
{
    /// <summary>
    /// Tạo ngoại lệ khi trẻ không đúng khối tuổi.
    /// </summary>
    public InvalidAgeForClassException(string childName, string className)
        : base("BR03", $"Trẻ {childName} không đúng khối tuổi của lớp {className}.")
    {
    }
}
