/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Enums;

/// <summary>
/// Trạng thái sức khỏe của trẻ.
/// </summary>
public enum HealthStatus
{
    /// <summary>Bình thường.</summary>
    Normal,
    /// <summary>Sốt (≥ 37,5°C), cần báo phụ huynh.</summary>
    Fever,
    /// <summary>Sốt cao (≥ 38,5°C), yêu cầu đón về.</summary>
    NeedPickup
}
