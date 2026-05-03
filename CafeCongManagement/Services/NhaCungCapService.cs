using System.Data;
using CafeCongManagement.DataAccess;
using CafeCongManagement.Models;

namespace CafeCongManagement.Services
{
    public class NhaCungCapService
    {
        private readonly NhaCungCapDAL _dal = new();

        public DataTable GetAllDecrypted() => _dal.GetAllDecrypted();

        public bool Add(NhaCungCap ncc, out string thongBao) => _dal.Add(ncc, out thongBao);

        public bool Update(NhaCungCap ncc, out string thongBao) => _dal.Update(ncc, out thongBao);

        public bool Delete(string maNcc, out string thongBao) => _dal.Delete(maNcc, out thongBao);
    }
}
