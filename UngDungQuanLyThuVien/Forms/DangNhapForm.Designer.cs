namespace UngDungQuanLyThuVien.Forms;

partial class DangNhapForm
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
        pnlKhung = new Panel();
        lblTenUngDung = new Label();
        lblTieuDe = new Label();
        lblHuongDan = new Label();
        lblTenDangNhap = new Label();
        txtTenDangNhap = new TextBox();
        lblMatKhau = new Label();
        txtMatKhau = new TextBox();
        btnHienMatKhau = new Button();
        lblTrangThai = new Label();
        btnDangNhap = new Button();
        btnDangKy = new Button();
        pnlKhung.SuspendLayout();
        SuspendLayout();
        // 
        // pnlKhung
        // 
        pnlKhung.Anchor = AnchorStyles.None;
        pnlKhung.BackColor = Color.White;
        pnlKhung.BorderStyle = BorderStyle.FixedSingle;
        pnlKhung.Controls.Add(lblTenUngDung);
        pnlKhung.Controls.Add(lblTieuDe);
        pnlKhung.Controls.Add(lblHuongDan);
        pnlKhung.Controls.Add(lblTenDangNhap);
        pnlKhung.Controls.Add(txtTenDangNhap);
        pnlKhung.Controls.Add(lblMatKhau);
        pnlKhung.Controls.Add(txtMatKhau);
        pnlKhung.Controls.Add(btnHienMatKhau);
        pnlKhung.Controls.Add(lblTrangThai);
        pnlKhung.Controls.Add(btnDangNhap);
        pnlKhung.Controls.Add(btnDangKy);
        pnlKhung.Location = new Point(30, 30);
        pnlKhung.Name = "pnlKhung";
        pnlKhung.Size = new Size(420, 412);
        pnlKhung.TabIndex = 0;
        // 
        // lblTenUngDung
        // 
        lblTenUngDung.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTenUngDung.ForeColor = Color.FromArgb(31, 78, 121);
        lblTenUngDung.Location = new Point(28, 24);
        lblTenUngDung.Name = "lblTenUngDung";
        lblTenUngDung.Size = new Size(364, 30);
        lblTenUngDung.TabIndex = 0;
        lblTenUngDung.Text = "QUẢN LÝ THƯ VIỆN";
        lblTenUngDung.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblTieuDe
        // 
        lblTieuDe.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(30, 41, 59);
        lblTieuDe.Location = new Point(28, 58);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(364, 26);
        lblTieuDe.TabIndex = 1;
        lblTieuDe.Text = "Đăng nhập";
        lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblHuongDan
        // 
        lblHuongDan.Font = new Font("Segoe UI", 9F);
        lblHuongDan.ForeColor = Color.FromArgb(100, 116, 139);
        lblHuongDan.Location = new Point(28, 88);
        lblHuongDan.Name = "lblHuongDan";
        lblHuongDan.Size = new Size(364, 22);
        lblHuongDan.TabIndex = 2;
        lblHuongDan.Text = "Nhập tên đăng nhập và mật khẩu để tiếp tục.";
        lblHuongDan.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblTenDangNhap
        // 
        lblTenDangNhap.Font = new Font("Segoe UI", 9.5F);
        lblTenDangNhap.ForeColor = Color.FromArgb(51, 65, 85);
        lblTenDangNhap.Location = new Point(28, 124);
        lblTenDangNhap.Name = "lblTenDangNhap";
        lblTenDangNhap.Size = new Size(364, 20);
        lblTenDangNhap.TabIndex = 3;
        lblTenDangNhap.Text = "Tên đăng nhập";
        // 
        // txtTenDangNhap
        // 
        txtTenDangNhap.BorderStyle = BorderStyle.FixedSingle;
        txtTenDangNhap.Font = new Font("Segoe UI", 10F);
        txtTenDangNhap.Location = new Point(28, 147);
        txtTenDangNhap.Name = "txtTenDangNhap";
        txtTenDangNhap.Size = new Size(364, 25);
        txtTenDangNhap.TabIndex = 4;
        // 
        // lblMatKhau
        // 
        lblMatKhau.Font = new Font("Segoe UI", 9.5F);
        lblMatKhau.ForeColor = Color.FromArgb(51, 65, 85);
        lblMatKhau.Location = new Point(28, 184);
        lblMatKhau.Name = "lblMatKhau";
        lblMatKhau.Size = new Size(364, 20);
        lblMatKhau.TabIndex = 5;
        lblMatKhau.Text = "Mật khẩu";
        // 
        // txtMatKhau
        // 
        txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
        txtMatKhau.Font = new Font("Segoe UI", 10F);
        txtMatKhau.Location = new Point(28, 207);
        txtMatKhau.Name = "txtMatKhau";
        txtMatKhau.Size = new Size(294, 25);
        txtMatKhau.TabIndex = 6;
        txtMatKhau.UseSystemPasswordChar = true;
        // 
        // btnHienMatKhau
        // 
        btnHienMatKhau.BackColor = Color.FromArgb(241, 245, 249);
        btnHienMatKhau.Cursor = Cursors.Hand;
        btnHienMatKhau.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnHienMatKhau.FlatStyle = FlatStyle.Flat;
        btnHienMatKhau.Font = new Font("Segoe UI", 9F);
        btnHienMatKhau.ForeColor = Color.FromArgb(51, 65, 85);
        btnHienMatKhau.Location = new Point(328, 206);
        btnHienMatKhau.Name = "btnHienMatKhau";
        btnHienMatKhau.Size = new Size(64, 27);
        btnHienMatKhau.TabIndex = 7;
        btnHienMatKhau.Text = "Hiện";
        btnHienMatKhau.UseVisualStyleBackColor = false;
        btnHienMatKhau.Click += btnHienMatKhau_Click;
        // 
        // lblTrangThai
        // 
        lblTrangThai.Font = new Font("Segoe UI", 9F);
        lblTrangThai.ForeColor = Color.FromArgb(220, 38, 38);
        lblTrangThai.Location = new Point(28, 242);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(364, 38);
        lblTrangThai.TabIndex = 8;
        lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnDangNhap
        // 
        btnDangNhap.BackColor = Color.FromArgb(31, 78, 121);
        btnDangNhap.Cursor = Cursors.Hand;
        btnDangNhap.FlatAppearance.BorderSize = 0;
        btnDangNhap.FlatStyle = FlatStyle.Flat;
        btnDangNhap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnDangNhap.ForeColor = Color.White;
        btnDangNhap.Location = new Point(28, 290);
        btnDangNhap.Name = "btnDangNhap";
        btnDangNhap.Size = new Size(364, 38);
        btnDangNhap.TabIndex = 9;
        btnDangNhap.Text = "Đăng nhập";
        btnDangNhap.UseVisualStyleBackColor = false;
        btnDangNhap.Click += btnDangNhap_Click;
        // 
        // btnDangKy
        // 
        btnDangKy.BackColor = Color.FromArgb(241, 245, 249);
        btnDangKy.Cursor = Cursors.Hand;
        btnDangKy.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnDangKy.FlatStyle = FlatStyle.Flat;
        btnDangKy.Font = new Font("Segoe UI", 9.5F);
        btnDangKy.ForeColor = Color.FromArgb(30, 41, 59);
        btnDangKy.Location = new Point(28, 340);
        btnDangKy.Name = "btnDangKy";
        btnDangKy.Size = new Size(364, 36);
        btnDangKy.TabIndex = 10;
        btnDangKy.Text = "Đăng ký";
        btnDangKy.UseVisualStyleBackColor = false;
        btnDangKy.Click += btnDangKy_Click;
        // 
        // DangNhapForm
        // 
        AcceptButton = btnDangNhap;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 246, 249);
        ClientSize = new Size(480, 472);
        Controls.Add(pnlKhung);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimumSize = new Size(480, 500);
        Name = "DangNhapForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý thư viện - Đăng nhập";
        pnlKhung.ResumeLayout(false);
        pnlKhung.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlKhung = null!;
    private Label lblTenUngDung = null!;
    private Label lblTieuDe = null!;
    private Label lblHuongDan = null!;
    private Label lblTenDangNhap = null!;
    private TextBox txtTenDangNhap = null!;
    private Label lblMatKhau = null!;
    private TextBox txtMatKhau = null!;
    private Button btnHienMatKhau = null!;
    private Label lblTrangThai = null!;
    private Button btnDangNhap = null!;
    private Button btnDangKy = null!;
}
