using CauPhanTimKiemSach;
using UngDungQuanLyThuVien.Helpers;
using UngDungQuanLyThuVien.Services;

namespace UngDungQuanLyThuVien.Forms;

/// <summary>
/// Giao diện trang chủ quản lý thư viện sách.
/// </summary>
public partial class TrangChuForm : Form
{
    private readonly string _tenDangNhap;
    private readonly KhoSach _khoSach;
    private bool _dangCapNhatBang;
    private bool _dangDongForm;
    private KetQuaThaoTacSach? _ketQuaTaiBanDau;

    /// <summary>
    /// Sự kiện được phát ra khi người dùng nhấn nút Đăng xuất.
    /// </summary>
    public event EventHandler? YeuCauDangXuat;

    public TrangChuForm(string tenDangNhap, KhoSach khoSach)
    {
        if (string.IsNullOrWhiteSpace(tenDangNhap))
        {
            throw new ArgumentException("Tên đăng nhập không được để trống.", nameof(tenDangNhap));
        }

        _tenDangNhap = tenDangNhap.Trim();
        _khoSach = khoSach ?? throw new ArgumentNullException(nameof(khoSach));

        InitializeComponent();
        Shown += TrangChuForm_Shown;
        FormClosing += (_, _) => _dangDongForm = true;
        FormClosed += (_, _) =>
        {
            _dangDongForm = true;
            dgvSach.SelectionChanged -= dgvSach_SelectionChanged;
            dgvSach.DataSource = null;
            GiaiPhongAnhBia();
        };
        KhoiTaoGiaoDienBanDau();
    }

    private void KhoiTaoGiaoDienBanDau()
    {
        lblNguoiDung.Text = $"Người dùng: {_tenDangNhap}";
        dgvSach.AutoGenerateColumns = false;
        dgvSach.DataSource = _nguonDuLieuSach;

        _ketQuaTaiBanDau = _khoSach.TaiDuLieu();
        if (_ketQuaTaiBanDau.ThanhCong)
        {
            IReadOnlyList<Sach> tatCa = _khoSach.LayTatCa();
            NapDanhSachLenBang(tatCa);
            CapNhatTrangThaiDanhSach(tatCa.Count, timKiem: false);
        }
        else
        {
            NapDanhSachLenBang(Array.Empty<Sach>(), boChon: true);
            HienThiTrangThaiLoi(_ketQuaTaiBanDau.ThongBao);
        }
    }

    private void TrangChuForm_Shown(object? sender, EventArgs e)
    {
        if (_ketQuaTaiBanDau is not null && !_ketQuaTaiBanDau.ThanhCong)
        {
            MessageBox.Show(
                this,
                _ketQuaTaiBanDau.ThongBao,
                "Lỗi tải dữ liệu sách",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void NapDanhSachLenBang(
        IReadOnlyList<Sach> danhSach,
        string? maSachCanChon = null,
        bool boChon = false)
    {
        _dangCapNhatBang = true;
        try
        {
            _nguonDuLieuSach.DataSource = danhSach.ToList();
            _nguonDuLieuSach.ResetBindings(false);
        }
        finally
        {
            _dangCapNhatBang = false;
        }

        if (boChon || danhSach.Count == 0 || dgvSach.Rows.Count == 0)
        {
            dgvSach.ClearSelection();
            dgvSach.CurrentCell = null;
            HienThiChiTietSach(null);
            return;
        }

        int chiSoChon = 0;
        if (!string.IsNullOrWhiteSpace(maSachCanChon))
        {
            chiSoChon = -1;
            for (int i = 0; i < dgvSach.Rows.Count; i++)
            {
                if (dgvSach.Rows[i].DataBoundItem is Sach item &&
                    string.Equals(item.MaSach, maSachCanChon.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    chiSoChon = i;
                    break;
                }
            }
        }

        if (chiSoChon < 0)
        {
            dgvSach.ClearSelection();
            dgvSach.CurrentCell = null;
            HienThiChiTietSach(null);
            return;
        }

        dgvSach.ClearSelection();
        if (dgvSach.Columns.Count > 0)
        {
            dgvSach.CurrentCell = dgvSach.Rows[chiSoChon].Cells[0];
        }
        dgvSach.Rows[chiSoChon].Selected = true;

        if (dgvSach.Rows[chiSoChon].DataBoundItem is Sach sachChon)
        {
            HienThiChiTietSach(sachChon);
        }
    }

    private void HienThiChiTietSach(Sach? sach)
    {
        if (sach is null)
        {
            lblGiaTriMaSach.Text = "—";
            lblGiaTriTenSach.Text = "—";
            lblGiaTriTacGia.Text = "—";
            lblGiaTriTheLoai.Text = "—";
            lblGiaTriNhaXuatBan.Text = "—";
            lblGiaTriNamXuatBan.Text = "—";
            lblGiaTriSoLuong.Text = "—";
            lblGiaTriViTri.Text = "—";
            txtGiaTriMoTa.Text = string.Empty;
            GiaiPhongAnhBia();
            return;
        }

        lblGiaTriMaSach.Text = LayGiaTriHienThi(sach.MaSach);
        lblGiaTriTenSach.Text = LayGiaTriHienThi(sach.TenSach);
        lblGiaTriTacGia.Text = LayGiaTriHienThi(sach.TacGia);
        lblGiaTriTheLoai.Text = LayGiaTriHienThi(sach.TheLoai);
        lblGiaTriNhaXuatBan.Text = LayGiaTriHienThi(sach.NhaXuatBan);
        lblGiaTriNamXuatBan.Text = sach.NamXuatBan.ToString();
        lblGiaTriSoLuong.Text = sach.SoLuong.ToString();
        lblGiaTriViTri.Text = LayGiaTriHienThi(sach.ViTriLuuTru);
        txtGiaTriMoTa.Text = sach.MoTa ?? string.Empty;

        Image? anhMoi = XuLyAnhBia.ChuyenBase64ThanhAnh(sach.AnhBiaBase64);
        Image? anhCu = picAnhBia.Image;
        picAnhBia.Image = anhMoi;
        anhCu?.Dispose();
    }

    private void GiaiPhongAnhBia()
    {
        Image? anhCu = picAnhBia.Image;
        picAnhBia.Image = null;
        anhCu?.Dispose();
    }

    private static string LayGiaTriHienThi(string? giaTri)
    {
        return string.IsNullOrWhiteSpace(giaTri) ? "—" : giaTri;
    }

    private void CapNhatTrangThaiDanhSach(int soLuongHienThi, bool timKiem)
    {
        lblTrangThaiDanhSach.ForeColor = Color.FromArgb(100, 116, 139);

        if (_khoSach.CoLoiDuLieu)
        {
            return;
        }

        if (soLuongHienThi == 0)
        {
            lblTrangThaiDanhSach.Text = timKiem
                ? "Không tìm thấy sách phù hợp với từ khóa."
                : "Danh sách sách đang trống.";
            return;
        }

        lblTrangThaiDanhSach.Text = timKiem
            ? $"Tìm thấy {soLuongHienThi} sách phù hợp."
            : $"Tổng số sách: {soLuongHienThi}.";
    }

    private void HienThiTrangThaiLoi(string thongBao)
    {
        lblTrangThaiDanhSach.ForeColor = Color.FromArgb(220, 38, 38);
        lblTrangThaiDanhSach.Text = thongBao;
    }

    private void ThucHienTimKiem()
    {
        if (_khoSach.CoLoiDuLieu)
        {
            MessageBox.Show(
                this,
                "Dữ liệu sách hiện tại đang bị lỗi đọc/định dạng nên không thể tìm kiếm.",
                "Lỗi dữ liệu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        // Ủy quyền hoàn toàn logic tìm kiếm cho CauPhanTimKiemSach.dll thông qua KhoSach
        IReadOnlyList<Sach> ketQua = _khoSach.TimKiem(txtTimKiem.Text);
        bool dangLoc = !string.IsNullOrWhiteSpace(txtTimKiem.Text);

        NapDanhSachLenBang(ketQua);
        CapNhatTrangThaiDanhSach(ketQua.Count, timKiem: dangLoc);
    }

    private Sach? LaySachDangChon()
    {
        if (IsDisposed || Disposing || _dangDongForm || _nguonDuLieuSach.Count == 0)
        {
            return null;
        }

        DataGridViewRow? dong = dgvSach.SelectedRows.Count > 0
            ? dgvSach.SelectedRows[0]
            : dgvSach.CurrentRow;

        if (dong is null || dong.Index < 0 || dong.Index >= _nguonDuLieuSach.Count)
        {
            return null;
        }

        return dong.DataBoundItem as Sach;
    }

    private void dgvSach_SelectionChanged(object? sender, EventArgs e)
    {
        if (_dangCapNhatBang || _dangDongForm || IsDisposed || Disposing)
        {
            return;
        }

        HienThiChiTietSach(LaySachDangChon());
    }

    private void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            e.Handled = true;
            ThucHienTimKiem();
        }
    }

    private void btnDangXuat_Click(object? sender, EventArgs e)
    {
        if (YeuCauDangXuat is not null)
        {
            YeuCauDangXuat.Invoke(this, EventArgs.Empty);
            return;
        }

        Close();
    }

    private void btnTimKiem_Click(object? sender, EventArgs e)
    {
        ThucHienTimKiem();
    }

    private void btnHienTatCa_Click(object? sender, EventArgs e)
    {
        txtTimKiem.Clear();
        if (_khoSach.CoLoiDuLieu)
        {
            KetQuaThaoTacSach ketQuaTai = _khoSach.TaiDuLieu();
            if (!ketQuaTai.ThanhCong)
            {
                NapDanhSachLenBang(Array.Empty<Sach>(), boChon: true);
                HienThiTrangThaiLoi(ketQuaTai.ThongBao);
                MessageBox.Show(this, ketQuaTai.ThongBao, "Lỗi dữ liệu sách", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        IReadOnlyList<Sach> tatCa = _khoSach.LayTatCa();
        NapDanhSachLenBang(tatCa);
        CapNhatTrangThaiDanhSach(tatCa.Count, timKiem: false);
    }

    private void btnThemSach_Click(object? sender, EventArgs e)
    {
        if (_khoSach.CoLoiDuLieu)
        {
            MessageBox.Show(
                this,
                "Không thể thêm sách khi tệp Sach.json đang gặp lỗi định dạng hoặc không đọc được.",
                "Lỗi dữ liệu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        using var form = new ThemSuaSachForm(_khoSach);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            txtTimKiem.Clear();
            IReadOnlyList<Sach> tatCa = _khoSach.LayTatCa();
            NapDanhSachLenBang(tatCa, maSachCanChon: form.MaSachKetQua);
            CapNhatTrangThaiDanhSach(tatCa.Count, timKiem: false);
        }
    }

    private void btnSuaSach_Click(object? sender, EventArgs e)
    {
        if (LaySachDangChon() is not Sach sachDangChon)
        {
            MessageBox.Show(
                this,
                "Vui lòng chọn một cuốn sách trong danh sách trước khi sửa.",
                "Chưa chọn sách",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        using var form = new ThemSuaSachForm(_khoSach, sachDangChon);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            bool dangLoc = !string.IsNullOrWhiteSpace(txtTimKiem.Text);
            IReadOnlyList<Sach> danhSachSauSua = dangLoc
                ? _khoSach.TimKiem(txtTimKiem.Text)
                : _khoSach.LayTatCa();

            // Nếu sách sau chỉnh sửa không còn khớp bộ lọc tìm kiếm, hiển thị lại toàn bộ để người dùng thấy bản ghi vừa cập nhật
            if (dangLoc && !danhSachSauSua.Any(s => string.Equals(s.MaSach, form.MaSachKetQua, StringComparison.OrdinalIgnoreCase)))
            {
                txtTimKiem.Clear();
                dangLoc = false;
                danhSachSauSua = _khoSach.LayTatCa();
            }

            NapDanhSachLenBang(danhSachSauSua, maSachCanChon: form.MaSachKetQua);
            CapNhatTrangThaiDanhSach(danhSachSauSua.Count, timKiem: dangLoc);
        }
    }

    private void btnXoaSach_Click(object? sender, EventArgs e)
    {
        if (LaySachDangChon() is not Sach sachDangChon)
        {
            MessageBox.Show(
                this,
                "Vui lòng chọn một cuốn sách trong danh sách trước khi xóa.",
                "Chưa chọn sách",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        DialogResult xacNhan = MessageBox.Show(
            this,
            $"Bạn có chắc chắn muốn xóa sách \"{sachDangChon.TenSach}\" (Mã: {sachDangChon.MaSach})?",
            "Xác nhận xóa sách",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (xacNhan != DialogResult.Yes)
        {
            return;
        }

        KetQuaThaoTacSach ketQua = _khoSach.Xoa(sachDangChon.MaSach);
        if (!ketQua.ThanhCong)
        {
            MessageBox.Show(
                this,
                ketQua.ThongBao,
                "Lỗi xóa sách",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        bool dangLoc = !string.IsNullOrWhiteSpace(txtTimKiem.Text);
        IReadOnlyList<Sach> danhSachConLai = dangLoc
            ? _khoSach.TimKiem(txtTimKiem.Text)
            : _khoSach.LayTatCa();

        NapDanhSachLenBang(danhSachConLai, boChon: true);
        CapNhatTrangThaiDanhSach(danhSachConLai.Count, timKiem: dangLoc);
    }
}
