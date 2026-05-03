using System.Data;
using CafeCongManagement.DataAccess;
using CafeCongManagement.Models;

namespace CafeCongManagement.Services
{
    public class NhanVienService
    {
        private readonly NhanVienDAL _dal = new();

        public DataTable GetAllDecrypted() => _dal.GetAllDecrypted();

        public bool Add(NhanVien nv, out string thongBao) => _dal.Add(nv, out thongBao);

        public bool Update(NhanVien nv, out string thongBao) => _dal.Update(nv, out thongBao);

        public bool Delete(string maNv, out string thongBao) => _dal.Delete(maNv, out thongBao);
    }
}
