namespace QuanLyBanQuanAo.GUI
{
    partial class frmBaoCaoDoanhThu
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.gbDieuKien = new System.Windows.Forms.GroupBox();
            this.tblDieuKien = new System.Windows.Forms.TableLayoutPanel();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpTu = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpDen = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.cboKieu = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cboChiSo = new System.Windows.Forms.ComboBox();
            this.flpNut = new System.Windows.Forms.FlowLayoutPanel();
            this.btnExcel = new System.Windows.Forms.Button();
            this.btnXem = new System.Windows.Forms.Button();
            this.tblKpi = new System.Windows.Forms.TableLayoutPanel();
            this.pnlThe1 = new System.Windows.Forms.Panel();
            this.lblSoHD = new System.Windows.Forms.Label();
            this.lblCap1 = new System.Windows.Forms.Label();
            this.pnlThe2 = new System.Windows.Forms.Panel();
            this.lblDoanhThu = new System.Windows.Forms.Label();
            this.lblCap2 = new System.Windows.Forms.Label();
            this.pnlThe3 = new System.Windows.Forms.Panel();
            this.lblLoiNhuan = new System.Windows.Forms.Label();
            this.lblCap3 = new System.Windows.Forms.Label();
            this.tblNoiDung = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBieuDo = new System.Windows.Forms.Panel();
            this.dgvBaoCao = new System.Windows.Forms.DataGridView();
            this.pnlDuoi = new System.Windows.Forms.Panel();
            this.btnDong = new System.Windows.Forms.Button();
            this.gbDieuKien.SuspendLayout();
            this.tblDieuKien.SuspendLayout();
            this.flpNut.SuspendLayout();
            this.tblKpi.SuspendLayout();
            this.pnlThe1.SuspendLayout();
            this.pnlThe2.SuspendLayout();
            this.pnlThe3.SuspendLayout();
            this.tblNoiDung.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).BeginInit();
            this.pnlDuoi.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(16, 33, 76);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1455, 62);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "BÁO CÁO THỐNG KÊ";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gbDieuKien
            // 
            this.gbDieuKien.Controls.Add(this.tblDieuKien);
            this.gbDieuKien.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbDieuKien.Name = "gbDieuKien";
            this.gbDieuKien.Padding = new System.Windows.Forms.Padding(16, 30, 16, 8);
            this.gbDieuKien.Size = new System.Drawing.Size(1455, 160);
            this.gbDieuKien.TabIndex = 1;
            this.gbDieuKien.TabStop = false;
            this.gbDieuKien.Text = "Điều kiện báo cáo & thống kê";
            // 
            // tblDieuKien
            // 
            this.tblDieuKien.ColumnCount = 6;
            this.tblDieuKien.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tblDieuKien.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tblDieuKien.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tblDieuKien.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tblDieuKien.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tblDieuKien.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.tblDieuKien.Controls.Add(this.label5, 0, 0);
            this.tblDieuKien.Controls.Add(this.dtpTu, 1, 0);
            this.tblDieuKien.Controls.Add(this.label6, 2, 0);
            this.tblDieuKien.Controls.Add(this.dtpDen, 3, 0);
            this.tblDieuKien.Controls.Add(this.label7, 4, 0);
            this.tblDieuKien.Controls.Add(this.cboKieu, 5, 0);
            this.tblDieuKien.Controls.Add(this.label8, 0, 1);
            this.tblDieuKien.Controls.Add(this.cboChiSo, 1, 1);
            this.tblDieuKien.Controls.Add(this.flpNut, 2, 1);
            this.tblDieuKien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblDieuKien.Name = "tblDieuKien";
            this.tblDieuKien.RowCount = 2;
            this.tblDieuKien.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblDieuKien.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblDieuKien.Size = new System.Drawing.Size(1423, 122);
            this.tblDieuKien.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label5.AutoSize = true;
            this.label5.Name = "label5";
            this.label5.Text = "Từ ngày";
            // 
            // dtpTu
            // 
            this.dtpTu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpTu.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTu.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
            this.dtpTu.Name = "dtpTu";
            this.dtpTu.TabIndex = 0;
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label6.AutoSize = true;
            this.label6.Name = "label6";
            this.label6.Text = "Đến ngày";
            // 
            // dtpDen
            // 
            this.dtpDen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpDen.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDen.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
            this.dtpDen.Name = "dtpDen";
            this.dtpDen.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label7.AutoSize = true;
            this.label7.Name = "label7";
            this.label7.Text = "Thống kê";
            // 
            // cboKieu
            // 
            this.cboKieu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboKieu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKieu.FormattingEnabled = true;
            this.cboKieu.Name = "cboKieu";
            this.cboKieu.TabIndex = 2;
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label8.AutoSize = true;
            this.label8.Name = "label8";
            this.label8.Text = "Biểu đồ theo";
            // 
            // cboChiSo
            // 
            this.cboChiSo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboChiSo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChiSo.FormattingEnabled = true;
            this.cboChiSo.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
            this.cboChiSo.Name = "cboChiSo";
            this.cboChiSo.TabIndex = 3;
            // 
            // flpNut
            // 
            this.flpNut.Controls.Add(this.btnExcel);
            this.flpNut.Controls.Add(this.btnXem);
            this.flpNut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpNut.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpNut.Name = "flpNut";
            this.flpNut.TabIndex = 4;
            this.tblDieuKien.SetColumnSpan(this.flpNut, 4);
            // 
            // btnExcel
            // 
            this.btnExcel.Margin = new System.Windows.Forms.Padding(8, 4, 0, 4);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(160, 46);
            this.btnExcel.TabIndex = 1;
            this.btnExcel.Text = "Xuất Excel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // btnXem
            // 
            this.btnXem.Margin = new System.Windows.Forms.Padding(8, 4, 0, 4);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(180, 46);
            this.btnXem.TabIndex = 0;
            this.btnXem.Text = "Xem báo cáo";
            this.btnXem.UseVisualStyleBackColor = true;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // tblKpi
            // 
            this.tblKpi.ColumnCount = 3;
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tblKpi.Controls.Add(this.pnlThe1, 0, 0);
            this.tblKpi.Controls.Add(this.pnlThe2, 1, 0);
            this.tblKpi.Controls.Add(this.pnlThe3, 2, 0);
            this.tblKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblKpi.Name = "tblKpi";
            this.tblKpi.RowCount = 1;
            this.tblKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblKpi.Size = new System.Drawing.Size(1455, 120);
            this.tblKpi.TabIndex = 2;
            // 
            // pnlThe1
            // 
            this.pnlThe1.BackColor = System.Drawing.Color.White;
            this.pnlThe1.Controls.Add(this.lblSoHD);
            this.pnlThe1.Controls.Add(this.lblCap1);
            this.pnlThe1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlThe1.Margin = new System.Windows.Forms.Padding(0, 12, 12, 12);
            this.pnlThe1.Name = "pnlThe1";
            this.pnlThe1.Padding = new System.Windows.Forms.Padding(22, 8, 8, 8);
            this.pnlThe1.TabIndex = 0;
            // 
            // lblSoHD
            // 
            this.lblSoHD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSoHD.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoHD.ForeColor = System.Drawing.Color.FromArgb(16, 33, 76);
            this.lblSoHD.Name = "lblSoHD";
            this.lblSoHD.Text = "0";
            this.lblSoHD.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCap1
            // 
            this.lblCap1.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCap1.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCap1.Name = "lblCap1";
            this.lblCap1.Size = new System.Drawing.Size(100, 30);
            this.lblCap1.Text = "Số hóa đơn";
            this.lblCap1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlThe2
            // 
            this.pnlThe2.BackColor = System.Drawing.Color.White;
            this.pnlThe2.Controls.Add(this.lblDoanhThu);
            this.pnlThe2.Controls.Add(this.lblCap2);
            this.pnlThe2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlThe2.Margin = new System.Windows.Forms.Padding(0, 12, 12, 12);
            this.pnlThe2.Name = "pnlThe2";
            this.pnlThe2.Padding = new System.Windows.Forms.Padding(22, 8, 8, 8);
            this.pnlThe2.TabIndex = 1;
            // 
            // lblDoanhThu
            // 
            this.lblDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDoanhThu.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoanhThu.ForeColor = System.Drawing.Color.FromArgb(16, 33, 76);
            this.lblDoanhThu.Name = "lblDoanhThu";
            this.lblDoanhThu.Text = "0";
            this.lblDoanhThu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCap2
            // 
            this.lblCap2.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCap2.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCap2.Name = "lblCap2";
            this.lblCap2.Size = new System.Drawing.Size(100, 30);
            this.lblCap2.Text = "Doanh thu (VNĐ)";
            this.lblCap2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlThe3
            // 
            this.pnlThe3.BackColor = System.Drawing.Color.White;
            this.pnlThe3.Controls.Add(this.lblLoiNhuan);
            this.pnlThe3.Controls.Add(this.lblCap3);
            this.pnlThe3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlThe3.Margin = new System.Windows.Forms.Padding(0, 12, 0, 12);
            this.pnlThe3.Name = "pnlThe3";
            this.pnlThe3.Padding = new System.Windows.Forms.Padding(22, 8, 8, 8);
            this.pnlThe3.TabIndex = 2;
            // 
            // lblLoiNhuan
            // 
            this.lblLoiNhuan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLoiNhuan.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoiNhuan.ForeColor = System.Drawing.Color.FromArgb(16, 33, 76);
            this.lblLoiNhuan.Name = "lblLoiNhuan";
            this.lblLoiNhuan.Text = "0";
            this.lblLoiNhuan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCap3
            // 
            this.lblCap3.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCap3.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCap3.Name = "lblCap3";
            this.lblCap3.Size = new System.Drawing.Size(100, 30);
            this.lblCap3.Text = "Lợi nhuận gộp (VNĐ)";
            this.lblCap3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tblNoiDung
            // 
            this.tblNoiDung.ColumnCount = 1;
            this.tblNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblNoiDung.Controls.Add(this.pnlBieuDo, 0, 0);
            this.tblNoiDung.Controls.Add(this.dgvBaoCao, 0, 1);
            this.tblNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblNoiDung.Name = "tblNoiDung";
            this.tblNoiDung.RowCount = 2;
            this.tblNoiDung.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 54F));
            this.tblNoiDung.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.tblNoiDung.Size = new System.Drawing.Size(1455, 400);
            this.tblNoiDung.TabIndex = 3;
            // 
            // pnlBieuDo
            // 
            this.pnlBieuDo.BackColor = System.Drawing.Color.White;
            this.pnlBieuDo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBieuDo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlBieuDo.Name = "pnlBieuDo";
            this.pnlBieuDo.Padding = new System.Windows.Forms.Padding(10);
            this.pnlBieuDo.TabIndex = 0;
            // 
            // dgvBaoCao
            // 
            this.dgvBaoCao.AllowUserToAddRows = false;
            this.dgvBaoCao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBaoCao.Margin = new System.Windows.Forms.Padding(0);
            this.dgvBaoCao.Name = "dgvBaoCao";
            this.dgvBaoCao.ReadOnly = true;
            this.dgvBaoCao.RowHeadersVisible = false;
            this.dgvBaoCao.RowHeadersWidth = 82;
            this.dgvBaoCao.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBaoCao.TabIndex = 1;
            // 
            // pnlDuoi
            // 
            this.pnlDuoi.Controls.Add(this.btnDong);
            this.pnlDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuoi.Name = "pnlDuoi";
            this.pnlDuoi.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.pnlDuoi.Size = new System.Drawing.Size(1455, 62);
            this.pnlDuoi.TabIndex = 4;
            // 
            // btnDong
            // 
            this.btnDong.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(160, 50);
            this.btnDong.TabIndex = 0;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // frmBaoCaoDoanhThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1495, 783);
            this.Controls.Add(this.tblNoiDung);
            this.Controls.Add(this.pnlDuoi);
            this.Controls.Add(this.tblKpi);
            this.Controls.Add(this.gbDieuKien);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmBaoCaoDoanhThu";
            this.Padding = new System.Windows.Forms.Padding(20, 10, 20, 14);
            this.Text = "Báo cáo thống kê";
            this.Load += new System.EventHandler(this.frmBaoCaoDoanhThu_Load);
            this.gbDieuKien.ResumeLayout(false);
            this.tblDieuKien.ResumeLayout(false);
            this.tblDieuKien.PerformLayout();
            this.flpNut.ResumeLayout(false);
            this.tblKpi.ResumeLayout(false);
            this.pnlThe1.ResumeLayout(false);
            this.pnlThe2.ResumeLayout(false);
            this.pnlThe3.ResumeLayout(false);
            this.tblNoiDung.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).EndInit();
            this.pnlDuoi.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox gbDieuKien;
        private System.Windows.Forms.TableLayoutPanel tblDieuKien;
        private System.Windows.Forms.DateTimePicker dtpDen;
        private System.Windows.Forms.DateTimePicker dtpTu;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cboKieu;
        private System.Windows.Forms.ComboBox cboChiSo;
        private System.Windows.Forms.FlowLayoutPanel flpNut;
        private System.Windows.Forms.TableLayoutPanel tblKpi;
        private System.Windows.Forms.Panel pnlThe1;
        private System.Windows.Forms.Panel pnlThe2;
        private System.Windows.Forms.Panel pnlThe3;
        private System.Windows.Forms.Label lblSoHD;
        private System.Windows.Forms.Label lblDoanhThu;
        private System.Windows.Forms.Label lblLoiNhuan;
        private System.Windows.Forms.Label lblCap1;
        private System.Windows.Forms.Label lblCap2;
        private System.Windows.Forms.Label lblCap3;
        private System.Windows.Forms.TableLayoutPanel tblNoiDung;
        private System.Windows.Forms.Panel pnlBieuDo;
        private System.Windows.Forms.DataGridView dgvBaoCao;
        private System.Windows.Forms.Panel pnlDuoi;
        private System.Windows.Forms.Button btnDong;
    }
}
