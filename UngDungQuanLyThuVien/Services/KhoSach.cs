using System.Security;
using System.Text;
using System.Text.Json;
using CauPhanTimKiemSach;
using UngDungQuanLyThuVien.Helpers;

namespace UngDungQuanLyThuVien.Services;

/// <summary>
/// Kết quả thực hiện một thao tác dữ liệu sách trong KhoSach.
/// </summary>
public sealed record KetQuaThaoTacSach(bool ThanhCong, string ThongBao, string? TruongLoi = null);

/// <summary>
/// Dịch vụ quản lý dữ liệu sách, lưu trữ bền vững bằng tệp JSON và tìm kiếm thông qua ITimKiemSach.
/// </summary>
public class KhoSach
{
    public const int NamXuatBanToiThieu = 1000;

    private static readonly UTF8Encoding Utf8KhongBom = new(encoderShouldEmitUTF8Identifier: false);

    private readonly List<Sach> _danhSachSach = new();
    private readonly ITimKiemSach _dichVuTimKiem;
    private readonly string _duongDanTepSach;
    private readonly object _khoaDongBo = new();
    private bool _duLieuDangLoi;

    public KhoSach(ITimKiemSach dichVuTimKiem)
        : this(dichVuTimKiem, DuongDanDuLieu.TepSach)
    {
    }

    public KhoSach(ITimKiemSach dichVuTimKiem, string duongDanTepSach)
    {
        _dichVuTimKiem = dichVuTimKiem ?? throw new ArgumentNullException(nameof(dichVuTimKiem));
        if (string.IsNullOrWhiteSpace(duongDanTepSach))
        {
            throw new ArgumentException("Đường dẫn tệp dữ liệu sách không được để trống.", nameof(duongDanTepSach));
        }

        _duongDanTepSach = Path.GetFullPath(duongDanTepSach.Trim());
    }

    /// <summary>
    /// Đường dẫn đầy đủ tới tệp JSON lưu trữ danh sách sách.
    /// </summary>
    public string DuongDanTepSach => _duongDanTepSach;

    /// <summary>
    /// Cho biết lần đọc dữ liệu gần nhất có đang gặp lỗi hay không.
    /// </summary>
    public bool CoLoiDuLieu
    {
        get
        {
            lock (_khoaDongBo)
            {
                return _duLieuDangLoi;
            }
        }
    }

    /// <summary>
    /// Thành phần tìm kiếm sách được cung cấp từ CauPhanTimKiemSach.dll.
    /// </summary>
    public ITimKiemSach DichVuTimKiem => _dichVuTimKiem;

    /// <summary>
    /// Danh sách sách hiện có trong kho dữ liệu.
    /// </summary>
    public IReadOnlyList<Sach> DanhSachSach => LayTatCa();

    /// <summary>
    /// Đọc dữ liệu từ tệp Sach.json. Nếu tệp chưa tồn tại sẽ khởi tạo danh sách mẫu và lưu xuống tệp.
    /// </summary>
    public KetQuaThaoTacSach TaiDuLieu()
    {
        lock (_khoaDongBo)
        {
            try
            {
                if (!File.Exists(_duongDanTepSach))
                {
                    List<Sach> duLieuMau = TaoDanhSachMau();
                    if (!GhiDanhSachXuongTep(duLieuMau, out string? loiGhiMau))
                    {
                        _danhSachSach.Clear();
                        _duLieuDangLoi = true;
                        return new KetQuaThaoTacSach(false, loiGhiMau ?? "Không thể khởi tạo tệp Sach.json.");
                    }

                    _danhSachSach.Clear();
                    _danhSachSach.AddRange(duLieuMau);
                    _duLieuDangLoi = false;
                    return new KetQuaThaoTacSach(true, $"Đã khởi tạo {_danhSachSach.Count} sách mẫu.");
                }

                string noiDung = File.ReadAllText(_duongDanTepSach, Encoding.UTF8);
                List<Sach>? duLieuDoc = JsonSerializer.Deserialize(noiDung, SachJsonContext.Default.ListSach);
                if (duLieuDoc is null)
                {
                    _danhSachSach.Clear();
                    _duLieuDangLoi = true;
                    return new KetQuaThaoTacSach(
                        false,
                        "Dữ liệu tệp Sach.json không đúng định dạng danh sách sách. Dữ liệu cũ trên đĩa được giữ nguyên.");
                }

                _danhSachSach.Clear();
                foreach (Sach? item in duLieuDoc)
                {
                    if (item is not null)
                    {
                        _danhSachSach.Add(ChuanHoaSach(item));
                    }
                }

                _duLieuDangLoi = false;
                return new KetQuaThaoTacSach(true, $"Đã tải {_danhSachSach.Count} sách.");
            }
            catch (JsonException)
            {
                _danhSachSach.Clear();
                _duLieuDangLoi = true;
                return new KetQuaThaoTacSach(
                    false,
                    "Tệp dữ liệu Sach.json không đúng định dạng JSON. Vui lòng kiểm tra lại tệp trước khi chỉnh sửa.");
            }
            catch (Exception ex) when (ex is IOException
                or UnauthorizedAccessException
                or NotSupportedException
                or ArgumentException
                or SecurityException)
            {
                _danhSachSach.Clear();
                _duLieuDangLoi = true;
                return new KetQuaThaoTacSach(false, $"Không thể đọc dữ liệu sách: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Lấy bản sao chỉ đọc của toàn bộ danh sách sách hiện có.
    /// </summary>
    public IReadOnlyList<Sach> LayTatCa()
    {
        lock (_khoaDongBo)
        {
            return _danhSachSach.ToList().AsReadOnly();
        }
    }

    /// <summary>
    /// Tìm một cuốn sách theo mã sách (không phân biệt chữ hoa, chữ thường).
    /// </summary>
    public Sach? TimTheoMa(string? maSach)
    {
        if (string.IsNullOrWhiteSpace(maSach))
        {
            return null;
        }

        string maChuanHoa = maSach.Trim();
        lock (_khoaDongBo)
        {
            return _danhSachSach.FirstOrDefault(
                s => string.Equals(s.MaSach, maChuanHoa, StringComparison.OrdinalIgnoreCase));
        }
    }

    /// <summary>
    /// Tìm kiếm sách thông qua interface ITimKiemSach của CauPhanTimKiemSach.dll.
    /// </summary>
    public IReadOnlyList<Sach> TimKiem(string? tuKhoa)
    {
        List<Sach> banSao;
        lock (_khoaDongBo)
        {
            banSao = _danhSachSach.ToList();
        }

        return _dichVuTimKiem.TimKiem(banSao, tuKhoa ?? string.Empty);
    }

    /// <summary>
    /// Thêm sách mới vào kho và lưu ngay xuống tệp JSON.
    /// </summary>
    public KetQuaThaoTacSach Them(Sach? sach)
    {
        KetQuaThaoTacSach kiemTra = KiemTraDuLieuSach(sach, out Sach sachChuanHoa);
        if (!kiemTra.ThanhCong)
        {
            return kiemTra;
        }

        lock (_khoaDongBo)
        {
            if (_duLieuDangLoi)
            {
                return new KetQuaThaoTacSach(
                    false,
                    "Không thể thêm sách khi tệp Sach.json hiện tại đang bị lỗi đọc hoặc sai định dạng.");
            }

            bool trungMa = _danhSachSach.Any(
                s => string.Equals(s.MaSach, sachChuanHoa.MaSach, StringComparison.OrdinalIgnoreCase));
            if (trungMa)
            {
                return new KetQuaThaoTacSach(
                    false,
                    $"Mã sách \"{sachChuanHoa.MaSach}\" đã tồn tại.",
                    nameof(Sach.MaSach));
            }

            List<Sach> danhSachMoi = _danhSachSach.ToList();
            danhSachMoi.Add(sachChuanHoa);

            if (!GhiDanhSachXuongTep(danhSachMoi, out string? loiGhi))
            {
                return new KetQuaThaoTacSach(false, loiGhi ?? "Không thể lưu dữ liệu sách.");
            }

            _danhSachSach.Add(sachChuanHoa);
            return new KetQuaThaoTacSach(true, "Thêm sách mới thành công.");
        }
    }

    /// <summary>
    /// Cập nhật thông tin sách theo mã sách ban đầu và lưu xuống tệp JSON.
    /// </summary>
    public KetQuaThaoTacSach CapNhat(string? maSachBanDau, Sach? sachMoi)
    {
        if (string.IsNullOrWhiteSpace(maSachBanDau))
        {
            return new KetQuaThaoTacSach(false, "Mã sách ban đầu không hợp lệ.", nameof(Sach.MaSach));
        }

        KetQuaThaoTacSach kiemTra = KiemTraDuLieuSach(sachMoi, out Sach sachChuanHoa);
        if (!kiemTra.ThanhCong)
        {
            return kiemTra;
        }

        string maGoc = maSachBanDau.Trim();
        lock (_khoaDongBo)
        {
            if (_duLieuDangLoi)
            {
                return new KetQuaThaoTacSach(
                    false,
                    "Không thể cập nhật sách khi tệp Sach.json hiện tại đang bị lỗi đọc hoặc sai định dạng.");
            }

            int viTri = _danhSachSach.FindIndex(
                s => string.Equals(s.MaSach, maGoc, StringComparison.OrdinalIgnoreCase));
            if (viTri < 0)
            {
                return new KetQuaThaoTacSach(false, $"Không tìm thấy sách có mã \"{maGoc}\".");
            }

            bool trungMaKhac = _danhSachSach.Where((_, index) => index != viTri).Any(
                s => string.Equals(s.MaSach, sachChuanHoa.MaSach, StringComparison.OrdinalIgnoreCase));
            if (trungMaKhac)
            {
                return new KetQuaThaoTacSach(
                    false,
                    $"Mã sách \"{sachChuanHoa.MaSach}\" đã được sử dụng cho sách khác.",
                    nameof(Sach.MaSach));
            }

            List<Sach> danhSachMoi = _danhSachSach.ToList();
            danhSachMoi[viTri] = sachChuanHoa;

            if (!GhiDanhSachXuongTep(danhSachMoi, out string? loiGhi))
            {
                return new KetQuaThaoTacSach(false, loiGhi ?? "Không thể lưu dữ liệu sách.");
            }

            _danhSachSach[viTri] = sachChuanHoa;
            return new KetQuaThaoTacSach(true, "Cập nhật thông tin sách thành công.");
        }
    }

    /// <summary>
    /// Xóa sách theo mã sách và lưu lại tệp JSON.
    /// </summary>
    public KetQuaThaoTacSach Xoa(string? maSach)
    {
        if (string.IsNullOrWhiteSpace(maSach))
        {
            return new KetQuaThaoTacSach(false, "Vui lòng chọn sách cần xóa.");
        }

        string maCanXoa = maSach.Trim();
        lock (_khoaDongBo)
        {
            if (_duLieuDangLoi)
            {
                return new KetQuaThaoTacSach(
                    false,
                    "Không thể xóa sách khi tệp Sach.json hiện tại đang bị lỗi đọc hoặc sai định dạng.");
            }

            int viTri = _danhSachSach.FindIndex(
                s => string.Equals(s.MaSach, maCanXoa, StringComparison.OrdinalIgnoreCase));
            if (viTri < 0)
            {
                return new KetQuaThaoTacSach(false, $"Không tìm thấy sách có mã \"{maCanXoa}\".");
            }

            List<Sach> danhSachMoi = _danhSachSach.ToList();
            danhSachMoi.RemoveAt(viTri);

            if (!GhiDanhSachXuongTep(danhSachMoi, out string? loiGhi))
            {
                return new KetQuaThaoTacSach(false, loiGhi ?? "Không thể lưu dữ liệu sách.");
            }

            _danhSachSach.RemoveAt(viTri);
            return new KetQuaThaoTacSach(true, "Xóa sách thành công.");
        }
    }

    private static KetQuaThaoTacSach KiemTraDuLieuSach(Sach? sach, out Sach sachChuanHoa)
    {
        if (sach is null)
        {
            sachChuanHoa = new Sach();
            return new KetQuaThaoTacSach(false, "Thông tin sách không được để trống.");
        }

        sachChuanHoa = ChuanHoaSach(sach);

        if (string.IsNullOrWhiteSpace(sachChuanHoa.MaSach))
        {
            return new KetQuaThaoTacSach(false, "Mã sách không được để trống.", nameof(Sach.MaSach));
        }

        if (string.IsNullOrWhiteSpace(sachChuanHoa.TenSach))
        {
            return new KetQuaThaoTacSach(false, "Tên sách không được để trống.", nameof(Sach.TenSach));
        }

        if (string.IsNullOrWhiteSpace(sachChuanHoa.TacGia))
        {
            return new KetQuaThaoTacSach(false, "Tác giả không được để trống.", nameof(Sach.TacGia));
        }

        int namToiDa = DateTime.Now.Year + 1;
        if (sachChuanHoa.NamXuatBan < NamXuatBanToiThieu || sachChuanHoa.NamXuatBan > namToiDa)
        {
            return new KetQuaThaoTacSach(
                false,
                $"Năm xuất bản phải từ {NamXuatBanToiThieu} đến {namToiDa}.",
                nameof(Sach.NamXuatBan));
        }

        if (sachChuanHoa.SoLuong < 0)
        {
            return new KetQuaThaoTacSach(false, "Số lượng không được âm.", nameof(Sach.SoLuong));
        }

        return new KetQuaThaoTacSach(true, string.Empty);
    }

    private static Sach ChuanHoaSach(Sach sach)
    {
        return new Sach
        {
            MaSach = (sach.MaSach ?? string.Empty).Trim(),
            TenSach = (sach.TenSach ?? string.Empty).Trim(),
            TacGia = (sach.TacGia ?? string.Empty).Trim(),
            TheLoai = (sach.TheLoai ?? string.Empty).Trim(),
            NhaXuatBan = (sach.NhaXuatBan ?? string.Empty).Trim(),
            NamXuatBan = sach.NamXuatBan,
            SoLuong = sach.SoLuong,
            ViTriLuuTru = (sach.ViTriLuuTru ?? string.Empty).Trim(),
            MoTa = (sach.MoTa ?? string.Empty).Trim(),
            AnhBiaBase64 = sach.AnhBiaBase64 ?? string.Empty
        };
    }

    private bool GhiDanhSachXuongTep(List<Sach> danhSach, out string? thongBaoLoi)
    {
        string? tepTam = null;
        try
        {
            string? thuMuc = Path.GetDirectoryName(_duongDanTepSach);
            if (!string.IsNullOrEmpty(thuMuc))
            {
                Directory.CreateDirectory(thuMuc);
            }

            string json = JsonSerializer.Serialize(danhSach, SachJsonContext.Default.ListSach);
            tepTam = Path.Combine(
                thuMuc ?? string.Empty,
                $"{Path.GetFileName(_duongDanTepSach)}.{Guid.NewGuid():N}.tmp");

            File.WriteAllText(tepTam, json, Utf8KhongBom);
            File.Move(tepTam, _duongDanTepSach, overwrite: true);

            thongBaoLoi = null;
            return true;
        }
        catch (Exception ex) when (ex is IOException
            or UnauthorizedAccessException
            or NotSupportedException
            or ArgumentException
            or SecurityException
            or JsonException)
        {
            thongBaoLoi = $"Không thể lưu dữ liệu sách xuống tệp: {ex.Message}";
            return false;
        }
        finally
        {
            if (tepTam is not null && File.Exists(tepTam))
            {
                try
                {
                    File.Delete(tepTam);
                }
                catch
                {
                    // Bỏ qua lỗi dọn tệp tạm nếu quá trình ghi gặp sự cố
                }
            }
        }
    }

    private static List<Sach> TaoDanhSachMau()
    {
        return new List<Sach>
        {
            new(
                "S001",
                "Lập trình C# cơ bản",
                "Nguyễn Văn A",
                "Công nghệ thông tin",
                "NXB Giáo Dục",
                2023,
                12,
                "Kệ A1",
                "Tài liệu hướng dẫn ngôn ngữ lập trình C# và .NET từ cơ bản đến ứng dụng thực tế."),
            new(
                "S002",
                "Đắc Nhân Tâm",
                "Dale Carnegie",
                "Kỹ năng sống",
                "NXB Trẻ",
                2021,
                8,
                "Kệ B2",
                "Nghệ thuật thu phục lòng người và kỹ năng giao tiếp ứng xử hiệu quả."),
            new(
                "S003",
                "Cấu trúc dữ liệu và giải thuật",
                "Trần Minh Tuấn",
                "Khoa học máy tính",
                "NXB Đại Học Quốc Gia",
                2022,
                10,
                "Kệ A2",
                "Trình bày các cấu trúc dữ liệu nền tảng và kỹ thuật phân tích thuật toán."),
            new(
                "S004",
                "Dế Mèn Phiêu Lưu Ký",
                "Tô Hoài",
                "Văn học thiếu nhi",
                "NXB Kim Đồng",
                2020,
                15,
                "Kệ C1",
                "Tác phẩm văn học kinh điển dành cho thiếu nhi Việt Nam."),
            new(
                "S005",
                "Thiết kế phần mềm hướng đối tượng",
                "Lê Hoàng Nam",
                "Công nghệ thông tin",
                "NXB Khoa Học và Kỹ Thuật",
                2024,
                6,
                "Kệ A3",
                "Nguyên lý thiết kế cấu phần, đóng gói và kiến trúc phần mềm dễ bảo trì.")
        };
    }
}
