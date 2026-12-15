namespace UngDungQuanLyThuVien.Helpers;

/// <summary>
/// Quản lý đường dẫn thư mục và tệp dữ liệu cục bộ của ứng dụng.
/// </summary>
public static class DuongDanDuLieu
{
    private const string TenThuMucUngDung = "DemoQuanLyThuVien";
    private const string TenTepTaiKhoan = "TaiKhoan.json";
    private const string TenTepSach = "Sach.json";

    /// <summary>
    /// Đường dẫn thư mục dữ liệu ứng dụng tại %LOCALAPPDATA%\DemoQuanLyThuVien.
    /// </summary>
    public static string ThuMucDuLieu
    {
        get
        {
            string? localAppData = Environment.GetEnvironmentVariable("LOCALAPPDATA");
            if (string.IsNullOrWhiteSpace(localAppData))
            {
                localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            }

            return Path.Combine(localAppData, TenThuMucUngDung);
        }
    }

    /// <summary>
    /// Đường dẫn đầy đủ đến tệp lưu trữ tài khoản TaiKhoan.json.
    /// </summary>
    public static string TepTaiKhoan => Path.Combine(ThuMucDuLieu, TenTepTaiKhoan);

    /// <summary>
    /// Đường dẫn đầy đủ đến tệp lưu trữ sách Sach.json.
    /// </summary>
    public static string TepSach => Path.Combine(ThuMucDuLieu, TenTepSach);

    /// <summary>
    /// Đảm bảo thư mục dữ liệu tồn tại trước khi khởi tạo dịch vụ.
    /// </summary>
    public static void DamBaoThuMucDuLieu()
    {
        Directory.CreateDirectory(ThuMucDuLieu);
    }
}
