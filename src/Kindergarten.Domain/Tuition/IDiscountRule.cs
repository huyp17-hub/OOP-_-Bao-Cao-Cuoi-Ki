/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Tuition;

/// <summary>
/// Luật giảm trừ học phí.
/// [Pattern: Strategy]
/// </summary>
public interface IDiscountRule
{
    /// <summary>Tên khoản giảm.</summary>
    string Name { get; }

    /// <summary>
    /// Trả về tỷ lệ giảm (ví dụ 0.10 = giảm 10%). Trả 0 nếu không áp dụng.
    /// </summary>
    decimal GetRate(TuitionContext context);
}
