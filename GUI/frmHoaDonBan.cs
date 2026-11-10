using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using QuanLyBanQuanAo.BLL;
using QuanLyBanQuanAo.DAL;

namespace QuanLyBanQuanAo.GUI
{
    public partial class frmHoaDonBan : Form
    {
        private readonly DataProcesser db = new DataProcesser();
        private readonly Function func = new Function();
        private readonly DataTable gio = new DataTable();

        private TextBox txtMaHD, txtSDT, txtDiaChi, txtGhiChu, txtTonKho, txtDonGia, txtThanhTien, txtTongTien, txtBangChu;
        private DateTimePicker dtpNgay;
        private ComboBox cboNV, cboKhach, cboThanhToan, cboHang, cboTimHD;
        private NumericUpDown nudSL, nudGG;
        private DataGridView dgv;
        private Label lblTrangThai;
        private CheckBox chkVangLai;
        private TextBox txtTimHang;       // ô gõ để tìm sản phẩm
        private GroupBox gbHang;
        private DataView dvHang;          // danh sách sản phẩm đang được lọc
        private TextBox txtQuet;          // ô nhận mã vạch từ máy quét
        private Label lblQuet;
        private Panel pnlQuet;            // "màn hình quét" vẽ bằng code
        private Timer tmQuet;
        private float quetT = 0f;         // vị trí dải sáng: 0 = trên cùng, 1 = dưới cùng
        private int quetHuong = 1;        // 1 = đang đi xuống, -1 = đang đi lên
        private Color flashMau = Color.Empty;
        private DateTime flashHet = DateTime.MinValue;
        private static readonly int[] mauVach = TaoMauVach();
        private Button btnMoi, btnThem, btnLuu, btnIn, btnHuy, btnMo, btnDong, btnXacNhan;

        private bool daLuu = false;            // true: hóa đơn đã lưu/đang xem -> khóa nhập
        private string trangThai = "";
        private double donGiaHienTai = 0;

        public frmHoaDonBan()
        {
            this.Name = "frmHoaDonBan";
            this.Text = "Lập hóa đơn bán hàng";
            this.ClientSize = new Size(990, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            gio.Columns.Add("MaQuanAo", typeof(string));
            gio.Columns.Add("TenQuanAo", typeof(string));
            gio.Columns.Add("KichCo", typeof(string));
            gio.Columns.Add("MauSac", typeof(string));
            gio.Columns.Add("SoLuong", typeof(int));
            gio.Columns.Add("DonGia", typeof(double));
            gio.Columns.Add("GiamGia", typeof(double));
            gio.Columns.Add("ThanhTien", typeof(double));

            BuildUI();
            this.Load += frmHoaDonBan_Load;
            Theme.Apply(this);
        }

        // ================================================================ giao diện
        private void BuildUI()
        {
            Label tieuDe = new Label();
            tieuDe.Text = "HÓA ĐƠN BÁN HÀNG";
            tieuDe.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            tieuDe.ForeColor = Theme.PrimaryDark;
            tieuDe.Left = 10; tieuDe.Top = 6; tieuDe.Width = 400; tieuDe.Height = 28;
            Controls.Add(tieuDe);

            // ---- thông tin chung
            GroupBox gb = new GroupBox();
            gb.Text = "Thông tin chung";
            gb.Left = 10; gb.Top = 36; gb.Width = 965; gb.Height = 182;
            gb.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(gb);

            UI.Lbl(gb, "Mã hóa đơn", 15, 20, 85);
            txtMaHD = UI.Txt(gb, 105, 20, 190, true);
            UI.Lbl(gb, "Ngày bán", 320, 20, 70);
            dtpNgay = new DateTimePicker();
            dtpNgay.Left = 395; dtpNgay.Top = 20; dtpNgay.Width = 170;
            dtpNgay.Format = DateTimePickerFormat.Custom; dtpNgay.CustomFormat = "dd/MM/yyyy HH:mm";
            gb.Controls.Add(dtpNgay);
            lblTrangThai = new Label();
            lblTrangThai.Left = 590; lblTrangThai.Top = 24; lblTrangThai.Width = 360; lblTrangThai.Height = 22;
            lblTrangThai.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTrangThai.ForeColor = Theme.Success;
            gb.Controls.Add(lblTrangThai);

            UI.Lbl(gb, "Nhân viên", 15, 52, 85);
            cboNV = UI.Cbo(gb, 105, 52, 190);
            UI.Lbl(gb, "Khách hàng", 320, 52, 75);
            cboKhach = UI.Cbo(gb, 395, 52, 250);
            UI.Lbl(gb, "Thanh toán", 665, 52, 75);
            cboThanhToan = UI.Cbo(gb, 745, 52, 200);
            cboThanhToan.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ" });

            // Khách vãng lai: mặc định tích sẵn -> bán tại quầy không cần chọn/ghi họ tên khách
            chkVangLai = new CheckBox();
            chkVangLai.Text = "Khách vãng lai (mua tại quầy, không cần lưu thông tin)";
            chkVangLai.Left = 395; chkVangLai.Top = 86; chkVangLai.Width = 550; chkVangLai.Height = 24;
            chkVangLai.Checked = true;
            chkVangLai.CheckedChanged += chkVangLai_CheckedChanged;
            gb.Controls.Add(chkVangLai);

            UI.Lbl(gb, "Điện thoại", 15, 116, 85);
            txtSDT = UI.Txt(gb, 105, 116, 190, true);
            UI.Lbl(gb, "Địa chỉ", 320, 116, 75);
            txtDiaChi = UI.Txt(gb, 395, 116, 550, true);

            UI.Lbl(gb, "Ghi chú", 15, 148, 85);
            txtGhiChu = UI.Txt(gb, 105, 148, 840, false);

            // ---- chọn hàng
            GroupBox gh = new GroupBox();
            gh.Text = "Chọn mặt hàng";
            gh.Left = 10; gh.Top = 224; gh.Width = 965; gh.Height = 92;
            gh.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(gh);

            gbHang = gh;

            // hàng 1: ô tìm + danh sách sản phẩm (đã lọc) + số lượng + nút thêm
            UI.Lbl(gh, "Sản phẩm", 15, 20, 70);
            txtTimHang = UI.Txt(gh, 90, 20, 190, false);
            txtTimHang.HandleCreated += delegate { SendMessage(txtTimHang.Handle, 0x1501, 1, "Gõ để tìm: tên, mã, size, màu..."); };
            txtTimHang.TextChanged += delegate { LocHang(); };
            txtTimHang.KeyDown += txtTimHang_KeyDown;
            cboHang = UI.Cbo(gh, 288, 20, 312);
            cboHang.DropDownWidth = 480;
            UI.Lbl(gh, "Số lượng", 612, 20, 60);
            nudSL = UI.Nud(gh, 676, 20, 70, 1, 9999, 1);
            btnThem = UI.Btn(gh, "Thêm vào hóa đơn", 760, 17, 185, btnThem_Click);

            // hàng 2: thông tin của sản phẩm đang chọn
            UI.Lbl(gh, "Tồn kho", 15, 54, 55);
            txtTonKho = UI.Txt(gh, 75, 54, 60, true);
            UI.Lbl(gh, "Đơn giá", 150, 54, 55);
            txtDonGia = UI.Txt(gh, 210, 54, 95, true);
            UI.Lbl(gh, "Giảm giá %", 320, 54, 75);
            nudGG = UI.Nud(gh, 395, 54, 70, 0, 100, 0);
            UI.Lbl(gh, "Thành tiền", 485, 54, 75);
            txtThanhTien = UI.Txt(gh, 565, 54, 120, true);
            Label goiY = new Label();
            goiY.Text = "(Nhấp đúp dòng bên dưới để xóa)";
            goiY.Left = 700; goiY.Top = 58; goiY.Width = 255; goiY.ForeColor = Theme.Muted;
            gh.Controls.Add(goiY);

            // ---- khung quét mã vạch (bên phải lưới chi tiết): bắn mã trên tag quần áo -> tự thêm vào hóa đơn
            GroupBox gq = new GroupBox();
            gq.Text = "Quét mã vạch";
            gq.Left = 790; gq.Top = 324; gq.Width = 185; gq.Height = 218;
            gq.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            Controls.Add(gq);

            pnlQuet = new KhungQuet();
            pnlQuet.Left = 10; pnlQuet.Top = 20; pnlQuet.Width = 165; pnlQuet.Height = 114;
            pnlQuet.Paint += pnlQuet_Paint;
            gq.Controls.Add(pnlQuet);

            txtQuet = UI.Txt(gq, 10, 142, 165, false);
            txtQuet.KeyDown += txtQuet_KeyDown;

            lblQuet = new Label();
            lblQuet.Left = 10; lblQuet.Top = 170; lblQuet.Width = 165; lblQuet.Height = 42;
            lblQuet.Text = "Bắn máy quét vào ô trên, quần áo tự thêm vào hóa đơn";
            lblQuet.ForeColor = Theme.Muted;
            gq.Controls.Add(lblQuet);

            // dải sáng chạy lên xuống (30ms đổi vị trí 1 lần)
            tmQuet = new Timer();
            tmQuet.Interval = 30;
            tmQuet.Tick += delegate
            {
                quetT += 0.02f * quetHuong;
                if (quetT >= 1f) { quetT = 1f; quetHuong = -1; }
                else if (quetT <= 0f) { quetT = 0f; quetHuong = 1; }
                pnlQuet.Invalidate();
            };
            tmQuet.Start();
            this.FormClosed += delegate { tmQuet.Stop(); tmQuet.Dispose(); };

            // ---- lưới chi tiết
            dgv = UI.Grid(this, 10, 324, 770, 218);
            dgv.DataSource = gio;
            UI.Headers(dgv, "Mã hàng", "Tên quần áo", "Size", "Màu", "Số lượng", "Đơn giá", "Giảm giá %", "Thành tiền");
            UI.Format(dgv, "N0", 5, 7);
            dgv.CellDoubleClick += dgv_CellDoubleClick;

            // ---- tổng tiền + nút
            Label l1 = UI.Lbl(this, "Tổng tiền", 10, 550, 70);
            txtTongTien = UI.Txt(this, 85, 550, 150, true);
            txtTongTien.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            Label l2 = UI.Lbl(this, "Bằng chữ", 250, 550, 65);
            txtBangChu = UI.Txt(this, 320, 550, 655, true);
            l1.Anchor = l2.Anchor = txtTongTien.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtBangChu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            btnMoi = UI.Btn(this, "Hóa đơn mới", 10, 600, 110, delegate { HoaDonMoi(true); });
            btnLuu = UI.Btn(this, "Lưu hóa đơn", 125, 600, 110, delegate { LuuHoaDon(); });
            btnIn = UI.Btn(this, "In ra Excel", 240, 600, 110, delegate { InExcel(); });
            btnHuy = UI.Btn(this, "Hủy hóa đơn", 355, 600, 110, delegate { HuyHoaDon(); });
            UI.Lbl(this, "Tìm hóa đơn:", 490, 600, 80);
            cboTimHD = UI.Cbo(this, 575, 600, 130);
            cboTimHD.DropDownWidth = 460;
            btnMo = UI.Btn(this, "Mở", 710, 600, 50, delegate { MoHoaDon(); });
            btnXacNhan = UI.Btn(this, "Xác nhận đơn", 765, 600, 110, delegate { XacNhanDon(); });
            btnDong = UI.Btn(this, "Đóng", 880, 600, 95, delegate { Close(); });
            foreach (Control c in new Control[] { btnMoi, btnLuu, btnIn, btnHuy, cboTimHD, btnMo, btnXacNhan, btnDong })
                c.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        }

        // ================================================================ nạp dữ liệu
        private void frmHoaDonBan_Load(object sender, EventArgs e)
        {
            func.FillCombo("SELECT MaNhanVien, MaNhanVien + N' - ' + TenNhanVien AS Ten FROM tblNhanVien ORDER BY MaNhanVien",
                cboNV, "MaNhanVien", "Ten");
            NapKhach();
            NapHang();
            NapDanhSachHD();

            cboKhach.SelectedIndexChanged += cboKhach_SelectedIndexChanged;
            cboHang.SelectedIndexChanged += cboHang_SelectedIndexChanged;
            nudSL.ValueChanged += delegate { TinhThanhTien(); };
            nudGG.ValueChanged += delegate { TinhThanhTien(); };

            HoaDonMoi(false);
            this.ActiveControl = txtQuet;
        }

        private void NapKhach()
        {
            func.FillCombo("SELECT MaKhach, TenKhach + N' - ' + DienThoai AS Ten FROM tblKhach WHERE MaKhach <> N'" + Function.MaKhachVangLai + "' ORDER BY TenKhach",
                cboKhach, "MaKhach", "Ten");
        }

        private void NapHang()
        {
            DataTable dt = db.DocBang("SELECT MaQuanAo, MaQuanAo + N' - ' + TenQuanAo + N' (' + KichCo + N', ' + MauSac + N')' AS Ten " +
                                      "FROM tblQuanAo WHERE SoLuong > 0 ORDER BY MaQuanAo");
            dt.Columns.Add("TimKiem", typeof(string));
            foreach (DataRow r in dt.Rows) r["TimKiem"] = BoDau(r["Ten"].ToString());

            dvHang = dt.DefaultView;
            cboHang.DisplayMember = "Ten";
            cboHang.ValueMember = "MaQuanAo";
            cboHang.DataSource = dvHang;
            LocHang();
        }

        // ================================================================ tìm sản phẩm
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);

        // Bỏ dấu tiếng Việt + chữ thường: "Áo Thun" -> "ao thun" (để gõ không dấu vẫn tìm ra)
        private static string BoDau(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            string n = s.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char ch in n)
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) sb.Append(ch);
            return sb.ToString().Replace('đ', 'd').Replace('Đ', 'D').ToLowerInvariant();
        }

        // Thoát các ký tự đặc biệt khi đưa vào điều kiện LIKE
        private static string ThoatLike(string s)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char ch in s)
            {
                if (ch == '\'') sb.Append("''");
                else if (ch == '*' || ch == '%' || ch == '[' || ch == ']') sb.Append('[').Append(ch).Append(']');
                else sb.Append(ch);
            }
            return sb.ToString();
        }

        // Lọc danh sách theo chữ đã gõ: nhiều từ cách nhau bằng dấu cách, sản phẩm phải chứa đủ các từ
        private void LocHang()
        {
            if (dvHang == null || txtTimHang == null) return;
            string f = "";
            foreach (string w in BoDau(txtTimHang.Text).Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                f += (f == "" ? "" : " AND ") + "TimKiem LIKE '%" + ThoatLike(w) + "%'";
            dvHang.RowFilter = f;

            // đang tìm: tự chọn món đầu tiên cho tiện; chưa gõ gì: để trống
            cboHang.SelectedIndex = (f != "" && dvHang.Count > 0) ? 0 : -1;
            cboHang_SelectedIndexChanged(null, null);   // cập nhật tồn kho, đơn giá theo món đang chọn
            gbHang.Text = f == "" ? "Chọn mặt hàng" : "Chọn mặt hàng - " + dvHang.Count + " sản phẩm phù hợp";
        }

        // Enter trong ô tìm -> mở danh sách để chọn (hoặc dùng phím mũi tên xuống)
        private void txtTimHang_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down) && cboHang.Items.Count > 0)
            {
                e.SuppressKeyPress = true;
                cboHang.Focus();
                cboHang.DroppedDown = true;
            }
        }

        private void NapDanhSachHD()
        {
            func.FillCombo("SELECT h.MaHDBan, h.MaHDBan + N' | ' + k.TenKhach + N' | ' + h.TrangThai AS Ten " +
                           "FROM tblHDBan h INNER JOIN tblKhach k ON h.MaKhach = k.MaKhach ORDER BY h.NgayBan DESC",
                cboTimHD, "MaHDBan", "Ten");
        }

        private static string Chuoi(ComboBox c)
        {
            return (c.SelectedIndex >= 0 && c.SelectedValue is string) ? (string)c.SelectedValue : null;
        }

        // Tích "Khách vãng lai" -> khóa ô chọn khách; bỏ tích -> chọn khách thành viên từ danh sách
        private void ApDungCheDoKhach()
        {
            chkVangLai.Enabled = !daLuu;
            cboKhach.Enabled = !daLuu && !chkVangLai.Checked;
            if (chkVangLai.Checked) cboKhach.SelectedIndex = -1;   // đồng thời xóa SĐT/địa chỉ hiển thị
        }

        private void chkVangLai_CheckedChanged(object sender, EventArgs e)
        {
            ApDungCheDoKhach();
        }

        private void cboKhach_SelectedIndexChanged(object sender, EventArgs e)
        {
            string ma = Chuoi(cboKhach);
            if (ma == null) { txtSDT.Text = ""; txtDiaChi.Text = ""; return; }
            DataTable dt = db.DocBang("SELECT DienThoai, DiaChi FROM tblKhach WHERE MaKhach = @m", DataProcesser.P("@m", ma));
            if (dt.Rows.Count > 0)
            {
                txtSDT.Text = dt.Rows[0]["DienThoai"].ToString();
                txtDiaChi.Text = dt.Rows[0]["DiaChi"].ToString();
            }
        }

        private void cboHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            string ma = Chuoi(cboHang);
            if (ma == null) { txtTonKho.Text = ""; txtDonGia.Text = ""; donGiaHienTai = 0; TinhThanhTien(); return; }
            DataTable dt = db.DocBang("SELECT SoLuong, DonGiaBan FROM tblQuanAo WHERE MaQuanAo = @m", DataProcesser.P("@m", ma));
            if (dt.Rows.Count > 0)
            {
                txtTonKho.Text = dt.Rows[0]["SoLuong"].ToString();
                donGiaHienTai = Convert.ToDouble(dt.Rows[0]["DonGiaBan"]);
                txtDonGia.Text = donGiaHienTai.ToString("N0");
            }
            TinhThanhTien();
        }

        private static double TinhTien(int sl, double dg, double gg)
        {
            return Math.Round(sl * dg * (100 - gg) / 100.0);
        }

        private void TinhThanhTien()
        {
            txtThanhTien.Text = TinhTien((int)nudSL.Value, donGiaHienTai, (double)nudGG.Value).ToString("N0");
        }

        private void CapNhatTong()
        {
            double tong = 0;
            foreach (DataRow r in gio.Rows) tong += Convert.ToDouble(r["ThanhTien"]);
            txtTongTien.Text = tong.ToString("N0");
            txtBangChu.Text = tong > 0 ? func.DocSoThanhChu((long)Math.Round(tong)) : "";
        }

        private double TongTien()
        {
            double tong = 0;
            foreach (DataRow r in gio.Rows) tong += Convert.ToDouble(r["ThanhTien"]);
            return tong;
        }

        // ================================================================ trạng thái form
        private void DatKhoa(bool khoa)
        {
            daLuu = khoa;
            dtpNgay.Enabled = cboNV.Enabled = cboThanhToan.Enabled = txtGhiChu.Enabled = !khoa;
            txtQuet.Enabled = !khoa;
            cboHang.Enabled = txtTimHang.Enabled = nudSL.Enabled = nudGG.Enabled = btnThem.Enabled = btnLuu.Enabled = !khoa;
            btnIn.Enabled = khoa;
            string q = PhienDangNhap.Quyen;
            btnHuy.Enabled = khoa && trangThai != "Đã hủy" && (q == "Admin" || q == "QuanLy");
            btnXacNhan.Enabled = khoa && trangThai == "Chờ xác nhận" && (q == "Admin" || q == "QuanLy");
            ApDungCheDoKhach();
        }

        private void HoaDonMoi(bool hoiXacNhan)
        {
            if (hoiXacNhan && !daLuu && gio.Rows.Count > 0)
            {
                if (MessageBox.Show("Hóa đơn hiện tại chưa lưu, bạn có muốn bỏ và tạo hóa đơn mới?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            }
            gio.Clear();
            trangThai = "";
            txtMaHD.Text = func.CreateKey("HDB");
            dtpNgay.Value = DateTime.Now;
            cboNV.SelectedIndex = -1;
            cboKhach.SelectedIndex = -1;
            chkVangLai.Checked = true;   // hóa đơn mới mặc định là khách vãng lai
            cboThanhToan.SelectedIndex = 0;
            txtTimHang.Text = "";
            cboHang.SelectedIndex = -1;
            txtGhiChu.Text = "";
            nudSL.Value = 1; nudGG.Value = 0;
            lblTrangThai.Text = "Hóa đơn mới (chưa lưu)";
            lblTrangThai.ForeColor = Theme.Warning;
            CapNhatTong();
            DatKhoa(false);
            txtQuet.Focus();
        }

        // ================================================================ thêm / xóa mặt hàng
        // Thêm 1 mặt hàng vào hóa đơn - dùng chung cho nút "Thêm vào hóa đơn" và máy quét mã vạch.
        // Trả về null nếu thành công, ngược lại trả về nội dung lỗi để báo cho người dùng.
        // gg = null: giữ giảm giá cũ của dòng đó (hoặc 0 nếu là dòng mới).
        private string ThemHang(string ma, int sl, double? gg, out string moTa)
        {
            moTa = "";
            // đọc lại tồn kho mới nhất từ CSDL
            DataTable dt = db.DocBang("SELECT MaQuanAo, TenQuanAo, KichCo, MauSac, SoLuong, DonGiaBan FROM tblQuanAo WHERE MaQuanAo = @m",
                DataProcesser.P("@m", ma));
            if (dt.Rows.Count == 0) return "Không tìm thấy sản phẩm có mã \"" + ma + "\"!";
            DataRow sp = dt.Rows[0];
            string maThat = sp["MaQuanAo"].ToString();
            int ton = Convert.ToInt32(sp["SoLuong"]);
            double dg = Convert.ToDouble(sp["DonGiaBan"]);

            DataRow daCo = gio.AsEnumerable().FirstOrDefault(r => r.Field<string>("MaQuanAo") == maThat);
            int slDaCo = daCo == null ? 0 : daCo.Field<int>("SoLuong");
            if (slDaCo + sl > ton)
                return "Không đủ hàng! Tồn kho: " + ton + ", trong hóa đơn đã có: " + slDaCo + ".";

            double giam = gg.HasValue ? gg.Value : (daCo == null ? 0 : daCo.Field<double>("GiamGia"));
            if (daCo != null)
            {
                daCo["SoLuong"] = slDaCo + sl;
                daCo["GiamGia"] = giam;
                daCo["DonGia"] = dg;
                daCo["ThanhTien"] = TinhTien(slDaCo + sl, dg, giam);
            }
            else
            {
                DataRow nr = gio.NewRow();
                nr["MaQuanAo"] = maThat;
                nr["TenQuanAo"] = sp["TenQuanAo"].ToString();
                nr["KichCo"] = sp["KichCo"].ToString();
                nr["MauSac"] = sp["MauSac"].ToString();
                nr["SoLuong"] = sl;
                nr["DonGia"] = dg;
                nr["GiamGia"] = giam;
                nr["ThanhTien"] = TinhTien(sl, dg, giam);
                gio.Rows.Add(nr);
            }
            CapNhatTong();
            moTa = sp["TenQuanAo"].ToString() + " (SL trong hóa đơn: " + (slDaCo + sl) + ")";
            return null;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string ma = Chuoi(cboHang);
            if (ma == null)
            {
                MessageBox.Show("Bạn chưa chọn sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboHang.Focus();
                return;
            }
            string moTa;
            string loi = ThemHang(ma, (int)nudSL.Value, (double)nudGG.Value, out moTa);
            if (loi != null)
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            nudSL.Value = 1;
            txtTimHang.Clear();      // xóa chữ đã tìm, sẵn sàng tìm món tiếp theo
            txtTimHang.Focus();
        }

        // ================================================================ máy quét mã vạch
        // Máy quét thật hoạt động như bàn phím: "gõ" nhanh mã vạch rồi nhấn Enter.
        // Mã vạch trên tag quần áo chính là Mã quần áo. Không có máy thì gõ tay mã rồi Enter cũng được.
        private void txtQuet_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;          // chặn tiếng "bíp" của Windows
            string ma = txtQuet.Text.Trim();
            txtQuet.Clear();
            if (ma == "" || daLuu) return;

            string moTa;
            string loi = ThemHang(ma, 1, null, out moTa);   // mỗi lần quét = 1 chiếc, quét lại thì cộng dồn
            if (loi == null)
            {
                lblQuet.Text = "Đã thêm: " + moTa;
                lblQuet.ForeColor = Theme.Success;
                flashMau = Color.FromArgb(34, 197, 94);
            }
            else
            {
                lblQuet.Text = loi;
                lblQuet.ForeColor = Theme.Danger;
                flashMau = Color.FromArgb(239, 68, 68);
            }
            flashHet = DateTime.Now.AddMilliseconds(450);
            txtQuet.Focus();                    // giữ con trỏ ở ô quét để quét tiếp món sau
        }

        // Panel bật chế độ vẽ đệm để hình chuyển động không bị giật/nháy
        private class KhungQuet : Panel
        {
            public KhungQuet()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }
        }

        // Mẫu vạch ngẫu nhiên nhưng cố định (để mã vạch trong hình luôn giống nhau)
        private static int[] TaoMauVach()
        {
            Random r = new Random(11);
            int[] a = new int[41];
            for (int i = 0; i < a.Length; i++) a[i] = r.Next(1, 4);
            return a;
        }

        // Hình chữ nhật bo góc
        private static GraphicsPath BoTron(Rectangle r, int bk)
        {
            int d = bk * 2;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        // Vẽ "màn hình quét": nền xanh, tem mã vạch, 4 góc ngắm, dải sáng quét lên xuống
        private void pnlQuet_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int W = pnlQuet.Width, H = pnlQuet.Height;

            // Bảng màu: xanh lá ngả xanh dương
            Color xanhLa = Color.FromArgb(32, 201, 168);
            Color xanhNhat = Color.FromArgb(125, 240, 220);
            Color xanhDuong = Color.FromArgb(56, 160, 248);
            bool flash = DateTime.Now < flashHet;

            // nền
            using (GraphicsPath nen = BoTron(new Rectangle(0, 0, W - 1, H - 1), 12))
            using (LinearGradientBrush bg = new LinearGradientBrush(new Rectangle(0, 0, W, H),
                Color.FromArgb(8, 47, 73), Color.FromArgb(6, 90, 85), LinearGradientMode.ForwardDiagonal))
                g.FillPath(bg, nen);

            // tem mã vạch (thẻ trắng + các vạch đen)
            Rectangle the = new Rectangle(W * 16 / 100, H * 20 / 100, W * 68 / 100, H * 58 / 100);
            using (GraphicsPath pt = BoTron(the, 6))
            using (SolidBrush trang = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
                g.FillPath(trang, pt);
            Rectangle trong = new Rectangle(the.Left + 10, the.Top + 9, the.Width - 20, the.Height - 18);
            float tong = 0; foreach (int w in mauVach) tong += w;
            float tl = trong.Width / tong, x = trong.Left;
            using (SolidBrush vach = new SolidBrush(Color.FromArgb(30, 41, 59)))
            {
                for (int i = 0; i < mauVach.Length; i++)
                {
                    float rong = mauVach[i] * tl;
                    if (i % 2 == 0) g.FillRectangle(vach, x, trong.Top, rong, trong.Height);
                    x += rong;
                }
            }

            // 4 góc ngắm (chuyển màu xanh lá -> xanh dương; nháy xanh/đỏ khi vừa quét)
            Rectangle vf = new Rectangle(10, 8, W - 20, H - 16);
            int L = 18;
            using (Brush bb = flash ? (Brush)new SolidBrush(flashMau)
                                    : new LinearGradientBrush(vf, xanhLa, xanhDuong, LinearGradientMode.Horizontal))
            using (Pen but = new Pen(bb, 3.5f))
            {
                but.StartCap = LineCap.Round; but.EndCap = LineCap.Round; but.LineJoin = LineJoin.Round;
                g.DrawLines(but, new Point[] { new Point(vf.Left, vf.Top + L), new Point(vf.Left, vf.Top), new Point(vf.Left + L, vf.Top) });
                g.DrawLines(but, new Point[] { new Point(vf.Right - L, vf.Top), new Point(vf.Right, vf.Top), new Point(vf.Right, vf.Top + L) });
                g.DrawLines(but, new Point[] { new Point(vf.Left, vf.Bottom - L), new Point(vf.Left, vf.Bottom), new Point(vf.Left + L, vf.Bottom) });
                g.DrawLines(but, new Point[] { new Point(vf.Right - L, vf.Bottom), new Point(vf.Right, vf.Bottom), new Point(vf.Right, vf.Bottom - L) });
            }

            if (flash)
            {
                // vừa quét xong: phủ màu xanh (thành công) hoặc đỏ (lỗi)
                using (SolidBrush ph = new SolidBrush(Color.FromArgb(70, flashMau)))
                    g.FillRectangle(ph, vf);
            }
            else
            {
                // dải sáng: mờ dần phía sau, vạch sáng rõ ở mép đang đi tới
                int bandH = 36;
                int range = vf.Height - bandH - 6;
                int y = vf.Top + 3 + (int)(quetT * range);
                Rectangle bd = new Rectangle(vf.Left + 6, y, vf.Width - 12, bandH);
                Color nhat = Color.FromArgb(0, xanhNhat), dam = Color.FromArgb(150, xanhLa);
                Color c1 = quetHuong > 0 ? nhat : dam, c2 = quetHuong > 0 ? dam : nhat;
                using (LinearGradientBrush lb = new LinearGradientBrush(bd, c1, c2, LinearGradientMode.Vertical))
                    g.FillRectangle(lb, bd);
                int yl = quetHuong > 0 ? bd.Bottom - 1 : bd.Top;
                using (Pen tia = new Pen(xanhNhat, 2f))
                    g.DrawLine(tia, bd.Left, yl, bd.Right, yl);
            }
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (daLuu || e.RowIndex < 0) return;
            if (MessageBox.Show("Xóa mặt hàng này khỏi hóa đơn?", "Xác nhận", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
            {
                gio.Rows.RemoveAt(e.RowIndex);
                CapNhatTong();
            }
        }

        // ================================================================ lưu hóa đơn
        private void LuuHoaDon()
        {
            if (daLuu) return;
            string maNV = Chuoi(cboNV);
            string maKH = chkVangLai.Checked ? Function.MaKhachVangLai : Chuoi(cboKhach);
            if (maNV == null) { MessageBox.Show("Bạn phải chọn nhân viên bán hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); cboNV.Focus(); return; }
            if (maKH == null) { MessageBox.Show("Bạn phải chọn khách hàng, hoặc tích \"Khách vãng lai\"!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); cboKhach.Focus(); return; }
            if (gio.Rows.Count == 0) { MessageBox.Show("Hóa đơn chưa có mặt hàng nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); cboHang.Focus(); return; }

            string maHD = txtMaHD.Text;
            double tong = TongTien();
            string hinhThuc = cboThanhToan.Text;
            string ghiChu = txtGhiChu.Text.Trim();
            DateTime ngay = dtpNgay.Value;
            string loi;

            bool ok = db.ThucThiGiaoDich(delegate (GiaoDich gd)
            {
                // khách vãng lai: nếu chưa có dòng "KVL" trong bảng khách thì tự tạo (chỉ tạo 1 lần duy nhất)
                if (maKH == Function.MaKhachVangLai)
                    gd.Chay("IF NOT EXISTS (SELECT 1 FROM tblKhach WHERE MaKhach = @k) " +
                            "INSERT INTO tblKhach(MaKhach, TenKhach, DiaChi, DienThoai) VALUES(@k, @ten, @dc, N'')",
                        DataProcesser.P("@k", maKH), DataProcesser.P("@ten", Function.TenKhachVangLai),
                        DataProcesser.P("@dc", "Mua tại quầy"));

                gd.Chay("INSERT INTO tblHDBan(MaHDBan, MaNhanVien, NgayBan, MaKhach, TongTien, TrangThai, HinhThucThanhToan, GhiChu) " +
                        "VALUES(@ma, @nv, @ngay, @kh, @tong, N'Đã thanh toán', @tt, @gc)",
                    DataProcesser.P("@ma", maHD), DataProcesser.P("@nv", maNV), DataProcesser.P("@ngay", ngay),
                    DataProcesser.P("@kh", maKH), DataProcesser.P("@tong", tong), DataProcesser.P("@tt", hinhThuc),
                    DataProcesser.P("@gc", ghiChu == "" ? null : ghiChu));

                foreach (DataRow r in gio.Rows)
                {
                    string maSP = r["MaQuanAo"].ToString();
                    int sl = Convert.ToInt32(r["SoLuong"]);
                    // trừ kho đồng thời kiểm tra đủ hàng (an toàn khi 2 người cùng bán)
                    int n = gd.Chay("UPDATE tblQuanAo SET SoLuong = SoLuong - @sl WHERE MaQuanAo = @ma AND SoLuong >= @sl",
                        DataProcesser.P("@sl", sl), DataProcesser.P("@ma", maSP));
                    if (n == 0) throw new Exception("Sản phẩm " + maSP + " không còn đủ số lượng trong kho. Hóa đơn chưa được lưu.");
                    gd.Chay("INSERT INTO tblChiTietHDBan(MaHDBan, MaQuanAo, SoLuong, DonGia, GiamGia, ThanhTien) " +
                            "VALUES(@ma, @sp, @sl, @dg, @gg, @tt)",
                        DataProcesser.P("@ma", maHD), DataProcesser.P("@sp", maSP), DataProcesser.P("@sl", sl),
                        DataProcesser.P("@dg", Convert.ToDouble(r["DonGia"])), DataProcesser.P("@gg", Convert.ToDouble(r["GiamGia"])),
                        DataProcesser.P("@tt", Convert.ToDouble(r["ThanhTien"])));
                }
            }, out loi);

            if (!ok)
            {
                MessageBox.Show(loi, "Không lưu được hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            trangThai = "Đã thanh toán";
            lblTrangThai.Text = "Đã lưu - Đã thanh toán";
            lblTrangThai.ForeColor = Theme.Success;
            DatKhoa(true);
            NapHang();
            NapDanhSachHD();
            if (MessageBox.Show("Lưu hóa đơn thành công!\nBạn có muốn in hóa đơn ra Excel không?", "Thông báo",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                InExcel();
        }

        // ================================================================ mở hóa đơn cũ
        private void MoHoaDon()
        {
            string ma = Chuoi(cboTimHD);
            if (ma == null) { MessageBox.Show("Hãy chọn mã hóa đơn cần mở!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            DataTable hd = db.DocBang("SELECT MaHDBan, MaNhanVien, NgayBan, MaKhach, TongTien, TrangThai, HinhThucThanhToan, GhiChu " +
                                      "FROM tblHDBan WHERE MaHDBan = @m", DataProcesser.P("@m", ma));
            if (hd.Rows.Count == 0) return;
            DataRow h = hd.Rows[0];

            NapKhach();   // nạp lại để có cả khách mới tạo từ form Đặt hàng
            gio.Clear();
            DataTable ct = db.DocBang("SELECT ct.MaQuanAo, qa.TenQuanAo, qa.KichCo, qa.MauSac, ct.SoLuong, ct.DonGia, ct.GiamGia, ct.ThanhTien " +
                                      "FROM tblChiTietHDBan ct INNER JOIN tblQuanAo qa ON ct.MaQuanAo = qa.MaQuanAo WHERE ct.MaHDBan = @m",
                DataProcesser.P("@m", ma));
            foreach (DataRow r in ct.Rows)
            {
                DataRow nr = gio.NewRow();
                nr["MaQuanAo"] = r["MaQuanAo"].ToString();
                nr["TenQuanAo"] = r["TenQuanAo"].ToString();
                nr["KichCo"] = r["KichCo"].ToString();
                nr["MauSac"] = r["MauSac"].ToString();
                nr["SoLuong"] = Convert.ToInt32(r["SoLuong"]);
                nr["DonGia"] = Convert.ToDouble(r["DonGia"]);
                nr["GiamGia"] = Convert.ToDouble(r["GiamGia"]);
                nr["ThanhTien"] = Convert.ToDouble(r["ThanhTien"]);
                gio.Rows.Add(nr);
            }

            txtMaHD.Text = h["MaHDBan"].ToString();
            dtpNgay.Value = Convert.ToDateTime(h["NgayBan"]);
            if (h["MaNhanVien"] == DBNull.Value) cboNV.SelectedIndex = -1; else cboNV.SelectedValue = h["MaNhanVien"].ToString();
            string maKhachHD = h["MaKhach"].ToString();
            if (maKhachHD == Function.MaKhachVangLai)
            {
                chkVangLai.Checked = true;
                cboKhach.SelectedIndex = -1;
            }
            else
            {
                chkVangLai.Checked = false;
                cboKhach.SelectedValue = maKhachHD;
            }
            int idx = cboThanhToan.Items.IndexOf(h["HinhThucThanhToan"].ToString());
            cboThanhToan.SelectedIndex = idx;
            txtGhiChu.Text = h["GhiChu"] == DBNull.Value ? "" : h["GhiChu"].ToString();
            trangThai = h["TrangThai"].ToString();
            lblTrangThai.Text = "Đang xem - Trạng thái: " + trangThai;
            lblTrangThai.ForeColor = trangThai == "Đã hủy" ? Theme.Danger : Theme.Success;
            CapNhatTong();
            DatKhoa(true);
        }

        // ================================================================ xác nhận đơn khách đặt online
        private void XacNhanDon()
        {
            if (!daLuu || trangThai != "Chờ xác nhận") return;
            string ma = txtMaHD.Text;
            if (MessageBox.Show("Xác nhận đơn " + ma + " và chuyển sang \"Đã thanh toán\"?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            if (db.CapNhatDuLieu("UPDATE tblHDBan SET TrangThai = N'Đã thanh toán' WHERE MaHDBan = @m AND TrangThai = N'Chờ xác nhận'",
                    DataProcesser.P("@m", ma)))
            {
                trangThai = "Đã thanh toán";
                lblTrangThai.Text = "Đang xem - Trạng thái: Đã thanh toán";
                lblTrangThai.ForeColor = Theme.Success;
                DatKhoa(true);
                MessageBox.Show("Đã xác nhận đơn hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ================================================================ hủy hóa đơn (hoàn kho)
        private void HuyHoaDon()
        {
            if (!daLuu || trangThai == "Đã hủy") return;
            string ma = txtMaHD.Text;
            if (MessageBox.Show("Hủy hóa đơn " + ma + "?\nSố lượng hàng sẽ được cộng trả lại kho.", "Xác nhận hủy",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            string loi;
            bool ok = db.ThucThiGiaoDich(delegate (GiaoDich gd)
            {
                int n = gd.Chay("UPDATE tblHDBan SET TrangThai = N'Đã hủy' WHERE MaHDBan = @m AND TrangThai <> N'Đã hủy'",
                    DataProcesser.P("@m", ma));
                if (n == 0) throw new Exception("Hóa đơn đã bị hủy trước đó.");
                gd.Chay("UPDATE qa SET qa.SoLuong = qa.SoLuong + ct.SoLuong " +
                        "FROM tblQuanAo qa INNER JOIN tblChiTietHDBan ct ON qa.MaQuanAo = ct.MaQuanAo WHERE ct.MaHDBan = @m",
                    DataProcesser.P("@m", ma));
            }, out loi);

            if (!ok) { MessageBox.Show(loi, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            trangThai = "Đã hủy";
            lblTrangThai.Text = "Đang xem - Trạng thái: Đã hủy";
            lblTrangThai.ForeColor = Theme.Danger;
            DatKhoa(true);
            NapHang();
            MessageBox.Show("Đã hủy hóa đơn và hoàn trả hàng về kho.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ================================================================ in Excel
        private void InExcel()
        {
            if (!daLuu) { MessageBox.Show("Hãy lưu hóa đơn trước khi in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string tenNV = cboNV.SelectedIndex >= 0 ? cboNV.Text : "(Đặt hàng online)";
            string tenKhach = chkVangLai.Checked ? Function.TenKhachVangLai : (cboKhach.SelectedIndex >= 0 ? cboKhach.Text : "");
            ExcelHelper.InHoaDon(txtMaHD.Text, dtpNgay.Value, tenNV, tenKhach, txtSDT.Text, txtDiaChi.Text,
                cboThanhToan.Text, gio, TongTien(), txtBangChu.Text);
        }
    }
}
