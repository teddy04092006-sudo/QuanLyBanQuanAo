using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyBanQuanAo.BLL;
using QuanLyBanQuanAo.DAL;

namespace QuanLyBanQuanAo.GUI
{
    /// <summary>
    /// Lịch sử đơn hàng dành cho khách mua: nhập số điện thoại (đã dùng khi đặt hàng) để xem lại
    /// các đơn đã đặt, lọc theo trạng thái, bấm vào một đơn để xem chi tiết từng sản phẩm.
    /// Chỉ đọc dữ liệu, không sửa/hủy đơn. Form viết thuần code (không dùng Designer).
    /// </summary>
    public class frmLichSuDonHang : Form
    {
        private readonly DataProcesser db = new DataProcesser();
        private readonly Function func = new Function();

        private Label lblTieuDe, lblKetQua, lblInfo, lblTong;
        private GroupBox gb;
        private TextBox txtSDT;
        private ComboBox cboTT;
        private Button btnXem, btnDong;
        private DataGridView dgvDon, dgvCT;

        // chỉ số cột của lưới đơn hàng (theo câu SELECT trong TraCuu)
        private const int C_MA = 0, C_NGAY = 1, C_HT = 2, C_TT = 3, C_TIEN = 4, C_GHICHU = 5, C_TEN = 6;

        public frmLichSuDonHang()
        {
            this.Name = "frmLichSuDonHang";
            this.Text = "Lịch sử đơn hàng";
            this.ClientSize = new Size(960, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            BuildUI();
            Theme.Apply(this);
            this.SizeChanged += delegate { BoCuc(); };
            this.Load += frmLichSuDonHang_Load;
        }

        // ---------------------------------------------------------------- giao diện
        private void BuildUI()
        {
            lblTieuDe = new Label();
            lblTieuDe.Text = "LỊCH SỬ ĐƠN HÀNG CỦA BẠN";
            lblTieuDe.Font = new Font("Arial", 14, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.Firebrick;
            lblTieuDe.UseMnemonic = false;
            Controls.Add(lblTieuDe);

            gb = new GroupBox();
            gb.Text = "Tra cứu đơn hàng";
            Controls.Add(gb);

            UI.Lbl(gb, "Số điện thoại", 15, 24, 95);
            txtSDT = UI.Txt(gb, 115, 24, 160, false);
            txtSDT.MaxLength = 10;
            txtSDT.KeyPress += func.ChiNhapSoNguyen;
            txtSDT.KeyDown += delegate (object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; TraCuu(); }
            };

            UI.Lbl(gb, "Trạng thái", 295, 24, 70);
            cboTT = UI.Cbo(gb, 370, 24, 150);
            cboTT.Items.AddRange(new object[] { "Tất cả", "Chờ xác nhận", "Đã thanh toán", "Đã hủy" });
            cboTT.SelectedIndex = 0;
            cboTT.SelectedIndexChanged += delegate { if (txtSDT.Text.Trim() != "") TraCuu(); };

            btnXem = UI.Btn(gb, "Xem lịch sử", 540, 22, 130, delegate { TraCuu(); });

            lblKetQua = new Label();
            lblKetQua.Font = new Font("Arial", 9.5f, FontStyle.Bold);
            lblKetQua.ForeColor = Color.DarkGreen;
            lblKetQua.UseMnemonic = false;
            lblKetQua.Text = "Nhập số điện thoại đã dùng khi đặt hàng để xem lại các đơn của bạn.";
            Controls.Add(lblKetQua);

            lblInfo = new Label();
            lblInfo.Font = new Font("Arial", 9.5f, FontStyle.Bold);
            lblInfo.ForeColor = Color.DarkBlue;
            lblInfo.UseMnemonic = false;
            Controls.Add(lblInfo);

            lblTong = new Label();
            lblTong.Font = new Font("Arial", 10, FontStyle.Bold);
            lblTong.UseMnemonic = false;
            Controls.Add(lblTong);

            dgvDon = UI.Grid(this, 0, 0, 100, 100);
            dgvDon.Anchor = AnchorStyles.Top | AnchorStyles.Left;   // vị trí/kích thước do BoCuc() đặt
            dgvCT = UI.Grid(this, 0, 0, 100, 100);
            dgvCT.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            btnDong = UI.Btn(this, "Đóng", 0, 0, 100, delegate { this.Close(); });
        }

        /// <summary>Căn lại bố cục theo kích thước form (form được Dock = Fill trong frmMain).</summary>
        private void BoCuc()
        {
            if (lblTieuDe == null) return;
            int le = 10, gap = 8;
            int rong = Math.Max(500, this.ClientSize.Width - 2 * le);

            lblTieuDe.SetBounds(le, 8, rong, 28);
            gb.SetBounds(le, 42, rong, 62);

            int cao1 = 24, cao2 = 26;   // chiều cao các dòng chữ
            int danhCho = this.ClientSize.Height - gb.Bottom - gap * 6 - cao1 * 2 - cao2 - btnDong.Height;
            if (danhCho < 200) danhCho = 200;
            int caoDon = danhCho * 45 / 100;
            int caoCT = danhCho - caoDon;

            dgvDon.SetBounds(le, gb.Bottom + gap, rong, caoDon);
            lblKetQua.SetBounds(le, dgvDon.Bottom + gap / 2, rong, cao1);
            lblInfo.SetBounds(le, lblKetQua.Bottom, rong, cao1);
            dgvCT.SetBounds(le, lblInfo.Bottom + gap / 2, rong, caoCT);
            lblTong.SetBounds(le, dgvCT.Bottom + gap, rong, cao2);
            btnDong.Left = le + rong - btnDong.Width;
            btnDong.Top = lblTong.Bottom + gap;
        }

        // ---------------------------------------------------------------- dữ liệu
        private void frmLichSuDonHang_Load(object sender, EventArgs e)
        {
            BoCuc();
            dgvDon.SelectionChanged += delegate { HienChiTiet(); };

            // vừa đặt hàng xong trong phiên này thì điền sẵn số điện thoại và tra luôn
            if (PhienDangNhap.SoDienThoai != "")
            {
                txtSDT.Text = PhienDangNhap.SoDienThoai;
                TraCuu();
            }
            else txtSDT.Focus();
        }

        private void TraCuu()
        {
            string sdt = txtSDT.Text.Trim();
            if (!func.KiemTraSoDienThoai(sdt))
            {
                MessageBox.Show("Số điện thoại không hợp lệ (bắt đầu bằng 0 và gồm 10 chữ số)!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }

            string sql = "SELECT h.MaHDBan, h.NgayBan, h.HinhThucThanhToan, h.TrangThai, h.TongTien, h.GhiChu, k.TenKhach " +
                         "FROM tblHDBan h INNER JOIN tblKhach k ON h.MaKhach = k.MaKhach " +
                         "WHERE k.DienThoai = @sdt";
            if (cboTT.SelectedIndex > 0) sql += " AND h.TrangThai = @tt";
            sql += " ORDER BY h.NgayBan DESC";

            DataTable dt = cboTT.SelectedIndex > 0
                ? db.DocBang(sql, DataProcesser.P("@sdt", sdt), DataProcesser.P("@tt", cboTT.Text))
                : db.DocBang(sql, DataProcesser.P("@sdt", sdt));

            dgvDon.DataSource = dt;
            UI.Headers(dgvDon, "Mã đơn hàng", "Ngày đặt", "Thanh toán", "Trạng thái", "Tổng tiền (VNĐ)");
            UI.Format(dgvDon, "dd/MM/yyyy HH:mm", C_NGAY);
            UI.Format(dgvDon, "N0", C_TIEN);
            if (dgvDon.Columns.Count > C_GHICHU) dgvDon.Columns[C_GHICHU].Visible = false;
            if (dgvDon.Columns.Count > C_TEN) dgvDon.Columns[C_TEN].Visible = false;

            double daMua = 0;
            foreach (DataGridViewRow r in dgvDon.Rows)
            {
                string t = Convert.ToString(r.Cells[C_TT].Value);
                if (t == "Chờ xác nhận") r.DefaultCellStyle.BackColor = Color.FromArgb(255, 236, 200);
                else if (t == "Đã hủy") r.DefaultCellStyle.ForeColor = Color.Gray;
                else if (t == "Đã thanh toán") daMua += Convert.ToDouble(r.Cells[C_TIEN].Value);
            }

            if (dt.Rows.Count == 0)
            {
                lblKetQua.ForeColor = Color.Firebrick;
                lblKetQua.Text = "Không tìm thấy đơn hàng nào" + (cboTT.SelectedIndex > 0 ? " ở trạng thái \"" + cboTT.Text + "\"" : "") +
                                 " với số điện thoại " + sdt + ".";
            }
            else
            {
                lblKetQua.ForeColor = Color.DarkGreen;
                lblKetQua.Text = "Khách hàng: " + Convert.ToString(dt.Rows[0]["TenKhach"]) + "  |  " + dt.Rows.Count +
                                 " đơn  |  Đã thanh toán: " + daMua.ToString("N0") + " VNĐ";
            }
            HienChiTiet();
        }

        private void HienChiTiet()
        {
            DataGridViewRow r = dgvDon.CurrentRow;
            if (r == null || dgvDon.Rows.Count == 0 || r.Cells.Count <= C_TEN)
            {
                dgvCT.DataSource = null;
                lblInfo.Text = "";
                lblTong.Text = "";
                return;
            }

            string ma = Convert.ToString(r.Cells[C_MA].Value);
            dgvCT.DataSource = db.DocBang(
                "SELECT ct.MaQuanAo, qa.TenQuanAo, qa.KichCo, qa.MauSac, ct.SoLuong, ct.DonGia, ct.GiamGia, ct.ThanhTien " +
                "FROM tblChiTietHDBan ct INNER JOIN tblQuanAo qa ON ct.MaQuanAo = qa.MaQuanAo WHERE ct.MaHDBan = @m",
                DataProcesser.P("@m", ma));
            UI.Headers(dgvCT, "Mã hàng", "Tên quần áo", "Size", "Màu", "Số lượng", "Đơn giá", "Giảm giá %", "Thành tiền");
            UI.Format(dgvCT, "N0", 5, 7);

            string tt = Convert.ToString(r.Cells[C_TT].Value);
            string gc = Convert.ToString(r.Cells[C_GHICHU].Value);
            string ghiChuTrangThai = "";
            if (tt == "Chờ xác nhận") ghiChuTrangThai = "  |  Cửa hàng đang chờ xác nhận đơn này";
            else if (tt == "Đã hủy") ghiChuTrangThai = "  |  Đơn đã bị hủy";
            lblInfo.Text = "Đơn " + ma + "  |  " + Convert.ToString(r.Cells[C_HT].Value) + "  |  " + tt +
                           ghiChuTrangThai + (gc != "" ? "  |  Ghi chú: " + gc : "");

            double tong = Convert.ToDouble(r.Cells[C_TIEN].Value);
            lblTong.Text = "Tổng tiền: " + tong.ToString("N0") + " VNĐ  -  " + func.DocSoThanhChu((long)Math.Round(tong));
        }
    }
}
