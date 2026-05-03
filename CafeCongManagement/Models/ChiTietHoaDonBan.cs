namespace CafeCongManagement.Models
{
    public class ChiTietHoaDonBan
    {
        public string MaBILL { get; set; } = string.Empty;
        public string MaSP { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public decimal DonGiaSP { get; set; }
        public decimal ThanhTien => SoLuong * DonGiaSP;
    }
}
