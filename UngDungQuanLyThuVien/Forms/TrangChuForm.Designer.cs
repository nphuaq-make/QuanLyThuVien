namespace UngDungQuanLyThuVien.Forms;

partial class TrangChuForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle headerStyle = new();
        DataGridViewCellStyle cellStyle = new();
        DataGridViewCellStyle altCellStyle = new();

        pnlThanhTieuDe = new Panel();
        pnlTieuDeTrai = new Panel();
        lblTenUngDung = new Label();
        lblPhuDe = new Label();
        flpNguoiDung = new FlowLayoutPanel();
        btnDangXuat = new Button();
        lblNguoiDung = new Label();
        pnlDuongKeTieuDe = new Panel();
        pnlNoiDungChinh = new Panel();
        pnlDanhSachSach = new Panel();
        lblTieuDeDanhSach = new Label();
        tlpThanhTimKiem = new TableLayoutPanel();
        txtTimKiem = new TextBox();
        btnTimKiem = new Button();
        btnHienTatCa = new Button();
        lblTrangThaiDanhSach = new Label();
        dgvSach = new DataGridView();
        colMaSach = new DataGridViewTextBoxColumn();
        colTenSach = new DataGridViewTextBoxColumn();
        colTacGia = new DataGridViewTextBoxColumn();
        colTheLoai = new DataGridViewTextBoxColumn();
        colNhaXuatBan = new DataGridViewTextBoxColumn();
        colNamXuatBan = new DataGridViewTextBoxColumn();
        colSoLuong = new DataGridViewTextBoxColumn();
        pnlKhoangCachGiua = new Panel();
        pnlChiTietSach = new Panel();
        lblTieuDeChiTiet = new Label();
        pnlAnhBia = new Panel();
        picAnhBia = new PictureBox();
        tlpThongTinChiTiet = new TableLayoutPanel();
        lblNhanMaSach = new Label();
        lblGiaTriMaSach = new Label();
        lblNhanTenSach = new Label();
        lblGiaTriTenSach = new Label();
        lblNhanTacGia = new Label();
        lblGiaTriTacGia = new Label();
        lblNhanTheLoai = new Label();
        lblGiaTriTheLoai = new Label();
        lblNhanNhaXuatBan = new Label();
        lblGiaTriNhaXuatBan = new Label();
        lblNhanNamXuatBan = new Label();
        lblGiaTriNamXuatBan = new Label();
        lblNhanSoLuong = new Label();
        lblGiaTriSoLuong = new Label();
        lblNhanViTri = new Label();
        lblGiaTriViTri = new Label();
        lblNhanMoTa = new Label();
        txtGiaTriMoTa = new TextBox();
        tlpThaoTac = new TableLayoutPanel();
        btnThemSach = new Button();
        btnSuaSach = new Button();
        btnXoaSach = new Button();
        _nguonDuLieuSach = new BindingSource(components);

        pnlThanhTieuDe.SuspendLayout();
        pnlTieuDeTrai.SuspendLayout();
        flpNguoiDung.SuspendLayout();
        pnlNoiDungChinh.SuspendLayout();
        pnlDanhSachSach.SuspendLayout();
        tlpThanhTimKiem.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSach).BeginInit();
        pnlChiTietSach.SuspendLayout();
        pnlAnhBia.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picAnhBia).BeginInit();
        tlpThongTinChiTiet.SuspendLayout();
        tlpThaoTac.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_nguonDuLieuSach).BeginInit();
        SuspendLayout();

        // 
        // pnlThanhTieuDe
        // 
        pnlThanhTieuDe.BackColor = Color.White;
        pnlThanhTieuDe.Controls.Add(pnlTieuDeTrai);
        pnlThanhTieuDe.Controls.Add(flpNguoiDung);
        pnlThanhTieuDe.Dock = DockStyle.Top;
        pnlThanhTieuDe.Name = "pnlThanhTieuDe";
        pnlThanhTieuDe.Padding = new Padding(20, 10, 20, 10);
        pnlThanhTieuDe.Size = new Size(1180, 68);
        pnlThanhTieuDe.TabIndex = 0;

        // 
        // pnlTieuDeTrai
        // 
        pnlTieuDeTrai.Controls.Add(lblTenUngDung);
        pnlTieuDeTrai.Controls.Add(lblPhuDe);
        pnlTieuDeTrai.Dock = DockStyle.Left;
        pnlTieuDeTrai.Name = "pnlTieuDeTrai";
        pnlTieuDeTrai.Size = new Size(440, 48);
        pnlTieuDeTrai.TabIndex = 0;

        // 
        // lblTenUngDung
        // 
        lblTenUngDung.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTenUngDung.ForeColor = Color.FromArgb(31, 78, 121);
        lblTenUngDung.Location = new Point(0, 0);
        lblTenUngDung.Name = "lblTenUngDung";
        lblTenUngDung.Size = new Size(440, 28);
        lblTenUngDung.TabIndex = 0;
        lblTenUngDung.Text = "QUẢN LÝ THƯ VIỆN";

        // 
        // lblPhuDe
        // 
        lblPhuDe.Font = new Font("Segoe UI", 9F);
        lblPhuDe.ForeColor = Color.FromArgb(100, 116, 139);
        lblPhuDe.Location = new Point(0, 28);
        lblPhuDe.Name = "lblPhuDe";
        lblPhuDe.Size = new Size(440, 20);
        lblPhuDe.TabIndex = 1;
        lblPhuDe.Text = "Hệ thống quản lý và tra cứu sách thư viện";

        // 
        // flpNguoiDung
        // 
        flpNguoiDung.AutoSize = true;
        flpNguoiDung.Controls.Add(btnDangXuat);
        flpNguoiDung.Controls.Add(lblNguoiDung);
        flpNguoiDung.Dock = DockStyle.Right;
        flpNguoiDung.FlowDirection = FlowDirection.RightToLeft;
        flpNguoiDung.Name = "flpNguoiDung";
        flpNguoiDung.Padding = new Padding(0, 6, 0, 0);
        flpNguoiDung.Size = new Size(280, 48);
        flpNguoiDung.TabIndex = 1;
        flpNguoiDung.WrapContents = false;

        // 
        // btnDangXuat
        // 
        btnDangXuat.BackColor = Color.FromArgb(248, 250, 252);
        btnDangXuat.Cursor = Cursors.Hand;
        btnDangXuat.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnDangXuat.FlatStyle = FlatStyle.Flat;
        btnDangXuat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDangXuat.ForeColor = Color.FromArgb(185, 28, 28);
        btnDangXuat.Margin = new Padding(14, 0, 0, 0);
        btnDangXuat.Name = "btnDangXuat";
        btnDangXuat.Size = new Size(108, 34);
        btnDangXuat.TabIndex = 1;
        btnDangXuat.Text = "Đăng xuất";
        btnDangXuat.UseVisualStyleBackColor = false;
        btnDangXuat.Click += btnDangXuat_Click;

        // 
        // lblNguoiDung
        // 
        lblNguoiDung.AutoSize = true;
        lblNguoiDung.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblNguoiDung.ForeColor = Color.FromArgb(30, 41, 59);
        lblNguoiDung.Margin = new Padding(0, 8, 0, 0);
        lblNguoiDung.Name = "lblNguoiDung";
        lblNguoiDung.Text = "Người dùng: ...";

        // 
        // pnlDuongKeTieuDe
        // 
        pnlDuongKeTieuDe.BackColor = Color.FromArgb(220, 227, 236);
        pnlDuongKeTieuDe.Dock = DockStyle.Top;
        pnlDuongKeTieuDe.Name = "pnlDuongKeTieuDe";
        pnlDuongKeTieuDe.Size = new Size(1180, 1);
        pnlDuongKeTieuDe.TabIndex = 1;

        // 
        // pnlNoiDungChinh
        // 
        pnlNoiDungChinh.BackColor = Color.FromArgb(244, 246, 249);
        pnlNoiDungChinh.Controls.Add(pnlDanhSachSach);
        pnlNoiDungChinh.Controls.Add(pnlKhoangCachGiua);
        pnlNoiDungChinh.Controls.Add(pnlChiTietSach);
        pnlNoiDungChinh.Dock = DockStyle.Fill;
        pnlNoiDungChinh.Name = "pnlNoiDungChinh";
        pnlNoiDungChinh.Padding = new Padding(16);
        pnlNoiDungChinh.TabIndex = 2;

        // 
        // pnlDanhSachSach
        // 
        pnlDanhSachSach.BackColor = Color.White;
        pnlDanhSachSach.BorderStyle = BorderStyle.FixedSingle;
        pnlDanhSachSach.Controls.Add(dgvSach);
        pnlDanhSachSach.Controls.Add(lblTrangThaiDanhSach);
        pnlDanhSachSach.Controls.Add(tlpThanhTimKiem);
        pnlDanhSachSach.Controls.Add(lblTieuDeDanhSach);
        pnlDanhSachSach.Dock = DockStyle.Fill;
        pnlDanhSachSach.Name = "pnlDanhSachSach";
        pnlDanhSachSach.Padding = new Padding(16);
        pnlDanhSachSach.TabIndex = 0;

        // 
        // lblTieuDeDanhSach
        // 
        lblTieuDeDanhSach.Dock = DockStyle.Top;
        lblTieuDeDanhSach.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTieuDeDanhSach.ForeColor = Color.FromArgb(30, 41, 59);
        lblTieuDeDanhSach.Name = "lblTieuDeDanhSach";
        lblTieuDeDanhSach.Size = new Size(710, 32);
        lblTieuDeDanhSach.TabIndex = 0;
        lblTieuDeDanhSach.Text = "Danh sách sách";

        // 
        // tlpThanhTimKiem
        // 
        tlpThanhTimKiem.ColumnCount = 3;
        tlpThanhTimKiem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpThanhTimKiem.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108F));
        tlpThanhTimKiem.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108F));
        tlpThanhTimKiem.Controls.Add(txtTimKiem, 0, 0);
        tlpThanhTimKiem.Controls.Add(btnTimKiem, 1, 0);
        tlpThanhTimKiem.Controls.Add(btnHienTatCa, 2, 0);
        tlpThanhTimKiem.Dock = DockStyle.Top;
        tlpThanhTimKiem.Name = "tlpThanhTimKiem";
        tlpThanhTimKiem.Padding = new Padding(0, 4, 0, 8);
        tlpThanhTimKiem.RowCount = 1;
        tlpThanhTimKiem.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpThanhTimKiem.Size = new Size(710, 46);
        tlpThanhTimKiem.TabIndex = 1;

        // 
        // txtTimKiem
        // 
        txtTimKiem.BorderStyle = BorderStyle.FixedSingle;
        txtTimKiem.Dock = DockStyle.Fill;
        txtTimKiem.Font = new Font("Segoe UI", 10F);
        txtTimKiem.Margin = new Padding(0, 3, 8, 3);
        txtTimKiem.Name = "txtTimKiem";
        txtTimKiem.PlaceholderText = "Nhập mã sách, tên sách, tác giả, thể loại, NXB hoặc năm...";
        txtTimKiem.TabIndex = 0;
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;

        // 
        // btnTimKiem
        // 
        btnTimKiem.BackColor = Color.FromArgb(31, 78, 121);
        btnTimKiem.Cursor = Cursors.Hand;
        btnTimKiem.Dock = DockStyle.Fill;
        btnTimKiem.FlatAppearance.BorderSize = 0;
        btnTimKiem.FlatStyle = FlatStyle.Flat;
        btnTimKiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnTimKiem.ForeColor = Color.White;
        btnTimKiem.Margin = new Padding(0, 1, 8, 1);
        btnTimKiem.Name = "btnTimKiem";
        btnTimKiem.TabIndex = 1;
        btnTimKiem.Text = "Tìm kiếm";
        btnTimKiem.UseVisualStyleBackColor = false;
        btnTimKiem.Click += btnTimKiem_Click;

        // 
        // btnHienTatCa
        // 
        btnHienTatCa.BackColor = Color.FromArgb(241, 245, 249);
        btnHienTatCa.Cursor = Cursors.Hand;
        btnHienTatCa.Dock = DockStyle.Fill;
        btnHienTatCa.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnHienTatCa.FlatStyle = FlatStyle.Flat;
        btnHienTatCa.Font = new Font("Segoe UI", 9.5F);
        btnHienTatCa.ForeColor = Color.FromArgb(30, 41, 59);
        btnHienTatCa.Margin = new Padding(0, 1, 0, 1);
        btnHienTatCa.Name = "btnHienTatCa";
        btnHienTatCa.TabIndex = 2;
        btnHienTatCa.Text = "Hiện tất cả";
        btnHienTatCa.UseVisualStyleBackColor = false;
        btnHienTatCa.Click += btnHienTatCa_Click;

        // 
        // lblTrangThaiDanhSach
        // 
        lblTrangThaiDanhSach.Dock = DockStyle.Top;
        lblTrangThaiDanhSach.Font = new Font("Segoe UI", 8.5F);
        lblTrangThaiDanhSach.ForeColor = Color.FromArgb(100, 116, 139);
        lblTrangThaiDanhSach.Name = "lblTrangThaiDanhSach";
        lblTrangThaiDanhSach.Size = new Size(710, 24);
        lblTrangThaiDanhSach.TabIndex = 2;
        lblTrangThaiDanhSach.Text = "Chưa có dữ liệu sách (chức năng quản lý sách sẽ được triển khai ở giai đoạn tiếp theo).";

        // 
        // dgvSach
        // 
        dgvSach.AllowUserToAddRows = false;
        dgvSach.AllowUserToDeleteRows = false;
        dgvSach.AllowUserToResizeRows = false;
        altCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        dgvSach.AlternatingRowsDefaultCellStyle = altCellStyle;
        dgvSach.AutoGenerateColumns = false;
        dgvSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSach.BackgroundColor = Color.White;
        dgvSach.BorderStyle = BorderStyle.FixedSingle;
        dgvSach.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        headerStyle.BackColor = Color.FromArgb(241, 245, 249);
        headerStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        headerStyle.ForeColor = Color.FromArgb(30, 41, 59);
        headerStyle.Padding = new Padding(6, 4, 6, 4);
        dgvSach.ColumnHeadersDefaultCellStyle = headerStyle;
        dgvSach.ColumnHeadersHeight = 36;
        dgvSach.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvSach.Columns.AddRange(
            colMaSach,
            colTenSach,
            colTacGia,
            colTheLoai,
            colNhaXuatBan,
            colNamXuatBan,
            colSoLuong);
        cellStyle.BackColor = Color.White;
        cellStyle.Font = new Font("Segoe UI", 9.5F);
        cellStyle.ForeColor = Color.FromArgb(30, 41, 59);
        cellStyle.Padding = new Padding(6, 4, 6, 4);
        cellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        cellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);
        dgvSach.DefaultCellStyle = cellStyle;
        dgvSach.Dock = DockStyle.Fill;
        dgvSach.EnableHeadersVisualStyles = false;
        dgvSach.GridColor = Color.FromArgb(226, 232, 240);
        dgvSach.MultiSelect = false;
        dgvSach.Name = "dgvSach";
        dgvSach.ReadOnly = true;
        dgvSach.RowHeadersVisible = false;
        dgvSach.RowTemplate.Height = 32;
        dgvSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSach.TabIndex = 3;
        dgvSach.SelectionChanged += dgvSach_SelectionChanged;

        // 
        // Columns
        // 
        colMaSach.DataPropertyName = "MaSach";
        colMaSach.FillWeight = 12F;
        colMaSach.HeaderText = "Mã sách";
        colMaSach.MinimumWidth = 70;
        colMaSach.Name = "colMaSach";
        colMaSach.ReadOnly = true;

        colTenSach.DataPropertyName = "TenSach";
        colTenSach.FillWeight = 24F;
        colTenSach.HeaderText = "Tên sách";
        colTenSach.MinimumWidth = 120;
        colTenSach.Name = "colTenSach";
        colTenSach.ReadOnly = true;

        colTacGia.DataPropertyName = "TacGia";
        colTacGia.FillWeight = 17F;
        colTacGia.HeaderText = "Tác giả";
        colTacGia.MinimumWidth = 95;
        colTacGia.Name = "colTacGia";
        colTacGia.ReadOnly = true;

        colTheLoai.DataPropertyName = "TheLoai";
        colTheLoai.FillWeight = 14F;
        colTheLoai.HeaderText = "Thể loại";
        colTheLoai.MinimumWidth = 85;
        colTheLoai.Name = "colTheLoai";
        colTheLoai.ReadOnly = true;

        colNhaXuatBan.DataPropertyName = "NhaXuatBan";
        colNhaXuatBan.FillWeight = 15F;
        colNhaXuatBan.HeaderText = "Nhà xuất bản";
        colNhaXuatBan.MinimumWidth = 95;
        colNhaXuatBan.Name = "colNhaXuatBan";
        colNhaXuatBan.ReadOnly = true;

        colNamXuatBan.DataPropertyName = "NamXuatBan";
        colNamXuatBan.FillWeight = 10F;
        colNamXuatBan.HeaderText = "Năm xuất bản";
        colNamXuatBan.MinimumWidth = 85;
        colNamXuatBan.Name = "colNamXuatBan";
        colNamXuatBan.ReadOnly = true;

        colSoLuong.DataPropertyName = "SoLuong";
        colSoLuong.FillWeight = 8F;
        colSoLuong.HeaderText = "Số lượng";
        colSoLuong.MinimumWidth = 70;
        colSoLuong.Name = "colSoLuong";
        colSoLuong.ReadOnly = true;

        // 
        // pnlKhoangCachGiua
        // 
        pnlKhoangCachGiua.BackColor = Color.Transparent;
        pnlKhoangCachGiua.Dock = DockStyle.Right;
        pnlKhoangCachGiua.Name = "pnlKhoangCachGiua";
        pnlKhoangCachGiua.Size = new Size(14, 619);
        pnlKhoangCachGiua.TabIndex = 1;

        // 
        // pnlChiTietSach
        // 
        pnlChiTietSach.BackColor = Color.White;
        pnlChiTietSach.BorderStyle = BorderStyle.FixedSingle;
        pnlChiTietSach.Controls.Add(tlpThongTinChiTiet);
        pnlChiTietSach.Controls.Add(pnlAnhBia);
        pnlChiTietSach.Controls.Add(lblTieuDeChiTiet);
        pnlChiTietSach.Controls.Add(tlpThaoTac);
        pnlChiTietSach.Dock = DockStyle.Right;
        pnlChiTietSach.Name = "pnlChiTietSach";
        pnlChiTietSach.Padding = new Padding(16);
        pnlChiTietSach.Size = new Size(390, 619);
        pnlChiTietSach.TabIndex = 2;

        // 
        // lblTieuDeChiTiet
        // 
        lblTieuDeChiTiet.Dock = DockStyle.Top;
        lblTieuDeChiTiet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTieuDeChiTiet.ForeColor = Color.FromArgb(30, 41, 59);
        lblTieuDeChiTiet.Name = "lblTieuDeChiTiet";
        lblTieuDeChiTiet.Size = new Size(356, 30);
        lblTieuDeChiTiet.TabIndex = 0;
        lblTieuDeChiTiet.Text = "Thông tin chi tiết";

        // 
        // pnlAnhBia
        // 
        pnlAnhBia.Controls.Add(picAnhBia);
        pnlAnhBia.Dock = DockStyle.Top;
        pnlAnhBia.Name = "pnlAnhBia";
        pnlAnhBia.Size = new Size(356, 158);
        pnlAnhBia.TabIndex = 1;

        // 
        // picAnhBia
        // 
        picAnhBia.Anchor = AnchorStyles.Top;
        picAnhBia.BackColor = Color.FromArgb(248, 250, 252);
        picAnhBia.BorderStyle = BorderStyle.FixedSingle;
        picAnhBia.Location = new Point(118, 6);
        picAnhBia.Name = "picAnhBia";
        picAnhBia.Size = new Size(120, 144);
        picAnhBia.SizeMode = PictureBoxSizeMode.Zoom;
        picAnhBia.TabIndex = 0;
        picAnhBia.TabStop = false;

        // 
        // tlpThongTinChiTiet
        // 
        tlpThongTinChiTiet.AutoScroll = true;
        tlpThongTinChiTiet.ColumnCount = 2;
        tlpThongTinChiTiet.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114F));
        tlpThongTinChiTiet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpThongTinChiTiet.Controls.Add(lblNhanMaSach, 0, 0);
        tlpThongTinChiTiet.Controls.Add(lblGiaTriMaSach, 1, 0);
        tlpThongTinChiTiet.Controls.Add(lblNhanTenSach, 0, 1);
        tlpThongTinChiTiet.Controls.Add(lblGiaTriTenSach, 1, 1);
        tlpThongTinChiTiet.Controls.Add(lblNhanTacGia, 0, 2);
        tlpThongTinChiTiet.Controls.Add(lblGiaTriTacGia, 1, 2);
        tlpThongTinChiTiet.Controls.Add(lblNhanTheLoai, 0, 3);
        tlpThongTinChiTiet.Controls.Add(lblGiaTriTheLoai, 1, 3);
        tlpThongTinChiTiet.Controls.Add(lblNhanNhaXuatBan, 0, 4);
        tlpThongTinChiTiet.Controls.Add(lblGiaTriNhaXuatBan, 1, 4);
        tlpThongTinChiTiet.Controls.Add(lblNhanNamXuatBan, 0, 5);
        tlpThongTinChiTiet.Controls.Add(lblGiaTriNamXuatBan, 1, 5);
        tlpThongTinChiTiet.Controls.Add(lblNhanSoLuong, 0, 6);
        tlpThongTinChiTiet.Controls.Add(lblGiaTriSoLuong, 1, 6);
        tlpThongTinChiTiet.Controls.Add(lblNhanViTri, 0, 7);
        tlpThongTinChiTiet.Controls.Add(lblGiaTriViTri, 1, 7);
        tlpThongTinChiTiet.Controls.Add(lblNhanMoTa, 0, 8);
        tlpThongTinChiTiet.Controls.Add(txtGiaTriMoTa, 1, 8);
        tlpThongTinChiTiet.Dock = DockStyle.Fill;
        tlpThongTinChiTiet.Name = "tlpThongTinChiTiet";
        tlpThongTinChiTiet.Padding = new Padding(0, 4, 0, 4);
        tlpThongTinChiTiet.RowCount = 9;
        for (int i = 0; i < 8; i++)
        {
            tlpThongTinChiTiet.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }
        tlpThongTinChiTiet.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        tlpThongTinChiTiet.TabIndex = 2;

        CauHinhNhanChiTiet(lblNhanMaSach, "lblNhanMaSach", "Mã sách:");
        CauHinhGiaTriChiTiet(lblGiaTriMaSach, "lblGiaTriMaSach");
        CauHinhNhanChiTiet(lblNhanTenSach, "lblNhanTenSach", "Tên sách:");
        CauHinhGiaTriChiTiet(lblGiaTriTenSach, "lblGiaTriTenSach");
        CauHinhNhanChiTiet(lblNhanTacGia, "lblNhanTacGia", "Tác giả:");
        CauHinhGiaTriChiTiet(lblGiaTriTacGia, "lblGiaTriTacGia");
        CauHinhNhanChiTiet(lblNhanTheLoai, "lblNhanTheLoai", "Thể loại:");
        CauHinhGiaTriChiTiet(lblGiaTriTheLoai, "lblGiaTriTheLoai");
        CauHinhNhanChiTiet(lblNhanNhaXuatBan, "lblNhanNhaXuatBan", "Nhà xuất bản:");
        CauHinhGiaTriChiTiet(lblGiaTriNhaXuatBan, "lblGiaTriNhaXuatBan");
        CauHinhNhanChiTiet(lblNhanNamXuatBan, "lblNhanNamXuatBan", "Năm xuất bản:");
        CauHinhGiaTriChiTiet(lblGiaTriNamXuatBan, "lblGiaTriNamXuatBan");
        CauHinhNhanChiTiet(lblNhanSoLuong, "lblNhanSoLuong", "Số lượng:");
        CauHinhGiaTriChiTiet(lblGiaTriSoLuong, "lblGiaTriSoLuong");
        CauHinhNhanChiTiet(lblNhanViTri, "lblNhanViTri", "Vị trí lưu trữ:");
        CauHinhGiaTriChiTiet(lblGiaTriViTri, "lblGiaTriViTri");
        CauHinhNhanChiTiet(lblNhanMoTa, "lblNhanMoTa", "Mô tả:");

        // 
        // txtGiaTriMoTa
        // 
        txtGiaTriMoTa.BackColor = Color.FromArgb(248, 250, 252);
        txtGiaTriMoTa.BorderStyle = BorderStyle.FixedSingle;
        txtGiaTriMoTa.Dock = DockStyle.Fill;
        txtGiaTriMoTa.Font = new Font("Segoe UI", 9F);
        txtGiaTriMoTa.ForeColor = Color.FromArgb(30, 41, 59);
        txtGiaTriMoTa.Margin = new Padding(0, 3, 0, 3);
        txtGiaTriMoTa.Multiline = true;
        txtGiaTriMoTa.Name = "txtGiaTriMoTa";
        txtGiaTriMoTa.ReadOnly = true;
        txtGiaTriMoTa.ScrollBars = ScrollBars.Vertical;
        txtGiaTriMoTa.TabIndex = 17;

        // 
        // tlpThaoTac
        // 
        tlpThaoTac.ColumnCount = 3;
        tlpThaoTac.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        tlpThaoTac.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        tlpThaoTac.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33334F));
        tlpThaoTac.Controls.Add(btnThemSach, 0, 0);
        tlpThaoTac.Controls.Add(btnSuaSach, 1, 0);
        tlpThaoTac.Controls.Add(btnXoaSach, 2, 0);
        tlpThaoTac.Dock = DockStyle.Bottom;
        tlpThaoTac.Name = "tlpThaoTac";
        tlpThaoTac.Padding = new Padding(0, 8, 0, 0);
        tlpThaoTac.RowCount = 1;
        tlpThaoTac.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpThaoTac.Size = new Size(356, 46);
        tlpThaoTac.TabIndex = 3;

        // 
        // btnThemSach
        // 
        btnThemSach.BackColor = Color.FromArgb(31, 78, 121);
        btnThemSach.Cursor = Cursors.Hand;
        btnThemSach.Dock = DockStyle.Fill;
        btnThemSach.FlatAppearance.BorderSize = 0;
        btnThemSach.FlatStyle = FlatStyle.Flat;
        btnThemSach.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnThemSach.ForeColor = Color.White;
        btnThemSach.Margin = new Padding(0, 0, 4, 0);
        btnThemSach.Name = "btnThemSach";
        btnThemSach.TabIndex = 0;
        btnThemSach.Text = "Thêm sách";
        btnThemSach.UseVisualStyleBackColor = false;
        btnThemSach.Click += btnThemSach_Click;

        // 
        // btnSuaSach
        // 
        btnSuaSach.BackColor = Color.FromArgb(241, 245, 249);
        btnSuaSach.Cursor = Cursors.Hand;
        btnSuaSach.Dock = DockStyle.Fill;
        btnSuaSach.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnSuaSach.FlatStyle = FlatStyle.Flat;
        btnSuaSach.Font = new Font("Segoe UI", 9.5F);
        btnSuaSach.ForeColor = Color.FromArgb(30, 41, 59);
        btnSuaSach.Margin = new Padding(2, 0, 2, 0);
        btnSuaSach.Name = "btnSuaSach";
        btnSuaSach.TabIndex = 1;
        btnSuaSach.Text = "Sửa sách";
        btnSuaSach.UseVisualStyleBackColor = false;
        btnSuaSach.Click += btnSuaSach_Click;

        // 
        // btnXoaSach
        // 
        btnXoaSach.BackColor = Color.FromArgb(254, 242, 242);
        btnXoaSach.Cursor = Cursors.Hand;
        btnXoaSach.Dock = DockStyle.Fill;
        btnXoaSach.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
        btnXoaSach.FlatStyle = FlatStyle.Flat;
        btnXoaSach.Font = new Font("Segoe UI", 9.5F);
        btnXoaSach.ForeColor = Color.FromArgb(185, 28, 28);
        btnXoaSach.Margin = new Padding(4, 0, 0, 0);
        btnXoaSach.Name = "btnXoaSach";
        btnXoaSach.TabIndex = 2;
        btnXoaSach.Text = "Xóa sách";
        btnXoaSach.UseVisualStyleBackColor = false;
        btnXoaSach.Click += btnXoaSach_Click;

        // 
        // TrangChuForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 246, 249);
        ClientSize = new Size(1180, 720);
        Controls.Add(pnlNoiDungChinh);
        Controls.Add(pnlDuongKeTieuDe);
        Controls.Add(pnlThanhTieuDe);
        MinimumSize = new Size(960, 620);
        Name = "TrangChuForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý thư viện - Trang chủ";

        pnlThanhTieuDe.ResumeLayout(false);
        pnlThanhTieuDe.PerformLayout();
        pnlTieuDeTrai.ResumeLayout(false);
        flpNguoiDung.ResumeLayout(false);
        flpNguoiDung.PerformLayout();
        pnlNoiDungChinh.ResumeLayout(false);
        pnlDanhSachSach.ResumeLayout(false);
        pnlDanhSachSach.PerformLayout();
        tlpThanhTimKiem.ResumeLayout(false);
        tlpThanhTimKiem.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSach).EndInit();
        pnlChiTietSach.ResumeLayout(false);
        pnlAnhBia.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picAnhBia).EndInit();
        tlpThongTinChiTiet.ResumeLayout(false);
        tlpThongTinChiTiet.PerformLayout();
        tlpThaoTac.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_nguonDuLieuSach).EndInit();
        ResumeLayout(false);
    }

    private static void CauHinhNhanChiTiet(Label label, string name, string text)
    {
        label.AutoSize = true;
        label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        label.ForeColor = Color.FromArgb(71, 85, 105);
        label.Margin = new Padding(0, 4, 6, 4);
        label.Name = name;
        label.Text = text;
    }

    private static void CauHinhGiaTriChiTiet(Label label, string name)
    {
        label.AutoSize = true;
        label.Dock = DockStyle.Fill;
        label.Font = new Font("Segoe UI", 9.5F);
        label.ForeColor = Color.FromArgb(30, 41, 59);
        label.Margin = new Padding(0, 4, 0, 4);
        label.MaximumSize = new Size(220, 0);
        label.Name = name;
        label.Text = "—";
    }

    #endregion

    private Panel pnlThanhTieuDe = null!;
    private Panel pnlTieuDeTrai = null!;
    private Label lblTenUngDung = null!;
    private Label lblPhuDe = null!;
    private FlowLayoutPanel flpNguoiDung = null!;
    private Button btnDangXuat = null!;
    private Label lblNguoiDung = null!;
    private Panel pnlDuongKeTieuDe = null!;
    private Panel pnlNoiDungChinh = null!;
    private Panel pnlDanhSachSach = null!;
    private Label lblTieuDeDanhSach = null!;
    private TableLayoutPanel tlpThanhTimKiem = null!;
    private TextBox txtTimKiem = null!;
    private Button btnTimKiem = null!;
    private Button btnHienTatCa = null!;
    private Label lblTrangThaiDanhSach = null!;
    private DataGridView dgvSach = null!;
    private DataGridViewTextBoxColumn colMaSach = null!;
    private DataGridViewTextBoxColumn colTenSach = null!;
    private DataGridViewTextBoxColumn colTacGia = null!;
    private DataGridViewTextBoxColumn colTheLoai = null!;
    private DataGridViewTextBoxColumn colNhaXuatBan = null!;
    private DataGridViewTextBoxColumn colNamXuatBan = null!;
    private DataGridViewTextBoxColumn colSoLuong = null!;
    private Panel pnlKhoangCachGiua = null!;
    private Panel pnlChiTietSach = null!;
    private Label lblTieuDeChiTiet = null!;
    private Panel pnlAnhBia = null!;
    private PictureBox picAnhBia = null!;
    private TableLayoutPanel tlpThongTinChiTiet = null!;
    private Label lblNhanMaSach = null!;
    private Label lblGiaTriMaSach = null!;
    private Label lblNhanTenSach = null!;
    private Label lblGiaTriTenSach = null!;
    private Label lblNhanTacGia = null!;
    private Label lblGiaTriTacGia = null!;
    private Label lblNhanTheLoai = null!;
    private Label lblGiaTriTheLoai = null!;
    private Label lblNhanNhaXuatBan = null!;
    private Label lblGiaTriNhaXuatBan = null!;
    private Label lblNhanNamXuatBan = null!;
    private Label lblGiaTriNamXuatBan = null!;
    private Label lblNhanSoLuong = null!;
    private Label lblGiaTriSoLuong = null!;
    private Label lblNhanViTri = null!;
    private Label lblGiaTriViTri = null!;
    private Label lblNhanMoTa = null!;
    private TextBox txtGiaTriMoTa = null!;
    private TableLayoutPanel tlpThaoTac = null!;
    private Button btnThemSach = null!;
    private Button btnSuaSach = null!;
    private Button btnXoaSach = null!;
    private BindingSource _nguonDuLieuSach = null!;
}
