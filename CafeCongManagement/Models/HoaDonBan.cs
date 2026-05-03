using System;

namespace CafeCongManagement.Models
{
    public class HoaDonBan
    {
        public string MaBILL { get; set; } = string.Empty;
        public decimal TongTien { get; set; }
        public string PTThanhToan { get; set; } = string.Empty;
        public DateTime TGBAN { get; set; }
        public string? MaKH { get; set; }
        public string MaNV { get; set; } = string.Empty;
        public string MSBAN { get; set; } = string.Empty;
    }
}
