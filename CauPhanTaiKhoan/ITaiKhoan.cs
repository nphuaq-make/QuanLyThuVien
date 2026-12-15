namespace CauPhanTaiKhoan;

/// <summary>
/// Giao diện định nghĩa các chức năng quản lý tài khoản người dùng.
/// </summary>
public interface ITaiKhoan
{
    /// <summary>
    /// Đăng ký tài khoản mới.
    /// </summary>
    /// <param name="tenDangNhap">Tên đăng nhập (sẽ được loại bỏ khoảng trắng đầu và cuối).</param>
    /// <param name="matKhau">Mật khẩu (giữ nguyên nội dung nhập vào).</param>
    /// <param name="xacNhan">Mật khẩu xác nhận (phải khớp chính xác với mật khẩu).</param>
    /// <returns>Kết quả thực hiện đăng ký.</returns>
    KetQuaTaiKhoan DangKy(string tenDangNhap, string matKhau, string xacNhan);

    /// <summary>
    /// Đăng nhập vào hệ thống bằng tên đăng nhập và mật khẩu.
    /// </summary>
    /// <param name="tenDangNhap">Tên đăng nhập (không phân biệt chữ hoa, chữ thường).</param>
    /// <param name="matKhau">Mật khẩu (kiểm tra chính xác theo nội dung nhập vào).</param>
    /// <returns>Kết quả thực hiện đăng nhập.</returns>
    KetQuaTaiKhoan DangNhap(string tenDangNhap, string matKhau);
}
