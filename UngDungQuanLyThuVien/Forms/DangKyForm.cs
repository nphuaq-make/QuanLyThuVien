using CauPhanTaiKhoan;

namespace UngDungQuanLyThuVien.Forms;

/// <summary>
/// Giao diện đăng ký tài khoản mới thông qua dịch vụ ITaiKhoan.
/// </summary>
public partial class DangKyForm : Form
{
    private readonly ITaiKhoan _dichVuTaiKhoan;
    private bool _hienMatKhau;
    private bool _dangXuLy;

    /// <summary>
    /// Tên đăng nhập vừa đăng ký thành công (đã chuẩn hóa) để điền sẵn khi quay lại màn hình đăng nhập.
    /// </summary>
    public string TenDangNhapDaDangKy { get; private set; } = string.Empty;

    public DangKyForm(ITaiKhoan dichVuTaiKhoan)
    {
        _dichVuTaiKhoan = dichVuTaiKhoan ?? throw new ArgumentNullException(nameof(dichVuTaiKhoan));
        InitializeComponent();
        CapNhatHienThiMatKhau();
    }

    private void btnHienMatKhau_Click(object? sender, EventArgs e)
    {
        _hienMatKhau = !_hienMatKhau;
        CapNhatHienThiMatKhau();
    }

    private async void btnDangKy_Click(object? sender, EventArgs e)
    {
        await ThucHienDangKyAsync();
    }

    private void btnQuayLai_Click(object? sender, EventArgs e)
    {
        if (_dangXuLy)
        {
            return;
        }

        DialogResult = DialogResult.Cancel;
        Close();
    }

    private async Task ThucHienDangKyAsync()
    {
        if (_dangXuLy)
        {
            return;
        }

        string tenDangNhap = txtTenDangNhap.Text;
        string matKhau = txtMatKhau.Text;
        string xacNhan = txtXacNhanMatKhau.Text;

        // Chỉ kiểm tra rỗng trên giao diện; mọi quy tắc nghiệp vụ thuộc về CauPhanTaiKhoan.dll
        if (string.IsNullOrWhiteSpace(tenDangNhap))
        {
            HienThiLoi("Vui lòng nhập tên đăng nhập.");
            txtTenDangNhap.Focus();
            return;
        }

        if (string.IsNullOrEmpty(matKhau))
        {
            HienThiLoi("Vui lòng nhập mật khẩu.");
            txtMatKhau.Focus();
            return;
        }

        if (string.IsNullOrEmpty(xacNhan))
        {
            HienThiLoi("Vui lòng nhập xác nhận mật khẩu.");
            txtXacNhanMatKhau.Focus();
            return;
        }

        DatTrangThaiDangXuLy(true);
        lblTrangThai.Text = string.Empty;

        try
        {
            KetQuaTaiKhoan ketQua = await Task.Run(
                () => _dichVuTaiKhoan.DangKy(tenDangNhap, matKhau, xacNhan));

            if (IsDisposed)
            {
                return;
            }

            if (ketQua.ThanhCong)
            {
                TenDangNhapDaDangKy = tenDangNhap.Trim();
                txtMatKhau.Clear();
                txtXacNhanMatKhau.Clear();

                MessageBox.Show(
                    this,
                    string.IsNullOrWhiteSpace(ketQua.ThongBao)
                        ? "Đăng ký tài khoản thành công."
                        : ketQua.ThongBao,
                    "Đăng ký thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            HienThiLoi(string.IsNullOrWhiteSpace(ketQua.ThongBao)
                ? "Đăng ký không thành công."
                : ketQua.ThongBao);
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                HienThiLoi($"Không thể thực hiện đăng ký: {ex.Message}");
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                DatTrangThaiDangXuLy(false);
            }
        }
    }

    private void CapNhatHienThiMatKhau()
    {
        bool anMatKhau = !_hienMatKhau;
        txtMatKhau.UseSystemPasswordChar = anMatKhau;
        txtXacNhanMatKhau.UseSystemPasswordChar = anMatKhau;
        btnHienMatKhau.Text = _hienMatKhau ? "Ẩn" : "Hiện";
    }

    private void HienThiLoi(string thongBao)
    {
        lblTrangThai.ForeColor = Color.FromArgb(220, 38, 38);
        lblTrangThai.Text = thongBao;
    }

    private void DatTrangThaiDangXuLy(bool dangXuLy)
    {
        _dangXuLy = dangXuLy;
        txtTenDangNhap.Enabled = !dangXuLy;
        txtMatKhau.Enabled = !dangXuLy;
        txtXacNhanMatKhau.Enabled = !dangXuLy;
        btnHienMatKhau.Enabled = !dangXuLy;
        btnDangKy.Enabled = !dangXuLy;
        btnQuayLai.Enabled = !dangXuLy;
        Cursor = dangXuLy ? Cursors.WaitCursor : Cursors.Default;
    }
}
