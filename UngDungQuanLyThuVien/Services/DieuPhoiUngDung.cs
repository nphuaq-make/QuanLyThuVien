using CauPhanTaiKhoan;
using UngDungQuanLyThuVien.Forms;

namespace UngDungQuanLyThuVien.Services;

/// <summary>
/// Điều phối luồng mở/đóng giữa các Form đăng nhập, đăng ký và trang chủ trên một ApplicationContext duy nhất.
/// </summary>
public sealed class DieuPhoiUngDung : ApplicationContext
{
    private readonly ITaiKhoan _dichVuTaiKhoan;
    private readonly KhoSach _khoSach;
    private DangNhapForm? _dangNhapForm;
    private TrangChuForm? _trangChuForm;
    private bool _dangChuyenDangXuat;

    public DieuPhoiUngDung(ITaiKhoan dichVuTaiKhoan, KhoSach khoSach)
    {
        _dichVuTaiKhoan = dichVuTaiKhoan ?? throw new ArgumentNullException(nameof(dichVuTaiKhoan));
        _khoSach = khoSach ?? throw new ArgumentNullException(nameof(khoSach));

        HienThiDangNhap();
    }

    private void HienThiDangNhap()
    {
        if (_dangNhapForm is null || _dangNhapForm.IsDisposed)
        {
            _dangNhapForm = new DangNhapForm(_dichVuTaiKhoan);
            _dangNhapForm.DangNhapThanhCong += DangNhapForm_DangNhapThanhCong;
            _dangNhapForm.FormClosed += DangNhapForm_FormClosed;
        }

        MainForm = _dangNhapForm;
        _dangNhapForm.Show();
        _dangNhapForm.Activate();
    }

    private void DangNhapForm_DangNhapThanhCong(object? sender, string tenDangNhap)
    {
        // Chống mở trùng nhiều cửa sổ TrangChuForm
        if (_trangChuForm is not null && !_trangChuForm.IsDisposed)
        {
            _trangChuForm.Activate();
            return;
        }

        _trangChuForm = new TrangChuForm(tenDangNhap, _khoSach);
        _trangChuForm.YeuCauDangXuat += TrangChuForm_YeuCauDangXuat;
        _trangChuForm.FormClosed += TrangChuForm_FormClosed;

        // Chuyển MainForm sang TrangChuForm trước khi ẩn DangNhapForm để ứng dụng không thoát ngoài ý muốn
        MainForm = _trangChuForm;
        _trangChuForm.Show();
        _trangChuForm.Activate();

        _dangNhapForm?.Hide();
    }

    private void TrangChuForm_YeuCauDangXuat(object? sender, EventArgs e)
    {
        if (_dangChuyenDangXuat || _trangChuForm is null)
        {
            return;
        }

        _dangChuyenDangXuat = true;
        try
        {
            if (_dangNhapForm is null || _dangNhapForm.IsDisposed)
            {
                HienThiDangNhap();
            }
            else
            {
                _dangNhapForm.DatLaiSauDangXuat();
                MainForm = _dangNhapForm;
                _dangNhapForm.Show();
                _dangNhapForm.Activate();
            }

            TrangChuForm trangChuCanDong = _trangChuForm;
            _trangChuForm = null;
            trangChuCanDong.YeuCauDangXuat -= TrangChuForm_YeuCauDangXuat;
            trangChuCanDong.FormClosed -= TrangChuForm_FormClosed;
            trangChuCanDong.Close();
            trangChuCanDong.Dispose();
        }
        finally
        {
            _dangChuyenDangXuat = false;
        }
    }

    private void TrangChuForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        if (sender is TrangChuForm trangChu)
        {
            trangChu.YeuCauDangXuat -= TrangChuForm_YeuCauDangXuat;
            trangChu.FormClosed -= TrangChuForm_FormClosed;
        }

        _trangChuForm = null;

        // Khi người dùng đóng TrangChuForm trực tiếp bằng nút X, giải phóng luôn DangNhapForm đang ẩn
        if (_dangNhapForm is not null && !_dangNhapForm.IsDisposed)
        {
            _dangNhapForm.FormClosed -= DangNhapForm_FormClosed;
            _dangNhapForm.Close();
            _dangNhapForm.Dispose();
            _dangNhapForm = null;
        }
    }

    private void DangNhapForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        if (sender is DangNhapForm dangNhap)
        {
            dangNhap.DangNhapThanhCong -= DangNhapForm_DangNhapThanhCong;
            dangNhap.FormClosed -= DangNhapForm_FormClosed;
        }

        _dangNhapForm = null;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_trangChuForm is not null && !_trangChuForm.IsDisposed)
            {
                _trangChuForm.YeuCauDangXuat -= TrangChuForm_YeuCauDangXuat;
                _trangChuForm.FormClosed -= TrangChuForm_FormClosed;
                _trangChuForm.Dispose();
                _trangChuForm = null;
            }

            if (_dangNhapForm is not null && !_dangNhapForm.IsDisposed)
            {
                _dangNhapForm.DangNhapThanhCong -= DangNhapForm_DangNhapThanhCong;
                _dangNhapForm.FormClosed -= DangNhapForm_FormClosed;
                _dangNhapForm.Dispose();
                _dangNhapForm = null;
            }
        }

        base.Dispose(disposing);
    }
}
