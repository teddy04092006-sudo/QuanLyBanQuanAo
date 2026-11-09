using System;
using System.Data;
using QuanLyBanQuanAo.DAL;

namespace QuanLyBanQuanAo.BLL
{
    /// <summary>
    /// Ưu đãi khách hàng thân thiết: khách (nhận diện theo số điện thoại) đã đặt từ SoDonToiThieu đơn trở lên
    /// thì các đơn đặt SAU ĐÓ được giảm PhanTramGiam%. Đơn đã hủy không tính vào số đơn.
    /// Muốn đổi điều kiện/mức giảm chỉ cần sửa 2 hằng số bên dưới.
    /// </summary>
    public static class KhachThanThiet
    {
        /// <summary>Số đơn đã đặt tối thiểu để được hưởng ưu đãi cho các đơn tiếp theo.</summary>
        public const int SoDonToiThieu = 3;

        /// <summary>Phần trăm giảm giá cho khách thân thiết.</summary>
        public const int PhanTramGiam = 5;

        private static readonly DataProcesser db = new DataProcesser();

        /// <summary>Số đơn khách đã đặt (không tính đơn đã hủy), tra theo số điện thoại.</summary>
        public static int DemDonDaDat(string soDienThoai)
        {
            string sdt = (soDienThoai ?? "").Trim();
            if (sdt == "") return 0;

            DataTable dt = db.DocBang(
                "SELECT COUNT(*) FROM tblHDBan h INNER JOIN tblKhach k ON h.MaKhach = k.MaKhach " +
                "WHERE k.DienThoai = @sdt AND ISNULL(h.TrangThai, N'') <> N'Đã hủy'",
                DataProcesser.P("@sdt", sdt));
            if (dt.Rows.Count == 0) return 0;
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        /// <summary>% giảm áp cho đơn kế tiếp của khách có số điện thoại này (0 nếu chưa đủ điều kiện).</summary>
        public static int PhanTramGiamCho(string soDienThoai)
        {
            return DuocGiam(DemDonDaDat(soDienThoai)) ? PhanTramGiam : 0;
        }

        public static bool DuocGiam(int soDonDaDat)
        {
            return soDonDaDat >= SoDonToiThieu;
        }

        /// <summary>Thành tiền 1 dòng sau giảm, làm tròn đến đồng.</summary>
        public static double ThanhTienSauGiam(int soLuong, double donGia, int phanTramGiam)
        {
            return Math.Round(soLuong * donGia * (100 - phanTramGiam) / 100.0, 0);
        }

        /// <summary>Dòng thông báo riêng cho khách theo số đơn đã đặt (hiện trên banner).</summary>
        public static string ThongBaoCaNhan(int soDonDaDat)
        {
            if (DuocGiam(soDonDaDat))
                return "Chúc mừng! Bạn đã đặt " + soDonDaDat + " đơn - ĐƠN NÀY ĐƯỢC GIẢM " + PhanTramGiam + "%";
            if (soDonDaDat <= 0)
                return "Bạn chưa có đơn nào. Đặt đủ " + SoDonToiThieu + " đơn để nhận ưu đãi giảm " + PhanTramGiam + "%";
            return "Bạn đã đặt " + soDonDaDat + " đơn - đặt thêm " + (SoDonToiThieu - soDonDaDat) +
                   " đơn nữa để nhận ưu đãi giảm " + PhanTramGiam + "%";
        }
    }
}
