/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Kindergarten.Infrastructure.Persistence.Dto;

namespace Kindergarten.Infrastructure.Persistence;

/// <summary>
/// Kho dữ liệu lưu vào một file JSON. File chưa có thì nạp dữ liệu mẫu.
/// [Pattern: Repository]
/// </summary>
public sealed class JsonKindergartenRepository : InMemoryKindergartenRepository
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        // Giữ nguyên chữ tiếng Việt có dấu trong file
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly Lock _fileLock = new();
    private readonly string _filePath;

    /// <summary>
    /// Mở kho dữ liệu từ đường dẫn file.
    /// </summary>
    public JsonKindergartenRepository(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        _filePath = Path.GetFullPath(filePath);

        if (File.Exists(_filePath))
        {
            Load();
        }
        else
        {
            SeedData.Fill(this, DateOnly.FromDateTime(DateTime.Today));
            Save();
        }
    }

    /// <summary>
    /// Ghi toàn bộ dữ liệu ra file.
    /// </summary>
    public override void Save()
    {
        lock (_fileLock)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

            // Ghi ra file tạm rồi mới thay file thật, để lỗi giữa chừng không làm hỏng dữ liệu cũ
            var tempPath = _filePath + ".tmp";
            File.WriteAllText(tempPath, JsonSerializer.Serialize(KindergartenDataMapper.ToDto(this), Options));
            File.Move(tempPath, _filePath, overwrite: true);
        }
    }

    private void Load()
    {
        var data = JsonSerializer.Deserialize<KindergartenDataDto>(File.ReadAllText(_filePath), Options)
            ?? throw new InvalidDataException($"File dữ liệu {_filePath} không có nội dung.");

        KindergartenDataMapper.Restore(data, this);
    }
}
