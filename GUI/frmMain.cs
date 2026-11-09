using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QuanLyBanQuanAo.BLL;

namespace QuanLyBanQuanAo.GUI
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            new Function().TaoTuDong200AnhSanPham();

            Theme.StyleMenu(menuStrip1);
            TaoNenVaTrangThai();

            GioHang.Bang.Clear();   // phiên mới -> giỏ hàng trống
            PhienDangNhap.SoDienThoai = "";
            this.Text = "CHƯƠNG TRÌNH QUẢN LÝ BÁN QUẦN ÁO - Xin chào: " + PhienDangNhap.HoTen + " (" + PhienDangNhap.Quyen + ")";

            // PHÂN QUYỀN TRÊN MENU THEO VAI TRÒ
            bool admin = PhienDangNhap.Quyen == "Admin";
            bool quanLy = PhienDangNhap.Quyen == "QuanLy";

            // Admin: toàn quyền | Quản lý: xem sản phẩm, quản lý khách, lập hóa đơn, xem doanh thu
            // Người mua: chỉ có chức năng Đặt mua quần áo
            mnuDanhMuc.Visible = admin || quanLy;
            mnuQuanAo.Visible = admin || quanLy;
            mnuKhachHang.Visible = admin || quanLy;
            mnuLoaiThoiTrang.Visible = admin;
            mnuChatLieu.Visible = admin;
            mnuNhanVien.Visible = admin;
            mnuLapHoaDon.Visible = admin || quanLy;
            mnuThongKe.Visible = admin || quanLy;

            // Bổ sung menu Nhà cung cấp và Hóa đơn nhập hàng vào MenuStrip bằng code (đảm bảo không lỗi Designer)
            ThemCacMenuMoi(admin, quanLy);

            // Người mua: menu "Mua hàng" (Xem sản phẩm -> Giỏ hàng & đặt hàng), mở sẵn form xem sản phẩm
            if (!admin && !quanLy)
            {
                mnuHoaDon.Text = "Mua hàng";
                mnuDatHang.Text = "Giỏ hàng && đặt hàng";
                ToolStripMenuItem mnuXemSP = new ToolStripMenuItem("Xem sản phẩm");
                mnuXemSP.Click += delegate { MoFormCon(new frmCuaHang()); };
                mnuHoaDon.DropDownItems.Insert(0, mnuXemSP);
                ToolStripMenuItem mnuLichSu = new ToolStripMenuItem("Lịch sử đơn hàng");
                mnuLichSu.Click += delegate { MoFormCon(new frmLichSuDonHang()); };
                mnuHoaDon.DropDownItems.Add(mnuLichSu);
                MoFormCon(new frmCuaHang());
            }
        }

        private void ThemCacMenuMoi(bool admin, bool quanLy)
        {
            if (admin || quanLy)
            {
                // 1. Menu Nhà cung cấp trong Danh mục
                ToolStripMenuItem mnuNCC = new ToolStripMenuItem("Nhà cung cấp");
                mnuNCC.Click += delegate
                {
                    MoFormCon(new frmDanhMuc("Nhà cung cấp", "tblNCC", new ColSpec[] {
                        new ColSpec("MaNCC", "Mã NCC"),
                        new ColSpec("TenNCC", "Tên nhà cung cấp"),
                        new ColSpec("DiaChi", "Địa chỉ"),
                        new ColSpec("DienThoai", "Điện thoại", "phone", true, null)
                    }, admin));
                };
                mnuDanhMuc.DropDownItems.Add(mnuNCC);

                // 2. Menu Mùa thời trang
                ToolStripMenuItem mnuMua = new ToolStripMenuItem("Mùa thời trang");
                mnuMua.Click += delegate
                {
                    MoFormCon(new frmDanhMuc("Mùa thời trang", "tblMua", new ColSpec[] {
                        new ColSpec("MaMua", "Mã mùa"),
                        new ColSpec("TenMua", "Tên mùa")
                    }, admin));
                };
                mnuDanhMuc.DropDownItems.Add(mnuMua);

                // 3. Menu Đối tượng
                ToolStripMenuItem mnuDT = new ToolStripMenuItem("Đối tượng sử dụng");
                mnuDT.Click += delegate
                {
                    MoFormCon(new frmDanhMuc("Đối tượng sử dụng", "tblDoiTuong", new ColSpec[] {
                        new ColSpec("MaDoiTuong", "Mã đối tượng"),
                        new ColSpec("TenDoiTuong", "Tên đối tượng (Nam, Nữ...)")
                    }, admin));
                };
                mnuDanhMuc.DropDownItems.Add(mnuDT);

                // 4. Menu Nơi sản xuất
                ToolStripMenuItem mnuNSX = new ToolStripMenuItem("Nơi sản xuất");
                mnuNSX.Click += delegate
                {
                    MoFormCon(new frmDanhMuc("Nơi sản xuất", "tblNoiSanXuat", new ColSpec[] {
                        new ColSpec("MaNSX", "Mã NSX"),
                        new ColSpec("TenNSX", "Tên nơi sản xuất")
                    }, admin));
                };
                mnuDanhMuc.DropDownItems.Add(mnuNSX);

                // 5. Menu Công việc
                if (admin)
                {
                    ToolStripMenuItem mnuCV = new ToolStripMenuItem("Công việc / Chức vụ");
                    mnuCV.Click += delegate
                    {
                        MoFormCon(new frmDanhMuc("Công việc / Chức vụ", "tblCongViec", new ColSpec[] {
                            new ColSpec("MaCV", "Mã CV"),
                            new ColSpec("TenCV", "Tên công việc")
                        }, true));
                    };
                    mnuDanhMuc.DropDownItems.Add(mnuCV);
                }

                // 6. Menu Hóa đơn nhập hàng trong mục Hóa đơn
                ToolStripMenuItem mnuHDNhap = new ToolStripMenuItem("Hóa đơn nhập hàng");
                mnuHDNhap.Click += delegate
                {
                    MoFormCon(new frmHoaDonNhap());
                };
                mnuHoaDon.DropDownItems.Add(mnuHDNhap);
            }
        }

        // ------------------------------------------------------------ GIAO DIỆN: nền gradient + thanh trạng thái
        private void TaoNenVaTrangThai()
        {
            // Nền vùng MDI: gradient xanh ngọc -> tím, kèm tên shop
            foreach (Control c in this.Controls)
            {
                MdiClient mdi = c as MdiClient;
                if (mdi == null) continue;
                Bitmap bmp = new Bitmap(1600, 900);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                    Theme.VeGradient(g, new Rectangle(0, 0, 1600, 900), Color.FromArgb(0, 121, 140), Color.FromArgb(106, 76, 147), 45f);
                    using (SolidBrush b1 = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
                    using (SolidBrush b2 = new SolidBrush(Color.FromArgb(35, 255, 193, 7)))
                    using (SolidBrush b3 = new SolidBrush(Color.FromArgb(30, 255, 107, 107)))
                    {
                        g.FillEllipse(b1, -150, -150, 600, 600);
                        g.FillEllipse(b2, 1150, 450, 650, 650);
                        g.FillEllipse(b3, 900, -200, 450, 450);
                    }
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    using (Font f1 = new Font("Times New Roman", 54, FontStyle.Bold | FontStyle.Italic))
                    using (Font f2 = new Font("Arial", 22, FontStyle.Regular))
                    {
                        g.DrawString(Function.TenShop, f1, Brushes.White, new RectangleF(0, 300, 1600, 150), sf);
                        g.DrawString("Quản lý bán quần áo  -  Xin chào, " + PhienDangNhap.HoTen, f2,
                            new SolidBrush(Color.FromArgb(255, 235, 150)), new RectangleF(0, 450, 1600, 60), sf);
                    }
                }
                mdi.BackgroundImage = bmp;
                mdi.BackgroundImageLayout = ImageLayout.Stretch;
                break;
            }

            // Thanh trạng thái: người dùng - quyền - đồng hồ
            StatusStrip st = new StatusStrip();
            st.BackColor = Theme.PrimaryDark;
            st.SizingGrip = false;
            ToolStripStatusLabel nd = new ToolStripStatusLabel("  Người dùng: " + PhienDangNhap.HoTen + "   |   Quyền: " + PhienDangNhap.Quyen);
            nd.ForeColor = Color.White;
            nd.Spring = true;
            nd.TextAlign = ContentAlignment.MiddleLeft;
            ToolStripStatusLabel dh = new ToolStripStatusLabel(DateTime.Now.ToString("dd/MM/yyyy  HH:mm:ss"));
            dh.ForeColor = Color.FromArgb(255, 224, 130);
            st.Items.Add(nd);
            st.Items.Add(dh);
            this.Controls.Add(st);

            Timer tm = new Timer();
            tm.Interval = 1000;
            tm.Tick += delegate { dh.Text = DateTime.Now.ToString("dd/MM/yyyy  HH:mm:ss"); };
            tm.Start();
            this.FormClosed += delegate { tm.Stop(); tm.Dispose(); };
        }

        // Mở form con trong form cha MDI (nếu đã mở rồi thì chỉ kích hoạt lại)
        public void MoFormCon(Form frmCon)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.Name == frmCon.Name)
                {
                    f.Activate();
                    frmCon.Dispose();
                    return;
                }
            }
            frmCon.MdiParent = this;
            frmCon.Dock = DockStyle.Fill;
            frmCon.Show();
        }

        // ------------------------------------------------------------ DANH MỤC
        private void quầnÁoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmQuanAo());
        }

        private void mnuLoaiThoiTrang_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmDanhMuc("Loại thời trang", "tblLoaiThoiTrang", new ColSpec[] {
                new ColSpec("MaLoai", "Mã loại"),
                new ColSpec("TenLoai", "Tên loại thời trang")
            }, PhienDangNhap.Quyen == "Admin"));
        }

        private void mnuChatLieu_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmDanhMuc("Chất liệu", "tblChatLieu", new ColSpec[] {
                new ColSpec("MaChatLieu", "Mã chất liệu"),
                new ColSpec("TenChatLieu", "Tên chất liệu")
            }, PhienDangNhap.Quyen == "Admin"));
        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmDanhMuc("Khách hàng", "tblKhach", new ColSpec[] {
                new ColSpec("MaKhach", "Mã khách"),
                new ColSpec("TenKhach", "Tên khách hàng"),
                new ColSpec("DiaChi", "Địa chỉ"),
                new ColSpec("DienThoai", "Điện thoại", "phone", true, null)
            }, PhienDangNhap.Quyen == "Admin" || PhienDangNhap.Quyen == "QuanLy"));
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmDanhMuc("Nhân viên", "tblNhanVien", new ColSpec[] {
                new ColSpec("MaNhanVien", "Mã nhân viên"),
                new ColSpec("TenNhanVien", "Tên nhân viên"),
                new ColSpec("GioiTinh", "Giới tính", "combo", true, new string[] { "Nam", "Nữ" }),
                new ColSpec("DiaChi", "Địa chỉ", "text", false, null),
                new ColSpec("DienThoai", "Điện thoại", "phone", false, null),
                new ColSpec("NgaySinh", "Ngày sinh", "date", false, null),
                new ColSpec("MaCV", "Mã CV", "text", false, null)
            }, PhienDangNhap.Quyen == "Admin"));
        }

        // ------------------------------------------------------------ HÓA ĐƠN
        private void mnuLapHoaDon_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmQuanLyDonHang());
        }

        private void mnuDatHang_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmDatHang());
        }

        // ------------------------------------------------------------ THỐNG KÊ
        private void mnuDoanhThu_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmBaoCaoDoanhThu());
        }

        // ------------------------------------------------------------ THOÁT
        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
