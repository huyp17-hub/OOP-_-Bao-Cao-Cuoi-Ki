/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Tuition;

/// <summary>
/// Một dòng giảm trừ trong bảng tính học phí.
/// </summary>
public record DiscountLine(string Name, decimal Rate, decimal Amount);

/// <summary>
/// Bảng chi tiết học phí tháng của một trẻ.
/// </summary>
public record TuitionBreakdown(
    decimal BaseFee,
    decimal MealFee,
    IReadOnlyList<DiscountLine> Discounts,
    decimal TotalRate,
    decimal DiscountAmount,
    decimal Total);
