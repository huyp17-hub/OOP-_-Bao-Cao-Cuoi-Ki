/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Infrastructure.Persistence.Dto;

/// <summary>Toàn bộ nội dung của file JSON.</summary>
public sealed record KindergartenDataDto(
    List<ParentDto> Parents,
    List<ChildDto> Children,
    List<ClassDto> Classes,
    List<HealthCheckDto> HealthChecks,
    List<MenuDto> Menus);
