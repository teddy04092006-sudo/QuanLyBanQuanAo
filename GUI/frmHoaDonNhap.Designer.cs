using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace QuanLyBanQuanAo.GUI
{
    partial class frmHoaDonNhap
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // frmHoaDonNhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 680);
            this.Name = "frmHoaDonNhap";
            this.Text = "Quản lý Hóa đơn nhập hàng";
            this.ResumeLayout(false);
        }
    }
}
