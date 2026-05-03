using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using CafeCongManagement.Helpers;
using CafeCongManagement.Models;
using CafeCongManagement.Services;

namespace CafeCongManagement.Forms
{
    public class KhachHangForm : Form
    {
        private readonly KhachHangService _service = new();
        private readonly DataGridView dgvKhachHang;
        private readonly TextBox txtMaKH;
        private readonly TextBox txtTenKH;
        private readonly DateTimePicker dtpNgaySinh;
        private readonly TextBox txtSDT;
        private readonly TextBox txtDiaChi;
        private readonly TextBox txtSearch;
        private readonly NumericUpDown nudPageSize;
        private readonly Label lblPageInfo;
        private DataTable cachedTable = new();
        private int currentPage = 1;

        public KhachHangForm()
        {
            Text = "Quản lý khách hàng";
            BackColor = Color.White;
            Padding = new Padding(20);

            var lblTitle = new Label
            {
                Text = "Quản lý khách hàng",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40
            };

            var panelInputs = new Panel
            {
                Dock = DockStyle.Top,
                Height = 200
            };

            panelInputs.Controls.AddRange(new Control[]
            {
                CreateLabel("Mã KH", 0, 0),
                txtMaKH = CreateTextBox(100, 0),
                CreateLabel("Tên KH", 0, 40),
                txtTenKH = CreateTextBox(100, 40),
                CreateLabel("Ngày sinh", 0, 80),
                dtpNgaySinh = new DateTimePicker { Left = 100, Top = 100, Width = 200, Format = DateTimePickerFormat.Short },
                CreateLabel("SĐT", 0, 120),
                txtSDT = CreateTextBox(100, 120),
                CreateLabel("Địa chỉ", 0, 160),
                txtDiaChi = CreateTextBox(100, 160, 520),
                CreateLabel("Tìm kiếm", 340, 0),
                txtSearch = CreateTextBox(420, 0, 200),
                CreateButton("Tìm kiếm", 340, 40, Search),
                CreateButton("Làm mới", 460, 40, RefreshData),
                CreateButton("Thêm", 340, 80, AddKH, Color.FromArgb(30, 115, 190)),
                CreateButton("Sửa", 460, 80, UpdateKH, Color.FromArgb(255, 140, 0)),
                CreateButton("Xóa", 580, 80, DeleteKH, Color.FromArgb(200, 40, 40)),
            });

            dgvKhachHang = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
            };
            dgvKhachHang.CellClick += DgvKhachHang_CellClick;
            var paginationPanel = CreatePaginationPanel(out nudPageSize, out lblPageInfo, PreviousPage, NextPage);

            Controls.Add(dgvKhachHang);
            Controls.Add(paginationPanel);
            Controls.Add(panelInputs);
            Controls.Add(lblTitle);
            Load += KhachHangForm_Load;
        }

        private void KhachHangForm_Load(object? sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            cachedTable = _service.GetAllDecrypted();
            ApplyPage();
        }

        private void Search(object? sender, EventArgs e)
        {
            currentPage = 1;
            ApplyPage();
        }

        private void RefreshData(object? sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            currentPage = 1;
            LoadData();
        }

        private void ApplyPage()
        {
            var table = GetFilteredTable();
            var pageSize = PaginationHelper.NormalizePageSize(nudPageSize.Value);
            dgvKhachHang.DataSource = PaginationHelper.Slice(table, currentPage, pageSize);
            lblPageInfo.Text = $"Trang {currentPage}/{PaginationHelper.GetTotalPages(table.Rows.Count, pageSize)} - {table.Rows.Count} dòng";
        }

        private DataTable GetFilteredTable()
        {
            var keyword = EscapeFilter(txtSearch.Text.Trim());
            if (string.IsNullOrEmpty(keyword))
                return cachedTable;

            var rows = cachedTable.Select($"MaKH LIKE '%{keyword}%' OR TenKH LIKE '%{keyword}%' OR SDTKH LIKE '%{keyword}%'");
            return rows.Length > 0 ? rows.CopyToDataTable() : cachedTable.Clone();
        }

        private void PreviousPage(object? sender, EventArgs e)
        {
            if (currentPage <= 1) return;
            currentPage--;
            ApplyPage();
        }

        private void NextPage(object? sender, EventArgs e)
        {
            var table = GetFilteredTable();
            var pageSize = PaginationHelper.NormalizePageSize(nudPageSize.Value);
            if (currentPage >= PaginationHelper.GetTotalPages(table.Rows.Count, pageSize)) return;
            currentPage++;
            ApplyPage();
        }

        private void AddKH(object? sender, EventArgs e)
        {
            if (!ValidateForm(out var kh)) return;
            if (!_service.Add(kh, out var thongBao))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }
            MessageHelper.ShowInfo("Thêm khách hàng thành công.");
            LoadData();
            ClearForm();
        }

        private void UpdateKH(object? sender, EventArgs e)
        {
            if (!ValidateForm(out var kh)) return;
            if (!_service.Update(kh, out var thongBao))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }
            MessageHelper.ShowInfo("Cập nhật khách hàng thành công.");
            LoadData();
            ClearForm();
        }

        private void DeleteKH(object? sender, EventArgs e)
        {
            var maKh = txtMaKH.Text.Trim();
            if (string.IsNullOrEmpty(maKh))
            {
                MessageHelper.ShowWarning("Vui lòng chọn khách hàng để xóa.");
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            if (!_service.Delete(maKh, out var thongBao))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }
            MessageHelper.ShowInfo("Xóa khách hàng thành công.");
            LoadData();
            ClearForm();
        }

        private void DgvKhachHang_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvKhachHang.Rows[e.RowIndex];
            txtMaKH.Text = row.Cells["MaKH"].Value?.ToString() ?? string.Empty;
            txtTenKH.Text = row.Cells["TenKH"].Value?.ToString() ?? string.Empty;
            dtpNgaySinh.Value = DateTime.TryParse(row.Cells["NgaySinhKH"].Value?.ToString(), out var date) ? date : DateTime.Now;
            txtSDT.Text = row.Cells["SDTKH"].Value?.ToString() ?? string.Empty;
            txtDiaChi.Text = row.Cells["DiaChiKH"].Value?.ToString() ?? string.Empty;
        }

        private bool ValidateForm(out KhachHang kh)
        {
            kh = new KhachHang();
            var maKh = txtMaKH.Text.Trim();
            var tenKh = txtTenKH.Text.Trim();
            var sdt = txtSDT.Text.Trim();
            var diaChi = txtDiaChi.Text.Trim();
            var ngaySinh = dtpNgaySinh.Value.Date;
            if (string.IsNullOrEmpty(maKh) || string.IsNullOrEmpty(tenKh))
            {
                MessageHelper.ShowWarning("Mã và tên khách hàng không được để trống.");
                return false;
            }
            if (!ValidationHelper.IsPhoneNumberValid(sdt))
            {
                MessageHelper.ShowWarning("Số điện thoại phải gồm 10 chữ số.");
                return false;
            }
            if (!ValidationHelper.IsPastDate(ngaySinh))
            {
                MessageHelper.ShowWarning("Ngày sinh phải nhỏ hơn ngày hiện tại.");
                return false;
            }
            kh.MaKH = maKh;
            kh.TenKH = tenKh;
            kh.NgaySinhKH = ngaySinh;
            kh.SDTKH = sdt;
            kh.DiaChiKH = diaChi;
            return true;
        }

        private void ClearForm()
        {
            txtMaKH.Text = string.Empty;
            txtTenKH.Text = string.Empty;
            dtpNgaySinh.Value = DateTime.Now.AddYears(-18);
            txtSDT.Text = string.Empty;
            txtDiaChi.Text = string.Empty;
        }

        private Label CreateLabel(string text, int left, int top)
        {
            return new Label
            {
                Text = text,
                Left = left,
                Top = top,
                Width = 100,
                Height = 30,
                Font = new Font("Segoe UI", 9F)
            };
        }

        private TextBox CreateTextBox(int left, int top, int width = 200)
        {
            return new TextBox
            {
                Left = left,
                Top = top + 20,
                Width = width,
                Height = 25,
                Font = new Font("Segoe UI", 9F)
            };
        }

        private Button CreateButton(string text, int left, int top, EventHandler onClick, Color? backColor = null)
        {
            var btn = new Button
            {
                Text = text,
                Left = left,
                Top = top,
                Width = 100,
                Height = 30,
                BackColor = backColor ?? Color.FromArgb(30, 115, 190),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += onClick;
            return btn;
        }

        private Panel CreatePaginationPanel(out NumericUpDown pageSizeInput, out Label pageInfo, EventHandler previous, EventHandler next)
        {
            var panel = new Panel { Dock = DockStyle.Bottom, Height = 42, BackColor = Color.White };
            panel.Controls.Add(new Label { Text = "Số dòng/trang", Left = 0, Top = 11, Width = 95 });
            pageSizeInput = new NumericUpDown { Left = 98, Top = 8, Width = 70, Minimum = 1, Maximum = PaginationHelper.MaxPageSize, Value = PaginationHelper.DefaultPageSize };
            pageSizeInput.ValueChanged += (_, _) => { currentPage = 1; ApplyPage(); };
            panel.Controls.Add(pageSizeInput);
            panel.Controls.Add(CreateButton("Trước", 188, 7, previous, Color.FromArgb(90, 90, 90)));
            panel.Controls.Add(CreateButton("Sau", 296, 7, next, Color.FromArgb(90, 90, 90)));
            pageInfo = new Label { Left = 414, Top = 11, Width = 260, Height = 24, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            panel.Controls.Add(pageInfo);
            return panel;
        }

        private static string EscapeFilter(string value)
        {
            return value.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
        }
    }
}
