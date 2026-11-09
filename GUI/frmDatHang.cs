using QuanLyBanQuanAo.BLL;
using QuanLyBanQuanAo.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanQuanAo.GUI
{
    public partial class frmDatHang : Form
    {
        DataProcesser dtBase = new DataProcesser();
        Function func = new Function();
        DataTable dtGioHang = GioHang.Bang;   // giỏ hàng dùng chung với form xem sản phẩm (frmCuaHang)
        BannerThanThiet banner;               // banner ưu đãi khách hàng thân thiết
        Label lblGiamGia;                     // dòng "đã giảm ..." dưới ô tổng tiền
        int phanTramGiam = 0;                 // % giảm đang áp cho số điện thoại đang nhập (0 nếu chưa đủ điều kiện)

        public frmDatHang()
        {
            InitializeComponent();
            this.dgvSanPham.CellClick += new DataGridViewCellEventHandler(this.dgvSanPham_CellClick);
            ThemBannerVaUuDai();
            pnlNoiDung.AutoScrollMinSize = new Size(1050, 620);        // nhỏ hơn mức này mới hiện thanh cuộn
            pnlNoiDung.SizeChanged += delegate { BoCucNoiDung(); };    // nội dung tự giãn theo chiều rộng form
            Theme.Apply(this);
        }

        private void frmDatHang_Load(object sender, EventArgs e)
        {
            func.TaoTuDong200AnhSanPham();
            picXemTruoc.SizeMode = PictureBoxSizeMode.Zoom;
            BoCucNoiDung();

            // Load danh mục loại thời trang để người mua lọc sản phẩm
            func.FillCombo("SELECT MaLoai, TenLoai FROM tblLoaiThoiTrang", cboLocLoaiThoiTrang, "MaLoai", "TenLoai");
            LoadSanPham("");

            // Khởi tạo bảng Giỏ hàng trên bộ nhớ
            if (dtGioHang.Columns.Count == 0)
            {
                dtGioHang.Columns.Add("MaQuanAo", typeof(string));
                dtGioHang.Columns.Add("TenQuanAo", typeof(string));
                dtGioHang.Columns.Add("KichSize", typeof(string));
                dtGioHang.Columns.Add("MauSac", typeof(string));
                dtGioHang.Columns.Add("SoLuong", typeof(int));
                dtGioHang.Columns.Add("DonGia", typeof(double));
                dtGioHang.Columns.Add("ThanhTien", typeof(double));
            }
            dgvGioHang.DataSource = dtGioHang;
            UI.Headers(dgvGioHang, "Mã", "Tên quần áo", "Kích cỡ", "Màu sắc", "SL", "Đơn giá", "Thành tiền");
            UI.Format(dgvGioHang, "N0", 5, 6);
            TaoNutXoaGioHang();
            CapNhatTongTien();                                  // giỏ có thể đã có hàng từ form xem sản phẩm
            this.Activated += delegate { CapNhatTongTien(); };  // quay lại form này thì cập nhật lại tổng tiền
            pnlNoiDung.AutoScrollPosition = new Point(0, 0);   // Ép thanh cuộn panel về đỉnh trên cùng
            txtDienThoai.Focus();
        }

        private void LoadSanPham(string maLoai)
        {
            string sql = @"SELECT qa.MaQuanAo, qa.TenQuanAo, l.TenLoai, cl.TenChatLieu, 
                                  qa.KichCo, qa.MauSac, qa.DonGiaBan, qa.SoLuong, qa.Anh, qa.GhiChu
                           FROM tblQuanAo qa
                           INNER JOIN tblLoaiThoiTrang l ON qa.MaLoai = l.MaLoai
                           INNER JOIN tblChatLieu cl ON qa.MaChatLieu = cl.MaChatLieu
                           WHERE qa.SoLuong > 0";
            if (!string.IsNullOrEmpty(maLoai))
            {
                sql += " AND qa.MaLoai = N'" + maLoai + "'";
            }
            dgvSanPham.DataSource = dtBase.DocBang(sql);
            UI.Headers(dgvSanPham, "Mã", "Tên quần áo", "Loại", "Chất liệu", "Kích cỡ", "Màu sắc", "Đơn giá", "Tồn", "Ảnh", "Ghi chú");
            UI.Format(dgvSanPham, "N0", 6);
            dgvSanPham.Columns["Anh"].Visible = false;
            dgvSanPham.Columns["GhiChu"].Visible = false;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLocLoaiThoiTrang.SelectedValue != null && cboLocLoaiThoiTrang.SelectedIndex != -1)
            {
                // Tránh lỗi khi ComboBox đang nạp DataRowView lúc khởi tạo
                if (cboLocLoaiThoiTrang.SelectedValue is string)
                {
                    LoadSanPham(cboLocLoaiThoiTrang.SelectedValue.ToString());
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dgvGioHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void HienThiXemTruocSanPham()
        {
            if (dgvSanPham.CurrentRow == null) return;

            string tenQA = dgvSanPham.CurrentRow.Cells["TenQuanAo"].Value != null ? dgvSanPham.CurrentRow.Cells["TenQuanAo"].Value.ToString() : "";
            string loai = dgvSanPham.CurrentRow.Cells["TenLoai"].Value != null ? dgvSanPham.CurrentRow.Cells["TenLoai"].Value.ToString() : "";
            string chatLieu = dgvSanPham.CurrentRow.Cells["TenChatLieu"].Value != null ? dgvSanPham.CurrentRow.Cells["TenChatLieu"].Value.ToString() : "";
            string size = dgvSanPham.CurrentRow.Cells["KichCo"].Value != null ? dgvSanPham.CurrentRow.Cells["KichCo"].Value.ToString() : "";
            string mau = dgvSanPham.CurrentRow.Cells["MauSac"].Value != null ? dgvSanPham.CurrentRow.Cells["MauSac"].Value.ToString() : "";
            double giaBan = 0;
            if (dgvSanPham.CurrentRow.Cells["DonGiaBan"].Value != null)
            {
                double.TryParse(dgvSanPham.CurrentRow.Cells["DonGiaBan"].Value.ToString(), out giaBan);
            }
            string fileAnh = dgvSanPham.CurrentRow.Cells["Anh"].Value != null ? dgvSanPham.CurrentRow.Cells["Anh"].Value.ToString() : "";

            lblThongTinSP.Text = string.Format("Sản phẩm: {0}\nLoại: {1} | Chất liệu: {2}\nKích cỡ: {3} | Màu: {4}\nĐơn giá: {5:N0} VNĐ",
                tenQA, loai, chatLieu, size, mau, giaBan);

            string duongDanAnh = Path.Combine(Application.StartupPath, "Images", "QuanAo", fileAnh);
            if (picXemTruoc.Image != null)
            {
                picXemTruoc.Image.Dispose();
                picXemTruoc.Image = null;
            }
            picXemTruoc.Image = Function.LayAnhKhongKhoaFile(duongDanAnh);
        }

        private void dgvSanPham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            HienThiXemTruocSanPham();
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            HienThiXemTruocSanPham();
        }

        private void txtDienThoai_Leave(object sender, EventArgs e)
        {
            string sdt = txtDienThoai.Text.Trim();
            if (sdt == "") return;

            DataTable dtKhach = dtBase.DocBang("SELECT TenKhach, DiaChi FROM tblKhach WHERE DienThoai = @sdt",
                DataProcesser.P("@sdt", sdt));
            if (dtKhach.Rows.Count > 0)
            {
                txtHoTenKhach.Text = dtKhach.Rows[0]["TenKhach"].ToString();
                txtDiaChi.Text = dtKhach.Rows[0]["DiaChi"].ToString();
            }
            CapNhatUuDai();
        }

        private void btnThemVaoGio_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm quần áo trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maQA = dgvSanPham.CurrentRow.Cells["MaQuanAo"].Value.ToString();
            string tenQA = dgvSanPham.CurrentRow.Cells["TenQuanAo"].Value.ToString();
            string size = dgvSanPham.CurrentRow.Cells["KichCo"].Value.ToString();
            string mau = dgvSanPham.CurrentRow.Cells["MauSac"].Value.ToString();
            double donGia = Convert.ToDouble(dgvSanPham.CurrentRow.Cells["DonGiaBan"].Value);
            int tonKho = Convert.ToInt32(dgvSanPham.CurrentRow.Cells["SoLuong"].Value);
            int soLuongMua = (int)nudSoLuongMua.Value;

            if (soLuongMua <= 0 || soLuongMua > tonKho)
            {
                MessageBox.Show("Số lượng đặt mua vượt quá tồn kho (" + tonKho + ")!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (DataRow r in dtGioHang.Rows)
            {
                if (r["MaQuanAo"].ToString() == maQA)
                {
                    r["SoLuong"] = Convert.ToInt32(r["SoLuong"]) + soLuongMua;
                    r["ThanhTien"] = Convert.ToInt32(r["SoLuong"]) * donGia;
                    CapNhatTongTien();
                    return;
                }
            }

            DataRow newRow = dtGioHang.NewRow();
            newRow["MaQuanAo"] = maQA;
            newRow["TenQuanAo"] = tenQA;
            newRow["KichCo"] = size;
            newRow["MauSac"] = mau;
            newRow["SoLuong"] = soLuongMua;
            newRow["DonGia"] = donGia;
            newRow["ThanhTien"] = soLuongMua * donGia;
            dtGioHang.Rows.Add(newRow);

            CapNhatTongTien();
        }

        // ---------------- Xóa sản phẩm khỏi giỏ hàng (nút tạo bằng code, nằm dưới bảng giỏ hàng)
        private void TaoNutXoaGioHang()
        {
            // nhấn phím Delete trên bảng giỏ hàng cũng xóa dòng đang chọn
            dgvGioHang.KeyDown += delegate (object s, KeyEventArgs ke)
            {
                if (ke.KeyCode == Keys.Delete) { ke.Handled = true; btnXoaSP_Click(s, EventArgs.Empty); }
            };
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null || dgvGioHang.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm trong giỏ hàng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataRowView drv = dgvGioHang.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null) return;

            string ten = Convert.ToString(drv.Row["TenQuanAo"]);
            if (MessageBox.Show("Xóa \"" + ten + "\" khỏi giỏ hàng?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            dtGioHang.Rows.Remove(drv.Row);
            CapNhatTongTien();
        }

        private void btnXoaHet_Click(object sender, EventArgs e)
        {
            if (dtGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Xóa toàn bộ sản phẩm trong giỏ hàng?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            dtGioHang.Clear();
            CapNhatTongTien();
        }

        private void CapNhatTongTien()
        {
            double goc = 0, sau = 0;
            foreach (DataRow r in dtGioHang.Rows)
            {
                goc += Convert.ToDouble(r["ThanhTien"]);
                sau += KhachThanThiet.ThanhTienSauGiam(Convert.ToInt32(r["SoLuong"]), Convert.ToDouble(r["DonGia"]), phanTramGiam);
            }
            txtTongTien.Text = sau.ToString("N0");

            if (lblGiamGia != null)
                lblGiamGia.Text = (phanTramGiam > 0 && goc > 0)
                    ? "Đã giảm " + phanTramGiam + "% khách thân thiết: -" + (goc - sau).ToString("N0") + " đ (giá gốc " + goc.ToString("N0") + " đ)"
                    : "";
        }

        /// <summary>
        /// Căn lại các khung theo kích thước form: cột trái cố định tỉ lệ, cột phải giãn hết phần còn lại.
        /// Sử dụng Math.Max để đảm bảo không bị méo giao diện khi form nhỏ hơn AutoScrollMinSize.
        /// </summary>
        private void BoCucNoiDung()
        {
            if (pnlNoiDung == null) return;
            int le = 16, gap = 16, top = 8, bot = 12;
            int W = Math.Max(1050, pnlNoiDung.ClientSize.Width);
            int H = Math.Max(620, pnlNoiDung.ClientSize.Height);

            int cotTrai = Math.Max(400, Math.Min(480, W * 30 / 100));
            int xPhai = le + cotTrai + gap;
            int rongPhai = W - xPhai - le;

            grpKhach.SetBounds(le, top, cotTrai, 270);
            int yXT = top + 270 + 8;
            grpXemTruoc.SetBounds(le, yXT, cotTrai, H - yXT - bot);

            int avail = H - top - bot - gap;
            int caoSP = Math.Max(240, avail * 37 / 100);
            int caoGio = avail - caoSP;
            grpSanPham.SetBounds(xPhai, top, rongPhai, caoSP);
            grpGioHang.SetBounds(xPhai, top + caoSP + gap, rongPhai, caoGio);
        }

        // ---------------- Ưu đãi khách hàng thân thiết
        /// <summary>Thêm banner trên đầu form (đẩy các control sẵn có xuống) và dòng hiển thị số tiền được giảm.</summary>
        private void ThemBannerVaUuDai()
        {
            lblGiamGia = new Label();
            lblGiamGia.AutoSize = false;
            lblGiamGia.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblGiamGia.ForeColor = Theme.Primary;
            lblGiamGia.UseMnemonic = false;
            lblGiamGia.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblGiamGia.Location = new Point(label3.Left, txtTongTien.Bottom + 6);
            lblGiamGia.Size = new Size(grpThanhToan.Left - label3.Left - 16, 44);
            grpGioHang.Controls.Add(lblGiamGia);

            banner = new BannerThanThiet();
            banner.Dock = DockStyle.Top;
            this.Controls.Add(banner);
            banner.SendToBack(); // Đưa banner về cuối Z-order để WinForms ưu tiên dock Top trước, tự động đẩy pnlNoiDung xuống dưới
        }

        /// <summary>Tra số đơn đã đặt của số điện thoại đang nhập -> cập nhật banner, % giảm và tổng tiền.</summary>
        private void CapNhatUuDai()
        {
            string sdt = txtDienThoai.Text.Trim();
            if (sdt == "")
            {
                phanTramGiam = 0;
                banner.DatDongCaNhan("");
            }
            else
            {
                int daDat = KhachThanThiet.DemDonDaDat(sdt);
                phanTramGiam = KhachThanThiet.DuocGiam(daDat) ? KhachThanThiet.PhanTramGiam : 0;
                banner.DatDongCaNhan(KhachThanThiet.ThongBaoCaNhan(daDat));
            }
            CapNhatTongTien();
        }

        private void btnXacNhanDatHang_Click(object sender, EventArgs e)
        {
            if (txtDienThoai.Text.Trim() == "" || txtHoTenKhach.Text.Trim() == "" || txtDiaChi.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Số điện thoại, Họ tên và Địa chỉ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng của bạn đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHD = func.CreateKey("DH");

            // ưu đãi khách thân thiết: tính lại từ CSDL ngay lúc đặt (không dựa vào số liệu cũ trên màn hình)
            int giamPhanTram = KhachThanThiet.PhanTramGiamCho(txtDienThoai.Text.Trim());
            double tongGoc = 0, tongTien = 0;
            foreach (DataRow r in dtGioHang.Rows)
            {
                tongGoc += Convert.ToDouble(r["ThanhTien"]);
                tongTien += KhachThanThiet.ThanhTienSauGiam(Convert.ToInt32(r["SoLuong"]), Convert.ToDouble(r["DonGia"]), giamPhanTram);
            }

            // ----- Hình thức thanh toán: chuyển khoản thì hiện QR + bắt buộc tải ảnh chuyển khoản
            string hinhThuc = rdoChuyenKhoan.Checked ? "Chuyển khoản" : "Tiền mặt";
            string anhGoc = null;
            if (rdoChuyenKhoan.Checked)
            {
                using (frmThanhToanChuyenKhoan f = new frmThanhToanChuyenKhoan(maHD, tongTien))
                {
                    if (f.ShowDialog(this) != DialogResult.OK) return;   // khách hủy -> chưa ghi gì vào CSDL
                    anhGoc = f.DuongDanAnh;
                }
            }

            string sdt = txtDienThoai.Text.Trim();
            string maKhach = func.GetFieldValues("SELECT MaKhach FROM tblKhach WHERE DienThoai = N'" + sdt + "'");
            if (string.IsNullOrEmpty(maKhach))
            {
                maKhach = "KH_" + sdt;
                string sqlInsertKhach = string.Format("INSERT INTO tblKhach VALUES(N'{0}', N'{1}', N'{2}', N'{3}')",
                    maKhach, txtHoTenKhach.Text.Trim(), txtDiaChi.Text.Trim(), sdt);
                dtBase.CapNhatDuLieu(sqlInsertKhach);
            }
            else
            {
                string sqlUpdateKhach = string.Format("UPDATE tblKhach SET TenKhach = N'{0}', DiaChi = N'{1}' WHERE MaKhach = N'{2}'",
                    txtHoTenKhach.Text.Trim(), txtDiaChi.Text.Trim(), maKhach);
                dtBase.CapNhatDuLieu(sqlUpdateKhach);
            }

            // ----- Lưu ảnh chuyển khoản vào thư mục Images\ChuyenKhoan, đặt tên theo mã đơn
            string tenAnh = null, fileDich = null;
            if (anhGoc != null)
            {
                try
                {
                    string thuMuc = Path.Combine(Application.StartupPath, "Images", "ChuyenKhoan");
                    Directory.CreateDirectory(thuMuc);
                    tenAnh = maHD + Path.GetExtension(anhGoc).ToLower();
                    fileDich = Path.Combine(thuMuc, tenAnh);
                    File.Copy(anhGoc, fileDich, true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không lưu được ảnh chuyển khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            string ghiChu = giamPhanTram > 0 ? "Ưu đãi khách hàng thân thiết: giảm " + giamPhanTram + "%" : null;
            bool okHD = dtBase.CapNhatDuLieu(
                "INSERT INTO tblHDBan(MaHDBan, MaNhanVien, NgayBan, MaKhach, TongTien, TrangThai, HinhThucThanhToan, AnhChuyenKhoan, GhiChu) " +
                "VALUES(@ma, NULL, GETDATE(), @kh, @tt, N'Chờ xác nhận', @ht, @anh, @gc)",
                DataProcesser.P("@ma", maHD), DataProcesser.P("@kh", maKhach), DataProcesser.P("@tt", tongTien),
                DataProcesser.P("@ht", hinhThuc), DataProcesser.P("@anh", tenAnh), DataProcesser.P("@gc", ghiChu));
            if (!okHD)
            {
                // tạo đơn thất bại thì xóa ảnh vừa copy để không bị rác
                try { if (fileDich != null && File.Exists(fileDich)) File.Delete(fileDich); } catch { }
                return;
            }

            foreach (DataRow r in dtGioHang.Rows)
            {
                string maQA = r["MaQuanAo"].ToString();
                int sl = Convert.ToInt32(r["SoLuong"]);
                double dg = Convert.ToDouble(r["DonGia"]);
                double tt = KhachThanThiet.ThanhTienSauGiam(sl, dg, giamPhanTram);   // thành tiền sau giảm

                dtBase.CapNhatDuLieu("INSERT INTO tblChiTietHDBan(MaHDBan, MaQuanAo, SoLuong, DonGia, GiamGia, ThanhTien) " +
                                     "VALUES(@ma, @qa, @sl, @dg, @gg, @tt)",
                    DataProcesser.P("@ma", maHD), DataProcesser.P("@qa", maQA), DataProcesser.P("@sl", sl),
                    DataProcesser.P("@dg", dg), DataProcesser.P("@gg", (double)giamPhanTram), DataProcesser.P("@tt", tt));

                string sqlTruKho = string.Format("UPDATE tblQuanAo SET SoLuong = SoLuong - {0} WHERE MaQuanAo = N'{1}'", sl, maQA);
                dtBase.CapNhatDuLieu(sqlTruKho);
            }

            PhienDangNhap.SoDienThoai = sdt;   // để form Lịch sử đơn hàng điền sẵn số điện thoại
            string thongBao = "Đặt hàng thành công! Mã đơn hàng: " + maHD;
            if (giamPhanTram > 0)
                thongBao += "\nƯu đãi khách hàng thân thiết: giảm " + giamPhanTram + "% (tiết kiệm " +
                            (tongGoc - tongTien).ToString("N0") + " VNĐ). Tổng thanh toán: " + tongTien.ToString("N0") + " VNĐ.";
            if (hinhThuc == "Chuyển khoản")
                thongBao += "\nCửa hàng sẽ xác nhận đơn sau khi kiểm tra khoản chuyển khoản của bạn.";
            else
                thongBao += "\nBạn sẽ thanh toán bằng tiền mặt khi nhận hàng.";
            MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            dtGioHang.Clear();
            GioHang.PhienBanKho++;   // báo form xem sản phẩm nạp lại tồn kho
            txtTongTien.Text = "0";
            CapNhatUuDai();   // đơn vừa đặt đã được tính -> cập nhật lại banner/ưu đãi cho đơn sau
            rdoTienMat.Checked = true;
            picXemTruoc.Image = null;
            lblThongTinSP.Text = "Chọn sản phẩm để xem trước";
            LoadSanPham("");
        }

        private void txtDienThoai_TextChanged(object sender, EventArgs e)
        {
            if (banner == null) return;
            // đủ 10 số thì tra ưu đãi ngay; đang sửa số thì bỏ thông báo/ưu đãi của số cũ
            if (txtDienThoai.Text.Trim().Length == 10) CapNhatUuDai();
            else
            {
                banner.DatDongCaNhan("");
                if (phanTramGiam != 0) { phanTramGiam = 0; CapNhatTongTien(); }
            }
        }
    }
}