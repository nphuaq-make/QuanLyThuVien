namespace CauPhanTimKiemSach;

/// <summary>
/// Đại diện cho thông tin một đầu sách trong thư viện.
/// </summary>
public class Sach
{
    public string MaSach { get; set; } = string.Empty;
    public string TenSach { get; set; } = string.Empty;
    public string TacGia { get; set; } = string.Empty;
    public string TheLoai { get; set; } = string.Empty;
    public string NhaXuatBan { get; set; } = string.Empty;
    public int NamXuatBan { get; set; }
    public int SoLuong { get; set; }
    public string ViTriLuuTru { get; set; } = string.Empty;
    public string MoTa { get; set; } = string.Empty;
    public string AnhBiaBase64 { get; set; } = string.Empty;

    /// <summary>
    /// Khởi tạo đối tượng sách mặc định.
    /// </summary>
    public Sach()
    {
    }

    /// <summary>
    /// Khởi tạo đối tượng sách với đầy đủ thông tin.
    /// </summary>
    public Sach(
        string maSach,
        string tenSach,
        string tacGia,
        string theLoai,
        string nhaXuatBan,
        int namXuatBan,
        int soLuong,
        string viTriLuuTru = "",
        string moTa = "",
        string anhBiaBase64 = "")
    {
        MaSach = maSach ?? string.Empty;
        TenSach = tenSach ?? string.Empty;
        TacGia = tacGia ?? string.Empty;
        TheLoai = theLoai ?? string.Empty;
        NhaXuatBan = nhaXuatBan ?? string.Empty;
        NamXuatBan = namXuatBan;
        SoLuong = soLuong;
        ViTriLuuTru = viTriLuuTru ?? string.Empty;
        MoTa = moTa ?? string.Empty;
        AnhBiaBase64 = anhBiaBase64 ?? string.Empty;
    }
}
