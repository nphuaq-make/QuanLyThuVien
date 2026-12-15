using System.Text.Json.Serialization;
using CauPhanTimKiemSach;

namespace UngDungQuanLyThuVien.Services;

[JsonSourceGenerationOptions(WriteIndented = true, PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(List<Sach>))]
[JsonSerializable(typeof(Sach))]
internal partial class SachJsonContext : JsonSerializerContext
{
}
