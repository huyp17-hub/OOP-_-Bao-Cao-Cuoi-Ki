/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Exceptions;

/// <summary>
/// Hóa đơn học phí đã được thanh toán trước đó.
/// </summary>
public sealed class InvoiceAlreadyPaidException : DomainException
{
    /// <summary>
    /// Tạo ngoại lệ khi thanh toán lại một hóa đơn.
    /// </summary>
    public InvoiceAlreadyPaidException(string childId, DateOnly month)
        : base("BR10", $"Học phí tháng {month:MM/yyyy} của trẻ {childId} đã được thanh toán.")
    {
    }
}
