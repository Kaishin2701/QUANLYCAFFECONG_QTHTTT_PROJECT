using System.Data;
using CafeCongManagement.DataAccess;
using CafeCongManagement.Models;

namespace CafeCongManagement.Services
{
    public class HoaDonBanService
    {
        private readonly HoaDonBanDAL _dal = new();

        public bool CreateBill(HoaDonBan bill, out string maBillOut, out string thongBao) => _dal.CreateBill(bill, out maBillOut, out thongBao);

        public bool AddItem(ChiTietHoaDonBan item, out string thongBao) => _dal.AddItem(item, out thongBao);

        public bool RemoveItem(string maBill, string maSp, out string thongBao) => _dal.RemoveItem(maBill, maSp, out thongBao);

        public bool CancelBill(string maBill, out string thongBao) => _dal.CancelBill(maBill, out thongBao);

        public DataTable GetBillDetails(string maBill) => _dal.GetBillDetails(maBill);

        public DataTable GetOpenTables() => _dal.GetOpenTables();
    }
}
