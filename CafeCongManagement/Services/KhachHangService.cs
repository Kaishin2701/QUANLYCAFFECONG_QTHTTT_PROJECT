using System.Data;
using CafeCongManagement.DataAccess;
using CafeCongManagement.Models;

namespace CafeCongManagement.Services
{
    public class KhachHangService
    {
        private readonly KhachHangDAL _dal = new();

        public DataTable GetAllDecrypted() => _dal.GetAllDecrypted();

        public bool Add(KhachHang kh, out string thongBao) => _dal.Add(kh, out thongBao);

        public bool Update(KhachHang kh, out string thongBao) => _dal.Update(kh, out thongBao);

        public bool Delete(string maKh, out string thongBao) => _dal.Delete(maKh, out thongBao);
    }
}
