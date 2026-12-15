using System.Collections.Concurrent;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CauPhanTaiKhoan;

/// <summary>
/// Dịch vụ quản lý đăng ký và đăng nhập tài khoản, lưu trữ dữ liệu bằng tệp JSON.
/// </summary>
public class DichVuTaiKhoan : ITaiKhoan
{
    private const int DoDaiTenDangNhapToiThieu = 3;
    private const int DoDaiTenDangNhapToiDa = 30;
    private const int DoDaiMatKhauToiThieu = 6;
    private const int DoDaiMatKhauToiDa = 128;
    private const int SoVongLapPbkdf2 = 100_000;
    private const int KichThuocSalt = 16;
    private const int KichThuocHash = 32;
    private const string ThongBaoDangNhapThatBai = "Tên đăng nhập hoặc mật khẩu chưa đúng.";

    private static readonly ConcurrentDictionary<string, object> KhoaTheoTep = new(StringComparer.OrdinalIgnoreCase);
    private static readonly UTF8Encoding Utf8KhongBom = new(encoderShouldEmitUTF8Identifier: false);

    private readonly string _duongDanTep;
    private readonly object _khoaDongBo;

    /// <summary>
    /// Khởi tạo dịch vụ tài khoản với đường dẫn tệp JSON lưu trữ.
    /// </summary>
    /// <param name="duongDanTep">Đường dẫn tệp JSON dùng để đọc và lưu danh sách tài khoản.</param>
    /// <exception cref="ArgumentException">Ném ra khi đường dẫn tệp trống hoặc không hợp lệ.</exception>
    public DichVuTaiKhoan(string duongDanTep)
    {
        if (string.IsNullOrWhiteSpace(duongDanTep))
        {
            throw new ArgumentException("Đường dẫn tệp dữ liệu tài khoản không được để trống.", nameof(duongDanTep));
        }

        _duongDanTep = Path.GetFullPath(duongDanTep.Trim());
        _khoaDongBo = KhoaTheoTep.GetOrAdd(_duongDanTep, static _ => new object());
    }

    /// <inheritdoc />
    public KetQuaTaiKhoan DangKy(string tenDangNhap, string matKhau, string xacNhan)
    {
        string? loiHopLe = KiemTraDuLieuDangKy(tenDangNhap, matKhau, xacNhan, out string tenChuanHoa);
        if (loiHopLe is not null)
        {
            return new KetQuaTaiKhoan(false, loiHopLe);
        }

        lock (_khoaDongBo)
        {
            List<BanGhiTaiKhoan>? danhSach = DocDanhSachTaiKhoan(out string? thongBaoLoi);
            if (danhSach is null)
            {
                return new KetQuaTaiKhoan(false, thongBaoLoi ?? "Không thể đọc dữ liệu tài khoản.");
            }

            bool daTonTai = danhSach.Any(
                tk => string.Equals(tk.TenDangNhap, tenChuanHoa, StringComparison.OrdinalIgnoreCase));
            if (daTonTai)
            {
                return new KetQuaTaiKhoan(false, "Tên đăng nhập đã tồn tại.");
            }

            BanGhiTaiKhoan taiKhoanMoi = TaoBanGhiTaiKhoan(tenChuanHoa, matKhau);
            danhSach.Add(taiKhoanMoi);

            if (!LuuDanhSachTaiKhoan(danhSach, out string? loiLuu))
            {
                return new KetQuaTaiKhoan(false, loiLuu ?? "Không thể lưu dữ liệu tài khoản.");
            }
        }

        return new KetQuaTaiKhoan(true, "Đăng ký tài khoản thành công.");
    }

    /// <inheritdoc />
    public KetQuaTaiKhoan DangNhap(string tenDangNhap, string matKhau)
    {
        string tenChuanHoa = (tenDangNhap ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(tenChuanHoa) || string.IsNullOrEmpty(matKhau))
        {
            return new KetQuaTaiKhoan(false, ThongBaoDangNhapThatBai);
        }

        List<BanGhiTaiKhoan>? danhSach;
        lock (_khoaDongBo)
        {
            danhSach = DocDanhSachTaiKhoan(out string? thongBaoLoi);
            if (danhSach is null)
            {
                return new KetQuaTaiKhoan(false, thongBaoLoi ?? "Không thể đọc dữ liệu tài khoản.");
            }
        }

        BanGhiTaiKhoan? taiKhoan = danhSach.FirstOrDefault(
            tk => string.Equals(tk.TenDangNhap, tenChuanHoa, StringComparison.OrdinalIgnoreCase));

        if (taiKhoan is null || !XacMinhMatKhau(matKhau, taiKhoan))
        {
            return new KetQuaTaiKhoan(false, ThongBaoDangNhapThatBai);
        }

        return new KetQuaTaiKhoan(true, "Đăng nhập thành công.");
    }

    private static string? KiemTraDuLieuDangKy(
        string? tenDangNhap,
        string? matKhau,
        string? xacNhan,
        out string tenChuanHoa)
    {
        tenChuanHoa = (tenDangNhap ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(tenChuanHoa))
        {
            return "Tên đăng nhập không được để trống.";
        }

        if (tenChuanHoa.Length < DoDaiTenDangNhapToiThieu || tenChuanHoa.Length > DoDaiTenDangNhapToiDa)
        {
            return $"Tên đăng nhập phải có độ dài từ {DoDaiTenDangNhapToiThieu} đến {DoDaiTenDangNhapToiDa} ký tự.";
        }

        if (!LaTenDangNhapHopLe(tenChuanHoa))
        {
            return "Tên đăng nhập chỉ được chứa chữ cái không dấu, chữ số và dấu gạch dưới.";
        }

        if (string.IsNullOrEmpty(matKhau))
        {
            return "Mật khẩu không được để trống.";
        }

        if (string.IsNullOrWhiteSpace(matKhau))
        {
            return "Mật khẩu không được chỉ chứa khoảng trắng.";
        }

        if (matKhau.Length < DoDaiMatKhauToiThieu || matKhau.Length > DoDaiMatKhauToiDa)
        {
            return $"Mật khẩu phải có độ dài từ {DoDaiMatKhauToiThieu} đến {DoDaiMatKhauToiDa} ký tự.";
        }

        if (xacNhan is null || !string.Equals(matKhau, xacNhan, StringComparison.Ordinal))
        {
            return "Mật khẩu xác nhận không khớp.";
        }

        return null;
    }

    private static bool LaTenDangNhapHopLe(string tenDangNhap)
    {
        foreach (char kyTu in tenDangNhap)
        {
            if (!char.IsAsciiLetterOrDigit(kyTu) && kyTu != '_')
            {
                return false;
            }
        }

        return true;
    }

    private static BanGhiTaiKhoan TaoBanGhiTaiKhoan(string tenDangNhap, string matKhau)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(KichThuocSalt);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            matKhau,
            salt,
            SoVongLapPbkdf2,
            HashAlgorithmName.SHA256,
            KichThuocHash);

        return new BanGhiTaiKhoan
        {
            TenDangNhap = tenDangNhap,
            Salt = Convert.ToBase64String(salt),
            Hash = Convert.ToBase64String(hash)
        };
    }

    private static bool XacMinhMatKhau(string matKhau, BanGhiTaiKhoan taiKhoan)
    {
        if (string.IsNullOrEmpty(taiKhoan.Salt) || string.IsNullOrEmpty(taiKhoan.Hash))
        {
            return false;
        }

        Span<byte> salt = stackalloc byte[KichThuocSalt];
        Span<byte> hashLuu = stackalloc byte[KichThuocHash];
        if (!Convert.TryFromBase64String(taiKhoan.Salt, salt, out int saltLength) || saltLength != KichThuocSalt)
        {
            return false;
        }

        if (!Convert.TryFromBase64String(taiKhoan.Hash, hashLuu, out int hashLength) || hashLength != KichThuocHash)
        {
            return false;
        }

        Span<byte> hashTinhToan = stackalloc byte[KichThuocHash];
        Rfc2898DeriveBytes.Pbkdf2(
            matKhau.AsSpan(),
            salt,
            hashTinhToan,
            SoVongLapPbkdf2,
            HashAlgorithmName.SHA256);

        return CryptographicOperations.FixedTimeEquals(hashTinhToan, hashLuu);
    }

    private List<BanGhiTaiKhoan>? DocDanhSachTaiKhoan(out string? thongBaoLoi)
    {
        try
        {
            if (!File.Exists(_duongDanTep))
            {
                thongBaoLoi = null;
                return new List<BanGhiTaiKhoan>();
            }

            string noiDung = File.ReadAllText(_duongDanTep, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(noiDung))
            {
                thongBaoLoi = null;
                return new List<BanGhiTaiKhoan>();
            }

            List<BanGhiTaiKhoan>? danhSach = JsonSerializer.Deserialize(
                noiDung,
                TaiKhoanJsonContext.Default.ListBanGhiTaiKhoan);
            thongBaoLoi = null;
            return danhSach?
                .Where(tk => tk is not null)
                .ToList()
                ?? new List<BanGhiTaiKhoan>();
        }
        catch (JsonException)
        {
            thongBaoLoi = "Dữ liệu tệp tài khoản không đúng định dạng JSON.";
            return null;
        }
        catch (Exception ex) when (ex is IOException
            or UnauthorizedAccessException
            or NotSupportedException
            or ArgumentException
            or SecurityException)
        {
            thongBaoLoi = $"Không thể đọc dữ liệu tài khoản: {ex.Message}";
            return null;
        }
    }

    private bool LuuDanhSachTaiKhoan(List<BanGhiTaiKhoan> danhSach, out string? thongBaoLoi)
    {
        string? tepTam = null;
        try
        {
            string? thuMuc = Path.GetDirectoryName(_duongDanTep);
            if (!string.IsNullOrEmpty(thuMuc))
            {
                Directory.CreateDirectory(thuMuc);
            }

            string json = JsonSerializer.Serialize(
                danhSach,
                TaiKhoanJsonContext.Default.ListBanGhiTaiKhoan);
            tepTam = Path.Combine(
                thuMuc ?? string.Empty,
                $"{Path.GetFileName(_duongDanTep)}.{Guid.NewGuid():N}.tmp");

            File.WriteAllText(tepTam, json, Utf8KhongBom);
            File.Move(tepTam, _duongDanTep, overwrite: true);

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
            thongBaoLoi = $"Không thể lưu dữ liệu tài khoản: {ex.Message}";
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
                    // Bỏ qua lỗi khi xóa tệp tạm sau thao tác ghi
                }
            }
        }
    }
}

internal sealed class BanGhiTaiKhoan
{
    public string TenDangNhap { get; set; } = string.Empty;
    public string Salt { get; set; } = string.Empty;
    public string Hash { get; set; } = string.Empty;
}

[JsonSourceGenerationOptions(WriteIndented = true, PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(List<BanGhiTaiKhoan>))]
internal partial class TaiKhoanJsonContext : JsonSerializerContext
{
}
