using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CafeCongManagement.DataAccess;
using CafeCongManagement.Helpers;

namespace CafeCongManagement.Forms
{
    public class DashboardForm : Form
    {
        private readonly Label lblSummary;
        private readonly DataGridView dgvTopProducts;
        private readonly DataGridView dgvTableStatus;

        public DashboardForm()
        {
            Text = "Dashboard";
            BackColor = Color.White;
            Padding = new Padding(20);

            lblSummary = new Label
            {
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                Dock = DockStyle.Top,
                Height = 120,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            dgvTopProducts = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 260,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            };

            dgvTableStatus = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            };

            var lblTopProducts = new Label
            {
                Text = "Sản phẩm bán chạy",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Height = 30,
                Dock = DockStyle.Top,
            };

            var lblTableStatus = new Label
            {
                Text = "Trạng thái bàn",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Height = 30,
                Dock = DockStyle.Top,
            };

            Controls.Add(dgvTableStatus);
            Controls.Add(lblTableStatus);
            Controls.Add(dgvTopProducts);
            Controls.Add(lblTopProducts);
            Controls.Add(lblSummary);

            Load += DashboardForm_Load;
        }

        private void DashboardForm_Load(object? sender, EventArgs e)
        {
            LoadSummary();
            LoadTopProducts();
            LoadTableStatus();
        }

        private void LoadSummary()
        {
            try
            {
                var totals = new[]
                {
                    GetScalar("SELECT COUNT(*) FROM SANPHAM", "Sản phẩm"),
                    GetScalar("SELECT COUNT(*) FROM KHACHHANG", "Khách hàng"),
                    GetScalar("SELECT COUNT(*) FROM NHANVIEN", "Nhân viên"),
                    GetScalar("SELECT COUNT(*) FROM NCC", "Nhà cung cấp"),
                    GetScalar("SELECT COUNT(*) FROM VITRI", "Bàn"),
                    GetScalar("SELECT COUNT(*) FROM HOADON_BAN", "Hóa đơn bán"),
                    GetScalar("SELECT COUNT(*) FROM HOADON_NHAP", "Hóa đơn nhập"),
                    GetScalar("SELECT ISNULL(SUM(TongTien), 0) FROM HOADON_BAN", "Doanh thu bán"),
                };

                lblSummary.Text = string.Join(Environment.NewLine, totals);
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Không thể tải dữ liệu dashboard: " + ex.Message);
            }
        }

        private void LoadTopProducts()
        {
            try
            {
                const string sql = @"SELECT TOP 10 s.MaSP, s.TenSP, SUM(c.SoLuong) AS SoLuongBan, SUM(c.ThanhTien) AS DoanhThu
FROM CTHD_BAN c
LEFT JOIN SANPHAM s ON c.MaSP = s.MaSP
GROUP BY s.MaSP, s.TenSP
ORDER BY DoanhThu DESC";
                dgvTopProducts.DataSource = DbHelper.ExecuteSelectCommand(sql);
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Không thể tải sản phẩm bán chạy: " + ex.Message);
            }
        }

        private void LoadTableStatus()
        {
            try
            {
                const string sql = @"SELECT TrangThai, COUNT(*) AS SoLuong
FROM VITRI
GROUP BY TrangThai";
                dgvTableStatus.DataSource = DbHelper.ExecuteSelectCommand(sql);
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Không thể tải trạng thái bàn: " + ex.Message);
            }
        }

        private string GetScalar(string sql, string label)
        {
            var value = DbHelper.ExecuteScalar(sql);
            if (value == null || value == DBNull.Value)
            {
                return $"{label}: 0";
            }

            if (decimal.TryParse(value.ToString(), out var number) && label.Contains("Doanh thu"))
            {
                return $"{label}: {FormatHelper.ToVnd(number)}";
            }

            return $"{label}: {value}";
        }
    }
}
