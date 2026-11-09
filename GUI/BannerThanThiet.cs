using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QuanLyBanQuanAo.BLL;

namespace QuanLyBanQuanAo.GUI
{
    /// <summary>
    /// Banner quảng bá ưu đãi khách hàng thân thiết (tự vẽ, không cần ảnh).
    /// Bên trái: huy hiệu vàng "-5%" + nội dung sự kiện. Bên phải: viên thuốc (pill) hiện dòng riêng cho khách
    /// (nếu có), đặt bằng DatDongCaNhan().
    /// </summary>
    internal class BannerThanThiet : Panel
    {
        private string dongCaNhan = "";

        private static readonly TextFormatFlags CoBan =
            TextFormatFlags.NoPadding | TextFormatFlags.Left | TextFormatFlags.NoPrefix;

        public BannerThanThiet()
        {
            this.Height = 76;
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
        }

        /// <summary>Đặt dòng thông báo riêng cho khách (chuỗi rỗng = chỉ hiện nội dung sự kiện).</summary>
        public void DatDongCaNhan(string s)
        {
            s = s ?? "";
            if (s == dongCaNhan) return;
            dongCaNhan = s;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle rc = this.ClientRectangle;
            if (rc.Width <= 0 || rc.Height <= 0) return;

            VeNen(g, rc);

            // ---- huy hiệu tròn vàng "-5%"
            int d = rc.Height - 22;
            Rectangle huyHieu = new Rectangle(18, (rc.Height - d) / 2 - 1, d, d);
            VeHuyHieu(g, huyHieu);

            // ---- vùng chữ: nếu có dòng riêng cho khách thì chia chiều ngang
            int xChu = huyHieu.Right + 16;
            int rongChu = rc.Width - xChu - 16;
            int rongPill = dongCaNhan == "" ? 0 : Math.Max(260, rongChu * 38 / 100);
            int rongSuKien = rongChu - rongPill - (rongPill > 0 ? 16 : 0);
            if (rongSuKien < 120) rongSuKien = 120;

            VeNoiDungSuKien(g, xChu, rongSuKien, rc.Height);

            if (rongPill > 0)
            {
                Rectangle pill = new Rectangle(rc.Width - 16 - rongPill, 14, rongPill, rc.Height - 28);
                VePill(g, pill);
            }
        }

        // ---------------------------------------------------------------- các phần vẽ
        private void VeNen(Graphics g, Rectangle rc)
        {
            // gradient ngang 3 điểm: navy -> xanh dương -> xanh sáng
            using (LinearGradientBrush nen = new LinearGradientBrush(rc, Theme.PrimaryDark, Theme.Accent, LinearGradientMode.Horizontal))
            {
                ColorBlend cb = new ColorBlend(3);
                cb.Colors = new Color[] { Theme.PrimaryDark, Color.FromArgb(26, 70, 150), Theme.Accent };
                cb.Positions = new float[] { 0f, 0.55f, 1f };
                nen.InterpolationColors = cb;
                g.FillRectangle(nen, rc);
            }

            // vân chéo rất nhạt cho đỡ phẳng
            GraphicsState st = g.Save();
            g.SetClip(rc);
            using (Pen van = new Pen(Color.FromArgb(14, 255, 255, 255), 10f))
            {
                for (int x = -rc.Height; x < rc.Width; x += 34)
                    g.DrawLine(van, x, rc.Bottom, x + rc.Height, rc.Top);
            }
            // hai hình tròn mờ ở góc phải
            using (SolidBrush mo = new SolidBrush(Color.FromArgb(28, 255, 255, 255)))
            {
                g.FillEllipse(mo, rc.Width - 150, -60, 190, 190);
                g.FillEllipse(mo, rc.Width - 260, rc.Height - 34, 100, 100);
            }
            g.Restore(st);

            // đường vàng mảnh ở đáy banner
            Rectangle day = new Rectangle(0, rc.Height - 3, rc.Width, 3);
            using (LinearGradientBrush v = new LinearGradientBrush(day, Theme.Gold, Color.FromArgb(0, Theme.Gold), LinearGradientMode.Horizontal))
                g.FillRectangle(v, day);
        }

        private void VeHuyHieu(Graphics g, Rectangle hh)
        {
            // bóng đổ
            using (SolidBrush bong = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                g.FillEllipse(bong, hh.X + 1, hh.Y + 3, hh.Width, hh.Height);

            // thân vàng gradient chéo
            using (LinearGradientBrush vang = new LinearGradientBrush(hh, Color.FromArgb(255, 220, 90), Color.FromArgb(245, 158, 11), 60f))
                g.FillEllipse(vang, hh);
            using (Pen vien = new Pen(Color.White, 2.5f))
                g.DrawEllipse(vien, hh);
            // viền trong mảnh
            Rectangle trong = Rectangle.Inflate(hh, -5, -5);
            using (Pen vien2 = new Pen(Color.FromArgb(120, 255, 255, 255), 1f))
                g.DrawEllipse(vien2, trong);

            using (StringFormat giua = new StringFormat())
            using (Font fBadge = new Font(Theme.FontChu, 14f, FontStyle.Bold))
            using (SolidBrush chu = new SolidBrush(Theme.PrimaryDark))
            {
                giua.Alignment = StringAlignment.Center;
                giua.LineAlignment = StringAlignment.Center;
                g.DrawString("-" + KhachThanThiet.PhanTramGiam + "%", fBadge, chu, hh, giua);
            }
        }

        private void VeNoiDungSuKien(Graphics g, int x, int rong, int cao)
        {
            Rectangle vung = new Rectangle(x, 0, rong, cao);
            GraphicsState st = g.Save();
            g.SetClip(vung);

            using (Font fTieuDe = new Font(Theme.FontChu, 14f, FontStyle.Bold))
            using (Font fPhu = new Font(Theme.FontChu, 10f, FontStyle.Regular))
            using (Font fPhuDam = new Font(Theme.FontChu, 10f, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "ƯU ĐÃI KHÁCH HÀNG THÂN THIẾT", fTieuDe, new Point(x, 14), Color.White, CoBan);

                Color nhat = Color.FromArgb(207, 224, 250);
                string s1 = "Đặt từ " + KhachThanThiet.SoDonToiThieu + " đơn trở lên, các đơn sau đó được ";
                string s2 = "GIẢM " + KhachThanThiet.PhanTramGiam + "%";
                string s3 = " tự động.";
                int y = 43;
                int cx = x;
                cx += RongChu(g, s1, fPhu);
                TextRenderer.DrawText(g, s1, fPhu, new Point(x, y), nhat, CoBan);
                TextRenderer.DrawText(g, s2, fPhuDam, new Point(cx, y), Theme.Gold, CoBan);
                cx += RongChu(g, s2, fPhuDam);
                TextRenderer.DrawText(g, s3, fPhu, new Point(cx, y), nhat, CoBan);
            }
            g.Restore(st);
        }

        private static int RongChu(Graphics g, string s, Font f)
        {
            return TextRenderer.MeasureText(g, s, f, new Size(int.MaxValue, int.MaxValue), CoBan).Width;
        }

        private void VePill(Graphics g, Rectangle pill)
        {
            int r = pill.Height / 2;
            using (GraphicsPath gp = Theme.TaoDuongBoGoc(pill, r))
            {
                using (SolidBrush nen = new SolidBrush(Color.FromArgb(46, 255, 255, 255)))
                    g.FillPath(nen, gp);
                using (Pen vien = new Pen(Color.FromArgb(110, 255, 255, 255), 1.2f))
                    g.DrawPath(vien, gp);
            }

            // ngôi sao vàng bên trái
            VeSao(g, pill.Left + r, pill.Top + pill.Height / 2f, 9f);

            Rectangle chu = new Rectangle(pill.Left + r + 14, pill.Top + 2, pill.Width - r - 14 - r + 6, pill.Height - 4);
            using (Font f = new Font(Theme.FontChu, 9.5f, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, dongCaNhan, f, chu, Color.White,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
        }

        private static void VeSao(Graphics g, float cx, float cy, float rNgoai)
        {
            PointF[] pts = new PointF[10];
            for (int i = 0; i < 10; i++)
            {
                double goc = -Math.PI / 2 + i * Math.PI / 5;
                float r = (i % 2 == 0) ? rNgoai : rNgoai * 0.45f;
                pts[i] = new PointF(cx + (float)(r * Math.Cos(goc)), cy + (float)(r * Math.Sin(goc)));
            }
            using (SolidBrush vang = new SolidBrush(Theme.Gold))
                g.FillPolygon(vang, pts);
        }
    }
}
