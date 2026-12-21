/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using System.Text.RegularExpressions;

namespace Kindergarten.Domain.Rules;

/// <summary>
/// Quy tắc số điện thoại, dùng chung cho phụ huynh và giáo viên.
/// </summary>
public static partial class PhoneRules
{
    /// <summary>
    /// Trả lại số điện thoại nếu hợp lệ (10 chữ số, bắt đầu bằng 0), sai thì ném <see cref="ArgumentException"/>.
    /// </summary>
    public static string Check(string phone)
        => PhoneRegex().IsMatch(phone)
            ? phone
            : throw new ArgumentException("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.", nameof(phone));

    [GeneratedRegex(@"^0\d{9}$")]
    private static partial Regex PhoneRegex();
}
