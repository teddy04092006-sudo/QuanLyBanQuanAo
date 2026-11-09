﻿using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyBanQuanAo.GUI
{
    /// <summary>
    /// Bảng màu + hàm tô màu dùng chung cho mọi form.
    /// Phong cách: tông xanh navy - xanh dương trên nền sáng dịu, điểm nhấn rất ít (cùng tông với giao diện web Alazea).
    /// Cách dùng: gọi Theme.Apply(this) ở cuối constructor của form.
    /// Control được thêm vào SAU đó (ví dụ thẻ sản phẩm) cũng tự được tô màu.
    /// Muốn đổi cả phong cách chỉ cần sửa các màu ở mục "bảng màu" bên dưới.
    /// </summary>
    internal static class Theme
    {
        // ---------------------------------------------------------------- bảng màu
        public const string FontChu = "Segoe UI";

        // Dải xanh chủ đạo (từ đậm tới nhạt)
        public static readonly Color PrimaryDark  = Color.FromArgb(16, 33, 76);     // navy đậm: thanh menu, tiêu đề, chữ nhấn
        public static readonly Color Primary      = Color.FromArgb(30, 92, 184);    // xanh dương chính
        public static readonly Color Accent       = Color.FromArgb(21, 101, 232);   // xanh dương sáng: nút hành động chính
        public static readonly Color PrimaryLight = Color.FromArgb(225, 236, 252);  // xanh rất nhạt: nền phụ, lề menu
        public static readonly Color Gold         = Color.FromArgb(251, 191, 36);   // vàng dịu: CHỈ dùng làm điểm nhấn nhỏ (huy hiệu ưu đãi)

        // Nền và chữ
        public static readonly Color FormBack     = Color.FromArgb(244, 247, 252);  // nền form
        public static readonly Color RowAlt       = Color.FromArgb(248, 250, 254);  // dòng xen kẽ trong bảng
        public static readonly Color RowSelect    = Color.FromArgb(219, 234, 254);  // dòng đang chọn
        public static readonly Color RowCho       = Color.FromArgb(254, 245, 217);  // dòng đơn "Chờ xác nhận" (vàng kem rất nhạt)
        public static readonly Color FocusBack    = Color.FromArgb(239, 246, 255);  // ô nhập khi đang gõ
        public static readonly Color Border       = Color.FromArgb(214, 223, 238);  // đường viền, kẻ bảng
        public static readonly Color TextDark     = Color.FromArgb(28, 40, 74);     // chữ chính
        public static readonly Color Muted        = Color.FromArgb(100, 116, 139);  // chữ phụ / nút trung tính

        // Màu trạng thái (dùng tiết chế)
        public static readonly Color Success      = Color.FromArgb(18, 140, 115);   // xanh ngọc dịu: thành công, thêm mới
        public static readonly Color Danger       = Color.FromArgb(220, 53, 69);    // đỏ: hủy, xóa, lỗi
        public static readonly Color Warning      = Color.FromArgb(200, 120, 20);   // cam đất: cảnh báo, sắp hết hàng
        public static readonly Color Slate        = Color.FromArgb(71, 85, 105);    // xám xanh: nút Sửa

        // Tên cũ (các form khác còn dùng) - trỏ về bảng màu mới
        public static readonly Color Green  = Success;
        public static readonly Color Blue   = Primary;
        public static readonly Color Orange = Warning;
        public static readonly Color Red    = Danger;
        public static readonly Color Purple = Color.FromArgb(54, 72, 150);          // chàm: nút in/xuất Excel
        public static readonly Color Gray   = Muted;

        // ---------------------------------------------------------------- tô màu đệ quy
        public static void Apply(Control root)
        {
            if (root == null) return;
            Form f = root as Form;
            if (f != null && !f.IsMdiContainer) f.BackColor = FormBack;

            Style(root);
            foreach (Control c in root.Controls) Apply(c);

            // control thêm sau (tạo bằng code) cũng được tô
            root.ControlAdded -= OnControlAdded;
            root.ControlAdded += OnControlAdded;
        }

        private static void OnControlAdded(object sender, ControlEventArgs e)
        {
            Apply(e.Control);
        }

        private static void Style(Control c)
        {
            Button b = c as Button;
            if (b != null) { StyleButton(b); return; }

            DataGridView g = c as DataGridView;
            if (g != null) { StyleGrid(g); return; }

            GroupBox gb = c as GroupBox;
            if (gb != null) { StyleGroup(gb); return; }

            TextBox t = c as TextBox;
            if (t != null) { StyleTextBox(t); return; }

            Label l = c as Label;
            if (l != null) { StyleLabel(l); return; }

            TabControl tc = c as TabControl;
            if (tc != null) { tc.Font = new Font(tc.Font, FontStyle.Bold); return; }
        }

        // ---------------------------------------------------------------- nút bấm
        /// <summary>Chọn màu theo chức năng của nút (dựa vào chữ hoặc tên). Toàn bộ cùng dải xanh, chỉ Hủy/Xóa màu đỏ.</summary>
        public static Color MauNut(string text, string name)
        {
            string s = ((text ?? "") + " " + (name ?? "")).ToLowerInvariant();
            if (s.Contains("xóa") || s.Contains("xoa") || s.Contains("hủy") || s.Contains("huy")) return Danger;
            if (s.Contains("sửa") || s.Contains("sua")) return Slate;
            if (s.Contains("excel") || s.Contains("in hóa") || s.Contains("btnin")) return Purple;
            if (s.Contains("lưu") || s.Contains("luu") || s.Contains("xác nhận") || s.Contains("xacnhan") || s.Contains("đặt hàng") || s.Contains("dathang")) return Accent;
            if (s.Contains("khách") || s.Contains("khach")) return Primary;
            if (s.Contains("thêm") || s.Contains("them")) return Success;
            if (s.Contains("đăng nhập") || s.Contains("dangnhap")) return Accent;
            if (s.Contains("giỏ") || s.Contains("gio") || s.Contains("quầy") || s.Contains("banquay")) return Primary;
            if (s.Contains("đóng") || s.Contains("dong") || s.Contains("thoát") || s.Contains("thoat") || s.Contains("bỏ qua") || s.Contains("boqua") || s.Contains("làm mới") || s.Contains("lammoi")) return Muted;
            return Primary;
        }

        public static Color SangHon(Color c, int d)
        {
            return Color.FromArgb(Math.Min(255, c.R + d), Math.Min(255, c.G + d), Math.Min(255, c.B + d));
        }

        public static Color ToiHon(Color c, int d)
        {
            return Color.FromArgb(Math.Max(0, c.R - d), Math.Max(0, c.G - d), Math.Max(0, c.B - d));
        }

        public static void StyleButton(Button b)
        {
            Color baseColor = MauNut(b.Text, b.Name);
            b.UseVisualStyleBackColor = false;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = SangHon(baseColor, 22);
            b.FlatAppearance.MouseDownBackColor = ToiHon(baseColor, 25);
            b.ForeColor = Color.White;
            b.Cursor = Cursors.Hand;
            b.Font = new Font(b.Font, FontStyle.Bold);

            Color mau = baseColor;
            Color mauTat = Color.FromArgb(176, 187, 204);
            b.BackColor = b.Enabled ? mau : mauTat;
            b.EnabledChanged += delegate
            {
                b.BackColor = b.Enabled ? mau : mauTat;
            };

            // Bo tròn góc nút (tự cập nhật khi đổi kích thước)
            BoGoc(b, 8);
            b.SizeChanged += delegate { BoGoc(b, 8); };
        }

        /// <summary>Bo tròn góc cho một control bằng Region.</summary>
        public static void BoGoc(Control c, int r)
        {
            if (c.Width <= 0 || c.Height <= 0) return;
            using (GraphicsPath gp = TaoDuongBoGoc(new Rectangle(0, 0, c.Width, c.Height), r))
            {
                Region old = c.Region;
                c.Region = new Region(gp);
                if (old != null) old.Dispose();
            }
        }

        public static GraphicsPath TaoDuongBoGoc(Rectangle rc, int r)
        {
            int d = r * 2;
            GraphicsPath gp = new GraphicsPath();
            gp.AddArc(rc.X, rc.Y, d, d, 180, 90);
            gp.AddArc(rc.Right - d, rc.Y, d, d, 270, 90);
            gp.AddArc(rc.Right - d, rc.Bottom - d, d, d, 0, 90);
            gp.AddArc(rc.X, rc.Bottom - d, d, d, 90, 90);
            gp.CloseFigure();
            return gp;
        }

        // ---------------------------------------------------------------- bảng dữ liệu
        public static void StyleGrid(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.GridColor = Color.FromArgb(226, 232, 240);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // dòng tiêu đề cột: nền xanh rất nhạt, chữ navy đậm (giống bảng ở trang web)
            Color nenDau = Color.FromArgb(222, 233, 249);
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = nenDau;
            g.ColumnHeadersDefaultCellStyle.ForeColor = PrimaryDark;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = nenDau;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = PrimaryDark;
            g.ColumnHeadersDefaultCellStyle.Font = new Font(g.Font, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

            g.DefaultCellStyle.ForeColor = TextDark;
            g.DefaultCellStyle.SelectionBackColor = RowSelect;
            g.DefaultCellStyle.SelectionForeColor = PrimaryDark;
            g.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = RowAlt;
            g.RowTemplate.Height = 32;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 38;
            g.AllowUserToResizeRows = false;
            g.RowHeadersVisible = false;
        }

        // ---------------------------------------------------------------- khung nhóm
        private static void StyleGroup(GroupBox gb)
        {
            gb.ForeColor = PrimaryDark;
            gb.BackColor = Color.White;
            gb.Paint -= VeKhungThe;
            gb.Paint += VeKhungThe;
            // ô nhập bên trong vẫn chữ tối cho dễ đọc (ForeColor của GroupBox là thuộc tính được thừa kế)
            foreach (Control c in gb.Controls)
            {
                if (c is TextBox || c is ComboBox || c is NumericUpDown || c is DateTimePicker)
                    c.ForeColor = TextDark;
            }
            gb.ControlAdded -= GroupControlAdded;
            gb.ControlAdded += GroupControlAdded;
        }

        // Vẽ khung thẻ: viền xanh nhạt bo góc + thanh nhấn xanh bên trái tiêu đề
        private static void VeKhungThe(object sender, PaintEventArgs e)
        {
            GroupBox gb = (GroupBox)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            Rectangle rc = new Rectangle(0, 10, gb.Width - 1, gb.Height - 11);
            using (GraphicsPath gp = TaoDuongBoGoc(rc, 10))
            using (Pen pen = new Pen(Border, 1.2f))
                g.DrawPath(pen, gp);
            if (!string.IsNullOrEmpty(gb.Text))
            {
                using (Font fTieuDe = new Font(gb.Font, FontStyle.Bold))
                {
                    Size sz = TextRenderer.MeasureText(gb.Text, fTieuDe);
                    Rectangle nen = new Rectangle(14, 0, sz.Width + 14, 22);
                    using (SolidBrush br = new SolidBrush(Color.White)) g.FillRectangle(br, nen);
                    using (SolidBrush br = new SolidBrush(Accent)) g.FillRectangle(br, 14, 4, 4, 14);
                    TextRenderer.DrawText(g, gb.Text, fTieuDe, new Point(22, 1), PrimaryDark);
                }
            }
        }

        private static void GroupControlAdded(object sender, ControlEventArgs e)
        {
            Control c = e.Control;
            if (c is TextBox || c is ComboBox || c is NumericUpDown || c is DateTimePicker)
                c.ForeColor = TextDark;
        }

        // ---------------------------------------------------------------- ô nhập: nền xanh rất nhạt khi đang gõ
        private static void StyleTextBox(TextBox t)
        {
            Color goc = t.BackColor;
            t.Enter += delegate { if (!t.ReadOnly && t.Enabled) { goc = t.BackColor; t.BackColor = FocusBack; } };
            t.Leave += delegate { if (!t.ReadOnly) t.BackColor = goc; };
        }

        // ---------------------------------------------------------------- nhãn tiêu đề
        private static void StyleLabel(Label l)
        {
            bool tieuDe = l.Font.Bold && l.Font.Size >= 13f && l.ForeColor.ToArgb() == Color.Firebrick.ToArgb();
            bool chuTrang = l.ForeColor.ToArgb() == Color.White.ToArgb();
            if (tieuDe || (l.Name == "lblTieuDe" && !chuTrang)) l.ForeColor = PrimaryDark;
        }

        // ---------------------------------------------------------------- menu
        public static void StyleMenu(MenuStrip m)
        {
            m.Renderer = new MenuRenderer();
            m.BackColor = PrimaryDark;
            m.ForeColor = Color.White;
            m.Font = new Font(FontChu, 10f, FontStyle.Regular);
        }

        /// <summary>Vẽ nền gradient cho một vùng.</summary>
        public static void VeGradient(Graphics g, Rectangle r, Color c1, Color c2, float goc)
        {
            if (r.Width <= 0 || r.Height <= 0) return;
            using (LinearGradientBrush br = new LinearGradientBrush(r, c1, c2, goc))
                g.FillRectangle(br, r);
        }

        private class MenuColors : ProfessionalColorTable
        {
            // mục của thanh menu ngang khi di chuột / bấm
            public override Color MenuItemSelectedGradientBegin { get { return Primary; } }
            public override Color MenuItemSelectedGradientEnd { get { return Primary; } }
            public override Color MenuItemPressedGradientBegin { get { return Accent; } }
            public override Color MenuItemPressedGradientEnd { get { return Accent; } }
            // mục trong danh sách thả xuống khi di chuột: nền xanh nhạt, chữ navy
            public override Color MenuItemSelected { get { return RowSelect; } }
            public override Color MenuItemBorder { get { return Color.FromArgb(147, 180, 230); } }
            public override Color ToolStripDropDownBackground { get { return Color.White; } }
            public override Color ImageMarginGradientBegin { get { return PrimaryLight; } }
            public override Color ImageMarginGradientMiddle { get { return PrimaryLight; } }
            public override Color ImageMarginGradientEnd { get { return PrimaryLight; } }
            public override Color MenuBorder { get { return Border; } }
        }

        private class MenuRenderer : ToolStripProfessionalRenderer
        {
            public MenuRenderer() : base(new MenuColors()) { }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                // mục ở thanh menu ngang: chữ trắng; mục trong danh sách thả xuống: chữ navy
                e.TextColor = e.Item.Owner is MenuStrip ? Color.White : PrimaryDark;
                base.OnRenderItemText(e);
            }

            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                if (e.ToolStrip is MenuStrip)
                    VeGradient(e.Graphics, new Rectangle(Point.Empty, e.ToolStrip.Size), PrimaryDark, Color.FromArgb(24, 52, 112), 0f);
                else
                    base.OnRenderToolStripBackground(e);
            }
        }
    }
}
