namespace CauPhanTaiKhoan;

/// <summary>
/// Đại diện cho kết quả trả về của các thao tác tài khoản.
/// </summary>
public class KetQuaTaiKhoan
{
    /// <summary>
    /// Cho biết thao tác có thành công hay không.
    /// </summary>
    public bool ThanhCong { get; set; }

    /// <summary>
    /// Thông báo kết quả chi tiết bằng tiếng Việt.
    /// </summary>
    public string ThongBao { get; set; } = string.Empty;

    /// <summary>
    /// Khởi tạo đối tượng kết quả mặc định.
    /// </summary>
    public KetQuaTaiKhoan()
    {
    }

    /// <summary>
    /// Khởi tạo đối tượng kết quả với trạng thái và thông báo cụ thể.
    /// </summary>
    /// <param name="thanhCong">Trạng thái thành công hay thất bại.</param>
    /// <param name="thongBao">Thông báo đi kèm.</param>
    public KetQuaTaiKhoan(bool thanhCong, string thongBao)
    {
        ThanhCong = thanhCong;
        ThongBao = thongBao ?? string.Empty;
    }
}
