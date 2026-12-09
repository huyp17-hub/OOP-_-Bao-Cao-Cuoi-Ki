/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Domain.Enums;

namespace Kindergarten.Domain.Rules;

/// <summary>
/// Quy tắc xếp khối theo tuổi, sĩ số và học phí cơ bản.
/// </summary>
public static class GradeRules
{
    /// <summary>Tuổi tối thiểu (tháng) để nhận vào trường.</summary>
    public const int MinAgeMonths = 18;
    /// <summary>Tuổi tối đa (tháng) để nhận vào trường.</summary>
    public const int MaxAgeMonths = 71;

    /// <summary>Phí ăn mỗi ngày (đồng).</summary>
    public const decimal MealFeePerDay = 35_000m;

    private const int NhaTreMin = 18, NhaTreMax = 35;
    private const int MamMin = 36, MamMax = 47;
    private const int ChoiMin = 48, ChoiMax = 59;
    private const int LaMin = 60, LaMax = 71;

    /// <summary>
    /// Xác định khối phù hợp theo tuổi (tháng). Trả về null nếu ngoài khoảng.
    /// </summary>
    public static Grade? GetGrade(int ageInMonths) => ageInMonths switch
    {
        >= NhaTreMin and <= NhaTreMax => Grade.NhaTre,
        >= MamMin and <= MamMax => Grade.Mam,
        >= ChoiMin and <= ChoiMax => Grade.Choi,
        >= LaMin and <= LaMax => Grade.La,
        _ => null
    };

    /// <summary>
    /// Sĩ số tối đa của khối.
    /// </summary>
    public static int GetCapacity(Grade grade) => grade switch
    {
        Grade.NhaTre => 20,
        Grade.Mam => 25,
        Grade.Choi => 30,
        Grade.La => 35,
        _ => throw new ArgumentOutOfRangeException(nameof(grade))
    };

    /// <summary>
    /// Học phí cơ bản hàng tháng (đồng) theo khối.
    /// </summary>
    public static decimal GetBaseTuition(Grade grade) => grade switch
    {
        Grade.NhaTre => 3_000_000m,
        Grade.Mam => 2_800_000m,
        Grade.Choi => 2_600_000m,
        Grade.La => 2_500_000m,
        _ => throw new ArgumentOutOfRangeException(nameof(grade))
    };
}
