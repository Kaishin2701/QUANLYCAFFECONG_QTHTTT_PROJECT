using System;

namespace CafeCongManagement.Models
{
    public class HoaDonNhap
    {
        public string MaHD_NH { get; set; } = string.Empty;
        public string MaNV { get; set; } = string.Empty;
        public string MaNCC { get; set; } = string.Empty;
        public DateTime NgayLap { get; set; }
        public string PTThanhToan { get; set; } = string.Empty;
        public decimal TongTien { get; set; }
        public decimal ThueVAT { get; set; }
    }
}
