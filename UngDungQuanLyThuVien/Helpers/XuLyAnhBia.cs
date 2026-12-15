using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace UngDungQuanLyThuVien.Helpers;

/// <summary>
/// Hỗ trợ kiểm tra, thay đổi kích thước, chuyển đổi PNG/Base64 và giải mã ảnh bìa sách an toàn.
/// </summary>
public static class XuLyAnhBia
{
    public const long KichThuocToiDaByte = 10L * 1024L * 1024L;
    public const int KichThuocCanhToiDa = 800;

    private static readonly string[] PhanMoRongHopLe = { ".jpg", ".jpeg", ".png", ".bmp" };

    /// <summary>
    /// Kết quả xử lý tệp ảnh đầu vào sang chuỗi Base64 PNG.
    /// </summary>
    public readonly record struct KetQuaXuLyAnh(bool ThanhCong, string Base64Png, string ThongBao);

    /// <summary>
    /// Đọc tệp ảnh gốc (tối đa 10 MB, định dạng JPG/JPEG/PNG/BMP thực tế), thu nhỏ cạnh dài nhất tối đa 800px
    /// giữ nguyên tỷ lệ và chuyển sang PNG Base64 mà không khóa tệp gốc.
    /// </summary>
    public static KetQuaXuLyAnh ChuyenTepAnhSangBase64Png(string duongDanTep)
    {
        if (string.IsNullOrWhiteSpace(duongDanTep) || !File.Exists(duongDanTep))
        {
            return new KetQuaXuLyAnh(false, string.Empty, "Không tìm thấy tệp ảnh đã chọn.");
        }

        string phanMoRong = Path.GetExtension(duongDanTep);
        if (!PhanMoRongHopLe.Contains(phanMoRong, StringComparer.OrdinalIgnoreCase))
        {
            return new KetQuaXuLyAnh(false, string.Empty, "Chỉ hỗ trợ định dạng ảnh JPG, JPEG, PNG hoặc BMP.");
        }

        try
        {
            var thongTinTep = new FileInfo(duongDanTep);
            if (thongTinTep.Length <= 0)
            {
                return new KetQuaXuLyAnh(false, string.Empty, "Tệp ảnh rỗng hoặc không hợp lệ.");
            }

            if (thongTinTep.Length > KichThuocToiDaByte)
            {
                return new KetQuaXuLyAnh(false, string.Empty, "Kích thước tệp ảnh vượt quá giới hạn tối đa 10 MB.");
            }

            // Đọc toàn bộ byte vào bộ nhớ để đóng handle tệp gốc ngay lập tức
            byte[] duLieuTep = File.ReadAllBytes(duongDanTep);
            using var luongDoc = new MemoryStream(duLieuTep);
            using Image anhGoc = Image.FromStream(luongDoc, useEmbeddedColorManagement: false, validateImageData: true);

            if (!LaDinhDangAnhHoTro(anhGoc.RawFormat))
            {
                return new KetQuaXuLyAnh(false, string.Empty, "Nội dung tệp không phải ảnh JPG, PNG hoặc BMP hợp lệ.");
            }

            if (anhGoc.Width <= 0 || anhGoc.Height <= 0)
            {
                return new KetQuaXuLyAnh(false, string.Empty, "Kích thước ảnh không hợp lệ.");
            }

            (int chieuRongMoi, int chieuCaoMoi) = TinhKichThuocMoi(anhGoc.Width, anhGoc.Height);
            using var anhDaXuLy = new Bitmap(chieuRongMoi, chieuCaoMoi, PixelFormat.Format32bppArgb);
            anhDaXuLy.SetResolution(96f, 96f);

            using (Graphics g = Graphics.FromImage(anhDaXuLy))
            {
                g.Clear(Color.Transparent);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(anhGoc, 0, 0, chieuRongMoi, chieuCaoMoi);
            }

            using var luongPng = new MemoryStream();
            anhDaXuLy.Save(luongPng, ImageFormat.Png);
            string base64 = Convert.ToBase64String(luongPng.ToArray());

            return new KetQuaXuLyAnh(true, base64, "Đã xử lý ảnh bìa thành công.");
        }
        catch (Exception ex) when (ex is ArgumentException
            or OutOfMemoryException
            or IOException
            or UnauthorizedAccessException
            or NotSupportedException
            or System.Runtime.InteropServices.ExternalException)
        {
            return new KetQuaXuLyAnh(false, string.Empty, $"Tệp ảnh không hợp lệ hoặc không thể đọc: {ex.Message}");
        }
    }

    /// <summary>
    /// Giải mã chuỗi Base64 thành đối tượng Bitmap độc lập để hiển thị trên PictureBox.
    /// Trả về null nếu chuỗi rỗng hoặc không hợp lệ.
    /// </summary>
    public static Image? ChuyenBase64ThanhAnh(string? base64)
    {
        if (string.IsNullOrWhiteSpace(base64))
        {
            return null;
        }

        try
        {
            byte[] duLieu = Convert.FromBase64String(base64);
            using var luong = new MemoryStream(duLieu);
            using Image anhTam = Image.FromStream(luong, useEmbeddedColorManagement: false, validateImageData: true);
            // Sao chép sang Bitmap mới để giải phóng hoàn toàn luồng MemoryStream
            return new Bitmap(anhTam);
        }
        catch (Exception ex) when (ex is FormatException
            or ArgumentException
            or OutOfMemoryException
            or System.Runtime.InteropServices.ExternalException)
        {
            return null;
        }
    }

    private static bool LaDinhDangAnhHoTro(ImageFormat dinhDang)
    {
        return dinhDang.Equals(ImageFormat.Jpeg)
            || dinhDang.Equals(ImageFormat.Png)
            || dinhDang.Equals(ImageFormat.Bmp);
    }

    private static (int Rong, int Cao) TinhKichThuocMoi(int rongGoc, int caoGoc)
    {
        int canhLonNhat = Math.Max(rongGoc, caoGoc);
        if (canhLonNhat <= KichThuocCanhToiDa)
        {
            return (rongGoc, caoGoc);
        }

        double tiLe = (double)KichThuocCanhToiDa / canhLonNhat;
        int rongMoi = Math.Max(1, (int)Math.Round(rongGoc * tiLe));
        int caoMoi = Math.Max(1, (int)Math.Round(caoGoc * tiLe));
        return (rongMoi, caoMoi);
    }
}
