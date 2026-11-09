using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyBanQuanAo.GUI
{
    /// <summary>
    /// Thẻ sản phẩm tự vẽ (bo góc, đổ bóng nhẹ, hiệu ứng di chuột / được chọn).
    /// Ảnh do form sở hữu và giải phóng (thẻ chỉ vẽ, không Dispose ảnh).
    /// </summary>
    internal class ProductCard : Control
    {
        public readonly DataRow Row;
        private readonly Image anh;
        private bool chon, hover;

        private static readonly Font fTen = new Font(Theme.FontChu, 9.5f, FontStyle.Bold);
        private static readonly Font fGia = new Font(Theme.FontChu, 12.5f, FontStyle.Bold);
        private static readonly Font fChip = new Font(Theme.FontChu, 8.5f, FontStyle.Regular);
        private static readonly Font fChipDam = new Font(Theme.FontChu, 8f, FontStyle.Bold);
        private static readonly Font fKho = new Font(Theme.FontChu, 8.5f, FontStyle.Regular);

        private const TextFormatFlags KhongLe = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;

        public ProductCard(DataRow r, Image img)
        {
            Row = r;
            anh = img;
            Size = new Size(212, 312);
            Margin = new Padding(8);
            Cursor = Cursors.Hand;
            BackColor = Theme.FormBack;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        public bool Chon
        {
            get { return chon; }
            set { if (chon != value) { chon = value; Invalidate(); } }
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.FormBack);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle card = new Rectangle(1, 1, Width - 3, Height - 4);

            // bóng đổ nhẹ
            Rectangle bong = card; bong.Offset(0, 2);
            using (GraphicsPath gb = Theme.TaoDuongBoGoc(bong, 12))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(hover || chon ? 34 : 16, 16, 33, 76)))
                g.FillPath(sb, gb);

            // thân thẻ + viền
            using (GraphicsPath gp = Theme.TaoDuongBoGoc(card, 12))
            {
                using (SolidBrush nen = new SolidBrush(chon ? Theme.FocusBack : Color.White))
                    g.FillPath(nen, gp);
                Color mauVien = chon ? Theme.Accent : (hover ? Color.FromArgb(147, 180, 230) : Theme.Border);
                using (Pen vien = new Pen(mauVien, chon ? 2.2f : 1.2f))
                    g.DrawPath(vien, gp);
            }

            VeAnh(g);

            int ton = Convert.ToInt32(Row["SoLuong"]);

            // tên (tối đa 2 dòng)
            TextRenderer.DrawText(g, Convert.ToString(Row["TenQuanAo"]), fTen,
                new Rectangle(12, 192, Width - 24, 36), Theme.TextDark,
                KhongLe | TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);

            // giá
            TextRenderer.DrawText(g, Convert.ToDouble(Row["DonGiaBan"]).ToString("N0") + " đ", fGia,
                new Point(12, 231), Theme.Accent, KhongLe);

            // chip kích cỡ + màu
            int x = 12, y = 263;
            x = VeChip(g, "Size " + Convert.ToString(Row["KichCo"]), x, y, Theme.PrimaryLight, Theme.Primary, fChipDam, Width - 12) + 6;
            if (x < Width - 40)
                VeChip(g, Convert.ToString(Row["MauSac"]), x, y, Color.FromArgb(240, 243, 249), Theme.Muted, fChip, Width - 12);

            // tồn kho
            string tk = ton <= 5 ? "Chỉ còn " + ton + " sản phẩm" : "Còn " + ton + " sản phẩm";
            TextRenderer.DrawText(g, tk, fKho, new Point(12, 289), ton <= 5 ? Theme.Warning : Theme.Muted, KhongLe);
        }

        private void VeAnh(Graphics g)
        {
            Rectangle ia = new Rectangle(10, 10, Width - 21, 172);
            using (GraphicsPath gp = Theme.TaoDuongBoGoc(ia, 8))
            {
                using (SolidBrush nen = new SolidBrush(Color.FromArgb(248, 250, 254)))
                    g.FillPath(nen, gp);

                if (anh != null && anh.Width > 0 && anh.Height > 0)
                {
                    GraphicsState st = g.Save();
                    g.SetClip(gp, CombineMode.Intersect);
                    float tl = Math.Min(ia.Width / (float)anh.Width, ia.Height / (float)anh.Height);
                    int w = (int)(anh.Width * tl), h = (int)(anh.Height * tl);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(anh, new Rectangle(ia.X + (ia.Width - w) / 2, ia.Y + (ia.Height - h) / 2, w, h));
                    g.Restore(st);
                }
                else
                {
                    TextRenderer.DrawText(g, "Chưa có ảnh", fChip, ia, Theme.Muted,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }

            // huy hiệu sắp hết hàng
            int ton = Convert.ToInt32(Row["SoLuong"]);
            if (ton <= 5)
            {
                string t = "Sắp hết";
                Size sz = TextRenderer.MeasureText(g, t, fChipDam, new Size(int.MaxValue, int.MaxValue), KhongLe);
                Rectangle b = new Rectangle(ia.Left + 8, ia.Top + 8, sz.Width + 16, 20);
                using (GraphicsPath gp = Theme.TaoDuongBoGoc(b, 10))
                using (SolidBrush nen = new SolidBrush(Theme.Warning))
                    g.FillPath(nen, gp);
                TextRenderer.DrawText(g, t, fChipDam, b, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        /// <summary>Vẽ chip bo tròn, trả về toạ độ x bên phải của chip.</summary>
        private int VeChip(Graphics g, string text, int x, int y, Color nen, Color chu, Font f, int xToiDa)
        {
            Size sz = TextRenderer.MeasureText(g, text, f, new Size(int.MaxValue, int.MaxValue), KhongLe);
            int w = Math.Min(sz.Width + 16, xToiDa - x);
            Rectangle rc = new Rectangle(x, y, w, 21);
            using (GraphicsPath gp = Theme.TaoDuongBoGoc(rc, 10))
            using (SolidBrush sb = new SolidBrush(nen))
                g.FillPath(sb, gp);
            TextRenderer.DrawText(g, text, f, rc, chu,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            return rc.Right;
        }
    }
}
