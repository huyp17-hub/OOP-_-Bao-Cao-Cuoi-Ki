/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;

namespace Kindergarten.Domain.Tuition;

/// <summary>
/// Thông tin cần thiết để tính học phí cho một trẻ trong tháng.
/// </summary>
public record TuitionContext(ChildProfile Child, Grade Grade, int DaysAttended, int SiblingOrder);
