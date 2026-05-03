using System.Data;
using CafeCongManagement.DataAccess;
using CafeCongManagement.Models;

namespace CafeCongManagement.Services
{
    public class HoaDonNhapService
    {
        private readonly HoaDonNhapDAL _dal = new();

        public bool CreateReceipt(HoaDonNhap receipt, out string maHdOut, out string thongBao) => _dal.CreateReceipt(receipt, out maHdOut, out thongBao);

        public bool AddItem(ChiTietHoaDonNhap item, out string thongBao) => _dal.AddItem(item, out thongBao);

        public bool RemoveItem(string maHd, string maNvl, out string thongBao) => _dal.RemoveItem(maHd, maNvl, out thongBao);

        public bool CancelReceipt(string maHd, out string thongBao) => _dal.CancelReceipt(maHd, out thongBao);

        public DataTable GetReceiptDetails(string maHd) => _dal.GetReceiptDetails(maHd);
    }
}
