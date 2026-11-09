using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyBanQuanAo.BLL;
using QuanLyBanQuanAo.DAL;

namespace QuanLyBanQuanAo.GUI
{
    /// <summary>
    /// Báo cáo thống kê tổng hợp: Doanh thu (ngày/tháng/năm/loại/NV/SP),
    /// Sản phẩm không bán được trong tháng, Báo cáo nhập hàng theo NCC,
    /// và Top 5 khách hàng mua nhiều nhất trong năm.
    /// </summary>
    public partial class frmBaoCaoDoanhThu : Form
    {
        private readonly DataProcesser db = new DataProcesser();

        // Bảng đang hiển thị (dùng lại khi xuất Excel)
        private DataTable dtHienTai;
        private string[] tieuDeCot;
        private double tongSoHD;   // tổng số hóa đơn (đếm không trùng) của lần xem gần nhất

        public frmBaoCaoDoanhThu()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        // ================================================================ LOAD
        private void frmBaoCaoDoanhThu_Load(object sender, EventArgs e)
        {
            gbDieuKien.Text = "Điều kiện báo cáo & thống kê";

            // Các kiểu thống kê (thứ tự khớp với switch trong TaoCauLenh)
            cboKieu.Items.Clear();
            cboKieu.Items.AddRange(new object[]
            {
                "Theo ngày",
                "Theo tháng",
                "Theo năm",
                "Theo nhân viên",
                "Theo loại thời trang",
                "Theo sản phẩm",
                "Sản phẩm không bán được (theo tháng)",
                "Nhập hàng theo Nhà cung cấp",
                "Top 5 khách hàng mua nhiều nhất (theo năm)"
            });
            cboKieu.SelectedIndex = 0;

            // Mặc định: từ đầu tháng đến hôm nay
            DateTime homNay = DateTime.Today;
            dtpTu.Value = new DateTime(homNay.Year, homNay.Month, 1);
            dtpDen.Value = homNay;

            // Tự căn bố cục theo kích thước form (form con được Dock = Fill trong frmMain)
            gbDieuKien.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            dgvBaoCao.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.SizeChanged += delegate { CanChinhBoCuc(); };
            CanChinhBoCuc();

            // Gắn sự kiện (Designer chưa gắn)
            btnXem.Click += btnXem_Click;
            btnExcel.Click += btnExcel_Click;
            btnDong.Click += btnDong_Click;

            // Ô tổng hợp: căn phải, chữ to dễ nhìn
            foreach (TextBox t in new TextBox[] { txtSoHD, txtDoanhThu, txtLoiNhuan })
            {
                t.TextAlign = HorizontalAlignment.Right;
                t.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }

            // Hiện luôn báo cáo mặc định khi mở form
            XemBaoCao();
        }

        // Căn khung điều kiện, lưới và nút Đóng vừa khít chiều ngang/dọc của form
        private void CanChinhBoCuc()
        {
            const int le = 35;
            int rong = this.ClientSize.Width - 2 * le;
            if (rong < 600) rong = 600;

            gbDieuKien.Left = le;
            gbDieuKien.Width = rong;

            dgvBaoCao.Left = le;
            dgvBaoCao.Width = rong;
            int cao = this.ClientSize.Height - dgvBaoCao.Top - 25;
            dgvBaoCao.Height = cao < 150 ? 150 : cao;

            btnDong.Left = le + rong - btnDong.Width;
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
            if (cboKieu.SelectedIndex <= 5)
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

            if (kieu <= 5)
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

                // Ô tổng hợp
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
                    txtSoHD.Text = string.Format("{0:#,##0}", tongSoHD);
                    txtDoanhThu.Text = string.Format("{0:#,##0}", Convert.ToDouble(tong.Rows[0]["DoanhThu"]));
                    txtLoiNhuan.Text = string.Format("{0:#,##0}", Convert.ToDouble(tong.Rows[0]["LoiNhuan"]));
                }
            }
            else if (kieu == 6)
            {
                // Báo cáo 6: Sản phẩm không bán được trong tháng chọn trước (tính theo khoảng dtpTu đến dtpDen)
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

                txtSoHD.Text = "SP chưa bán: " + dt.Rows.Count;
                txtDoanhThu.Text = "0";
                txtLoiNhuan.Text = "0";
            }
            else if (kieu == 7)
            {
                // Báo cáo 7: Danh sách hóa đơn và tổng tiền nhập hàng theo Nhà cung cấp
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

                double tongTienNhap = TongCot(dt, "DoanhThu");
                txtSoHD.Text = "HĐ nhập: " + TongCot(dt, "SoHD");
                txtDoanhThu.Text = string.Format("{0:#,##0}", tongTienNhap);
                txtLoiNhuan.Text = "Tiền hàng nhập";
            }
            else if (kieu == 8)
            {
                // Báo cáo 9: Top 5 khách hàng mua nhiều hàng nhất theo Năm chọn trước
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

                double tongTop5 = TongCot(dt, "TongTienMua");
                txtSoHD.Text = "Top 5 KH VIP - Năm " + nam;
                txtDoanhThu.Text = string.Format("{0:#,##0}", tongTop5);
                txtLoiNhuan.Text = "Doanh thu Top 5";
            }

            if (dtHienTai == null || dtHienTai.Rows.Count == 0)
                MessageBox.Show("Không có dữ liệu phù hợp với điều kiện báo cáo này.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                case 0: // theo ngày
                    tenNhom = "Ngày";
                    bieuThuc = "CONVERT(NVARCHAR(10), h.NgayBan, 103)";
                    orderBy = "MIN(h.NgayBan)";
                    break;
                case 1: // theo tháng
                    tenNhom = "Tháng";
                    bieuThuc = "CONVERT(NVARCHAR(7), h.NgayBan, 120)";   // yyyy-MM
                    orderBy = "MIN(h.NgayBan)";
                    break;
                case 2: // theo năm
                    tenNhom = "Năm";
                    bieuThuc = "CAST(YEAR(h.NgayBan) AS NVARCHAR(4))";
                    orderBy = "MIN(h.NgayBan)";
                    break;
                case 3: // theo nhân viên
                    tenNhom = "Nhân viên";
                    joinThem = "LEFT JOIN tblNhanVien n ON n.MaNhanVien = h.MaNhanVien ";
                    bieuThuc = "ISNULL(n.TenNhanVien, N'(Chưa phân công)')";
                    orderBy = "SUM(ct.ThanhTien) DESC";
                    break;
                case 4: // theo loại thời trang
                    tenNhom = "Loại thời trang";
                    joinThem = "JOIN tblLoaiThoiTrang l ON l.MaLoai = q.MaLoai ";
                    bieuThuc = "l.TenLoai";
                    orderBy = "SUM(ct.ThanhTien) DESC";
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
