/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Exceptions;

namespace Kindergarten.Domain.Tuition;

/// <summary>
/// Hóa đơn học phí một tháng của một trẻ. Giữ nguyên bảng tính tại lúc lập hóa đơn.
/// </summary>
public sealed class TuitionInvoice
{
    /// <summary>Mã trẻ.</summary>
    public string ChildId { get; }

    /// <summary>Tháng tính học phí, luôn là ngày mùng 1.</summary>
    public DateOnly Month { get; }

    /// <summary>Bảng tính học phí.</summary>
    public TuitionBreakdown Breakdown { get; }

    /// <summary>Đã thanh toán hay chưa.</summary>
    public bool IsPaid { get; private set; }

    /// <summary>
    /// Tạo hóa đơn chưa thanh toán.
    /// </summary>
    public TuitionInvoice(string childId, DateOnly month, TuitionBreakdown breakdown)
    {
        if (string.IsNullOrWhiteSpace(childId))
            throw new ArgumentException("Mã trẻ không được để trống.", nameof(childId));

        ChildId = childId;
        Month = new DateOnly(month.Year, month.Month, 1);
        Breakdown = breakdown ?? throw new ArgumentNullException(nameof(breakdown));
    }

    /// <summary>
    /// Đánh dấu đã thanh toán. Hóa đơn đã thanh toán rồi thì ném <see cref="InvoiceAlreadyPaidException"/> (BR10).
    /// </summary>
    public void MarkPaid()
    {
        if (IsPaid)
            throw new InvoiceAlreadyPaidException(ChildId, Month);
        IsPaid = true;
    }
}
