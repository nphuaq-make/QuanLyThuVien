namespace UngDungQuanLyThuVien.Forms;

partial class DangKyForm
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
        lblTieuDe = new Label();
        lblHuongDan = new Label();
        lblTenDangNhap = new Label();
        txtTenDangNhap = new TextBox();
        lblMatKhau = new Label();
        txtMatKhau = new TextBox();
        btnHienMatKhau = new Button();
        lblXacNhanMatKhau = new Label();
        txtXacNhanMatKhau = new TextBox();
        lblTrangThai = new Label();
        btnDangKy = new Button();
        btnQuayLai = new Button();
        pnlKhung.SuspendLayout();
        SuspendLayout();
        // 
        // pnlKhung
        // 
        pnlKhung.Anchor = AnchorStyles.None;
        pnlKhung.BackColor = Color.White;
        pnlKhung.BorderStyle = BorderStyle.FixedSingle;
        pnlKhung.Controls.Add(lblTieuDe);
        pnlKhung.Controls.Add(lblHuongDan);
        pnlKhung.Controls.Add(lblTenDangNhap);
        pnlKhung.Controls.Add(txtTenDangNhap);
        pnlKhung.Controls.Add(lblMatKhau);
        pnlKhung.Controls.Add(txtMatKhau);
        pnlKhung.Controls.Add(btnHienMatKhau);
        pnlKhung.Controls.Add(lblXacNhanMatKhau);
        pnlKhung.Controls.Add(txtXacNhanMatKhau);
        pnlKhung.Controls.Add(lblTrangThai);
        pnlKhung.Controls.Add(btnDangKy);
        pnlKhung.Controls.Add(btnQuayLai);
        pnlKhung.Location = new Point(30, 30);
        pnlKhung.Name = "pnlKhung";
        pnlKhung.Size = new Size(420, 456);
        pnlKhung.TabIndex = 0;
        // 
        // lblTieuDe
        // 
        lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(31, 78, 121);
        lblTieuDe.Location = new Point(28, 22);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(364, 30);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "Đăng ký tài khoản";
        lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblHuongDan
        // 
        lblHuongDan.Font = new Font("Segoe UI", 8.5F);
        lblHuongDan.ForeColor = Color.FromArgb(100, 116, 139);
        lblHuongDan.Location = new Point(28, 56);
        lblHuongDan.Name = "lblHuongDan";
        lblHuongDan.Size = new Size(364, 34);
        lblHuongDan.TabIndex = 1;
        lblHuongDan.Text = "Tên đăng nhập 3–30 ký tự (chữ không dấu, số, _). Mật khẩu 6–128 ký tự.";
        lblHuongDan.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblTenDangNhap
        // 
        lblTenDangNhap.Font = new Font("Segoe UI", 9.5F);
        lblTenDangNhap.ForeColor = Color.FromArgb(51, 65, 85);
        lblTenDangNhap.Location = new Point(28, 100);
        lblTenDangNhap.Name = "lblTenDangNhap";
        lblTenDangNhap.Size = new Size(364, 20);
        lblTenDangNhap.TabIndex = 2;
        lblTenDangNhap.Text = "Tên đăng nhập";
        // 
        // txtTenDangNhap
        // 
        txtTenDangNhap.BorderStyle = BorderStyle.FixedSingle;
        txtTenDangNhap.Font = new Font("Segoe UI", 10F);
        txtTenDangNhap.Location = new Point(28, 123);
        txtTenDangNhap.Name = "txtTenDangNhap";
        txtTenDangNhap.Size = new Size(364, 25);
        txtTenDangNhap.TabIndex = 3;
        // 
        // lblMatKhau
        // 
        lblMatKhau.Font = new Font("Segoe UI", 9.5F);
        lblMatKhau.ForeColor = Color.FromArgb(51, 65, 85);
        lblMatKhau.Location = new Point(28, 160);
        lblMatKhau.Name = "lblMatKhau";
        lblMatKhau.Size = new Size(364, 20);
        lblMatKhau.TabIndex = 4;
        lblMatKhau.Text = "Mật khẩu";
        // 
        // txtMatKhau
        // 
        txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
        txtMatKhau.Font = new Font("Segoe UI", 10F);
        txtMatKhau.Location = new Point(28, 183);
        txtMatKhau.Name = "txtMatKhau";
        txtMatKhau.Size = new Size(294, 25);
        txtMatKhau.TabIndex = 5;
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
        btnHienMatKhau.Location = new Point(328, 182);
        btnHienMatKhau.Name = "btnHienMatKhau";
        btnHienMatKhau.Size = new Size(64, 27);
        btnHienMatKhau.TabIndex = 6;
        btnHienMatKhau.Text = "Hiện";
        btnHienMatKhau.UseVisualStyleBackColor = false;
        btnHienMatKhau.Click += btnHienMatKhau_Click;
        // 
        // lblXacNhanMatKhau
        // 
        lblXacNhanMatKhau.Font = new Font("Segoe UI", 9.5F);
        lblXacNhanMatKhau.ForeColor = Color.FromArgb(51, 65, 85);
        lblXacNhanMatKhau.Location = new Point(28, 220);
        lblXacNhanMatKhau.Name = "lblXacNhanMatKhau";
        lblXacNhanMatKhau.Size = new Size(364, 20);
        lblXacNhanMatKhau.TabIndex = 7;
        lblXacNhanMatKhau.Text = "Xác nhận mật khẩu";
        // 
        // txtXacNhanMatKhau
        // 
        txtXacNhanMatKhau.BorderStyle = BorderStyle.FixedSingle;
        txtXacNhanMatKhau.Font = new Font("Segoe UI", 10F);
        txtXacNhanMatKhau.Location = new Point(28, 243);
        txtXacNhanMatKhau.Name = "txtXacNhanMatKhau";
        txtXacNhanMatKhau.Size = new Size(364, 25);
        txtXacNhanMatKhau.TabIndex = 8;
        txtXacNhanMatKhau.UseSystemPasswordChar = true;
        // 
        // lblTrangThai
        // 
        lblTrangThai.Font = new Font("Segoe UI", 9F);
        lblTrangThai.ForeColor = Color.FromArgb(220, 38, 38);
        lblTrangThai.Location = new Point(28, 278);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(364, 44);
        lblTrangThai.TabIndex = 9;
        lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnDangKy
        // 
        btnDangKy.BackColor = Color.FromArgb(31, 78, 121);
        btnDangKy.Cursor = Cursors.Hand;
        btnDangKy.FlatAppearance.BorderSize = 0;
        btnDangKy.FlatStyle = FlatStyle.Flat;
        btnDangKy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnDangKy.ForeColor = Color.White;
        btnDangKy.Location = new Point(28, 332);
        btnDangKy.Name = "btnDangKy";
        btnDangKy.Size = new Size(364, 38);
        btnDangKy.TabIndex = 10;
        btnDangKy.Text = "Đăng ký";
        btnDangKy.UseVisualStyleBackColor = false;
        btnDangKy.Click += btnDangKy_Click;
        // 
        // btnQuayLai
        // 
        btnQuayLai.BackColor = Color.FromArgb(241, 245, 249);
        btnQuayLai.Cursor = Cursors.Hand;
        btnQuayLai.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnQuayLai.FlatStyle = FlatStyle.Flat;
        btnQuayLai.Font = new Font("Segoe UI", 9.5F);
        btnQuayLai.ForeColor = Color.FromArgb(30, 41, 59);
        btnQuayLai.Location = new Point(28, 382);
        btnQuayLai.Name = "btnQuayLai";
        btnQuayLai.Size = new Size(364, 36);
        btnQuayLai.TabIndex = 11;
        btnQuayLai.Text = "Quay lại đăng nhập";
        btnQuayLai.UseVisualStyleBackColor = false;
        btnQuayLai.Click += btnQuayLai_Click;
        // 
        // DangKyForm
        // 
        AcceptButton = btnDangKy;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 246, 249);
        CancelButton = btnQuayLai;
        ClientSize = new Size(480, 516);
        Controls.Add(pnlKhung);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimumSize = new Size(480, 540);
        Name = "DangKyForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý thư viện - Đăng ký tài khoản";
        pnlKhung.ResumeLayout(false);
        pnlKhung.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlKhung = null!;
    private Label lblTieuDe = null!;
    private Label lblHuongDan = null!;
    private Label lblTenDangNhap = null!;
    private TextBox txtTenDangNhap = null!;
    private Label lblMatKhau = null!;
    private TextBox txtMatKhau = null!;
    private Button btnHienMatKhau = null!;
    private Label lblXacNhanMatKhau = null!;
    private TextBox txtXacNhanMatKhau = null!;
    private Label lblTrangThai = null!;
    private Button btnDangKy = null!;
    private Button btnQuayLai = null!;
}
