/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Tuition;

/// <summary>
/// Giảm 10% học phí cơ bản cho con thứ hai trở đi (BR08).
/// [Pattern: Strategy]
/// </summary>
public sealed class SiblingDiscountRule : IDiscountRule
{
    /// <inheritdoc />
    public string Name => "Con thứ hai trở đi";

    /// <inheritdoc />
    public decimal GetRate(TuitionContext context)
        => context.SiblingOrder >= 2 ? 0.10m : 0m;
}
