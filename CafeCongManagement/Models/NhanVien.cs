using System;

namespace CafeCongManagement.Models
{
    public class NhanVien
    {
        public string MaNV { get; set; } = string.Empty;
        public string TenNV { get; set; } = string.Empty;
        public string GioiTinh { get; set; } = string.Empty;
        public DateTime NgaySinhNV { get; set; }
        public string STK { get; set; } = string.Empty;
        public string SDTNV { get; set; } = string.Empty;
    }
}
