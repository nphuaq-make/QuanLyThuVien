using System.Globalization;
using System.Text;

namespace CauPhanTimKiemSach;

/// <summary>
/// Dịch vụ tìm kiếm và lọc danh sách sách hỗ trợ tiếng Việt có dấu, không dấu và nhiều từ khóa.
/// </summary>
public class DichVuTimKiemSach : ITimKiemSach
{
    /// <inheritdoc />
    public IReadOnlyList<Sach> TimKiem(IEnumerable<Sach> danhSach, string tuKhoa)
    {
        if (danhSach is null)
        {
            return Array.Empty<Sach>();
        }

        string[] cacTuKhoa = TachVaChuanHoaTuKhoa(tuKhoa);
        if (cacTuKhoa.Length == 0)
        {
            // Từ khóa rỗng hoặc chỉ chứa khoảng trắng: trả về toàn bộ sách hợp lệ trong một bản sao chỉ đọc
            return LayTatCaSachHopLe(danhSach);
        }

        var ketQua = new List<Sach>();
        foreach (Sach? sach in danhSach)
        {
            if (sach is null)
            {
                continue;
            }

            string thongTinSach = TaoChuoiTimKiem(sach);
            if (KhopTatCaTuKhoa(thongTinSach, cacTuKhoa))
            {
                ketQua.Add(sach);
            }
        }

        return ketQua.AsReadOnly();
    }

    private static IReadOnlyList<Sach> LayTatCaSachHopLe(IEnumerable<Sach> danhSach)
    {
        var ketQua = new List<Sach>();
        foreach (Sach? sach in danhSach)
        {
            if (sach is not null)
            {
                ketQua.Add(sach);
            }
        }

        return ketQua.AsReadOnly();
    }

    private static string[] TachVaChuanHoaTuKhoa(string? tuKhoa)
    {
        if (string.IsNullOrWhiteSpace(tuKhoa))
        {
            return Array.Empty<string>();
        }

        // Tách theo mọi ký tự khoảng trắng trước khi chuẩn hóa từng từ
        string[] cacPhan = tuKhoa.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var cacTuChuanHoa = new List<string>(cacPhan.Length);

        foreach (string phan in cacPhan)
        {
            string tuDaChuanHoa = ChuanHoaTiengViet(phan);
            if (!string.IsNullOrEmpty(tuDaChuanHoa))
            {
                cacTuChuanHoa.Add(tuDaChuanHoa);
            }
        }

        return cacTuChuanHoa.ToArray();
    }

    private static string TaoChuoiTimKiem(Sach sach)
    {
        // Chỉ ghép 6 trường được phép tìm kiếm, ngăn cách bằng khoảng trắng để tránh ghép nhầm ranh giới giữa các trường
        string thongTinGop = string.Concat(
            sach.MaSach ?? string.Empty, " ",
            sach.TenSach ?? string.Empty, " ",
            sach.TacGia ?? string.Empty, " ",
            sach.TheLoai ?? string.Empty, " ",
            sach.NhaXuatBan ?? string.Empty, " ",
            sach.NamXuatBan.ToString(CultureInfo.InvariantCulture));

        return ChuanHoaTiengViet(thongTinGop);
    }

    private static bool KhopTatCaTuKhoa(string thongTinSach, string[] cacTuKhoa)
    {
        foreach (string tu in cacTuKhoa)
        {
            if (!thongTinSach.Contains(tu, StringComparison.Ordinal))
            {
                return false;
            }
        }

        return true;
    }

    private static string ChuanHoaTiengViet(string? chuoi)
    {
        if (string.IsNullOrEmpty(chuoi))
        {
            return string.Empty;
        }

        // Phân rã chuỗi Unicode (FormD) để tách chữ cái gốc khỏi các dấu tổ hợp (cả dựng sẵn lẫn tổ hợp)
        string chuoiPhanRa = chuoi.Normalize(NormalizationForm.FormD);
        var ketQua = new StringBuilder(chuoiPhanRa.Length);

        foreach (char kyTu in chuoiPhanRa)
        {
            // Bỏ qua dấu thanh và dấu phụ tổ hợp
            if (CharUnicodeInfo.GetUnicodeCategory(kyTu) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            // Chữ Đ/đ không phân rã qua FormD nên cần chuyển đổi tường minh sang d
            char kyTuChuanHoa = kyTu switch
            {
                'đ' or 'Đ' => 'd',
                _ => char.ToLowerInvariant(kyTu)
            };

            ketQua.Append(kyTuChuanHoa);
        }

        // Đưa chuỗi kết quả về dạng FormC chuẩn hóa trước khi so khớp
        return ketQua.ToString().Normalize(NormalizationForm.FormC);
    }
}
