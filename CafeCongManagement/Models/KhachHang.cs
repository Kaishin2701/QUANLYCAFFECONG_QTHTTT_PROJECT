using System;

namespace CafeCongManagement.Models
{
    public class KhachHang
    {
        public string MaKH { get; set; } = string.Empty;
        public string TenKH { get; set; } = string.Empty;
        public DateTime NgaySinhKH { get; set; }
        public string SDTKH { get; set; } = string.Empty;
        public string DiaChiKH { get; set; } = string.Empty;
    }
}
