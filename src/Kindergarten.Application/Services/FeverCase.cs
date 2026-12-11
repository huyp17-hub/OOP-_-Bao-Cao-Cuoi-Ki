/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Entities;

namespace Kindergarten.Application.Services;

/// <summary>Một trường hợp trẻ sốt: trẻ nào và phiếu kiểm tra tương ứng.</summary>
public sealed record FeverCase(ChildProfile Child, DailyHealthCheck Check);
