namespace UngDungQuanLyThuVien.Forms;

partial class ThemSuaSachForm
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
        errNhapLieu = new ErrorProvider(components);
        pnlTieuDe = new Panel();
        lblTieuDe = new Label();
        pnlDuongKeTren = new Panel();
        pnlNoiDung = new Panel();
        tlpNhapLieu = new TableLayoutPanel();
        lblMaSach = new Label();
        txtMaSach = new TextBox();
        lblTenSach = new Label();
        txtTenSach = new TextBox();
        lblTacGia = new Label();
        txtTacGia = new TextBox();
        lblTheLoai = new Label();
        txtTheLoai = new TextBox();
        lblNhaXuatBan = new Label();
        txtNhaXuatBan = new TextBox();
        lblNamXuatBan = new Label();
        txtNamXuatBan = new TextBox();
        lblSoLuong = new Label();
        txtSoLuong = new TextBox();
        lblViTriLuuTru = new Label();
        txtViTriLuuTru = new TextBox();
        lblMoTa = new Label();
        txtMoTa = new TextBox();
        pnlAnhBiaKhung = new Panel();
        lblAnhBia = new Label();
        picAnhBia = new PictureBox();
        btnChonAnh = new Button();
        btnXoaAnh = new Button();
        lblGhiChuAnh = new Label();
        pnlDuongKeDuoi = new Panel();
        pnlChanTrang = new Panel();
        lblLoi = new Label();
        btnLuu = new Button();
        btnHuy = new Button();

        ((System.ComponentModel.ISupportInitialize)errNhapLieu).BeginInit();
        pnlTieuDe.SuspendLayout();
        pnlNoiDung.SuspendLayout();
        tlpNhapLieu.SuspendLayout();
        pnlAnhBiaKhung.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picAnhBia).BeginInit();
        pnlChanTrang.SuspendLayout();
        SuspendLayout();

        // 
        // errNhapLieu
        // 
        errNhapLieu.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errNhapLieu.ContainerControl = this;

        // 
        // pnlTieuDe
        // 
        pnlTieuDe.BackColor = Color.White;
        pnlTieuDe.Controls.Add(lblTieuDe);
        pnlTieuDe.Dock = DockStyle.Top;
        pnlTieuDe.Name = "pnlTieuDe";
        pnlTieuDe.Padding = new Padding(20, 12, 20, 12);
        pnlTieuDe.Size = new Size(740, 52);
        pnlTieuDe.TabIndex = 0;

        // 
        // lblTieuDe
        // 
        lblTieuDe.Dock = DockStyle.Fill;
        lblTieuDe.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(31, 78, 121);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Text = "Thêm sách mới";
        lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;

        // 
        // pnlDuongKeTren
        // 
        pnlDuongKeTren.BackColor = Color.FromArgb(220, 227, 236);
        pnlDuongKeTren.Dock = DockStyle.Top;
        pnlDuongKeTren.Name = "pnlDuongKeTren";
        pnlDuongKeTren.Size = new Size(740, 1);
        pnlDuongKeTren.TabIndex = 1;

        // 
        // pnlNoiDung
        // 
        pnlNoiDung.BackColor = Color.FromArgb(244, 246, 249);
        pnlNoiDung.Controls.Add(tlpNhapLieu);
        pnlNoiDung.Controls.Add(pnlAnhBiaKhung);
        pnlNoiDung.Dock = DockStyle.Fill;
        pnlNoiDung.Name = "pnlNoiDung";
        pnlNoiDung.Padding = new Padding(18, 14, 18, 10);
        pnlNoiDung.TabIndex = 2;

        // 
        // tlpNhapLieu
        // 
        tlpNhapLieu.BackColor = Color.White;
        tlpNhapLieu.BorderStyle = BorderStyle.FixedSingle;
        tlpNhapLieu.ColumnCount = 2;
        tlpNhapLieu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126F));
        tlpNhapLieu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpNhapLieu.Controls.Add(lblMaSach, 0, 0);
        tlpNhapLieu.Controls.Add(txtMaSach, 1, 0);
        tlpNhapLieu.Controls.Add(lblTenSach, 0, 1);
        tlpNhapLieu.Controls.Add(txtTenSach, 1, 1);
        tlpNhapLieu.Controls.Add(lblTacGia, 0, 2);
        tlpNhapLieu.Controls.Add(txtTacGia, 1, 2);
        tlpNhapLieu.Controls.Add(lblTheLoai, 0, 3);
        tlpNhapLieu.Controls.Add(txtTheLoai, 1, 3);
        tlpNhapLieu.Controls.Add(lblNhaXuatBan, 0, 4);
        tlpNhapLieu.Controls.Add(txtNhaXuatBan, 1, 4);
        tlpNhapLieu.Controls.Add(lblNamXuatBan, 0, 5);
        tlpNhapLieu.Controls.Add(txtNamXuatBan, 1, 5);
        tlpNhapLieu.Controls.Add(lblSoLuong, 0, 6);
        tlpNhapLieu.Controls.Add(txtSoLuong, 1, 6);
        tlpNhapLieu.Controls.Add(lblViTriLuuTru, 0, 7);
        tlpNhapLieu.Controls.Add(txtViTriLuuTru, 1, 7);
        tlpNhapLieu.Controls.Add(lblMoTa, 0, 8);
        tlpNhapLieu.Controls.Add(txtMoTa, 1, 8);
        tlpNhapLieu.Dock = DockStyle.Fill;
        tlpNhapLieu.Name = "tlpNhapLieu";
        tlpNhapLieu.Padding = new Padding(14, 12, 22, 12);
        tlpNhapLieu.RowCount = 9;
        for (int i = 0; i < 8; i++)
        {
            tlpNhapLieu.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        }
        tlpNhapLieu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpNhapLieu.TabIndex = 0;

        CauHinhNhan(lblMaSach, "lblMaSach", "Mã sách (*)");
        CauHinhTextBox(txtMaSach, "txtMaSach", 0);
        CauHinhNhan(lblTenSach, "lblTenSach", "Tên sách (*)");
        CauHinhTextBox(txtTenSach, "txtTenSach", 1);
        CauHinhNhan(lblTacGia, "lblTacGia", "Tác giả (*)");
        CauHinhTextBox(txtTacGia, "txtTacGia", 2);
        CauHinhNhan(lblTheLoai, "lblTheLoai", "Thể loại");
        CauHinhTextBox(txtTheLoai, "txtTheLoai", 3);
        CauHinhNhan(lblNhaXuatBan, "lblNhaXuatBan", "Nhà xuất bản");
        CauHinhTextBox(txtNhaXuatBan, "txtNhaXuatBan", 4);
        CauHinhNhan(lblNamXuatBan, "lblNamXuatBan", "Năm xuất bản (*)");
        CauHinhTextBox(txtNamXuatBan, "txtNamXuatBan", 5);
        CauHinhNhan(lblSoLuong, "lblSoLuong", "Số lượng (*)");
        CauHinhTextBox(txtSoLuong, "txtSoLuong", 6);
        CauHinhNhan(lblViTriLuuTru, "lblViTriLuuTru", "Vị trí lưu trữ");
        CauHinhTextBox(txtViTriLuuTru, "txtViTriLuuTru", 7);
        CauHinhNhan(lblMoTa, "lblMoTa", "Mô tả");

        // 
        // txtMoTa
        // 
        txtMoTa.BorderStyle = BorderStyle.FixedSingle;
        txtMoTa.Dock = DockStyle.Fill;
        txtMoTa.Font = new Font("Segoe UI", 9.5F);
        txtMoTa.Margin = new Padding(0, 4, 0, 2);
        txtMoTa.Multiline = true;
        txtMoTa.Name = "txtMoTa";
        txtMoTa.ScrollBars = ScrollBars.Vertical;
        txtMoTa.TabIndex = 8;

        // 
        // pnlAnhBiaKhung
        // 
        pnlAnhBiaKhung.BackColor = Color.White;
        pnlAnhBiaKhung.BorderStyle = BorderStyle.FixedSingle;
        pnlAnhBiaKhung.Controls.Add(lblAnhBia);
        pnlAnhBiaKhung.Controls.Add(picAnhBia);
        pnlAnhBiaKhung.Controls.Add(btnChonAnh);
        pnlAnhBiaKhung.Controls.Add(btnXoaAnh);
        pnlAnhBiaKhung.Controls.Add(lblGhiChuAnh);
        pnlAnhBiaKhung.Dock = DockStyle.Right;
        pnlAnhBiaKhung.Margin = new Padding(12, 0, 0, 0);
        pnlAnhBiaKhung.Name = "pnlAnhBiaKhung";
        pnlAnhBiaKhung.Size = new Size(246, 424);
        pnlAnhBiaKhung.TabIndex = 1;

        // 
        // lblAnhBia
        // 
        lblAnhBia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblAnhBia.ForeColor = Color.FromArgb(30, 41, 59);
        lblAnhBia.Location = new Point(16, 12);
        lblAnhBia.Name = "lblAnhBia";
        lblAnhBia.Size = new Size(214, 24);
        lblAnhBia.TabIndex = 0;
        lblAnhBia.Text = "Ảnh bìa sách";
        lblAnhBia.TextAlign = ContentAlignment.MiddleCenter;

        // 
        // picAnhBia
        // 
        picAnhBia.BackColor = Color.FromArgb(248, 250, 252);
        picAnhBia.BorderStyle = BorderStyle.FixedSingle;
        picAnhBia.Location = new Point(38, 42);
        picAnhBia.Name = "picAnhBia";
        picAnhBia.Size = new Size(170, 224);
        picAnhBia.SizeMode = PictureBoxSizeMode.Zoom;
        picAnhBia.TabIndex = 1;
        picAnhBia.TabStop = false;

        // 
        // btnChonAnh
        // 
        btnChonAnh.BackColor = Color.FromArgb(31, 78, 121);
        btnChonAnh.Cursor = Cursors.Hand;
        btnChonAnh.FlatAppearance.BorderSize = 0;
        btnChonAnh.FlatStyle = FlatStyle.Flat;
        btnChonAnh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnChonAnh.ForeColor = Color.White;
        btnChonAnh.Location = new Point(26, 280);
        btnChonAnh.Name = "btnChonAnh";
        btnChonAnh.Size = new Size(194, 34);
        btnChonAnh.TabIndex = 2;
        btnChonAnh.Text = "Chọn ảnh bìa...";
        btnChonAnh.UseVisualStyleBackColor = false;
        btnChonAnh.Click += btnChonAnh_Click;

        // 
        // btnXoaAnh
        // 
        btnXoaAnh.BackColor = Color.FromArgb(241, 245, 249);
        btnXoaAnh.Cursor = Cursors.Hand;
        btnXoaAnh.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnXoaAnh.FlatStyle = FlatStyle.Flat;
        btnXoaAnh.Font = new Font("Segoe UI", 9.5F);
        btnXoaAnh.ForeColor = Color.FromArgb(30, 41, 59);
        btnXoaAnh.Location = new Point(26, 322);
        btnXoaAnh.Name = "btnXoaAnh";
        btnXoaAnh.Size = new Size(194, 32);
        btnXoaAnh.TabIndex = 3;
        btnXoaAnh.Text = "Xóa ảnh";
        btnXoaAnh.UseVisualStyleBackColor = false;
        btnXoaAnh.Click += btnXoaAnh_Click;

        // 
        // lblGhiChuAnh
        // 
        lblGhiChuAnh.Font = new Font("Segoe UI", 8.5F);
        lblGhiChuAnh.ForeColor = Color.FromArgb(100, 116, 139);
        lblGhiChuAnh.Location = new Point(16, 362);
        lblGhiChuAnh.Name = "lblGhiChuAnh";
        lblGhiChuAnh.Size = new Size(214, 48);
        lblGhiChuAnh.TabIndex = 4;
        lblGhiChuAnh.Text = "Hỗ trợ JPG, JPEG, PNG, BMP.\r\nTối đa 10 MB, tự thu gọn <= 800 px.";
        lblGhiChuAnh.TextAlign = ContentAlignment.MiddleCenter;

        // 
        // pnlDuongKeDuoi
        // 
        pnlDuongKeDuoi.BackColor = Color.FromArgb(220, 227, 236);
        pnlDuongKeDuoi.Dock = DockStyle.Bottom;
        pnlDuongKeDuoi.Name = "pnlDuongKeDuoi";
        pnlDuongKeDuoi.Size = new Size(740, 1);
        pnlDuongKeDuoi.TabIndex = 3;

        // 
        // pnlChanTrang
        // 
        pnlChanTrang.BackColor = Color.White;
        pnlChanTrang.Controls.Add(lblLoi);
        pnlChanTrang.Controls.Add(btnLuu);
        pnlChanTrang.Controls.Add(btnHuy);
        pnlChanTrang.Dock = DockStyle.Bottom;
        pnlChanTrang.Name = "pnlChanTrang";
        pnlChanTrang.Size = new Size(740, 68);
        pnlChanTrang.TabIndex = 4;

        // 
        // lblLoi
        // 
        lblLoi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblLoi.Font = new Font("Segoe UI", 9F);
        lblLoi.ForeColor = Color.FromArgb(220, 38, 38);
        lblLoi.Location = new Point(18, 12);
        lblLoi.Name = "lblLoi";
        lblLoi.Size = new Size(466, 44);
        lblLoi.TabIndex = 0;
        lblLoi.TextAlign = ContentAlignment.MiddleLeft;

        // 
        // btnLuu
        // 
        btnLuu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLuu.BackColor = Color.FromArgb(31, 78, 121);
        btnLuu.Cursor = Cursors.Hand;
        btnLuu.FlatAppearance.BorderSize = 0;
        btnLuu.FlatStyle = FlatStyle.Flat;
        btnLuu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLuu.ForeColor = Color.White;
        btnLuu.Location = new Point(496, 16);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(108, 36);
        btnLuu.TabIndex = 1;
        btnLuu.Text = "Lưu";
        btnLuu.UseVisualStyleBackColor = false;
        btnLuu.Click += btnLuu_Click;

        // 
        // btnHuy
        // 
        btnHuy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnHuy.BackColor = Color.FromArgb(241, 245, 249);
        btnHuy.Cursor = Cursors.Hand;
        btnHuy.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnHuy.FlatStyle = FlatStyle.Flat;
        btnHuy.Font = new Font("Segoe UI", 9.5F);
        btnHuy.ForeColor = Color.FromArgb(30, 41, 59);
        btnHuy.Location = new Point(614, 16);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new Size(108, 36);
        btnHuy.TabIndex = 2;
        btnHuy.Text = "Hủy";
        btnHuy.UseVisualStyleBackColor = false;
        btnHuy.Click += btnHuy_Click;

        // 
        // ThemSuaSachForm
        // 
        AcceptButton = btnLuu;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 246, 249);
        CancelButton = btnHuy;
        ClientSize = new Size(740, 560);
        Controls.Add(pnlNoiDung);
        Controls.Add(pnlDuongKeTren);
        Controls.Add(pnlTieuDe);
        Controls.Add(pnlDuongKeDuoi);
        Controls.Add(pnlChanTrang);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(740, 560);
        Name = "ThemSuaSachForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thông tin sách";

        ((System.ComponentModel.ISupportInitialize)errNhapLieu).EndInit();
        pnlTieuDe.ResumeLayout(false);
        pnlNoiDung.ResumeLayout(false);
        tlpNhapLieu.ResumeLayout(false);
        tlpNhapLieu.PerformLayout();
        pnlAnhBiaKhung.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picAnhBia).EndInit();
        pnlChanTrang.ResumeLayout(false);
        ResumeLayout(false);
    }

    private static void CauHinhNhan(Label label, string name, string text)
    {
        label.AutoSize = true;
        label.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        label.ForeColor = Color.FromArgb(51, 65, 85);
        label.Margin = new Padding(0, 8, 8, 4);
        label.Name = name;
        label.Text = text;
    }

    private static void CauHinhTextBox(TextBox textBox, string name, int tabIndex)
    {
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.Dock = DockStyle.Fill;
        textBox.Font = new Font("Segoe UI", 9.5F);
        textBox.Margin = new Padding(0, 4, 0, 4);
        textBox.Name = name;
        textBox.TabIndex = tabIndex;
    }

    #endregion

    private ErrorProvider errNhapLieu = null!;
    private Panel pnlTieuDe = null!;
    private Label lblTieuDe = null!;
    private Panel pnlDuongKeTren = null!;
    private Panel pnlNoiDung = null!;
    private TableLayoutPanel tlpNhapLieu = null!;
    private Label lblMaSach = null!;
    private TextBox txtMaSach = null!;
    private Label lblTenSach = null!;
    private TextBox txtTenSach = null!;
    private Label lblTacGia = null!;
    private TextBox txtTacGia = null!;
    private Label lblTheLoai = null!;
    private TextBox txtTheLoai = null!;
    private Label lblNhaXuatBan = null!;
    private TextBox txtNhaXuatBan = null!;
    private Label lblNamXuatBan = null!;
    private TextBox txtNamXuatBan = null!;
    private Label lblSoLuong = null!;
    private TextBox txtSoLuong = null!;
    private Label lblViTriLuuTru = null!;
    private TextBox txtViTriLuuTru = null!;
    private Label lblMoTa = null!;
    private TextBox txtMoTa = null!;
    private Panel pnlAnhBiaKhung = null!;
    private Label lblAnhBia = null!;
    private PictureBox picAnhBia = null!;
    private Button btnChonAnh = null!;
    private Button btnXoaAnh = null!;
    private Label lblGhiChuAnh = null!;
    private Panel pnlDuongKeDuoi = null!;
    private Panel pnlChanTrang = null!;
    private Label lblLoi = null!;
    private Button btnLuu = null!;
    private Button btnHuy = null!;
}
