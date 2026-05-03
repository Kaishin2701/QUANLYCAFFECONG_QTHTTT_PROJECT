using System.Data;
using CafeCongManagement.DataAccess;
using CafeCongManagement.Models;

namespace CafeCongManagement.Services
{
    public class LoaiSanPhamService
    {
        private readonly LoaiSanPhamDAL _dal = new();

        public DataTable GetAll() => _dal.GetAll();

        public DataTable Search(string keyword) => _dal.Search(keyword);

        public DataTable SearchPaged(string keyword, int pageIndex, int pageSize, out int totalRows)
            => _dal.SearchPaged(keyword, pageIndex, pageSize, out totalRows);

        public bool Add(LoaiSanPham loai, out string thongBao) => _dal.Add(loai, out thongBao);

        public bool Update(LoaiSanPham loai, out string thongBao) => _dal.Update(loai, out thongBao);

        public bool Delete(string maLSP, out string thongBao) => _dal.Delete(maLSP, out thongBao);
    }
}
