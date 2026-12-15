# Ứng dụng Quản lý Thư viện Sách

## 1. Giới thiệu

- **Tên ứng dụng:** Quản lý Thư viện Sách (`UngDungQuanLyThuVien`)
- **Mục đích:** Hỗ trợ quản lý tài khoản thủ thư/người dùng và quản lý kho sách thư viện (thêm, sửa, xóa, xem chi tiết ảnh bìa và tìm kiếm tiếng Việt có dấu/không dấu).
- **Công nghệ sử dụng:** C#, .NET 10, Windows Forms (`net10.0-windows`), `System.Text.Json`, mã hóa mật khẩu `PBKDF2-SHA256`.
- **Mô hình kiến trúc:** Gồm 3 project tách biệt theo hướng lập trình dựa trên cấu phần (Component-Based Programming):
  1. `CauPhanTaiKhoan` (Class Library `.NET 10`)
  2. `CauPhanTimKiemSach` (Class Library `.NET 10`)
  3. `UngDungQuanLyThuVien` (Windows Forms App `.NET 10`)

---

## 2. Cấu trúc hệ thống

```text
QuanLyThuVien/
├── QuanLyThuVien.slnx
├── TaoUngDung.cmd                    # Script build Release và đóng gói tự động
├── README.md
├── CauPhanTaiKhoan/                  # Project DLL quản lý tài khoản
├── CauPhanTimKiemSach/               # Project DLL tìm kiếm sách
├── CauPhanDaDongGoi/                 # Thư mục chứa 2 DLL đã build Release
└── UngDungQuanLyThuVien/
    ├── UngDungQuanLyThuVien.csproj   # Tham chiếu DLL qua <Reference> + <HintPath>
    ├── Program.cs                    # Khởi tạo dịch vụ và ApplicationContext
    ├── Forms/                        # DangNhapForm, DangKyForm, TrangChuForm, ThemSuaSachForm
    ├── Services/                     # DieuPhoiUngDung, KhoSach
    ├── Helpers/                      # DuongDanDuLieu, XuLyAnhBia
    ├── ThuVien/                      # Bản sao 2 DLL cho quá trình biên dịch ứng dụng
    ├── MoUngDung.cmd                 # Script kiểm tra runtime và mở ứng dụng
    └── ChayThu/                      # Gói triển khai hoàn chỉnh để chạy độc lập
```

### Cách các cấu phần giao tiếp
- **DLL tài khoản (`CauPhanTaiKhoan.dll`)**: cung cấp interface `ITaiKhoan`, lớp kết quả `KetQuaTaiKhoan` và dịch vụ `DichVuTaiKhoan` (xác thực dữ liệu đăng ký, băm PBKDF2-SHA256 100.000 vòng lặp với salt 16 byte, đọc/ghi `TaiKhoan.json`). Không chứa Windows Forms hay giao diện.
- **DLL tìm kiếm sách (`CauPhanTimKiemSach.dll`)**: cung cấp DTO `Sach`, interface `ITimKiemSach` và dịch vụ `DichVuTimKiemSach` (tìm kiếm nhiều từ khóa trên 6 trường, chuẩn hóa tiếng Việt `NormalizationForm.FormD`, chuyển `đ/Đ -> d`). Không chứa Windows Forms hay I/O JSON.
- **Ứng dụng chính (`UngDungQuanLyThuVien`)**: tham chiếu hai DLL thông qua `<Reference>` và `<HintPath>ThuVien/...</HintPath>` (`<Private>true</Private>`), khởi tạo `ITaiKhoan` và `ITimKiemSach` một lần ở `Program.cs` rồi truyền vào `DieuPhoiUngDung`, `KhoSach` và các Form.

---

## 3. Yêu cầu môi trường

- **Máy lập trình / build ứng dụng:**
  - Hệ điều hành: Windows.
  - Công cụ: **.NET 10 SDK** (tải tại [https://dotnet.microsoft.com/download/dotnet/10.0](https://dotnet.microsoft.com/download/dotnet/10.0)).
- **Máy sử dụng (chỉ chạy ứng dụng):**
  - Hệ điều hành: Windows.
  - Runtime: **.NET 10 Windows Desktop Runtime** (`Microsoft.WindowsDesktop.App 10.x`).
  - **Không** cần cài Visual Studio và **không** cần cài .NET SDK trên máy người dùng cuối.

---

## 4. Cách build

Chạy tệp `TaoUngDung.cmd` tại thư mục gốc Solution:

```cmd
TaoUngDung.cmd
```

Script sẽ tự động:
1. Kiểm tra Windows, công cụ `dotnet`, .NET 10 SDK và các tệp `.csproj`.
2. Build `CauPhanTaiKhoan` và `CauPhanTimKiemSach` ở cấu hình `Release`.
3. Sao chép hai DLL vào `CauPhanDaDongGoi\` và `UngDungQuanLyThuVien\ThuVien\`.
4. Build `UngDungQuanLyThuVien` ở cấu hình `Release`.
5. Đóng gói toàn bộ file thực thi, DLL và tệp cấu hình runtime vào `UngDungQuanLyThuVien\ChayThu\`.

---

## 5. Cách chạy

- **Cách 1 (khuyến nghị):** Double-click hoặc chạy `UngDungQuanLyThuVien\MoUngDung.cmd`.
  - Nếu chưa có gói `ChayThu`, script sẽ tự động gọi `TaoUngDung.cmd` để build và đóng gói.
  - Kiểm tra sự tồn tại của `.NET 10 Windows Desktop Runtime` trước khi chạy và tránh mở trùng nhiều tiến trình.
- **Cách 2:** Chạy trực tiếp `UngDungQuanLyThuVien\ChayThu\UngDungQuanLyThuVien.exe` sau khi đã đóng gói.

---

## 6. Dữ liệu

Toàn bộ dữ liệu người dùng được lưu tách biệt khỏi mã nguồn và thư mục đóng gói, tại:

```text
%LOCALAPPDATA%\DemoQuanLyThuVien
```

Ví dụ: `C:\Users\<TenNguoiDung>\AppData\Local\DemoQuanLyThuVien`

Các tệp dữ liệu:
- `TaiKhoan.json`: lưu danh sách tài khoản (tên đăng nhập, `Salt` Base64, `Hash` Base64 — tuyệt đối không lưu mật khẩu văn bản rõ).
- `Sach.json`: lưu danh sách sách và chuỗi ảnh bìa PNG Base64. Khi chạy lần đầu mà chưa có `Sach.json`, ứng dụng tự khởi tạo 5 cuốn sách mẫu; nếu tệp đã tồn tại với mảng rỗng `[]`, ứng dụng giữ nguyên danh sách rỗng.
- **Dùng chung dữ liệu sách:** mọi tài khoản đăng nhập trên cùng máy đều đọc và cập nhật chung tệp `Sach.json`; thao tác đăng xuất không xóa dữ liệu sách.

---

## 7. Cách chuyển sang máy khác

1. Chạy `TaoUngDung.cmd` trên máy build.
2. Sao chép toàn bộ thư mục `UngDungQuanLyThuVien\ChayThu` sang máy đích (không cần mang theo source code).
3. Đảm bảo thư mục đích có đủ các tệp:
   - `UngDungQuanLyThuVien.exe`
   - `UngDungQuanLyThuVien.dll`
   - `UngDungQuanLyThuVien.runtimeconfig.json`
   - `UngDungQuanLyThuVien.deps.json`
   - `CauPhanTaiKhoan.dll`
   - `CauPhanTimKiemSach.dll`
4. Trên máy đích, cài **.NET 10 Windows Desktop Runtime** nếu chưa có.
5. Chạy `UngDungQuanLyThuVien.exe` trực tiếp trong thư mục vừa sao chép.

---

## 8. Các chức năng

- **Đăng ký tài khoản:** kiểm tra tên đăng nhập 3–30 ký tự (`a-z`, `A-Z`, `0-9`, `_`), không trùng (không phân biệt hoa/thường), mật khẩu 6–128 ký tự, xác nhận khớp; tự động điền tên đăng nhập về màn hình đăng nhập khi thành công.
- **Đăng nhập / Đăng xuất:** hỗ trợ phím `Enter`, ẩn/hiện mật khẩu, không phân biệt hoa/thường tên đăng nhập, bảo vệ phiên làm việc và quay lại đăng nhập sạch khi đăng xuất.
- **Thêm sách:** nhập đầy đủ thông tin sách, kiểm tra trường bắt buộc (`Mã sách`, `Tên sách`, `Tác giả`), mã sách duy nhất, năm xuất bản hợp lệ và số lượng không âm; lưu ngay vào `Sach.json`.
- **Sửa sách:** chỉnh sửa thông tin theo mã sách ban đầu, giữ nguyên ảnh bìa cũ nếu không chọn ảnh mới.
- **Xóa sách:** yêu cầu chọn dòng trên bảng, hiển thị hộp thoại xác nhận Có/Không, xóa khỏi `Sach.json` và dọn sạch thông tin chi tiết cùng ảnh bìa đang hiển thị.
- **Tìm kiếm sách:** nhập từ khóa có dấu hoặc không dấu, chữ `đ/Đ`, nhiều từ khóa ở bất kỳ thứ tự nào trên 6 trường (`Mã sách`, `Tên sách`, `Tác giả`, `Thể loại`, `Nhà xuất bản`, `Năm xuất bản`), nhấn nút `Tìm kiếm` hoặc `Enter`; nhấn `Hiện tất cả` để xem toàn bộ.
- **Quản lý ảnh bìa:** chọn ảnh JPG, JPEG, PNG hoặc BMP (tối đa 10 MB, kiểm tra định dạng ảnh thực tế), tự động thu nhỏ cạnh dài nhất về tối đa 800 px giữ nguyên tỷ lệ, lưu dạng PNG Base64 và giải phóng khóa tệp gốc ngay sau khi xử lý.

---

## 9. Xử lý lỗi thường gặp

- **Thiếu .NET 10 Windows Desktop Runtime:**
  - Biểu hiện: `MoUngDung.cmd` báo thiếu `Microsoft.WindowsDesktop.App 10.x` hoặc EXE không khởi chạy được.
  - Cách khắc phục: Tải và cài **Windows Desktop Runtime 10.0** đúng kiến trúc hệ thống (x64) từ trang chính thức của Microsoft.
- **Không tìm thấy DLL (`CauPhanTaiKhoan.dll` hoặc `CauPhanTimKiemSach.dll`):**
  - Biểu hiện: Lỗi thiếu assembly khi chạy EXE hoặc build ứng dụng.
  - Cách khắc phục: Không chỉ sao chép riêng file `.exe`; hãy chạy lại `TaoUngDung.cmd` và sao chép trọn bộ thư mục `ChayThu`.
- **Không ghi được tệp JSON (`TaiKhoan.json` hoặc `Sach.json`):**
  - Biểu hiện: Thông báo lỗi ghi tệp và thao tác không lưu thành công.
  - Cách khắc phục: Kiểm tra quyền ghi vào `%LOCALAPPDATA%\DemoQuanLyThuVien` hoặc kiểm tra xem tệp có đang bị đặt thuộc tính Read-Only hay bị khóa bởi tiến trình khác không.
- **Tệp JSON bị lỗi định dạng:**
  - Biểu hiện: Ứng dụng thông báo tệp JSON không đúng định dạng và giữ nguyên nội dung cũ trên đĩa (không ghi đè).
  - Cách khắc phục: Mở tệp trong `%LOCALAPPDATA%\DemoQuanLyThuVien` để sửa lại cú pháp JSON hợp lệ hoặc sao lưu rồi tạo lại tệp mới.
- **Ảnh bìa không hợp lệ:**
  - Biểu hiện: Hệ thống từ chối ảnh khi chọn tệp.
  - Cách khắc phục: Đảm bảo tệp là ảnh JPG, JPEG, PNG hoặc BMP thật (không phải tệp định dạng khác đổi đuôi) và có dung lượng không vượt quá 10 MB.
