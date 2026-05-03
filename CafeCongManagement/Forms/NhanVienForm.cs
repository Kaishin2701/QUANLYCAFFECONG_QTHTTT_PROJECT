using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CafeCongManagement.Helpers;
using CafeCongManagement.Models;
using CafeCongManagement.Services;

namespace CafeCongManagement.Forms
{
    public class NhanVienForm : Form
    {
        private readonly NhanVienService _service = new();
        private readonly DataGridView dgvNhanVien;
        private readonly TextBox txtMaNV;
        private readonly TextBox txtTenNV;
        private readonly ComboBox cboGioiTinh;
        private readonly DateTimePicker dtpNgaySinh;
        private readonly TextBox txtSTK;
        private readonly TextBox txtSDT;
        private readonly TextBox txtSearch;
        private readonly NumericUpDown nudPageSize;
        private readonly Label lblPageInfo;

        private DataTable cachedTable = new();
        private int currentPage = 1;

        public NhanVienForm()
        {
            Text = "Quản lý nhân viên";
            BackColor = Color.FromArgb(250, 248, 244);
            Padding = new Padding(18);

            var title = new Label
            {
                Text = "Quản lý nhân viên",
                Dock = DockStyle.Top,
                Height = 42,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(58, 46, 37)
            };

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                BackColor = Color.White,
                Padding = new Padding(12)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 176));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            var inputLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 4,
                Padding = new Padding(0, 4, 0, 8)
            };
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            txtMaNV = CreateTextBox();
            txtTenNV = CreateTextBox();
            cboGioiTinh = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cboGioiTinh.Items.AddRange(new[] { "Nam", "Nữ" });
            cboGioiTinh.SelectedIndex = 0;
            dtpNgaySinh = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short };
            txtSTK = CreateTextBox();
            txtSDT = CreateTextBox();
            txtSearch = CreateTextBox();

            AddInput(inputLayout, "Mã NV", txtMaNV, 0, 0);
            AddInput(inputLayout, "Tên NV", txtTenNV, 0, 2);
            AddInput(inputLayout, "Giới tính", cboGioiTinh, 0, 4);
            AddInput(inputLayout, "Ngày sinh", dtpNgaySinh, 1, 0);
            AddInput(inputLayout, "STK", txtSTK, 1, 2);
            AddInput(inputLayout, "SĐT", txtSDT, 1, 4);
            AddInput(inputLayout, "Tìm kiếm", txtSearch, 2, 0);

            var actionPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 2, 0, 0)
            };
            actionPanel.Controls.Add(CreateButton("Tìm kiếm", Search, Color.FromArgb(58, 96, 130)));
            actionPanel.Controls.Add(CreateButton("Làm mới", RefreshData, Color.FromArgb(58, 96, 130)));
            actionPanel.Controls.Add(CreateButton("Thêm", AddNV, Color.FromArgb(44, 76, 52)));
            actionPanel.Controls.Add(CreateButton("Sửa", UpdateNV, Color.FromArgb(210, 130, 42)));
            actionPanel.Controls.Add(CreateButton("Xóa", DeleteNV, Color.FromArgb(180, 54, 54)));
            inputLayout.Controls.Add(actionPanel, 2, 3);
            inputLayout.SetColumnSpan(actionPanel, 4);

            dgvNhanVien = new DataGridView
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
            dgvNhanVien.CellClick += DgvNhanVien_CellClick;

            var pagination = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 6, 0, 0)
            };
            pagination.Controls.Add(new Label { Text = "Số dòng/trang", Width = 96, Height = 28, TextAlign = ContentAlignment.MiddleLeft });
            nudPageSize = new NumericUpDown
            {
                Width = 72,
                Minimum = 1,
                Maximum = PaginationHelper.MaxPageSize,
                Value = PaginationHelper.DefaultPageSize
            };
            nudPageSize.ValueChanged += (_, _) => { currentPage = 1; ApplyPage(); };
            pagination.Controls.Add(nudPageSize);
            pagination.Controls.Add(CreateButton("Trước", PreviousPage, Color.FromArgb(90, 90, 90), 84));
            pagination.Controls.Add(CreateButton("Sau", NextPage, Color.FromArgb(90, 90, 90), 84));
            lblPageInfo = new Label { Width = 300, Height = 28, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            pagination.Controls.Add(lblPageInfo);

            root.Controls.Add(inputLayout, 0, 0);
            root.Controls.Add(dgvNhanVien, 0, 1);
            root.Controls.Add(pagination, 0, 2);

            Controls.Add(root);
            Controls.Add(title);
            Load += NhanVienForm_Load;
        }

        private void NhanVienForm_Load(object? sender, EventArgs e) => LoadData();

        private void LoadData()
        {
            cachedTable = _service.GetAllDecrypted();
            ApplyPage();
        }

        private void ApplyPage()
        {
            var table = GetFilteredTable();
            var pageSize = PaginationHelper.NormalizePageSize(nudPageSize.Value);
            var totalPages = PaginationHelper.GetTotalPages(table.Rows.Count, pageSize);
            if (currentPage > totalPages)
                currentPage = totalPages;

            dgvNhanVien.DataSource = PaginationHelper.Slice(table, currentPage, pageSize);
            lblPageInfo.Text = $"Trang {currentPage}/{totalPages} - {table.Rows.Count} dòng";
        }

        private DataTable GetFilteredTable()
        {
            var keyword = EscapeFilter(txtSearch.Text.Trim());
            if (string.IsNullOrEmpty(keyword))
                return cachedTable;

            var rows = cachedTable.Select($"MaNV LIKE '%{keyword}%' OR TenNV LIKE '%{keyword}%' OR SDTNV LIKE '%{keyword}%'");
            return rows.Length > 0 ? rows.CopyToDataTable() : cachedTable.Clone();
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

        private void PreviousPage(object? sender, EventArgs e)
        {
            if (currentPage <= 1)
                return;

            currentPage--;
            ApplyPage();
        }

        private void NextPage(object? sender, EventArgs e)
        {
            var pageSize = PaginationHelper.NormalizePageSize(nudPageSize.Value);
            var totalPages = PaginationHelper.GetTotalPages(GetFilteredTable().Rows.Count, pageSize);
            if (currentPage >= totalPages)
                return;

            currentPage++;
            ApplyPage();
        }

        private void AddNV(object? sender, EventArgs e)
        {
            if (!ValidateForm(out var nv)) return;
            if (!_service.Add(nv, out var thongBao))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }

            MessageHelper.ShowInfo("Thêm nhân viên thành công.");
            LoadData();
            ClearForm();
        }

        private void UpdateNV(object? sender, EventArgs e)
        {
            if (!ValidateForm(out var nv)) return;
            if (!_service.Update(nv, out var thongBao))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }

            MessageHelper.ShowInfo("Cập nhật nhân viên thành công.");
            LoadData();
            ClearForm();
        }

        private void DeleteNV(object? sender, EventArgs e)
        {
            var maNv = txtMaNV.Text.Trim();
            if (string.IsNullOrEmpty(maNv))
            {
                MessageHelper.ShowWarning("Vui lòng chọn nhân viên để xóa.");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (!_service.Delete(maNv, out var thongBao))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }

            MessageHelper.ShowInfo("Xóa nhân viên thành công.");
            LoadData();
            ClearForm();
        }

        private void DgvNhanVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvNhanVien.Rows[e.RowIndex];
            txtMaNV.Text = row.Cells["MaNV"].Value?.ToString() ?? string.Empty;
            txtTenNV.Text = row.Cells["TenNV"].Value?.ToString() ?? string.Empty;
            cboGioiTinh.SelectedItem = row.Cells["GioiTinh"].Value?.ToString() ?? "Nam";
            dtpNgaySinh.Value = DateTime.TryParse(row.Cells["NgaySinhNV"].Value?.ToString(), out var date) ? date : DateTime.Now;
            txtSTK.Text = row.Cells["STK"].Value?.ToString() ?? string.Empty;
            txtSDT.Text = row.Cells["SDTNV"].Value?.ToString() ?? string.Empty;
        }

        private bool ValidateForm(out NhanVien nv)
        {
            nv = new NhanVien();
            var maNv = txtMaNV.Text.Trim();
            var tenNv = txtTenNV.Text.Trim();
            var gioiTinh = cboGioiTinh.SelectedItem?.ToString() ?? string.Empty;
            var ngaySinh = dtpNgaySinh.Value.Date;
            var stk = txtSTK.Text.Trim();
            var sdt = txtSDT.Text.Trim();

            if (string.IsNullOrEmpty(maNv) || string.IsNullOrEmpty(tenNv))
            {
                MessageHelper.ShowWarning("Mã và tên nhân viên không được để trống.");
                return false;
            }

            if (!ValidationHelper.IsGenderValid(gioiTinh))
            {
                MessageHelper.ShowWarning("Giới tính phải là Nam hoặc Nữ.");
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

            nv.MaNV = maNv;
            nv.TenNV = tenNv;
            nv.GioiTinh = gioiTinh;
            nv.NgaySinhNV = ngaySinh;
            nv.STK = stk;
            nv.SDTNV = sdt;
            return true;
        }

        private void ClearForm()
        {
            txtMaNV.Text = string.Empty;
            txtTenNV.Text = string.Empty;
            cboGioiTinh.SelectedIndex = 0;
            dtpNgaySinh.Value = DateTime.Now.AddYears(-20);
            txtSTK.Text = string.Empty;
            txtSDT.Text = string.Empty;
        }

        private static void AddInput(TableLayoutPanel panel, string label, Control input, int row, int col)
        {
            panel.Controls.Add(new Label
            {
                Text = label,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            }, col, row);
            panel.Controls.Add(input, col + 1, row);
        }

        private static TextBox CreateTextBox()
        {
            return new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F) };
        }

        private static Button CreateButton(string text, EventHandler onClick, Color color, int width = 104)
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
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 8, 0)
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += onClick;
            return button;
        }

        private static string EscapeFilter(string value)
        {
            return value.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
        }
    }
}
