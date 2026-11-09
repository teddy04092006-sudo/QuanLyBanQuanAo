using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QuanLyBanQuanAo.BLL;
using QuanLyBanQuanAo.DAL;

namespace QuanLyBanQuanAo.GUI
{
    public partial class frmHoaDonNhap : Form
    {
        private readonly DataProcesser db = new DataProcesser();
        private readonly Function func = new Function();
        private readonly DataTable dtGioNhap = new DataTable();

        private TextBox txtSoHDN, txtDiaChiNCC, txtDienThoaiNCC, txtGhiChu;
        private TextBox txtTenHang, txtTonKho, txtDonGiaNhap, txtGiaBanDuKien, txtThanhTien, txtTongTien, txtBangChu;
        private DateTimePicker dtpNgayNhap;
        private ComboBox cboNV, cboNCC, cboHang, cboTimHDN;
        private NumericUpDown nudSoLuong, nudGiamGia;
        private DataGridView dgvChiTiet;
        private PictureBox picAnh;
        private Button btnMoi, btnThemHang, btnLuu, btnIn, btnHuy, btnTim, btnDong;

        private bool daLuu = false;

        public frmHoaDonNhap()
        {
            InitializeComponent();
            KhoiTaoBangGioNhap();
            XayDungGiaoDien();
            Theme.Apply(this);
        }

        private void KhoiTaoBangGioNhap()
        {
            dtGioNhap.Columns.Add("MaQuanAo", typeof(string));
            dtGioNhap.Columns.Add("TenQuanAo", typeof(string));
            dtGioNhap.Columns.Add("KichCo", typeof(string));
            dtGioNhap.Columns.Add("MauSac", typeof(string));
            dtGioNhap.Columns.Add("SoLuong", typeof(int));
            dtGioNhap.Columns.Add("DonGia", typeof(double));
            dtGioNhap.Columns.Add("GiamGia", typeof(double));
            dtGioNhap.Columns.Add("ThanhTien", typeof(double));
        }

        private void XayDungGiaoDien()
        {
            this.Text = "Lập & Quản lý Hóa đơn nhập hàng";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(1040, 700);

            Label lblTieuDe = new Label
            {
                Text = "HÓA ĐƠN NHẬP HÀNG",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Theme.PrimaryDark,
                Location = new Point(15, 8),
                AutoSize = true
            };
            this.Controls.Add(lblTieuDe);

            // GroupBox Thông tin chung
            GroupBox gbChung = new GroupBox
            {
                Text = "Thông tin chung hóa đơn nhập",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                Location = new Point(15, 38),
                Size = new Size(1010, 140)
            };

            // Hàng 1
            ThemNhan(gbChung, "Số HĐN:", 20, 26);
            txtSoHDN = new TextBox { Location = new Point(95, 23), Width = 175, ReadOnly = true, BackColor = Color.WhiteSmoke };
            gbChung.Controls.Add(txtSoHDN);

            ThemNhan(gbChung, "Ngày nhập:", 300, 26);
            dtpNgayNhap = new DateTimePicker { Location = new Point(395, 23), Width = 180, Format = DateTimePickerFormat.Short };
            gbChung.Controls.Add(dtpNgayNhap);

            ThemNhan(gbChung, "Nhân viên:", 610, 26);
            cboNV = new ComboBox { Location = new Point(720, 23), Width = 265, DropDownStyle = ComboBoxStyle.DropDownList };
            gbChung.Controls.Add(cboNV);

            // Hàng 2
            ThemNhan(gbChung, "Nhà cung cấp:", 20, 62);
            cboNCC = new ComboBox { Location = new Point(125, 59), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            cboNCC.SelectedIndexChanged += cboNCC_SelectedIndexChanged;
            gbChung.Controls.Add(cboNCC);

            ThemNhan(gbChung, "Địa chỉ:", 380, 62);
            txtDiaChiNCC = new TextBox { Location = new Point(445, 59), Width = 260, ReadOnly = true, BackColor = Color.WhiteSmoke };
            gbChung.Controls.Add(txtDiaChiNCC);

            ThemNhan(gbChung, "Điện thoại:", 725, 62);
            txtDienThoaiNCC = new TextBox { Location = new Point(810, 59), Width = 175, ReadOnly = true, BackColor = Color.WhiteSmoke };
            gbChung.Controls.Add(txtDienThoaiNCC);

            // Hàng 3
            ThemNhan(gbChung, "Ghi chú:", 20, 98);
            txtGhiChu = new TextBox { Location = new Point(95, 95), Width = 890 };
            gbChung.Controls.Add(txtGhiChu);

            this.Controls.Add(gbChung);

            // GroupBox Thông tin mặt hàng
            GroupBox gbHang = new GroupBox
            {
                Text = "Thông tin mặt hàng nhập (Tự động cập nhật Giá bán = 110% Giá nhập)",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                Location = new Point(15, 184),
                Size = new Size(1010, 155)
            };

            ThemNhan(gbHang, "Mã hàng:", 20, 28);
            cboHang = new ComboBox { Location = new Point(95, 25), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cboHang.SelectedIndexChanged += cboHang_SelectedIndexChanged;
            gbHang.Controls.Add(cboHang);

            ThemNhan(gbHang, "Tên hàng:", 300, 28);
            txtTenHang = new TextBox { Location = new Point(375, 25), Width = 310, ReadOnly = true, BackColor = Color.WhiteSmoke };
            gbHang.Controls.Add(txtTenHang);

            ThemNhan(gbHang, "Tồn kho:", 710, 28);
            txtTonKho = new TextBox { Location = new Point(780, 25), Width = 70, ReadOnly = true, TextAlign = HorizontalAlignment.Right, BackColor = Color.WhiteSmoke };
            gbHang.Controls.Add(txtTonKho);

            // PictureBox xem ảnh nhỏ
            picAnh = new PictureBox
            {
                Location = new Point(875, 20),
                Size = new Size(110, 125),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            gbHang.Controls.Add(picAnh);

            // Hàng 2 của GroupBox Hàng
            ThemNhan(gbHang, "Số lượng:", 20, 68);
            nudSoLuong = new NumericUpDown { Location = new Point(95, 65), Width = 80, Minimum = 1, Maximum = 10000, Value = 10, TextAlign = HorizontalAlignment.Right };
            nudSoLuong.ValueChanged += delegate { TinhThanhTien(); };
            gbHang.Controls.Add(nudSoLuong);

            ThemNhan(gbHang, "Đơn giá nhập:", 190, 68);
            txtDonGiaNhap = new TextBox { Location = new Point(285, 65), Width = 125, TextAlign = HorizontalAlignment.Right };
            txtDonGiaNhap.TextChanged += delegate { TinhThanhTien(); };
            gbHang.Controls.Add(txtDonGiaNhap);

            ThemNhan(gbHang, "Giá bán (110%):", 425, 68);
            txtGiaBanDuKien = new TextBox { Location = new Point(535, 65), Width = 120, ReadOnly = true, TextAlign = HorizontalAlignment.Right, BackColor = Theme.PrimaryLight, ForeColor = Theme.PrimaryDark, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            gbHang.Controls.Add(txtGiaBanDuKien);

            ThemNhan(gbHang, "Giảm giá %:", 680, 68);
            nudGiamGia = new NumericUpDown { Location = new Point(765, 65), Width = 65, Minimum = 0, Maximum = 100, Value = 0, TextAlign = HorizontalAlignment.Right };
            nudGiamGia.ValueChanged += delegate { TinhThanhTien(); };
            gbHang.Controls.Add(nudGiamGia);

            ThemNhan(gbHang, "Thành tiền:", 20, 108);
            txtThanhTien = new TextBox { Location = new Point(105, 105), Width = 160, ReadOnly = true, TextAlign = HorizontalAlignment.Right, BackColor = Theme.FocusBack, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            gbHang.Controls.Add(txtThanhTien);

            btnThemHang = new Button
            {
                Text = "+ Thêm vào HĐN",
                Location = new Point(300, 103),
                Size = new Size(150, 32),
                BackColor = Theme.Success,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnThemHang.Click += btnThemHang_Click;
            gbHang.Controls.Add(btnThemHang);

            this.Controls.Add(gbHang);

            // DataGridView Chi tiết hóa đơn nhập
            dgvChiTiet = new DataGridView
            {
                Location = new Point(15, 348),
                Size = new Size(1010, 215),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };
            dgvChiTiet.DataSource = dtGioNhap;
            this.Controls.Add(dgvChiTiet);

            // Footer tính tổng và đọc số thành chữ
            ThemNhan(this, "Tổng tiền nhập:", 560, 574);
            txtTongTien = new TextBox
            {
                Location = new Point(670, 571),
                Size = new Size(200, 26),
                ReadOnly = true,
                TextAlign = HorizontalAlignment.Right,
                BackColor = Theme.FocusBack,
                ForeColor = Theme.PrimaryDark,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            this.Controls.Add(txtTongTien);

            ThemNhan(this, "Bằng chữ:", 15, 608);
            txtBangChu = new TextBox
            {
                Location = new Point(95, 605),
                Size = new Size(930, 24),
                ReadOnly = true,
                BackColor = Color.WhiteSmoke
            };
            this.Controls.Add(txtBangChu);

            // Thanh nút chức năng dưới cùng
            int btnTop = 645;
            btnMoi = TaoNut("HĐ Mới", 15, btnTop, btnMoi_Click);
            btnLuu = TaoNut("Lưu HĐ Nhập", 125, btnTop, btnLuu_Click);
            btnHuy = TaoNut("Hủy HĐ này", 255, btnTop, btnHuy_Click);
            btnIn = TaoNut("Xuất Excel", 375, btnTop, btnIn_Click);

            ThemNhan(this, "Tra cứu HĐN:", 500, btnTop + 6);
            cboTimHDN = new ComboBox { Location = new Point(600, btnTop + 3), Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(cboTimHDN);

            btnTim = TaoNut("Mở HĐN", 770, btnTop, btnTim_Click);
            btnDong = TaoNut("Đóng", 925, btnTop, delegate { this.Close(); });

            this.Controls.Add(btnMoi);
            this.Controls.Add(btnLuu);
            this.Controls.Add(btnHuy);
            this.Controls.Add(btnIn);
            this.Controls.Add(btnTim);
            this.Controls.Add(btnDong);

            this.Load += frmHoaDonNhap_Load;
        }

        private void ThemNhan(Control parent, string text, int x, int y)
        {
            Label lbl = new Label { Text = text, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            parent.Controls.Add(lbl);
        }

        private Button TaoNut(string text, int x, int y, EventHandler onClick)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(100, 32),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btn.Click += onClick;
            return btn;
        }

        // ================================================================ LOAD & DỮ LIỆU
        private void frmHoaDonNhap_Load(object sender, EventArgs e)
        {
            // Nạp nhân viên
            func.FillCombo("SELECT MaNhanVien, TenNhanVien FROM tblNhanVien", cboNV, "MaNhanVien", "TenNhanVien");
            // Nạp nhà cung cấp
            func.FillCombo("SELECT MaNCC, TenNCC FROM tblNCC", cboNCC, "MaNCC", "TenNCC");
            // Nạp danh sách mã quần áo
            func.FillCombo("SELECT MaQuanAo, MaQuanAo + ' - ' + TenQuanAo AS Display FROM tblQuanAo ORDER BY MaQuanAo", cboHang, "MaQuanAo", "Display");
            // Nạp danh sách số HĐN tra cứu
            NapComboTimHDN();

            DinhDangLuoi();
            LamMoiForm();
        }

        private void NapComboTimHDN()
        {
            func.FillCombo("SELECT SoHDN FROM tblHDNhap ORDER BY NgayNhap DESC", cboTimHDN, "SoHDN", "SoHDN");
        }

        private void DinhDangLuoi()
        {
            if (dgvChiTiet.Columns.Count >= 8)
            {
                dgvChiTiet.Columns[0].HeaderText = "Mã Hàng";
                dgvChiTiet.Columns[1].HeaderText = "Tên Quần Áo";
                dgvChiTiet.Columns[2].HeaderText = "Size";
                dgvChiTiet.Columns[3].HeaderText = "Màu";
                dgvChiTiet.Columns[4].HeaderText = "Số Lượng";
                dgvChiTiet.Columns[5].HeaderText = "Đơn Giá Nhập";
                dgvChiTiet.Columns[6].HeaderText = "Giảm Giá %";
                dgvChiTiet.Columns[7].HeaderText = "Thành Tiền";

                dgvChiTiet.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvChiTiet.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvChiTiet.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvChiTiet.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                dgvChiTiet.Columns[5].DefaultCellStyle.Format = "#,##0";
                dgvChiTiet.Columns[7].DefaultCellStyle.Format = "#,##0";
                dgvChiTiet.Columns[1].Width = 220;
            }
        }

        private void cboNCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboNCC.SelectedValue != null && cboNCC.SelectedValue is string)
            {
                DataTable dt = db.DocBang("SELECT DiaChi, DienThoai FROM tblNCC WHERE MaNCC = @ncc", DataProcesser.P("@ncc", cboNCC.SelectedValue.ToString()));
                if (dt.Rows.Count > 0)
                {
                    txtDiaChiNCC.Text = dt.Rows[0]["DiaChi"].ToString();
                    txtDienThoaiNCC.Text = dt.Rows[0]["DienThoai"].ToString();
                }
            }
        }

        private void cboHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboHang.SelectedValue != null && cboHang.SelectedValue is string)
            {
                string ma = cboHang.SelectedValue.ToString();
                DataTable dt = db.DocBang("SELECT TenQuanAo, SoLuong, DonGiaNhap, Anh FROM tblQuanAo WHERE MaQuanAo = @ma", DataProcesser.P("@ma", ma));
                if (dt.Rows.Count > 0)
                {
                    txtTenHang.Text = dt.Rows[0]["TenQuanAo"].ToString();
                    txtTonKho.Text = dt.Rows[0]["SoLuong"].ToString();
                    double giaNhap = Convert.ToDouble(dt.Rows[0]["DonGiaNhap"]);
                    txtDonGiaNhap.Text = giaNhap.ToString("0");
                    TinhThanhTien();

                    string fileAnh = dt.Rows[0]["Anh"].ToString();
                    string path = Path.Combine(Application.StartupPath, "Images", "QuanAo", fileAnh);
                    if (picAnh.Image != null) picAnh.Image.Dispose();
                    picAnh.Image = Function.LayAnhKhongKhoaFile(path);
                }
            }
        }

        private void TinhThanhTien()
        {
            double giaNhap = 0;
            double.TryParse(txtDonGiaNhap.Text.Trim(), out giaNhap);
            int sl = (int)nudSoLuong.Value;
            double gg = (double)nudGiamGia.Value;

            double giaBan110 = Math.Round(giaNhap * 1.1, 0);
            txtGiaBanDuKien.Text = string.Format("{0:N0}", giaBan110);

            double thanhTien = sl * giaNhap * (1.0 - gg / 100.0);
            txtThanhTien.Text = string.Format("{0:N0}", thanhTien);
        }

        private void CapNhatTongTien()
        {
            double tong = 0;
            foreach (DataRow r in dtGioNhap.Rows)
            {
                tong += Convert.ToDouble(r["ThanhTien"]);
            }
            txtTongTien.Text = string.Format("{0:N0}", tong);
            txtBangChu.Text = func.DocSoThanhChu((long)tong);
        }

        private void btnThemHang_Click(object sender, EventArgs e)
        {
            if (daLuu)
            {
                MessageBox.Show("Hóa đơn này đã lưu hoặc đang xem. Hãy bấm [HĐ Mới] để tạo đợt nhập mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (cboHang.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double giaNhap = 0;
            if (!double.TryParse(txtDonGiaNhap.Text.Trim(), out giaNhap) || giaNhap <= 0)
            {
                MessageBox.Show("Đơn giá nhập phải là số dương!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGiaNhap.Focus();
                return;
            }

            string maQA = cboHang.SelectedValue.ToString();
            int sl = (int)nudSoLuong.Value;
            double gg = (double)nudGiamGia.Value;
            double tt = sl * giaNhap * (1.0 - gg / 100.0);

            // Kiểm tra trùng trong lưới nhập
            foreach (DataRow r in dtGioNhap.Rows)
            {
                if (r["MaQuanAo"].ToString() == maQA)
                {
                    r["SoLuong"] = Convert.ToInt32(r["SoLuong"]) + sl;
                    r["DonGia"] = giaNhap;
                    r["GiamGia"] = gg;
                    r["ThanhTien"] = Convert.ToInt32(r["SoLuong"]) * giaNhap * (1.0 - gg / 100.0);
                    CapNhatTongTien();
                    return;
                }
            }

            DataTable dtQA = db.DocBang("SELECT TenQuanAo, KichCo, MauSac FROM tblQuanAo WHERE MaQuanAo = @ma", DataProcesser.P("@ma", maQA));
            DataRow nr = dtGioNhap.NewRow();
            nr["MaQuanAo"] = maQA;
            nr["TenQuanAo"] = dtQA.Rows[0]["TenQuanAo"].ToString();
            nr["KichCo"] = dtQA.Rows[0]["KichCo"].ToString();
            nr["MauSac"] = dtQA.Rows[0]["MauSac"].ToString();
            nr["SoLuong"] = sl;
            nr["DonGia"] = giaNhap;
            nr["GiamGia"] = gg;
            nr["ThanhTien"] = tt;
            dtGioNhap.Rows.Add(nr);

            CapNhatTongTien();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (daLuu)
            {
                MessageBox.Show("Hóa đơn này đã được lưu vào hệ thống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (cboNCC.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboNCC.Focus();
                return;
            }
            if (dtGioNhap.Rows.Count == 0)
            {
                MessageBox.Show("Hóa đơn nhập chưa có mặt hàng nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string soHDN = txtSoHDN.Text.Trim();
            string maNV = cboNV.SelectedValue != null ? cboNV.SelectedValue.ToString() : null;
            string maNCC = cboNCC.SelectedValue.ToString();
            DateTime ngayNhap = dtpNgayNhap.Value;
            string ghiChu = txtGhiChu.Text.Trim();

            string loi;
            bool thanhCong = db.ThucThiGiaoDich(delegate (GiaoDich gd)
            {
                // Thêm vào tblHDNhap
                gd.Chay("INSERT INTO tblHDNhap (SoHDN, MaNhanVien, NgayNhap, MaNCC, TongTien, GhiChu) VALUES (@so, @nv, @ngay, @ncc, 0, @gc)",
                    DataProcesser.P("@so", soHDN),
                    DataProcesser.P("@nv", (object)maNV ?? DBNull.Value),
                    DataProcesser.P("@ngay", ngayNhap),
                    DataProcesser.P("@ncc", maNCC),
                    DataProcesser.P("@gc", ghiChu));

                // Thêm chi tiết nhập (Trigger SQL sẽ tự cộng kho, đổi DonGiaNhap và DonGiaBan = 110% giá nhập)
                foreach (DataRow r in dtGioNhap.Rows)
                {
                    gd.Chay("INSERT INTO tblChiTietHDNhap (SoHDN, MaQuanAo, SoLuong, DonGia, GiamGia, ThanhTien) VALUES (@so, @ma, @sl, @dg, @gg, @tt)",
                        DataProcesser.P("@so", soHDN),
                        DataProcesser.P("@ma", r["MaQuanAo"].ToString()),
                        DataProcesser.P("@sl", Convert.ToInt32(r["SoLuong"])),
                        DataProcesser.P("@dg", Convert.ToDouble(r["DonGia"])),
                        DataProcesser.P("@gg", Convert.ToDouble(r["GiamGia"])),
                        DataProcesser.P("@tt", Convert.ToDouble(r["ThanhTien"])));
                }
            }, out loi);

            if (thanhCong)
            {
                daLuu = true;
                btnLuu.Enabled = false;
                btnThemHang.Enabled = false;
                NapComboTimHDN();
                MessageBox.Show("Lưu hóa đơn nhập hàng thành công!\nTồn kho, giá nhập và giá bán (= 110% giá nhập) của các sản phẩm đã được tự động cập nhật.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Lỗi khi lưu hóa đơn nhập: " + loi, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void LamMoiForm()
        {
            daLuu = false;
            txtSoHDN.Text = func.CreateKey("HDN");
            dtpNgayNhap.Value = DateTime.Now;
            txtGhiChu.Text = "";
            dtGioNhap.Rows.Clear();
            txtTongTien.Text = "0";
            txtBangChu.Text = "Không đồng";
            btnLuu.Enabled = true;
            btnThemHang.Enabled = true;
            cboHang.SelectedIndex = -1;
            txtTenHang.Text = "";
            txtTonKho.Text = "";
            txtDonGiaNhap.Text = "0";
            txtGiaBanDuKien.Text = "0";
            txtThanhTien.Text = "0";
            if (picAnh.Image != null) picAnh.Image.Dispose();
            picAnh.Image = null;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (!daLuu)
            {
                LamMoiForm();
                return;
            }

            string soHDN = txtSoHDN.Text.Trim();
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa hóa đơn nhập " + soHDN + "?\nSố lượng nhập sẽ được tự động trừ lùi khỏi kho qua Trigger SQL.",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            if (db.CapNhatDuLieu("DELETE FROM tblHDNhap WHERE SoHDN = @so", DataProcesser.P("@so", soHDN)))
            {
                MessageBox.Show("Đã xóa hóa đơn nhập và hoàn trả số lượng tồn kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NapComboTimHDN();
                LamMoiForm();
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            if (cboTimHDN.SelectedValue == null) return;
            string soHDN = cboTimHDN.SelectedValue.ToString();

            DataTable dtHDN = db.DocBang("SELECT * FROM tblHDNhap WHERE SoHDN = @so", DataProcesser.P("@so", soHDN));
            if (dtHDN.Rows.Count == 0) return;

            DataRow h = dtHDN.Rows[0];
            txtSoHDN.Text = h["SoHDN"].ToString();
            dtpNgayNhap.Value = Convert.ToDateTime(h["NgayNhap"]);
            if (h["MaNhanVien"] != DBNull.Value) cboNV.SelectedValue = h["MaNhanVien"].ToString();
            cboNCC.SelectedValue = h["MaNCC"].ToString();
            txtGhiChu.Text = h["GhiChu"] != DBNull.Value ? h["GhiChu"].ToString() : "";

            // Nạp chi tiết
            DataTable dtCT = db.DocBang(@"SELECT ct.MaQuanAo, qa.TenQuanAo, qa.KichCo, qa.MauSac, ct.SoLuong, ct.DonGia, ct.GiamGia, ct.ThanhTien 
                                          FROM tblChiTietHDNhap ct 
                                          INNER JOIN tblQuanAo qa ON ct.MaQuanAo = qa.MaQuanAo 
                                          WHERE ct.SoHDN = @so", DataProcesser.P("@so", soHDN));

            dtGioNhap.Rows.Clear();
            foreach (DataRow r in dtCT.Rows)
            {
                DataRow nr = dtGioNhap.NewRow();
                nr["MaQuanAo"] = r["MaQuanAo"].ToString();
                nr["TenQuanAo"] = r["TenQuanAo"].ToString();
                nr["KichCo"] = r["KichCo"].ToString();
                nr["MauSac"] = r["MauSac"].ToString();
                nr["SoLuong"] = Convert.ToInt32(r["SoLuong"]);
                nr["DonGia"] = Convert.ToDouble(r["DonGia"]);
                nr["GiamGia"] = Convert.ToDouble(r["GiamGia"]);
                nr["ThanhTien"] = Convert.ToDouble(r["ThanhTien"]);
                dtGioNhap.Rows.Add(nr);
            }

            CapNhatTongTien();
            daLuu = true;
            btnLuu.Enabled = false;
            btnThemHang.Enabled = false;
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dtGioNhap.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất Excel!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string[] headers = new string[] { "Mã Hàng", "Tên Quần Áo", "Size", "Màu", "Số Lượng", "Đơn Giá Nhập", "Giảm Giá %", "Thành Tiền" };
            string tieuDe = "HÓA ĐƠN NHẬP HÀNG - " + txtSoHDN.Text + " (NCC: " + cboNCC.Text + ")";
            ExcelHelper.XuatBang(dtGioNhap, tieuDe, headers, "HoaDonNhap_" + txtSoHDN.Text);
        }
    }
}
