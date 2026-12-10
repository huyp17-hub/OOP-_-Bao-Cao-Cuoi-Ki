/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Tuition;

/// <summary>
/// Giảm 50% học phí cơ bản cho trẻ diện chính sách (BR09).
/// [Pattern: Strategy]
/// </summary>
public sealed class PolicyDiscountRule : IDiscountRule
{
    /// <inheritdoc />
    public string Name => "Diện chính sách";

    /// <inheritdoc />
    public decimal GetRate(TuitionContext context)
        => context.Child.IsPolicyBeneficiary ? 0.50m : 0m;
}
