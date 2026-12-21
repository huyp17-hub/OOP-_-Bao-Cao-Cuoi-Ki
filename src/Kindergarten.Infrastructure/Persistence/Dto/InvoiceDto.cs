/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Tuition;

namespace Kindergarten.Infrastructure.Persistence.Dto;

/// <summary>Hóa đơn học phí trong file JSON, dùng luôn bảng tính của Domain vì chỉ gồm số liệu.</summary>
public sealed record InvoiceDto(string ChildId, DateOnly Month, bool IsPaid, TuitionBreakdown Breakdown);
