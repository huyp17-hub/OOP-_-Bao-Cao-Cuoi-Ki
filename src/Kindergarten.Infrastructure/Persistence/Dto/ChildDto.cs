/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Enums;

namespace Kindergarten.Infrastructure.Persistence.Dto;

/// <summary>Trẻ trong file JSON, chỉ giữ mã phụ huynh để tránh quan hệ vòng.</summary>
public sealed record ChildDto(
    string Id,
    string FullName,
    DateOnly DateOfBirth,
    Gender Gender,
    string ParentId,
    bool IsPolicyBeneficiary,
    List<string> Allergies);
