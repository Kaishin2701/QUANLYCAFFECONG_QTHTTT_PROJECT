using System.Data;
using CafeCongManagement.DataAccess;

namespace CafeCongManagement.Services
{
    public class BanService
    {
        private readonly BanDAL _dal = new();

        public DataTable GetAll() => _dal.GetAll();

        public DataTable Search(string keyword, string khuVuc, string trangThai) => _dal.Search(keyword, khuVuc, trangThai);

        public DataTable SearchPaged(string keyword, string khuVuc, string trangThai, int pageIndex, int pageSize, out int totalRows)
            => _dal.SearchPaged(keyword, khuVuc, trangThai, pageIndex, pageSize, out totalRows);

        public bool UpdateStatus(string maBan, string trangThai, out string thongBao) => _dal.UpdateStatus(maBan, trangThai, out thongBao);
    }
}
