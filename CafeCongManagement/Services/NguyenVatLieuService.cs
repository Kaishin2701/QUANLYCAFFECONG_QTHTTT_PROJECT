using System.Data;
using CafeCongManagement.DataAccess;
using CafeCongManagement.Models;

namespace CafeCongManagement.Services
{
    public class NguyenVatLieuService
    {
        private readonly NguyenVatLieuDAL _dal = new();

        public DataTable GetAll() => _dal.GetAll();

        public DataTable Search(string keyword) => _dal.Search(keyword);

        public DataTable SearchPaged(string keyword, int pageIndex, int pageSize, out int totalRows)
            => _dal.SearchPaged(keyword, pageIndex, pageSize, out totalRows);

        public bool Add(NguyenVatLieu nvl, out string thongBao) => _dal.Add(nvl, out thongBao);

        public bool Update(NguyenVatLieu nvl, out string thongBao) => _dal.Update(nvl, out thongBao);

        public bool Delete(string maNvl, out string thongBao) => _dal.Delete(maNvl, out thongBao);
    }
}
