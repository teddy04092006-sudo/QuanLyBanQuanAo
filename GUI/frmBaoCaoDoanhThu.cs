using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuanLyBanQuanAo.BLL;
using QuanLyBanQuanAo.DAL;

namespace QuanLyBanQuanAo.GUI
{
    /// <summary>
    /// Báo cáo thống kê tổng hợp (kèm biểu đồ cột):
    /// Doanh thu theo ngày / tháng / năm / nhân viên / loại thời trang / MỨC GIÁ / sản phẩm,
    /// Sản phẩm không bán được, Nhập hàng theo NCC, Top 5 khách hàng.
    /// </summary>
    public partial class frmBaoCaoDoanhThu : Form
    {
        // Chỉ số các kiểu thống kê (khớp thứ tự trong cboKieu)
        private const int K_NGAY = 0, K_THANG = 1, K_NAM = 2, K_NHANVIEN = 3, K_LOAI = 4,
                          K_MUCGIA = 5, K_SANPHAM = 6, K_KHONGBAN = 7, K_NCC = 8, K_TOP5 = 9;
        private const int K_CUOI_NHOM_DOANHTHU = K_SANPHAM;   // các kiểu 0..6 có chung 5 cột chuẩn

        private readonly DataProcesser db = new DataProcesser();

        // Bảng đang hiển thị (dùng lại khi xuất Excel và khi vẽ biểu đồ)
        private DataTable dtHienTai;
        private string[] tieuDeCot;
        private double tongSoHD;   // tổng số hóa đơn (đếm không trùng) của lần xem gần nhất
        private int kieuHienTai = -1;
        private Chart chart;

        public frmBaoCaoDoanhThu()
        {
            InitializeComponent();
            TaoBieuDo();
            Theme.Apply(this);
            TaoThe(pnlThe1, Theme.Accent);
            TaoThe(pnlThe2, Theme.Success);
            TaoThe(pnlThe3, Theme.Purple);
            TaoThe(pnlBieuDo, Theme.Primary);
        }

        // ================================================================ GIAO DIỆN
        // Vẽ viền mảnh + thanh nhấn màu bên trái cho các "thẻ" (ô tổng hợp, khung biểu đồ)
        private static void TaoThe(Panel p, Color nhan)
        {
            p.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen pen = new Pen(Theme.Border))
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                using (SolidBrush br = new SolidBrush(nhan))
                    e.Graphics.FillRectangle(br, 0, 0, 6, p.Height);
            };
            p.Resize += delegate { p.Invalidate(); };
        }

        private void TaoBieuDo()
        {
            chart = new Chart();
            chart.Dock = DockStyle.Fill;
            chart.BackColor = Color.White;
            chart.AntiAliasing = AntiAliasingStyles.All;
            chart.TextAntiAliasingQuality = TextAntiAliasingQuality.High;

            ChartArea ca = new ChartArea("ca");
            ca.BackColor = Color.White;
            ca.AxisX.Interval = 1;
            ca.AxisX.MajorGrid.Enabled = false;
            ca.AxisX.LineColor = Theme.Border;
            ca.AxisX.MajorTickMark.Enabled = false;
            ca.AxisX.LabelStyle.Font = new Font(Theme.FontChu, 9f);
            ca.AxisX.LabelStyle.ForeColor = Theme.TextDark;
            ca.AxisY.LineColor = Color.White;
            ca.AxisY.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            ca.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            ca.AxisY.MajorTickMark.Enabled = false;
            ca.AxisY.LabelStyle.Format = "#,##0";
            ca.AxisY.LabelStyle.Font = new Font(Theme.FontChu, 9f);
            ca.AxisY.LabelStyle.ForeColor = Theme.Muted;
            chart.ChartAreas.Add(ca);

            Series s = new Series("s");
            s.ChartType = SeriesChartType.Column;
            s.Color = Theme.Accent;
            s.BackSecondaryColor = Theme.PrimaryDark;
            s.BackGradientStyle = GradientStyle.TopBottom;
            s.IsValueShownAsLabel = true;
            s.LabelFormat = "#,##0";
            s.Font = new Font(Theme.FontChu, 9f, FontStyle.Bold);
            s.LabelForeColor = Theme.PrimaryDark;
            s.ToolTip = "#VALX: #VAL{N0}";
            s.IsVisibleInLegend = false;
            s["PointWidth"] = "0.55";
            chart.Series.Add(s);

            Title t = new Title();
            t.Text = "";
            t.Font = new Font(Theme.FontChu, 12f, FontStyle.Bold);
            t.ForeColor = Theme.PrimaryDark;
            t.Alignment = ContentAlignment.TopLeft;
            chart.Titles.Add(t);

            pnlBieuDo.Controls.Add(chart);
        }

        // ================================================================ LOAD
        private void frmBaoCaoDoanhThu_Load(object sender, EventArgs e)
        {
            // Các kiểu thống kê (thứ tự khớp với các hằng K_... và TaoCauLenh)
            cboKieu.Items.Clear();
            cboKieu.Items.AddRange(new object[]
            {
                "Theo ngày",
                "Theo tháng",
                "Theo năm",
                "Theo nhân viên",
                "Theo loại thời trang",
                "Theo mức giá",
                "Theo sản phẩm",
                "Sản phẩm không bán được (theo khoảng ngày)",
                "Nhập hàng theo Nhà cung cấp",
                "Top 5 khách hàng mua nhiều nhất (theo năm)"
            });
            cboKieu.SelectedIndex = K_LOAI;   // mở lên là thấy ngay biểu đồ theo loại quần áo

            cboChiSo.Items.Clear();
            cboChiSo.Items.AddRange(new object[] { "Doanh thu", "Số lượng bán", "Lợi nhuận gộp", "Số hóa đơn" });
            cboChiSo.SelectedIndex = 0;
            cboChiSo.SelectedIndexChanged += delegate { VeBieuDo(); };

            // Mặc định: từ đầu tháng đến hôm nay
            DateTime homNay = DateTime.Today;
            dtpTu.Value = new DateTime(homNay.Year, homNay.Month, 1);
            dtpDen.Value = homNay;

            // Hiện luôn báo cáo mặc định khi mở form
            XemBaoCao();
        }

        // ================================================================ SỰ KIỆN NÚT
        private void btnXem_Click(object sender, EventArgs e)
        {
            XemBaoCao();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (dtHienTai == null || dtHienTai.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu. Hãy bấm \"Xem báo cáo\" trước khi xuất Excel!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tieuDe = "BÁO CÁO: " + cboKieu.Text.ToUpper() +
                            " (" + dtpTu.Value.ToString("dd/MM/yyyy") + " - " + dtpDen.Value.ToString("dd/MM/yyyy") + ")";

            // Nếu là kiểu doanh thu chuẩn 5 cột thì thêm dòng TỔNG
            if (cboKieu.SelectedIndex <= K_CUOI_NHOM_DOANHTHU)
            {
                DataTable xuat = new DataTable();
                xuat.Columns.Add("Nhom", typeof(string));
                xuat.Columns.Add("SoHD", typeof(double));
                xuat.Columns.Add("SoLuong", typeof(double));
                xuat.Columns.Add("DoanhThu", typeof(double));
                xuat.Columns.Add("LoiNhuan", typeof(double));
                foreach (DataRow r in dtHienTai.Rows)
                    xuat.Rows.Add(r["Nhom"].ToString(), Convert.ToDouble(r["SoHD"]), Convert.ToDouble(r["SoLuong"]),
                                  Convert.ToDouble(r["DoanhThu"]), Convert.ToDouble(r["LoiNhuan"]));
                xuat.Rows.Add("TỔNG", tongSoHD, TongCot(dtHienTai, "SoLuong"),
                              TongCot(dtHienTai, "DoanhThu"), TongCot(dtHienTai, "LoiNhuan"));

                ExcelHelper.XuatBang(xuat, tieuDe, tieuDeCot, "BaoCaoDoanhThu");
            }
            else
            {
                ExcelHelper.XuatBang(dtHienTai, tieuDe, tieuDeCot, "BaoCaoThongKe");
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ================================================================ XỬ LÝ CHÍNH
        private void DatThe(string c1, string v1, string c2, string v2, string c3, string v3)
        {
            lblCap1.Text = c1; lblSoHD.Text = v1;
            lblCap2.Text = c2; lblDoanhThu.Text = v2;
            lblCap3.Text = c3; lblLoiNhuan.Text = v3;
        }

        private void XemBaoCao()
        {
            if (dtpTu.Value.Date > dtpDen.Value.Date)
            {
                MessageBox.Show("\"Từ ngày\" không được lớn hơn \"Đến ngày\"!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpTu.Focus();
                return;
            }
            if (cboKieu.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn kiểu thống kê!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKieu.Focus();
                return;
            }

            DateTime tu = dtpTu.Value.Date;
            DateTime den = dtpDen.Value.Date.AddDays(1);   // lấy trọn ngày cuối: NgayBan < ngày sau
            int kieu = cboKieu.SelectedIndex;
            kieuHienTai = kieu;

            // Biểu đồ "theo chỉ số" chỉ có nghĩa với các báo cáo doanh thu chuẩn và nhập hàng
            cboChiSo.Enabled = (kieu <= K_CUOI_NHOM_DOANHTHU || kieu == K_NCC);

            if (kieu <= K_CUOI_NHOM_DOANHTHU)
            {
                // Nhóm báo cáo doanh thu thông thường
                string tenNhom;
                string sql = TaoCauLenh(kieu, out tenNhom);
                DataTable dt = db.DocBang(sql, DataProcesser.P("@tu", tu), DataProcesser.P("@den", den));

                dtHienTai = dt;
                tieuDeCot = new string[] { tenNhom, "Số hóa đơn", "Số lượng bán", "Doanh thu", "Lợi nhuận gộp" };

                dgvBaoCao.DataSource = dt;
                if (dgvBaoCao.Columns.Count >= 5)
                {
                    for (int i = 0; i < tieuDeCot.Length; i++)
                        dgvBaoCao.Columns[i].HeaderText = tieuDeCot[i];
                    for (int i = 1; i < 5; i++)
                        dgvBaoCao.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvBaoCao.Columns["DoanhThu"].DefaultCellStyle.Format = "#,##0";
                    dgvBaoCao.Columns["LoiNhuan"].DefaultCellStyle.Format = "#,##0";
                    dgvBaoCao.Columns["SoHD"].DefaultCellStyle.Format = "#,##0";
                    dgvBaoCao.Columns["SoLuong"].DefaultCellStyle.Format = "#,##0";
                }

                // Các ô tổng hợp
                DataTable tong = db.DocBang(
                    "SELECT COUNT(DISTINCT h.MaHDBan) AS SoHD, " +
                    "ISNULL(SUM(ct.ThanhTien), 0) AS DoanhThu, " +
                    "ISNULL(SUM(ct.ThanhTien - ct.SoLuong * q.DonGiaNhap), 0) AS LoiNhuan " +
                    "FROM tblHDBan h " +
                    "JOIN tblChiTietHDBan ct ON ct.MaHDBan = h.MaHDBan " +
                    "JOIN tblQuanAo q ON q.MaQuanAo = ct.MaQuanAo " +
                    "WHERE h.TrangThai = N'Đã thanh toán' AND h.NgayBan >= @tu AND h.NgayBan < @den",
                    DataProcesser.P("@tu", tu), DataProcesser.P("@den", den));

                if (tong.Rows.Count > 0)
                {
                    tongSoHD = Convert.ToDouble(tong.Rows[0]["SoHD"]);
                    DatThe("Số hóa đơn", string.Format("{0:#,##0}", tongSoHD),
                           "Doanh thu (VNĐ)", string.Format("{0:#,##0}", Convert.ToDouble(tong.Rows[0]["DoanhThu"])),
                           "Lợi nhuận gộp (VNĐ)", string.Format("{0:#,##0}", Convert.ToDouble(tong.Rows[0]["LoiNhuan"])));
                }
            }
            else if (kieu == K_KHONGBAN)
            {
                // Sản phẩm không bán được trong khoảng ngày chọn
                string sql = @"SELECT qa.MaQuanAo, qa.TenQuanAo, l.TenLoai, qa.KichCo, qa.MauSac, qa.SoLuong AS TonKho, qa.DonGiaBan
                               FROM tblQuanAo qa
                               INNER JOIN tblLoaiThoiTrang l ON qa.MaLoai = l.MaLoai
                               WHERE qa.MaQuanAo NOT IN (
                                   SELECT DISTINCT ct.MaQuanAo 
                                   FROM tblChiTietHDBan ct
                                   INNER JOIN tblHDBan h ON ct.MaHDBan = h.MaHDBan
                                   WHERE h.TrangThai = N'Đã thanh toán' 
                                     AND h.NgayBan >= @tu AND h.NgayBan < @den
                               )
                               ORDER BY qa.MaQuanAo";

                DataTable dt = db.DocBang(sql, DataProcesser.P("@tu", tu), DataProcesser.P("@den", den));
                dtHienTai = dt;
                tieuDeCot = new string[] { "Mã Quần Áo", "Tên Quần Áo", "Loại", "Size", "Màu", "Tồn Kho", "Đơn Giá Bán" };

                dgvBaoCao.DataSource = dt;
                if (dgvBaoCao.Columns.Count >= 7)
                {
                    for (int i = 0; i < tieuDeCot.Length; i++)
                        dgvBaoCao.Columns[i].HeaderText = tieuDeCot[i];
                    dgvBaoCao.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvBaoCao.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvBaoCao.Columns[6].DefaultCellStyle.Format = "#,##0";
                }

                double tonKho = TongCot(dt, "TonKho");
                double giaTriTon = 0;
                foreach (DataRow r in dt.Rows)
                    giaTriTon += Convert.ToDouble(r["TonKho"]) * Convert.ToDouble(r["DonGiaBan"]);
                DatThe("Sản phẩm chưa bán", dt.Rows.Count.ToString(),
                       "Tổng tồn kho (cái)", string.Format("{0:#,##0}", tonKho),
                       "Giá trị tồn (giá bán)", string.Format("{0:#,##0}", giaTriTon));
            }
            else if (kieu == K_NCC)
            {
                // Danh sách hóa đơn và tổng tiền nhập hàng theo Nhà cung cấp
                string sql = @"SELECT ncc.TenNCC AS Nhom,
                                      COUNT(DISTINCT hd.SoHDN) AS SoHD,
                                      ISNULL(SUM(ct.SoLuong), 0) AS SoLuong,
                                      ISNULL(SUM(ct.ThanhTien), 0) AS DoanhThu,
                                      0 AS LoiNhuan
                               FROM tblNCC ncc
                               LEFT JOIN tblHDNhap hd ON ncc.MaNCC = hd.MaNCC AND hd.NgayNhap >= @tu AND hd.NgayNhap < @den
                               LEFT JOIN tblChiTietHDNhap ct ON hd.SoHDN = ct.SoHDN
                               GROUP BY ncc.TenNCC
                               ORDER BY DoanhThu DESC";

                DataTable dt = db.DocBang(sql, DataProcesser.P("@tu", tu), DataProcesser.P("@den", den));
                dtHienTai = dt;
                tieuDeCot = new string[] { "Nhà Cung Cấp", "Số HĐ Nhập", "Tổng SL Nhập", "Tổng Tiền Nhập", "Ghi Chú" };

                dgvBaoCao.DataSource = dt;
                if (dgvBaoCao.Columns.Count >= 5)
                {
                    for (int i = 0; i < tieuDeCot.Length; i++)
                        dgvBaoCao.Columns[i].HeaderText = tieuDeCot[i];
                    dgvBaoCao.Columns["DoanhThu"].HeaderText = "Tổng Tiền Nhập";
                    dgvBaoCao.Columns["LoiNhuan"].Visible = false;
                    dgvBaoCao.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvBaoCao.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvBaoCao.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvBaoCao.Columns[3].DefaultCellStyle.Format = "#,##0";
                }

                DatThe("Hóa đơn nhập", string.Format("{0:#,##0}", TongCot(dt, "SoHD")),
                       "Tổng tiền nhập (VNĐ)", string.Format("{0:#,##0}", TongCot(dt, "DoanhThu")),
                       "Tổng số lượng nhập", string.Format("{0:#,##0}", TongCot(dt, "SoLuong")));
            }
            else if (kieu == K_TOP5)
            {
                // Top 5 khách hàng mua nhiều nhất theo năm của "Từ ngày"
                int nam = dtpTu.Value.Year;
                DateTime dauNam = new DateTime(nam, 1, 1);
                DateTime cuoiNam = new DateTime(nam + 1, 1, 1);

                string sql = @"SELECT TOP 5 
                                      k.MaKhach, k.TenKhach, k.DienThoai, k.DiaChi,
                                      COUNT(DISTINCT h.MaHDBan) AS SoDonHang,
                                      SUM(h.TongTien) AS TongTienMua
                               FROM tblKhach k
                               INNER JOIN tblHDBan h ON k.MaKhach = h.MaKhach
                               WHERE h.TrangThai = N'Đã thanh toán' 
                                 AND k.MaKhach <> N'KVL'   -- bỏ khách vãng lai (không phải 1 người cụ thể)
                                 AND h.NgayBan >= @dauNam AND h.NgayBan < @cuoiNam
                               GROUP BY k.MaKhach, k.TenKhach, k.DienThoai, k.DiaChi
                               ORDER BY TongTienMua DESC";

                DataTable dt = db.DocBang(sql, DataProcesser.P("@dauNam", dauNam), DataProcesser.P("@cuoiNam", cuoiNam));
                dtHienTai = dt;
                tieuDeCot = new string[] { "Mã Khách", "Tên Khách Hàng", "Điện Thoại", "Địa Chỉ", "Số Đơn Hàng", "Tổng Tiền Mua (VNĐ)" };

                dgvBaoCao.DataSource = dt;
                if (dgvBaoCao.Columns.Count >= 6)
                {
                    for (int i = 0; i < tieuDeCot.Length; i++)
                        dgvBaoCao.Columns[i].HeaderText = tieuDeCot[i];
                    dgvBaoCao.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvBaoCao.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvBaoCao.Columns[5].DefaultCellStyle.Format = "#,##0";
                }

                DatThe("Khách hàng VIP - Năm " + nam, dt.Rows.Count.ToString(),
                       "Doanh thu Top 5 (VNĐ)", string.Format("{0:#,##0}", TongCot(dt, "TongTienMua")),
                       "Tổng số đơn hàng", string.Format("{0:#,##0}", TongCot(dt, "SoDonHang")));
            }

            VeBieuDo();

            if (dtHienTai == null || dtHienTai.Rows.Count == 0)
                MessageBox.Show("Không có dữ liệu phù hợp với điều kiện báo cáo này.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ================================================================ BIỂU ĐỒ CỘT
        private static string RutGon(string s, int n)
        {
            if (s == null) return "";
            return s.Length <= n ? s : s.Substring(0, n - 1) + "…";
        }

        private static double So(object o)
        {
            return (o == null || o == DBNull.Value) ? 0 : Convert.ToDouble(o);
        }

        /// <summary>Vẽ biểu đồ cột từ bảng đang hiển thị (dtHienTai) theo kiểu và chỉ số đang chọn.</summary>
        private void VeBieuDo()
        {
            if (chart == null) return;
            Series s = chart.Series[0];
            s.Points.Clear();
            Title tt = chart.Titles[0];

            if (dtHienTai == null || dtHienTai.Rows.Count == 0)
            {
                tt.Text = "Không có dữ liệu để vẽ biểu đồ";
                return;
            }

            int kieu = kieuHienTai;
            string tieuDe;
            int soDiem = 0;

            if (kieu <= K_CUOI_NHOM_DOANHTHU || kieu == K_NCC)
            {
                string cot, tenChiSo;
                switch (cboChiSo.SelectedIndex)
                {
                    case 1: cot = "SoLuong"; tenChiSo = "Số lượng bán"; break;
                    case 2: cot = "LoiNhuan"; tenChiSo = "Lợi nhuận gộp (VNĐ)"; break;
                    case 3: cot = "SoHD"; tenChiSo = "Số hóa đơn"; break;
                    default: cot = "DoanhThu"; tenChiSo = "Doanh thu (VNĐ)"; break;
                }
                if (kieu == K_NCC)
                {
                    // Nhập hàng không có "lợi nhuận": dùng tổng tiền nhập
                    if (cot == "LoiNhuan") { cot = "DoanhThu"; }
                    if (cot == "DoanhThu") tenChiSo = "Tổng tiền nhập (VNĐ)";
                }

                int gioiHan = (kieu == K_SANPHAM) ? 12 : 40;   // sản phẩm: chỉ vẽ top 12 cho dễ nhìn
                foreach (DataRow r in dtHienTai.Rows)
                {
                    if (soDiem >= gioiHan) break;
                    string nhan = RutGon(Convert.ToString(r["Nhom"]), kieu == K_SANPHAM ? 26 : 30);
                    s.Points.AddXY(nhan, So(r[cot]));
                    soDiem++;
                }
                string tenNhom = (kieu == K_NCC) ? "nhà cung cấp" : tieuDeCot[0].ToLower();
                tieuDe = tenChiSo + " theo " + tenNhom + (kieu == K_SANPHAM ? " (Top 12)" : "");
            }
            else if (kieu == K_KHONGBAN)
            {
                // Đếm số sản phẩm chưa bán theo từng loại quần áo
                List<string> loai = new List<string>();
                Dictionary<string, double> dem = new Dictionary<string, double>();
                foreach (DataRow r in dtHienTai.Rows)
                {
                    string l = Convert.ToString(r["TenLoai"]);
                    if (!dem.ContainsKey(l)) { dem[l] = 0; loai.Add(l); }
                    dem[l] += 1;
                }
                foreach (string l in loai) { s.Points.AddXY(RutGon(l, 30), dem[l]); soDiem++; }
                tieuDe = "Số sản phẩm chưa bán được theo loại quần áo";
            }
            else
            {
                // Top 5 khách hàng
                foreach (DataRow r in dtHienTai.Rows)
                {
                    s.Points.AddXY(RutGon(Convert.ToString(r["TenKhach"]), 24), So(r["TongTienMua"]));
                    soDiem++;
                }
                tieuDe = "Top 5 khách hàng - Tổng tiền mua (VNĐ)";
            }

            tt.Text = tieuDe;
            // Nhiều cột thì nghiêng nhãn trục X cho khỏi chồng chữ
            chart.ChartAreas[0].AxisX.LabelStyle.Angle = soDiem > 8 ? -35 : 0;
            s["PointWidth"] = soDiem <= 3 ? "0.35" : "0.55";
        }

        /// <summary>
        /// Sinh câu SELECT theo kiểu thống kê. Luôn trả về 5 cột:
        /// Nhom, SoHD, SoLuong, DoanhThu, LoiNhuan.
        /// </summary>
        private string TaoCauLenh(int kieu, out string tenNhom)
        {
            string bieuThuc;                 // biểu thức nhóm (cột đầu)
            string joinThem = "";            // JOIN bổ sung nếu cần
            string orderBy;

            switch (kieu)
            {
                case K_NGAY:
                    tenNhom = "Ngày";
                    bieuThuc = "CONVERT(NVARCHAR(10), h.NgayBan, 103)";
                    orderBy = "MIN(h.NgayBan)";
                    break;
                case K_THANG:
                    tenNhom = "Tháng";
                    bieuThuc = "CONVERT(NVARCHAR(7), h.NgayBan, 120)";   // yyyy-MM
                    orderBy = "MIN(h.NgayBan)";
                    break;
                case K_NAM:
                    tenNhom = "Năm";
                    bieuThuc = "CAST(YEAR(h.NgayBan) AS NVARCHAR(4))";
                    orderBy = "MIN(h.NgayBan)";
                    break;
                case K_NHANVIEN:
                    tenNhom = "Nhân viên";
                    joinThem = "LEFT JOIN tblNhanVien n ON n.MaNhanVien = h.MaNhanVien ";
                    bieuThuc = "ISNULL(n.TenNhanVien, N'(Chưa phân công)')";
                    orderBy = "SUM(ct.ThanhTien) DESC";
                    break;
                case K_LOAI:
                    tenNhom = "Loại thời trang";
                    joinThem = "JOIN tblLoaiThoiTrang l ON l.MaLoai = q.MaLoai ";
                    bieuThuc = "l.TenLoai";
                    orderBy = "SUM(ct.ThanhTien) DESC";
                    break;
                case K_MUCGIA:
                    // Chia mức giá theo đơn giá bán thực tế của dòng hóa đơn
                    tenNhom = "Mức giá";
                    bieuThuc = "CASE " +
                               "WHEN ct.DonGia < 100000 THEN N'Dưới 100K' " +
                               "WHEN ct.DonGia < 200000 THEN N'100K - 200K' " +
                               "WHEN ct.DonGia < 300000 THEN N'200K - 300K' " +
                               "WHEN ct.DonGia < 500000 THEN N'300K - 500K' " +
                               "WHEN ct.DonGia < 1000000 THEN N'500K - 1 triệu' " +
                               "ELSE N'Trên 1 triệu' END";
                    orderBy = "MIN(ct.DonGia)";
                    break;
                default: // theo sản phẩm
                    tenNhom = "Sản phẩm";
                    bieuThuc = "ct.MaQuanAo + N' - ' + q.TenQuanAo + N' (' + q.KichCo + N', ' + q.MauSac + N')'";
                    orderBy = "SUM(ct.ThanhTien) DESC";
                    break;
            }

            return "SELECT " + bieuThuc + " AS Nhom, " +
                   "COUNT(DISTINCT h.MaHDBan) AS SoHD, " +
                   "SUM(ct.SoLuong) AS SoLuong, " +
                   "SUM(ct.ThanhTien) AS DoanhThu, " +
                   "SUM(ct.ThanhTien - ct.SoLuong * q.DonGiaNhap) AS LoiNhuan " +
                   "FROM tblHDBan h " +
                   "JOIN tblChiTietHDBan ct ON ct.MaHDBan = h.MaHDBan " +
                   "JOIN tblQuanAo q ON q.MaQuanAo = ct.MaQuanAo " +
                   joinThem +
                   "WHERE h.TrangThai = N'Đã thanh toán' AND h.NgayBan >= @tu AND h.NgayBan < @den " +
                   "GROUP BY " + bieuThuc + " " +
                   "ORDER BY " + orderBy;
        }

        // Cộng một cột số của DataTable
        private static double TongCot(DataTable dt, string tenCot)
        {
            double s = 0;
            foreach (DataRow r in dt.Rows)
                if (r[tenCot] != DBNull.Value) s += Convert.ToDouble(r[tenCot]);
            return s;
        }
    }
}
