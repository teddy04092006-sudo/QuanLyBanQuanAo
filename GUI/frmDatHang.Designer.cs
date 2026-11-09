namespace QuanLyBanQuanAo.GUI
{
    partial class frmDatHang
    {
        private System.ComponentModel.IContainer components = null;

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
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.grpKhach = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDienThoai = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtHoTenKhach = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.grpXemTruoc = new System.Windows.Forms.GroupBox();
            this.picXemTruoc = new System.Windows.Forms.PictureBox();
            this.lblThongTinSP = new System.Windows.Forms.Label();
            this.grpSanPham = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cboLocLoaiThoiTrang = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.nudSoLuongMua = new System.Windows.Forms.NumericUpDown();
            this.btnThemVaoGio = new System.Windows.Forms.Button();
            this.dgvSanPham = new System.Windows.Forms.DataGridView();
            this.grpGioHang = new System.Windows.Forms.GroupBox();
            this.dgvGioHang = new System.Windows.Forms.DataGridView();
            this.btnXoaSP = new System.Windows.Forms.Button();
            this.btnXoaHet = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTongTien = new System.Windows.Forms.TextBox();
            this.grpThanhToan = new System.Windows.Forms.GroupBox();
            this.rdoTienMat = new System.Windows.Forms.RadioButton();
            this.rdoChuyenKhoan = new System.Windows.Forms.RadioButton();
            this.btnXacNhanDatHang = new System.Windows.Forms.Button();
            this.pnlNoiDung.SuspendLayout();
            this.grpKhach.SuspendLayout();
            this.grpXemTruoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picXemTruoc)).BeginInit();
            this.grpSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongMua)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            this.grpGioHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).BeginInit();
            this.grpThanhToan.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlNoiDung  (vùng chứa toàn bộ nội dung; banner được thêm bằng code, Dock Top)
            // 
            this.pnlNoiDung.AutoScroll = true;
            this.pnlNoiDung.AutoScrollMinSize = new System.Drawing.Size(1300, 790);
            this.pnlNoiDung.Controls.Add(this.grpKhach);
            this.pnlNoiDung.Controls.Add(this.grpXemTruoc);
            this.pnlNoiDung.Controls.Add(this.grpSanPham);
            this.pnlNoiDung.Controls.Add(this.grpGioHang);
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.TabIndex = 0;
            // 
            // grpKhach  : THÔNG TIN KHÁCH HÀNG (trên trái)
            // 
            this.grpKhach.Controls.Add(this.label5);
            this.grpKhach.Controls.Add(this.txtDienThoai);
            this.grpKhach.Controls.Add(this.label4);
            this.grpKhach.Controls.Add(this.txtHoTenKhach);
            this.grpKhach.Controls.Add(this.label6);
            this.grpKhach.Controls.Add(this.txtDiaChi);
            this.grpKhach.Location = new System.Drawing.Point(16, 8);
            this.grpKhach.Name = "grpKhach";
            this.grpKhach.Size = new System.Drawing.Size(440, 270);
            this.grpKhach.TabIndex = 0;
            this.grpKhach.TabStop = false;
            this.grpKhach.Text = "Thông tin khách hàng";
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 38);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 20);
            this.label5.Text = "Số điện thoại";
            // 
            this.txtDienThoai.Location = new System.Drawing.Point(16, 62);
            this.txtDienThoai.MaxLength = 10;
            this.txtDienThoai.Name = "txtDienThoai";
            this.txtDienThoai.Size = new System.Drawing.Size(408, 26);
            this.txtDienThoai.TabIndex = 0;
            this.txtDienThoai.TextChanged += new System.EventHandler(this.txtDienThoai_TextChanged);
            this.txtDienThoai.Leave += new System.EventHandler(this.txtDienThoai_Leave);
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 112);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 20);
            this.label4.Text = "Họ tên khách";
            // 
            this.txtHoTenKhach.Location = new System.Drawing.Point(16, 136);
            this.txtHoTenKhach.Name = "txtHoTenKhach";
            this.txtHoTenKhach.Size = new System.Drawing.Size(408, 26);
            this.txtHoTenKhach.TabIndex = 1;
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(16, 186);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 20);
            this.label6.Text = "Địa chỉ";
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(16, 210);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(408, 26);
            this.txtDiaChi.TabIndex = 2;
            // 
            // grpXemTruoc : XEM TRƯỚC SẢN PHẨM (dưới trái, co giãn theo chiều cao)
            // 
            this.grpXemTruoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.grpXemTruoc.Controls.Add(this.picXemTruoc);
            this.grpXemTruoc.Controls.Add(this.lblThongTinSP);
            this.grpXemTruoc.Location = new System.Drawing.Point(16, 286);
            this.grpXemTruoc.Name = "grpXemTruoc";
            this.grpXemTruoc.Size = new System.Drawing.Size(440, 496);
            this.grpXemTruoc.TabIndex = 3;
            this.grpXemTruoc.TabStop = false;
            this.grpXemTruoc.Text = "Xem trước sản phẩm";
            // 
            this.picXemTruoc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.picXemTruoc.BackColor = System.Drawing.Color.FromArgb(244, 247, 252);
            this.picXemTruoc.Location = new System.Drawing.Point(16, 34);
            this.picXemTruoc.Name = "picXemTruoc";
            this.picXemTruoc.Size = new System.Drawing.Size(408, 346);
            this.picXemTruoc.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picXemTruoc.TabStop = false;
            // 
            this.lblThongTinSP.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblThongTinSP.Location = new System.Drawing.Point(16, 390);
            this.lblThongTinSP.Name = "lblThongTinSP";
            this.lblThongTinSP.Size = new System.Drawing.Size(408, 90);
            this.lblThongTinSP.Text = "Chọn sản phẩm để xem trước hình ảnh và thông số";
            // 
            // grpSanPham : CHỌN SẢN PHẨM (trên phải)
            // 
            this.grpSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpSanPham.Controls.Add(this.label1);
            this.grpSanPham.Controls.Add(this.cboLocLoaiThoiTrang);
            this.grpSanPham.Controls.Add(this.label2);
            this.grpSanPham.Controls.Add(this.nudSoLuongMua);
            this.grpSanPham.Controls.Add(this.btnThemVaoGio);
            this.grpSanPham.Controls.Add(this.dgvSanPham);
            this.grpSanPham.Location = new System.Drawing.Point(472, 8);
            this.grpSanPham.Name = "grpSanPham";
            this.grpSanPham.Size = new System.Drawing.Size(1012, 300);
            this.grpSanPham.TabIndex = 1;
            this.grpSanPham.TabStop = false;
            this.grpSanPham.Text = "Chọn sản phẩm";
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 20);
            this.label1.Text = "Lọc thời trang";
            // 
            this.cboLocLoaiThoiTrang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocLoaiThoiTrang.FormattingEnabled = true;
            this.cboLocLoaiThoiTrang.Location = new System.Drawing.Point(140, 38);
            this.cboLocLoaiThoiTrang.Name = "cboLocLoaiThoiTrang";
            this.cboLocLoaiThoiTrang.Size = new System.Drawing.Size(260, 28);
            this.cboLocLoaiThoiTrang.TabIndex = 0;
            this.cboLocLoaiThoiTrang.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(440, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 20);
            this.label2.Text = "Số lượng mua";
            // 
            this.nudSoLuongMua.Location = new System.Drawing.Point(560, 38);
            this.nudSoLuongMua.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            this.nudSoLuongMua.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoLuongMua.Name = "nudSoLuongMua";
            this.nudSoLuongMua.Size = new System.Drawing.Size(80, 26);
            this.nudSoLuongMua.TabIndex = 1;
            this.nudSoLuongMua.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            this.btnThemVaoGio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThemVaoGio.Location = new System.Drawing.Point(840, 30);
            this.btnThemVaoGio.Name = "btnThemVaoGio";
            this.btnThemVaoGio.Size = new System.Drawing.Size(156, 44);
            this.btnThemVaoGio.TabIndex = 2;
            this.btnThemVaoGio.Text = "Thêm vào giỏ";
            this.btnThemVaoGio.UseVisualStyleBackColor = true;
            this.btnThemVaoGio.Click += new System.EventHandler(this.btnThemVaoGio_Click);
            // 
            this.dgvSanPham.AllowUserToAddRows = false;
            this.dgvSanPham.AllowUserToDeleteRows = false;
            this.dgvSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSanPham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSanPham.Location = new System.Drawing.Point(16, 88);
            this.dgvSanPham.MultiSelect = false;
            this.dgvSanPham.Name = "dgvSanPham";
            this.dgvSanPham.ReadOnly = true;
            this.dgvSanPham.RowHeadersWidth = 62;
            this.dgvSanPham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSanPham.Size = new System.Drawing.Size(980, 196);
            this.dgvSanPham.TabIndex = 3;
            // 
            // grpGioHang : GIỎ HÀNG + TỔNG TIỀN + THANH TOÁN (dưới phải)
            // 
            this.grpGioHang.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpGioHang.Controls.Add(this.dgvGioHang);
            this.grpGioHang.Controls.Add(this.btnXoaSP);
            this.grpGioHang.Controls.Add(this.btnXoaHet);
            this.grpGioHang.Controls.Add(this.label3);
            this.grpGioHang.Controls.Add(this.txtTongTien);
            this.grpGioHang.Controls.Add(this.grpThanhToan);
            this.grpGioHang.Controls.Add(this.btnXacNhanDatHang);
            this.grpGioHang.Location = new System.Drawing.Point(472, 316);
            this.grpGioHang.Name = "grpGioHang";
            this.grpGioHang.Size = new System.Drawing.Size(1012, 466);
            this.grpGioHang.TabIndex = 2;
            this.grpGioHang.TabStop = false;
            this.grpGioHang.Text = "Giỏ hàng";
            // 
            this.dgvGioHang.AllowUserToAddRows = false;
            this.dgvGioHang.AllowUserToDeleteRows = false;
            this.dgvGioHang.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvGioHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGioHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGioHang.Location = new System.Drawing.Point(16, 34);
            this.dgvGioHang.MultiSelect = false;
            this.dgvGioHang.Name = "dgvGioHang";
            this.dgvGioHang.ReadOnly = true;
            this.dgvGioHang.RowHeadersWidth = 62;
            this.dgvGioHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGioHang.Size = new System.Drawing.Size(980, 220);
            this.dgvGioHang.TabIndex = 0;
            // 
            this.btnXoaSP.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXoaSP.Location = new System.Drawing.Point(646, 262);
            this.btnXoaSP.Name = "btnXoaSP";
            this.btnXoaSP.Size = new System.Drawing.Size(170, 40);
            this.btnXoaSP.TabIndex = 1;
            this.btnXoaSP.Text = "Xóa sản phẩm";
            this.btnXoaSP.UseVisualStyleBackColor = true;
            this.btnXoaSP.Click += new System.EventHandler(this.btnXoaSP_Click);
            // 
            this.btnXoaHet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXoaHet.Location = new System.Drawing.Point(826, 262);
            this.btnXoaHet.Name = "btnXoaHet";
            this.btnXoaHet.Size = new System.Drawing.Size(170, 40);
            this.btnXoaHet.TabIndex = 2;
            this.btnXoaHet.Text = "Xóa hết giỏ";
            this.btnXoaHet.UseVisualStyleBackColor = true;
            this.btnXoaHet.Click += new System.EventHandler(this.btnXoaHet_Click);
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 316);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 20);
            this.label3.Text = "Tổng tiền (VNĐ)";
            // 
            this.txtTongTien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtTongTien.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtTongTien.Location = new System.Drawing.Point(16, 342);
            this.txtTongTien.Name = "txtTongTien";
            this.txtTongTien.ReadOnly = true;
            this.txtTongTien.Size = new System.Drawing.Size(300, 38);
            this.txtTongTien.TabIndex = 3;
            this.txtTongTien.Text = "0";
            this.txtTongTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // grpThanhToan
            // 
            this.grpThanhToan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.grpThanhToan.Controls.Add(this.rdoTienMat);
            this.grpThanhToan.Controls.Add(this.rdoChuyenKhoan);
            this.grpThanhToan.Location = new System.Drawing.Point(500, 310);
            this.grpThanhToan.Name = "grpThanhToan";
            this.grpThanhToan.Size = new System.Drawing.Size(496, 70);
            this.grpThanhToan.TabIndex = 4;
            this.grpThanhToan.TabStop = false;
            this.grpThanhToan.Text = "Hình thức thanh toán";
            // 
            this.rdoTienMat.AutoSize = true;
            this.rdoTienMat.Checked = true;
            this.rdoTienMat.Location = new System.Drawing.Point(20, 32);
            this.rdoTienMat.Name = "rdoTienMat";
            this.rdoTienMat.Size = new System.Drawing.Size(96, 24);
            this.rdoTienMat.TabIndex = 0;
            this.rdoTienMat.TabStop = true;
            this.rdoTienMat.Text = "Tiền mặt";
            this.rdoTienMat.UseVisualStyleBackColor = true;
            // 
            this.rdoChuyenKhoan.AutoSize = true;
            this.rdoChuyenKhoan.Location = new System.Drawing.Point(220, 32);
            this.rdoChuyenKhoan.Name = "rdoChuyenKhoan";
            this.rdoChuyenKhoan.Size = new System.Drawing.Size(180, 24);
            this.rdoChuyenKhoan.TabIndex = 1;
            this.rdoChuyenKhoan.Text = "Chuyển khoản (QR)";
            this.rdoChuyenKhoan.UseVisualStyleBackColor = true;
            // 
            this.btnXacNhanDatHang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXacNhanDatHang.Location = new System.Drawing.Point(500, 390);
            this.btnXacNhanDatHang.Name = "btnXacNhanDatHang";
            this.btnXacNhanDatHang.Size = new System.Drawing.Size(496, 56);
            this.btnXacNhanDatHang.TabIndex = 5;
            this.btnXacNhanDatHang.Text = "Đặt hàng";
            this.btnXacNhanDatHang.UseVisualStyleBackColor = true;
            this.btnXacNhanDatHang.Click += new System.EventHandler(this.btnXacNhanDatHang_Click);
            // 
            // frmDatHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1500, 880);
            this.Controls.Add(this.pnlNoiDung);
            this.MinimumSize = new System.Drawing.Size(1200, 700);
            this.Name = "frmDatHang";
            this.Text = "Giỏ hàng & Đặt hàng";
            this.Load += new System.EventHandler(this.frmDatHang_Load);
            this.pnlNoiDung.ResumeLayout(false);
            this.grpKhach.ResumeLayout(false);
            this.grpKhach.PerformLayout();
            this.grpXemTruoc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picXemTruoc)).EndInit();
            this.grpSanPham.ResumeLayout(false);
            this.grpSanPham.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongMua)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            this.grpGioHang.ResumeLayout(false);
            this.grpGioHang.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).EndInit();
            this.grpThanhToan.ResumeLayout(false);
            this.grpThanhToan.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlNoiDung;
        private System.Windows.Forms.GroupBox grpKhach;
        private System.Windows.Forms.GroupBox grpXemTruoc;
        private System.Windows.Forms.GroupBox grpSanPham;
        private System.Windows.Forms.GroupBox grpGioHang;
        private System.Windows.Forms.ComboBox cboLocLoaiThoiTrang;
        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.PictureBox picXemTruoc;
        private System.Windows.Forms.NumericUpDown nudSoLuongMua;
        private System.Windows.Forms.Button btnThemVaoGio;
        private System.Windows.Forms.DataGridView dgvGioHang;
        private System.Windows.Forms.TextBox txtTongTien;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtHoTenKhach;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.TextBox txtDienThoai;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnXacNhanDatHang;
        private System.Windows.Forms.Label lblThongTinSP;
        private System.Windows.Forms.GroupBox grpThanhToan;
        private System.Windows.Forms.RadioButton rdoTienMat;
        private System.Windows.Forms.RadioButton rdoChuyenKhoan;
        private System.Windows.Forms.Button btnXoaSP;
        private System.Windows.Forms.Button btnXoaHet;
    }
}
