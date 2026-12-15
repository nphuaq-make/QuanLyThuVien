using CauPhanTimKiemSach;
using UngDungQuanLyThuVien.Helpers;
using UngDungQuanLyThuVien.Services;

namespace UngDungQuanLyThuVien.Forms;

/// <summary>
/// Biểu mẫu nhập liệu dùng chung cho thêm mới và chỉnh sửa thông tin sách.
/// </summary>
public partial class ThemSuaSachForm : Form
{
    private readonly KhoSach _khoSach;
    private readonly string? _maSachBanDau;
    private readonly bool _laCheDoSua;
    private string _anhBiaBase64 = string.Empty;

    /// <summary>
    /// Mã sách sau khi lưu thành công để màn hình danh sách chọn đúng dòng tương ứng.
    /// </summary>
    public string MaSachKetQua { get; private set; } = string.Empty;

    /// <summary>
    /// Khởi tạo biểu mẫu ở chế độ thêm sách mới.
    /// </summary>
    public ThemSuaSachForm(KhoSach khoSach)
        : this(khoSach, null)
    {
    }

    /// <summary>
    /// Khởi tạo biểu mẫu ở chế độ thêm mới hoặc chỉnh sửa thông tin sách hiện có.
    /// </summary>
    public ThemSuaSachForm(KhoSach khoSach, Sach? sachCanSua)
    {
        _khoSach = khoSach ?? throw new ArgumentNullException(nameof(khoSach));
        _laCheDoSua = sachCanSua is not null;
        _maSachBanDau = sachCanSua?.MaSach;

        InitializeComponent();
        FormClosed += (_, _) => GiaiPhongAnhPreview();

        if (_laCheDoSua && sachCanSua is not null)
        {
            Text = "Chỉnh sửa thông tin sách";
            lblTieuDe.Text = "Chỉnh sửa thông tin sách";
            NapThongTinSach(sachCanSua);
        }
        else
        {
            Text = "Thêm sách mới";
            lblTieuDe.Text = "Thêm sách mới";
            txtNamXuatBan.Text = DateTime.Now.Year.ToString();
            txtSoLuong.Text = "1";
        }
    }

    /// <summary>
    /// Nạp và xử lý ảnh bìa từ một đường dẫn tệp cục bộ.
    /// </summary>
    public bool NapAnhTuTep(string duongDanTep)
    {
        XuLyAnhBia.KetQuaXuLyAnh ketQua = XuLyAnhBia.ChuyenTepAnhSangBase64Png(duongDanTep);
        if (!ketQua.ThanhCong)
        {
            MessageBox.Show(
                this,
                ketQua.ThongBao,
                "Ảnh bìa không hợp lệ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }

        _anhBiaBase64 = ketQua.Base64Png;
        CapNhatAnhPreview(_anhBiaBase64);
        return true;
    }

    private void NapThongTinSach(Sach sach)
    {
        txtMaSach.Text = sach.MaSach ?? string.Empty;
        txtTenSach.Text = sach.TenSach ?? string.Empty;
        txtTacGia.Text = sach.TacGia ?? string.Empty;
        txtTheLoai.Text = sach.TheLoai ?? string.Empty;
        txtNhaXuatBan.Text = sach.NhaXuatBan ?? string.Empty;
        txtNamXuatBan.Text = sach.NamXuatBan.ToString();
        txtSoLuong.Text = sach.SoLuong.ToString();
        txtViTriLuuTru.Text = sach.ViTriLuuTru ?? string.Empty;
        txtMoTa.Text = sach.MoTa ?? string.Empty;
        _anhBiaBase64 = sach.AnhBiaBase64 ?? string.Empty;
        CapNhatAnhPreview(_anhBiaBase64);
    }

    private void btnChonAnh_Click(object? sender, EventArgs e)
    {
        using var hopThoai = new OpenFileDialog
        {
            Title = "Chọn ảnh bìa sách",
            Filter = "Tệp ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp",
            Multiselect = false,
            CheckFileExists = true
        };

        if (hopThoai.ShowDialog(this) == DialogResult.OK)
        {
            NapAnhTuTep(hopThoai.FileName);
        }
    }

    private void btnXoaAnh_Click(object? sender, EventArgs e)
    {
        _anhBiaBase64 = string.Empty;
        GiaiPhongAnhPreview();
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        XoaToanBoLoi();

        if (!KiemTraHopLeTruocKhiLuu(out int namXuatBan, out int soLuong))
        {
            return;
        }

        var sach = new Sach
        {
            MaSach = txtMaSach.Text.Trim(),
            TenSach = txtTenSach.Text.Trim(),
            TacGia = txtTacGia.Text.Trim(),
            TheLoai = txtTheLoai.Text.Trim(),
            NhaXuatBan = txtNhaXuatBan.Text.Trim(),
            NamXuatBan = namXuatBan,
            SoLuong = soLuong,
            ViTriLuuTru = txtViTriLuuTru.Text.Trim(),
            MoTa = txtMoTa.Text.Trim(),
            AnhBiaBase64 = _anhBiaBase64
        };

        KetQuaThaoTacSach ketQua = _laCheDoSua
            ? _khoSach.CapNhat(_maSachBanDau, sach)
            : _khoSach.Them(sach);

        if (!ketQua.ThanhCong)
        {
            HienThiLoiTheoTruong(ketQua.TruongLoi, ketQua.ThongBao);
            return;
        }

        MaSachKetQua = sach.MaSach;
        MessageBox.Show(
            this,
            ketQua.ThongBao,
            "Thông báo",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnHuy_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private bool KiemTraHopLeTruocKhiLuu(out int namXuatBan, out int soLuong)
    {
        namXuatBan = 0;
        soLuong = 0;

        if (string.IsNullOrWhiteSpace(txtMaSach.Text))
        {
            HienThiLoiTaiControl(txtMaSach, "Mã sách không được để trống.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtTenSach.Text))
        {
            HienThiLoiTaiControl(txtTenSach, "Tên sách không được để trống.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtTacGia.Text))
        {
            HienThiLoiTaiControl(txtTacGia, "Tác giả không được để trống.");
            return false;
        }

        if (!int.TryParse(txtNamXuatBan.Text.Trim(), out namXuatBan))
        {
            HienThiLoiTaiControl(txtNamXuatBan, "Năm xuất bản phải là số nguyên hợp lệ.");
            return false;
        }

        int namToiDa = DateTime.Now.Year + 1;
        if (namXuatBan < KhoSach.NamXuatBanToiThieu || namXuatBan > namToiDa)
        {
            HienThiLoiTaiControl(
                txtNamXuatBan,
                $"Năm xuất bản phải nằm trong khoảng {KhoSach.NamXuatBanToiThieu}–{namToiDa}.");
            return false;
        }

        if (!int.TryParse(txtSoLuong.Text.Trim(), out soLuong) || soLuong < 0)
        {
            HienThiLoiTaiControl(txtSoLuong, "Số lượng phải là số nguyên không âm (>= 0).");
            return false;
        }

        return true;
    }

    private void HienThiLoiTheoTruong(string? truongLoi, string thongBao)
    {
        Control? controlLoi = truongLoi switch
        {
            nameof(Sach.MaSach) => txtMaSach,
            nameof(Sach.TenSach) => txtTenSach,
            nameof(Sach.TacGia) => txtTacGia,
            nameof(Sach.NamXuatBan) => txtNamXuatBan,
            nameof(Sach.SoLuong) => txtSoLuong,
            _ => null
        };

        if (controlLoi is not null)
        {
            HienThiLoiTaiControl(controlLoi, thongBao);
            return;
        }

        lblLoi.Text = thongBao;
    }

    private void HienThiLoiTaiControl(Control control, string thongBao)
    {
        errNhapLieu.SetError(control, thongBao);
        lblLoi.Text = thongBao;
        control.Focus();
    }

    private void XoaToanBoLoi()
    {
        errNhapLieu.Clear();
        lblLoi.Text = string.Empty;
    }

    private void CapNhatAnhPreview(string? base64)
    {
        Image? anhMoi = XuLyAnhBia.ChuyenBase64ThanhAnh(base64);
        Image? anhCu = picAnhBia.Image;
        picAnhBia.Image = anhMoi;
        anhCu?.Dispose();
    }

    private void GiaiPhongAnhPreview()
    {
        Image? anhCu = picAnhBia.Image;
        picAnhBia.Image = null;
        anhCu?.Dispose();
    }
}
