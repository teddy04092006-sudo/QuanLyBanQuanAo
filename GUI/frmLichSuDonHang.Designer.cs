namespace QuanLyBanQuanAo.GUI
{
    partial class frmLichSuDonHang
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.gb = new System.Windows.Forms.GroupBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblTT = new System.Windows.Forms.Label();
            this.cboTT = new System.Windows.Forms.ComboBox();
            this.btnXem = new System.Windows.Forms.Button();
            this.pnlDuoi = new System.Windows.Forms.Panel();
            this.lblTong = new System.Windows.Forms.Label();
            this.btnDong = new System.Windows.Forms.Button();
            this.split = new System.Windows.Forms.SplitContainer();
            this.dgvDon = new System.Windows.Forms.DataGridView();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.dgvCT = new System.Windows.Forms.DataGridView();
            this.lblInfo = new System.Windows.Forms.Label();
            this.gb.SuspendLayout();
            this.pnlDuoi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout();
            this.split.Panel2.SuspendLayout();
            this.split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCT)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Padding = new System.Windows.Forms.Padding(10, 6, 0, 0);
            this.lblTieuDe.Size = new System.Drawing.Size(1074, 40);
            this.lblTieuDe.TabIndex = 3;
            this.lblTieuDe.Text = "LỊCH SỬ ĐƠN HÀNG CỦA BẠN";
            this.lblTieuDe.UseMnemonic = false;
            // 
            // gb
            // 
            this.gb.Controls.Add(this.lblSDT);
            this.gb.Controls.Add(this.txtSDT);
            this.gb.Controls.Add(this.lblTT);
            this.gb.Controls.Add(this.cboTT);
            this.gb.Controls.Add(this.btnXem);
            this.gb.Dock = System.Windows.Forms.DockStyle.Top;
            this.gb.Location = new System.Drawing.Point(0, 40);
            this.gb.Name = "gb";
            this.gb.Size = new System.Drawing.Size(1074, 62);
            this.gb.TabIndex = 2;
            this.gb.TabStop = false;
            this.gb.Text = "Tra cứu đơn hàng";
            // 
            // lblSDT
            // 
            this.lblSDT.Location = new System.Drawing.Point(15, 27);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.AutoSize = true; this.lblSDT.TabIndex = 0;
            this.lblSDT.Text = "Số điện thoại";
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(115, 24);
            this.txtSDT.MaxLength = 10;
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(160, 31);
            this.txtSDT.TabIndex = 1;
            // 
            // lblTT
            // 
            this.lblTT.Location = new System.Drawing.Point(295, 27);
            this.lblTT.Name = "lblTT";
            this.lblTT.AutoSize = true; this.lblTT.TabIndex = 2;
            this.lblTT.Text = "Trạng thái";
            // 
            // cboTT
            // 
            this.cboTT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTT.Items.AddRange(new object[] {
            "Tất cả",
            "Chờ xác nhận",
            "Đã thanh toán",
            "Đã hủy"});
            this.cboTT.Location = new System.Drawing.Point(370, 24);
            this.cboTT.Name = "cboTT";
            this.cboTT.Size = new System.Drawing.Size(150, 33);
            this.cboTT.TabIndex = 3;
            // 
            // btnXem
            // 
            this.btnXem.Location = new System.Drawing.Point(540, 22);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(130, 30);
            this.btnXem.TabIndex = 4;
            this.btnXem.Text = "Xem lịch sử";
            this.btnXem.UseVisualStyleBackColor = true;
            // 
            // pnlDuoi
            // 
            this.pnlDuoi.Controls.Add(this.lblTong);
            this.pnlDuoi.Controls.Add(this.btnDong);
            this.pnlDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuoi.Location = new System.Drawing.Point(0, 560);
            this.pnlDuoi.Name = "pnlDuoi";
            this.pnlDuoi.Size = new System.Drawing.Size(1074, 80);
            this.pnlDuoi.TabIndex = 1;
            // 
            // lblTong
            // 
            this.lblTong.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTong.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblTong.Location = new System.Drawing.Point(0, 0);
            this.lblTong.Name = "lblTong";
            this.lblTong.Padding = new System.Windows.Forms.Padding(10, 4, 0, 0);
            this.lblTong.Size = new System.Drawing.Size(1074, 32);
            this.lblTong.TabIndex = 0;
            this.lblTong.UseMnemonic = false;
            // 
            // btnDong
            // 
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.Location = new System.Drawing.Point(964, 38);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(100, 32);
            this.btnDong.TabIndex = 1;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            // 
            // split
            // 
            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.Location = new System.Drawing.Point(0, 102);
            this.split.Name = "split";
            this.split.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // split.Panel1
            // 
            this.split.Panel1.Controls.Add(this.dgvDon);
            this.split.Panel1.Controls.Add(this.lblKetQua);
            // 
            // split.Panel2
            // 
            this.split.Panel2.Controls.Add(this.dgvCT);
            this.split.Panel2.Controls.Add(this.lblInfo);
            this.split.Size = new System.Drawing.Size(1074, 458);
            this.split.SplitterDistance = 200;
            this.split.TabIndex = 0;
            // 
            // dgvDon
            // 
            this.dgvDon.AllowUserToAddRows = false;
            this.dgvDon.AllowUserToDeleteRows = false;
            this.dgvDon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDon.BackgroundColor = System.Drawing.Color.White;
            this.dgvDon.ColumnHeadersHeight = 46;
            this.dgvDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDon.Location = new System.Drawing.Point(0, 0);
            this.dgvDon.Name = "dgvDon";
            this.dgvDon.ReadOnly = true;
            this.dgvDon.RowHeadersVisible = false;
            this.dgvDon.RowHeadersWidth = 82;
            this.dgvDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDon.Size = new System.Drawing.Size(1074, 174);
            this.dgvDon.TabIndex = 0;
            // 
            // lblKetQua
            // 
            this.lblKetQua.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblKetQua.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKetQua.Location = new System.Drawing.Point(0, 174);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Padding = new System.Windows.Forms.Padding(10, 4, 0, 0);
            this.lblKetQua.Size = new System.Drawing.Size(1074, 26);
            this.lblKetQua.TabIndex = 1;
            this.lblKetQua.Text = "Nhập số điện thoại đã dùng khi đặt hàng để xem lại các đơn của bạn.";
            this.lblKetQua.UseMnemonic = false;
            // 
            // dgvCT
            // 
            this.dgvCT.AllowUserToAddRows = false;
            this.dgvCT.AllowUserToDeleteRows = false;
            this.dgvCT.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCT.BackgroundColor = System.Drawing.Color.White;
            this.dgvCT.ColumnHeadersHeight = 46;
            this.dgvCT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCT.Location = new System.Drawing.Point(0, 26);
            this.dgvCT.Name = "dgvCT";
            this.dgvCT.ReadOnly = true;
            this.dgvCT.RowHeadersVisible = false;
            this.dgvCT.RowHeadersWidth = 82;
            this.dgvCT.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCT.Size = new System.Drawing.Size(1074, 228);
            this.dgvCT.TabIndex = 0;
            // 
            // lblInfo
            // 
            this.lblInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblInfo.Location = new System.Drawing.Point(0, 0);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Padding = new System.Windows.Forms.Padding(10, 4, 0, 0);
            this.lblInfo.Size = new System.Drawing.Size(1074, 26);
            this.lblInfo.TabIndex = 1;
            this.lblInfo.UseMnemonic = false;
            // 
            // frmLichSuDonHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1074, 640);
            this.Controls.Add(this.split);
            this.Controls.Add(this.pnlDuoi);
            this.Controls.Add(this.gb);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmLichSuDonHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lịch sử đơn hàng";
            this.gb.ResumeLayout(false);
            this.gb.PerformLayout();
            this.pnlDuoi.ResumeLayout(false);
            this.split.Panel1.ResumeLayout(false);
            this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
            this.split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCT)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblTong;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.Label lblTT;
        private System.Windows.Forms.GroupBox gb;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.ComboBox cboTT;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.DataGridView dgvDon;
        private System.Windows.Forms.DataGridView dgvCT;
        private System.Windows.Forms.Panel pnlDuoi;
        private System.Windows.Forms.SplitContainer split;
    }
}
