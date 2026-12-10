/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Rules;

namespace Kindergarten.Domain.Tuition;

/// <summary>
/// Tính học phí tháng theo BR07–BR09: học phí cơ bản, tiền ăn, và các khoản giảm trừ.
/// </summary>
public sealed class TuitionFeeCalculator
{
    private readonly IReadOnlyList<IDiscountRule> _rules;

    /// <summary>
    /// Tạo bộ tính học phí với danh sách luật giảm trừ.
    /// </summary>
    public TuitionFeeCalculator(IEnumerable<IDiscountRule> rules)
    {
        _rules = rules.ToList().AsReadOnly();
    }

    /// <summary>
    /// Tính học phí cho một trẻ trong tháng.
    /// </summary>
    public TuitionBreakdown Calculate(TuitionContext context)
    {
        if (context.DaysAttended < 0)
            throw new ArgumentOutOfRangeException(nameof(context), "Số ngày đi học không được âm.");

        var baseFee = GradeRules.GetBaseTuition(context.Grade);
        var mealFee = GradeRules.MealFeePerDay * context.DaysAttended;

        // Chạy từng luật giảm, ghi lại từng dòng
        var discounts = new List<DiscountLine>();
        var totalRate = 0m;

        foreach (var rule in _rules)
        {
            var rate = rule.GetRate(context);
            if (rate > 0)
            {
                discounts.Add(new DiscountLine(rule.Name, rate, baseFee * rate));
                totalRate += rate;
            }
        }

        // Tổng giảm tối đa 70% (BR09)
        if (totalRate > 0.70m)
            totalRate = 0.70m;

        var discountAmount = baseFee * totalRate;
        var total = baseFee - discountAmount + mealFee;

        return new TuitionBreakdown(baseFee, mealFee, discounts.AsReadOnly(), totalRate, discountAmount, total);
    }
}
