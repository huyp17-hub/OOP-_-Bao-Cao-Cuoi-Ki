/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Web.Services;

/// <summary>
/// Lấy thông báo lỗi để hiện cho người dùng.
/// </summary>
public static class ExceptionMessageExtensions
{
    /// <summary>
    /// Trả về thông báo lỗi, bỏ phần " (Parameter 'x')" mà .NET tự thêm vào <see cref="ArgumentException"/>.
    /// </summary>
    /// <param name="exception">Ngoại lệ cần lấy thông báo.</param>
    /// <returns>Thông báo tiếng Việt gọn để hiện trên Snackbar.</returns>
    public static string ToUserMessage(this Exception exception)
    {
        if (exception is ArgumentException { ParamName: { } paramName } argumentException)
            return argumentException.Message.Replace($" (Parameter '{paramName}')", string.Empty);

        return exception.Message;
    }
}
