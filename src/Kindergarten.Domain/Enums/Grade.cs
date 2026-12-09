/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Domain.Enums;

/// <summary>
/// Khối lớp theo độ tuổi.
/// </summary>
public enum Grade
{
    /// <summary>Nhà trẻ (18–35 tháng).</summary>
    NhaTre,
    /// <summary>Mầm (36–47 tháng).</summary>
    Mam,
    /// <summary>Chồi (48–59 tháng).</summary>
    Choi,
    /// <summary>Lá (60–71 tháng).</summary>
    La
}

/// <summary>
/// Phương thức mở rộng cho <see cref="Grade"/>.
/// </summary>
public static class GradeExtensions
{
    /// <summary>
    /// Trả về tên tiếng Việt của khối.
    /// </summary>
    public static string ToVietnamese(this Grade grade) => grade switch
    {
        Grade.NhaTre => "Nhà trẻ",
        Grade.Mam => "Mầm",
        Grade.Choi => "Chồi",
        Grade.La => "Lá",
        _ => grade.ToString()
    };
}
