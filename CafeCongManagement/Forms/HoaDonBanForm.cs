using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CafeCongManagement.DataAccess;
using CafeCongManagement.Helpers;
using CafeCongManagement.Models;
using CafeCongManagement.Services;

namespace CafeCongManagement.Forms
{
    public class HoaDonBanForm : Form
    {
        private readonly HoaDonBanService _billService = new();
        private readonly SanPhamService _productService = new();
        private readonly NhanVienService _employeeService = new();
        private readonly KhachHangService _customerService = new();

        private readonly DataGridView dgvTables;
        private readonly DataGridView dgvProducts;
        private readonly DataGridView dgvDetails;
        private readonly ComboBox cboNhanVien;
        private readonly ComboBox cboKhachHang;
        private readonly ComboBox cboThanhToan;
        private readonly NumericUpDown nudSoLuong;
        private readonly Label lblCurrentBill;
        private readonly Label lblTotal;

        private string currentBill = string.Empty;

        public HoaDonBanForm()
        {
            Text = "Hóa đơn bán";
            BackColor = Color.FromArgb(250, 248, 244);
            Padding = new Padding(18);

            var title = new Label
            {
                Text = "Hóa đơn bán hàng",
                Dock = DockStyle.Top,
                Height = 42,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(58, 46, 37)
            };

            var main = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1
            };
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));

            dgvTables = CreateGrid();
            dgvTables.CellClick += SelectTable;
            main.Controls.Add(CreateSection("Bàn trống", dgvTables), 0, 0);

            dgvProducts = CreateGrid();
            dgvProducts.CellClick += SelectProduct;
            var menuPanel = CreateSection("Menu sản phẩm", dgvProducts);
            var menuActions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.LeftToRight };
            menuActions.Controls.Add(new Label { Text = "Số lượng", Width = 68, Height = 30, TextAlign = ContentAlignment.MiddleLeft });
            nudSoLuong = new NumericUpDown { Width = 80, Minimum = 1, Maximum = 999, Value = 1 };
            menuActions.Controls.Add(nudSoLuong);
            menuActions.Controls.Add(CreateButton("Thêm món", AddItem, Color.FromArgb(44, 76, 52), 110));
            menuPanel.Controls.Add(menuActions);
            main.Controls.Add(menuPanel, 1, 0);

            var rightPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10), BackColor = Color.White };
            lblCurrentBill = new Label
            {
                Text = "Chưa mở bill",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 76, 52)
            };

            var inputPanel = new TableLayoutPanel { Dock = DockStyle.Top, Height = 128, ColumnCount = 2, RowCount = 4 };
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            cboNhanVien = CreateCombo();
            cboKhachHang = CreateCombo();
            cboThanhToan = CreateCombo();
            cboThanhToan.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ" });
            cboThanhToan.SelectedIndex = 0;
            AddInput(inputPanel, "Nhân viên", cboNhanVien, 0);
            AddInput(inputPanel, "Khách hàng", cboKhachHang, 1);
            AddInput(inputPanel, "Thanh toán", cboThanhToan, 2);
            inputPanel.Controls.Add(CreateButton("Mở bill", OpenBill, Color.FromArgb(132, 88, 48), 120), 1, 3);

            dgvDetails = CreateGrid();
            dgvDetails.Dock = DockStyle.Fill;
            lblTotal = new Label
            {
                Text = "Tổng tiền: 0 đ",
                Dock = DockStyle.Bottom,
                Height = 34,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.FromArgb(132, 88, 48)
            };

            var bottomActions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft };
            bottomActions.Controls.Add(CreateButton("Hủy bill", CancelBill, Color.FromArgb(180, 54, 54), 110));
            bottomActions.Controls.Add(CreateButton("Xóa món", RemoveItem, Color.FromArgb(210, 130, 42), 110));
            bottomActions.Controls.Add(CreateButton("Làm mới", RefreshAll, Color.FromArgb(58, 96, 130), 110));

            rightPanel.Controls.Add(dgvDetails);
            rightPanel.Controls.Add(bottomActions);
            rightPanel.Controls.Add(lblTotal);
            rightPanel.Controls.Add(inputPanel);
            rightPanel.Controls.Add(lblCurrentBill);
            main.Controls.Add(rightPanel, 2, 0);

            Controls.Add(main);
            Controls.Add(title);
            Load += HoaDonBanForm_Load;
        }

        private void HoaDonBanForm_Load(object? sender, EventArgs e) => LoadAll();

        private void LoadAll()
        {
            LoadTables();
            LoadProducts();
            LoadEmployees();
            LoadCustomers();
            LoadDetails();
        }

        private void LoadTables()
        {
            try
            {
                dgvTables.DataSource = _billService.GetOpenTables();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Không thể tải danh sách bàn trống: " + ex.Message);
            }
        }

        private void LoadProducts()
        {
            dgvProducts.DataSource = _productService.SearchPaged(string.Empty, string.Empty, 1, PaginationHelper.MaxPageSize, out _);
        }

        private void LoadEmployees()
        {
            const string sql = "SELECT MaNV, TenNV FROM NHANVIEN ORDER BY MaNV OFFSET 0 ROWS FETCH NEXT 100 ROWS ONLY";
            cboNhanVien.DataSource = DbHelper.ExecuteSelectCommand(sql);
            cboNhanVien.DisplayMember = "TenNV";
            cboNhanVien.ValueMember = "MaNV";
        }

        private void LoadCustomers()
        {
            const string sql = "SELECT MaKH, TenKH FROM KHACHHANG ORDER BY MaKH OFFSET 0 ROWS FETCH NEXT 100 ROWS ONLY";
            var table = DbHelper.ExecuteSelectCommand(sql);
            var emptyRow = table.NewRow();
            emptyRow["MaKH"] = string.Empty;
            emptyRow["TenKH"] = "Khách lẻ";
            table.Rows.InsertAt(emptyRow, 0);
            cboKhachHang.DataSource = table;
            cboKhachHang.DisplayMember = "TenKH";
            cboKhachHang.ValueMember = "MaKH";
        }

        private void OpenBill(object? sender, EventArgs e)
        {
            if (dgvTables.CurrentRow == null)
            {
                MessageHelper.ShowWarning("Vui lòng chọn bàn trống.");
                return;
            }

            var bill = new HoaDonBan
            {
                MaNV = GetSelectedValue(cboNhanVien),
                MaKH = GetSelectedValue(cboKhachHang),
                MSBAN = GetCell(dgvTables.CurrentRow, "MSBan"),
                PTThanhToan = cboThanhToan.Text,
                TGBAN = DateTime.Now
            };

            if (string.IsNullOrWhiteSpace(bill.MaNV) || string.IsNullOrWhiteSpace(bill.MSBAN))
            {
                MessageHelper.ShowWarning("Thiếu nhân viên hoặc bàn.");
                return;
            }

            if (_billService.CreateBill(bill, out var maBillOut, out var thongBao))
            {
                currentBill = maBillOut.Trim();
                lblCurrentBill.Text = "Bill hiện tại: " + currentBill;
                MessageHelper.ShowInfo(thongBao);
                LoadTables();
                LoadDetails();
                return;
            }

            MessageHelper.ShowError(thongBao);
        }

        private void AddItem(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(currentBill))
            {
                MessageHelper.ShowWarning("Vui lòng mở bill trước khi thêm món.");
                return;
            }

            if (dgvProducts.CurrentRow == null)
            {
                MessageHelper.ShowWarning("Vui lòng chọn sản phẩm.");
                return;
            }

            var item = new ChiTietHoaDonBan
            {
                MaBILL = currentBill,
                MaSP = GetCell(dgvProducts.CurrentRow, "MaSP"),
                SoLuong = (int)nudSoLuong.Value,
                DonGiaSP = GetDecimal(dgvProducts.CurrentRow, "GiaSP")
            };

            if (_billService.AddItem(item, out var thongBao))
            {
                MessageHelper.ShowInfo(thongBao);
                LoadDetails();
                return;
            }

            MessageHelper.ShowError(thongBao);
        }

        private void RemoveItem(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(currentBill) || dgvDetails.CurrentRow == null)
            {
                MessageHelper.ShowWarning("Vui lòng chọn món trong bill.");
                return;
            }

            var maSp = GetCell(dgvDetails.CurrentRow, "MaSP");
            if (_billService.RemoveItem(currentBill, maSp, out var thongBao))
            {
                MessageHelper.ShowInfo(thongBao);
                LoadDetails();
                return;
            }

            MessageHelper.ShowError(thongBao);
        }

        private void CancelBill(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(currentBill))
            {
                MessageHelper.ShowWarning("Chưa có bill để hủy.");
                return;
            }

            if (MessageBox.Show("Hủy bill hiện tại?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (_billService.CancelBill(currentBill, out var thongBao))
            {
                currentBill = string.Empty;
                lblCurrentBill.Text = "Chưa mở bill";
                MessageHelper.ShowInfo(thongBao);
                LoadTables();
                LoadDetails();
                return;
            }

            MessageHelper.ShowError(thongBao);
        }

        private void RefreshAll(object? sender, EventArgs e) => LoadAll();

        private void LoadDetails()
        {
            if (string.IsNullOrWhiteSpace(currentBill))
            {
                dgvDetails.DataSource = null;
                lblTotal.Text = "Tổng tiền: 0 đ";
                return;
            }

            var table = _billService.GetBillDetails(currentBill);
            dgvDetails.DataSource = table;
            decimal total = 0;
            foreach (DataRow row in table.Rows)
            {
                if (decimal.TryParse(row["ThanhTien"]?.ToString(), out var value))
                    total += value;
            }
            lblTotal.Text = "Tổng tiền: " + FormatHelper.ToVnd(total);
        }

        private void SelectTable(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                dgvTables.Rows[e.RowIndex].Selected = true;
        }

        private void SelectProduct(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                dgvProducts.Rows[e.RowIndex].Selected = true;
        }

        private static Panel CreateSection(string title, Control content)
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10), BackColor = Color.White };
            panel.Controls.Add(content);
            panel.Controls.Add(new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(58, 46, 37)
            });
            return panel;
        }

        private static DataGridView CreateGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                MultiSelect = false
            };
        }

        private static ComboBox CreateCombo()
        {
            return new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        }

        private static Button CreateButton(string text, EventHandler onClick, Color color, int width)
        {
            var button = new Button
            {
                Text = text,
                Width = width,
                Height = 32,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += onClick;
            return button;
        }

        private static void AddInput(TableLayoutPanel panel, string label, Control input, int row)
        {
            panel.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
            panel.Controls.Add(input, 1, row);
        }

        private static string GetSelectedValue(ComboBox combo)
        {
            return combo.SelectedValue?.ToString()?.Trim() ?? string.Empty;
        }

        private static string GetCell(DataGridViewRow row, string name)
        {
            return row.Cells[name].Value?.ToString()?.Trim() ?? string.Empty;
        }

        private static decimal GetDecimal(DataGridViewRow row, string name)
        {
            return decimal.TryParse(row.Cells[name].Value?.ToString(), out var value) ? value : 0;
        }
    }
}
