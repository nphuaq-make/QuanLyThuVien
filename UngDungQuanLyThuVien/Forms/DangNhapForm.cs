using CauPhanTaiKhoan;

namespace UngDungQuanLyThuVien.Forms;

/// <summary>
/// Giao diện đăng nhập và điều hướng sang màn hình đăng ký hoặc trang chủ.
/// </summary>
public partial class DangNhapForm : Form
{
    private readonly ITaiKhoan _dichVuTaiKhoan;
    private bool _hienMatKhau;
    private bool _dangXuLy;
    private bool _dangMoDangKy;

    /// <summary>
    /// Sự kiện được phát ra khi người dùng đăng nhập thành công, kèm tên đăng nhập đã chuẩn hóa.
    /// </summary>
    public event EventHandler<string>? DangNhapThanhCong;

    public DangNhapForm(ITaiKhoan dichVuTaiKhoan)
    {
        _dichVuTaiKhoan = dichVuTaiKhoan ?? throw new ArgumentNullException(nameof(dichVuTaiKhoan));
        InitializeComponent();
        CapNhatHienThiMatKhau();
    }

    /// <summary>
    /// Đặt lại trạng thái biểu mẫu khi người dùng quay lại màn hình đăng nhập sau khi đăng xuất.
    /// </summary>
    public void DatLaiSauDangXuat()
    {
        txtTenDangNhap.Clear();
        txtMatKhau.Clear();
        lblTrangThai.Text = string.Empty;
        _hienMatKhau = false;
        CapNhatHienThiMatKhau();
        txtTenDangNhap.Focus();
    }

    private void btnHienMatKhau_Click(object? sender, EventArgs e)
    {
        _hienMatKhau = !_hienMatKhau;
        CapNhatHienThiMatKhau();
    }

    private async void btnDangNhap_Click(object? sender, EventArgs e)
    {
        await ThucHienDangNhapAsync();
    }

    private void btnDangKy_Click(object? sender, EventArgs e)
    {
        if (_dangXuLy || _dangMoDangKy)
        {
            return;
        }

        _dangMoDangKy = true;
        try
        {
            using var dangKyForm = new DangKyForm(_dichVuTaiKhoan);
            if (dangKyForm.ShowDialog(this) == DialogResult.OK &&
                !string.IsNullOrWhiteSpace(dangKyForm.TenDangNhapDaDangKy))
            {
                txtTenDangNhap.Text = dangKyForm.TenDangNhapDaDangKy;
                txtMatKhau.Clear();
                lblTrangThai.Text = string.Empty;
                _hienMatKhau = false;
                CapNhatHienThiMatKhau();
                txtMatKhau.Focus();
            }
        }
        finally
        {
            _dangMoDangKy = false;
        }
    }

    private async Task ThucHienDangNhapAsync()
    {
        if (_dangXuLy)
        {
            return;
        }

        string tenDangNhap = txtTenDangNhap.Text;
        string matKhau = txtMatKhau.Text;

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

        DatTrangThaiDangXuLy(true);
        lblTrangThai.Text = string.Empty;

        try
        {
            KetQuaTaiKhoan ketQua = await Task.Run(() => _dichVuTaiKhoan.DangNhap(tenDangNhap, matKhau));
            if (IsDisposed)
            {
                return;
            }

            if (ketQua.ThanhCong)
            {
                txtMatKhau.Clear();
                lblTrangThai.Text = string.Empty;
                DangNhapThanhCong?.Invoke(this, tenDangNhap.Trim());
                return;
            }

            txtMatKhau.Clear();
            HienThiLoi(string.IsNullOrWhiteSpace(ketQua.ThongBao)
                ? "Đăng nhập không thành công."
                : ketQua.ThongBao);
            txtMatKhau.Focus();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                HienThiLoi($"Không thể thực hiện đăng nhập: {ex.Message}");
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
        txtMatKhau.UseSystemPasswordChar = !_hienMatKhau;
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
        btnHienMatKhau.Enabled = !dangXuLy;
        btnDangNhap.Enabled = !dangXuLy;
        btnDangKy.Enabled = !dangXuLy;
        Cursor = dangXuLy ? Cursors.WaitCursor : Cursors.Default;
    }
}
