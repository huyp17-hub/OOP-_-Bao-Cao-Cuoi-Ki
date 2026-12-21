/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using System.Globalization;
using Kindergarten.Application.Abstractions;
using Kindergarten.Domain.Entities;

namespace Kindergarten.Application.Services;

/// <summary>
/// Các hàm tìm theo mã và sinh mã mới, dùng chung cho các service.
/// </summary>
internal static class RepositoryExtensions
{
    /// <summary>Tìm trẻ theo mã, không có thì báo lỗi.</summary>
    public static ChildProfile FindChild(this IKindergartenRepository repository, string id)
        => repository.Children.FirstOrDefault(c => c.Id == id)
            ?? throw new KeyNotFoundException($"Không tìm thấy trẻ có mã {id}.");

    /// <summary>Tìm phụ huynh theo mã, không có thì báo lỗi.</summary>
    public static Parent FindParent(this IKindergartenRepository repository, string id)
        => repository.Parents.FirstOrDefault(p => p.Id == id)
            ?? throw new KeyNotFoundException($"Không tìm thấy phụ huynh có mã {id}.");

    /// <summary>Tìm lớp theo mã, không có thì báo lỗi.</summary>
    public static KindergartenClass FindClass(this IKindergartenRepository repository, string id)
        => repository.Classes.FirstOrDefault(c => c.Id == id)
            ?? throw new KeyNotFoundException($"Không tìm thấy lớp có mã {id}.");

    /// <summary>Tìm giáo viên theo mã, không có thì báo lỗi.</summary>
    public static Teacher FindTeacher(this IKindergartenRepository repository, string id)
        => repository.Teachers.FirstOrDefault(t => t.Id == id)
            ?? throw new KeyNotFoundException($"Không tìm thấy giáo viên có mã {id}.");

    /// <summary>
    /// Sinh mã kế tiếp từ các mã đang có, ví dụ TR009 thì ra TR010.
    /// </summary>
    public static string NextId(this IEnumerable<string> ids, string prefix, int digits)
    {
        var max = ids
            .Where(id => id.StartsWith(prefix, StringComparison.Ordinal))
            .Select(id => int.TryParse(id.AsSpan(prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? n : 0)
            .DefaultIfEmpty(0)
            .Max();
        return prefix + (max + 1).ToString(CultureInfo.InvariantCulture).PadLeft(digits, '0');
    }
}
