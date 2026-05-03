using System.Data;
using CafeCongManagement.DataAccess;
using CafeCongManagement.Models;

namespace CafeCongManagement.Services
{
    public class SanPhamService
    {
        private readonly SanPhamDAL _dal = new();

        public DataTable GetAllWithLoai() => _dal.GetAllWithLoai();

        public DataTable Search(string keyword, string maLsp) => _dal.Search(keyword, maLsp);

        public DataTable SearchPaged(string keyword, string maLsp, int pageIndex, int pageSize, out int totalRows)
            => _dal.SearchPaged(keyword, maLsp, pageIndex, pageSize, out totalRows);

        public bool Add(SanPham sanPham, out string thongBao, out bool isOk) => _dal.Add(sanPham, out thongBao, out isOk);

        public bool Update(SanPham sanPham, out string thongBao, out bool isOk) => _dal.Update(sanPham, out thongBao, out isOk);

        public bool Delete(string maSp, out string thongBao, out bool isOk) => _dal.Delete(maSp, out thongBao, out isOk);
    }
}
