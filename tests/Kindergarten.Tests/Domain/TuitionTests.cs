/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Tuition;

namespace Kindergarten.Tests.Domain;

/// <summary>
/// Test tính học phí và các luật giảm trừ (BR07–BR09).
/// </summary>
public sealed class TuitionTests
{
    private static readonly IDiscountRule[] StandardRules =
        [new SiblingDiscountRule(), new PolicyDiscountRule()];

    private static Parent CreateParent()
        => new("PH001", "Nguyễn Văn A", "0912345678", "Hà Nội");

    private static ChildProfile CreateChild(string id, Parent parent, int ageMonths, bool isPolicy = false)
        => new(id, $"Trẻ {id}", DateOnly.FromDateTime(DateTime.Today.AddMonths(-ageMonths)),
            Gender.Male, parent, isPolicy);

    // Chồi, 20 ngày, không giảm
    // 2.600.000 + 35.000 × 20 = 2.600.000 + 700.000 = 3.300.000
    [Fact]
    public void Choi_20Days_NoDiscount_Total3_300_000()
    {
        var parent = CreateParent();
        var child = CreateChild("TR001", parent, 50);
        var ctx = new TuitionContext(child, Grade.Choi, DaysAttended: 20, SiblingOrder: 1);
        var calc = new TuitionFeeCalculator(StandardRules);

        var result = calc.Calculate(ctx);

        Assert.Equal(2_600_000m, result.BaseFee);
        Assert.Equal(700_000m, result.MealFee);
        Assert.Empty(result.Discounts);
        Assert.Equal(3_300_000m, result.Total);
    }

    // Mầm, 22 ngày, con thứ 2 → giảm 10%
    // 2.800.000 × 0,9 + 35.000 × 22 = 2.520.000 + 770.000 = 3.290.000
    [Fact]
    public void Mam_22Days_Sibling2_Total3_290_000()
    {
        var parent = CreateParent();
        var child = CreateChild("TR001", parent, 40);
        var ctx = new TuitionContext(child, Grade.Mam, DaysAttended: 22, SiblingOrder: 2);
        var calc = new TuitionFeeCalculator(StandardRules);

        var result = calc.Calculate(ctx);

        Assert.Equal(2_800_000m, result.BaseFee);
        Assert.Equal(770_000m, result.MealFee);
        Assert.Single(result.Discounts);
        Assert.Equal(0.10m, result.TotalRate);
        Assert.Equal(280_000m, result.DiscountAmount);
        Assert.Equal(3_290_000m, result.Total);
    }

    // Lá, 20 ngày, diện chính sách → giảm 50%
    // 2.500.000 × 0,5 + 35.000 × 20 = 1.250.000 + 700.000 = 1.950.000
    [Fact]
    public void La_20Days_Policy_Total1_950_000()
    {
        var parent = CreateParent();
        var child = CreateChild("TR001", parent, 65, isPolicy: true);
        var ctx = new TuitionContext(child, Grade.La, DaysAttended: 20, SiblingOrder: 1);
        var calc = new TuitionFeeCalculator(StandardRules);

        var result = calc.Calculate(ctx);

        Assert.Equal(2_500_000m, result.BaseFee);
        Assert.Equal(0.50m, result.TotalRate);
        Assert.Equal(1_250_000m, result.DiscountAmount);
        Assert.Equal(1_950_000m, result.Total);
    }

    // Nhà trẻ, 18 ngày, con thứ 2 + diện chính sách → 10% + 50% = 60%
    // 3.000.000 × 0,4 + 35.000 × 18 = 1.200.000 + 630.000 = 1.830.000
    [Fact]
    public void NhaTre_18Days_Sibling2_Policy_60Percent_Total1_830_000()
    {
        var parent = CreateParent();
        var child = CreateChild("TR001", parent, 25, isPolicy: true);
        var ctx = new TuitionContext(child, Grade.NhaTre, DaysAttended: 18, SiblingOrder: 2);
        var calc = new TuitionFeeCalculator(StandardRules);

        var result = calc.Calculate(ctx);

        Assert.Equal(3_000_000m, result.BaseFee);
        Assert.Equal(630_000m, result.MealFee);
        Assert.Equal(2, result.Discounts.Count);
        Assert.Equal(0.60m, result.TotalRate);
        Assert.Equal(1_800_000m, result.DiscountAmount);
        Assert.Equal(1_830_000m, result.Total);
    }

    // Nhà trẻ, 0 ngày, 3 luật (10% + 50% + 30% = 90%) → giới hạn 70%
    // 3.000.000 × 0,3 + 0 = 900.000
    [Fact]
    public void TotalDiscount_CappedAt70Percent()
    {
        var parent = CreateParent();
        var child = CreateChild("TR001", parent, 25, isPolicy: true);

        var extraRule = new FakeDiscountRule("Luật giả", 0.30m);
        IDiscountRule[] rules = [new SiblingDiscountRule(), new PolicyDiscountRule(), extraRule];

        var ctx = new TuitionContext(child, Grade.NhaTre, DaysAttended: 0, SiblingOrder: 2);
        var calc = new TuitionFeeCalculator(rules);

        var result = calc.Calculate(ctx);

        Assert.Equal(0.70m, result.TotalRate);
        Assert.Equal(2_100_000m, result.DiscountAmount);
        Assert.Equal(900_000m, result.Total);
    }

    [Fact]
    public void NegativeDays_ThrowsArgumentOutOfRange()
    {
        var parent = CreateParent();
        var child = CreateChild("TR001", parent, 50);
        var ctx = new TuitionContext(child, Grade.Choi, DaysAttended: -1, SiblingOrder: 1);
        var calc = new TuitionFeeCalculator(StandardRules);

        Assert.Throws<ArgumentOutOfRangeException>(() => calc.Calculate(ctx));
    }

    /// <summary>
    /// Luật giảm giả dùng cho test.
    /// </summary>
    private sealed class FakeDiscountRule(string name, decimal rate) : IDiscountRule
    {
        public string Name => name;
        public decimal GetRate(TuitionContext context) => rate;
    }
}
