using System;
using System.Data;
using CafeCongManagement.DataAccess;

namespace CafeCongManagement.Services
{
    public class BaoCaoService
    {
        private readonly BaoCaoDAL _dal = new();

        public DataTable GetDoanhThuTheoSanPham(DateTime fromDate, DateTime toDate, out string thongBao, out bool isOk)
        {
            return _dal.GetDoanhThuTheoSanPham(fromDate, toDate, out thongBao, out isOk);
        }
    }
}
