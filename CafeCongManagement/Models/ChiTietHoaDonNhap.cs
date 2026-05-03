using System;

namespace CafeCongManagement.Models
{
    public class ChiTietHoaDonNhap
    {
        public string MaHD_NH { get; set; } = string.Empty;
        public string MaNVL { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public DateTime HSD { get; set; }
        public decimal DonGiaNVL { get; set; }
        public decimal ThanhTien => SoLuong * DonGiaNVL;
    }
}
