/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Exceptions;

/// <summary>
/// Ngoại lệ cơ sở cho các lỗi vi phạm nghiệp vụ.
/// </summary>
public class DomainException : Exception
{
    /// <summary>
    /// Mã quy tắc nghiệp vụ bị vi phạm (ví dụ: BR01).
    /// </summary>
    public string RuleCode { get; }

    /// <summary>
    /// Tạo ngoại lệ nghiệp vụ với mã quy tắc và thông báo.
    /// </summary>
    public DomainException(string ruleCode, string message)
        : base($"[{ruleCode}] {message}")
    {
        RuleCode = ruleCode;
    }
}
