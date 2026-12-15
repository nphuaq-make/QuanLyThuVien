using CauPhanTaiKhoan;
using CauPhanTimKiemSach;
using UngDungQuanLyThuVien.Helpers;
using UngDungQuanLyThuVien.Services;

namespace UngDungQuanLyThuVien;

internal static class Program
{
    /// <summary>
    /// Điểm khởi chạy chính của ứng dụng Quản lý thư viện.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            DuongDanDuLieu.DamBaoThuMucDuLieu();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể khởi tạo thư mục dữ liệu tại \"{DuongDanDuLieu.ThuMucDuLieu}\": {ex.Message}",
                "Lỗi khởi tạo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        ITaiKhoan dichVuTaiKhoan = new DichVuTaiKhoan(DuongDanDuLieu.TepTaiKhoan);
        ITimKiemSach dichVuTimKiemSach = new DichVuTimKiemSach();
        var khoSach = new KhoSach(dichVuTimKiemSach, DuongDanDuLieu.TepSach);

        using var dieuPhoi = new DieuPhoiUngDung(dichVuTaiKhoan, khoSach);
        Application.Run(dieuPhoi);
    }
}
