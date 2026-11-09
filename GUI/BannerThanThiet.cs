using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QuanLyBanQuanAo.BLL;

namespace QuanLyBanQuanAo.GUI
{
    /// <summary>
    /// Banner quảng bá ưu đãi khách hàng thân thiết (tự vẽ, không cần ảnh).
    /// Bên trái: huy hiệu "-5%" + nội dung sự kiện. Bên phải: dòng riêng cho khách (nếu có), đặt bằng DatDongCaNhan().
    /// </summary>
    internal class BannerThanThiet : Panel
    {
        private string dongCaNhan = "";

        public BannerThanThiet()
        {
            this.Height = 68;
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
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            Rectangle rc = this.ClientRectangle;
            if (rc.Width <= 0 || rc.Height <= 0) return;

            // nền gradient tím -> san hô
            using (LinearGradientBrush nen = new LinearGradientBrush(rc, Theme.PrimaryDark, Theme.Accent, 0f))
                g.FillRectangle(nen, rc);

            // vài hình tròn mờ trang trí
            using (SolidBrush mo = new SolidBrush(Color.FromArgb(35, 255, 255, 255)))
            {
                g.FillEllipse(mo, rc.Width - 180, -50, 170, 170);
                g.FillEllipse(mo, rc.Width * 45 / 100, rc.Height - 30, 90, 90);
            }

            // huy hiệu tròn vàng "-5%"
            int d = rc.Height - 16;
            Rectangle huyHieu = new Rectangle(14, 8, d, d);
            using (SolidBrush vang = new SolidBrush(Theme.Gold))
                g.FillEllipse(vang, huyHieu);
            using (Pen vien = new Pen(Color.White, 2.5f))
                g.DrawEllipse(vien, huyHieu);
            StringFormat giua = new StringFormat();
            giua.Alignment = StringAlignment.Center;
            giua.LineAlignment = StringAlignment.Center;
            using (Font fBadge = new Font("Segoe UI", 13, FontStyle.Bold))
            using (SolidBrush chuBadge = new SolidBrush(Theme.PrimaryDark))
                g.DrawString("-" + KhachThanThiet.PhanTramGiam + "%", fBadge, chuBadge, huyHieu, giua);

            // phần chữ bên phải: nếu có dòng riêng cho khách thì chia đôi chiều ngang
            int xChu = huyHieu.Right + 14;
            int rongChu = rc.Width - xChu - 12;
            int rongDongCaNhan = dongCaNhan == "" ? 0 : Math.Max(220, rongChu * 38 / 100);
            int rongSuKien = rongChu - rongDongCaNhan - (rongDongCaNhan > 0 ? 12 : 0);

            StringFormat trai = new StringFormat();
            trai.Trimming = StringTrimming.EllipsisCharacter;
            using (Font f1 = new Font("Segoe UI", 13, FontStyle.Bold))
            using (Font f2 = new Font("Segoe UI", 9.5f, FontStyle.Regular))
            {
                g.DrawString("ƯU ĐÃI KHÁCH HÀNG THÂN THIẾT", f1, Brushes.White,
                    new RectangleF(xChu, 8, rongSuKien, 26), trai);
                g.DrawString("Đặt từ " + KhachThanThiet.SoDonToiThieu + " đơn trở lên, các đơn sau đó được GIẢM " +
                             KhachThanThiet.PhanTramGiam + "% tự động.",
                    f2, Brushes.White, new RectangleF(xChu, 36, rongSuKien, 28), trai);
            }

            if (rongDongCaNhan > 0)
            {
                Rectangle khung = new Rectangle(rc.Width - 12 - rongDongCaNhan, 8, rongDongCaNhan, rc.Height - 16);
                using (SolidBrush nenKhung = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                    g.FillRectangle(nenKhung, khung);

                StringFormat canGiua = new StringFormat();
                canGiua.Alignment = StringAlignment.Center;
                canGiua.LineAlignment = StringAlignment.Center;
                canGiua.Trimming = StringTrimming.EllipsisWord;
                using (Font f3 = new Font("Segoe UI", 9.5f, FontStyle.Bold))
                using (SolidBrush chuVang = new SolidBrush(Color.FromArgb(219, 234, 254)))
                    g.DrawString(dongCaNhan, f3, chuVang,
                        new RectangleF(khung.Left + 6, khung.Top + 2, khung.Width - 12, khung.Height - 4), canGiua);
            }
        }
    }
}
