namespace CauPhanTimKiemSach;

/// <summary>
/// Giao diện định nghĩa chức năng tìm kiếm và lọc danh sách sách.
/// </summary>
public interface ITimKiemSach
{
    /// <summary>
    /// Tìm kiếm sách trong danh sách dựa trên từ khóa.
    /// </summary>
    /// <param name="danhSach">Danh sách sách đầu vào.</param>
    /// <param name="tuKhoa">Từ khóa cần tìm (có thể có dấu hoặc không dấu, nhiều từ).</param>
    /// <returns>Danh sách chỉ đọc chứa các sách phù hợp (không bao giờ trả về null).</returns>
    IReadOnlyList<Sach> TimKiem(IEnumerable<Sach> danhSach, string tuKhoa);
}
