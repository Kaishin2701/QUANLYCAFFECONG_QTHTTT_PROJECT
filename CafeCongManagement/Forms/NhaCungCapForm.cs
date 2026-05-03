using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CafeCongManagement.Helpers;
using CafeCongManagement.Models;
using CafeCongManagement.Services;

namespace CafeCongManagement.Forms
{
    public class NhaCungCapForm : Form
    {
        private readonly NhaCungCapService _service = new();
        private readonly DataGridView dgvNCC;
        private readonly TextBox txtMaNCC;
        private readonly TextBox txtTenNCC;
        private readonly TextBox txtSDT;
        private readonly TextBox txtDiaChi;
        private readonly TextBox txtSearch;
        private readonly NumericUpDown nudPageSize;
        private readonly Label lblPageInfo;
        private DataTable cachedTable = new();
        private int currentPage = 1;

        public NhaCungCapForm()
        {
            Text = "Quản lý nhà cung cấp";
            BackColor = Color.White;
            Padding = new Padding(20);

            var lblTitle = new Label
            {
                Text = "Quản lý nhà cung cấp",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40
            };

            var panelInputs = new Panel { Dock = DockStyle.Top, Height = 200 };

            panelInputs.Controls.AddRange(new Control[]
            {
                CreateLabel("Mã NCC", 0, 0),
                txtMaNCC = CreateTextBox(100, 0),
                CreateLabel("Tên NCC", 0, 40),
                txtTenNCC = CreateTextBox(100, 40),
                CreateLabel("SĐT", 0, 80),
                txtSDT = CreateTextBox(100, 80),
                CreateLabel("Địa chỉ", 0, 120),
                txtDiaChi = CreateTextBox(100, 120, 520),
                CreateLabel("Tìm kiếm", 340, 0),
                txtSearch = CreateTextBox(420, 0, 200),
                CreateButton("Tìm kiếm", 340, 40, Search),
                CreateButton("Làm mới", 460, 40, RefreshData),
                CreateButton("Thêm", 340, 80, AddNCC, Color.FromArgb(30, 115, 190)),
                CreateButton("Sửa", 460, 80, UpdateNCC, Color.FromArgb(255, 140, 0)),
                CreateButton("Xóa", 580, 80, DeleteNCC, Color.FromArgb(200, 40, 40)),
            });

            dgvNCC = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
            };
            dgvNCC.CellClick += DgvNCC_CellClick;
            var paginationPanel = CreatePaginationPanel(out nudPageSize, out lblPageInfo, PreviousPage, NextPage);

            Controls.Add(dgvNCC);
            Controls.Add(paginationPanel);
            Controls.Add(panelInputs);
            Controls.Add(lblTitle);
            Load += NhaCungCapForm_Load;
        }

        private void NhaCungCapForm_Load(object? sender, EventArgs e) => LoadData();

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
            dgvNCC.DataSource = PaginationHelper.Slice(table, currentPage, pageSize);
            lblPageInfo.Text = $"Trang {currentPage}/{PaginationHelper.GetTotalPages(table.Rows.Count, pageSize)} - {table.Rows.Count} dòng";
        }

        private DataTable GetFilteredTable()
        {
            var keyword = EscapeFilter(txtSearch.Text.Trim());
            if (string.IsNullOrEmpty(keyword))
                return cachedTable;

            var rows = cachedTable.Select($"MaNCC LIKE '%{keyword}%' OR TenNCC LIKE '%{keyword}%' OR SDTNCC LIKE '%{keyword}%'");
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

        private void AddNCC(object? sender, EventArgs e)
        {
            if (!ValidateForm(out var ncc)) return;
            if (!_service.Add(ncc, out var thongBao))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }
            MessageHelper.ShowInfo("Thêm nhà cung cấp thành công.");
            LoadData();
            ClearForm();
        }

        private void UpdateNCC(object? sender, EventArgs e)
        {
            if (!ValidateForm(out var ncc)) return;
            if (!_service.Update(ncc, out var thongBao))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }
            MessageHelper.ShowInfo("Cập nhật nhà cung cấp thành công.");
            LoadData();
            ClearForm();
        }

        private void DeleteNCC(object? sender, EventArgs e)
        {
            var maNcc = txtMaNCC.Text.Trim();
            if (string.IsNullOrEmpty(maNcc))
            {
                MessageHelper.ShowWarning("Vui lòng chọn nhà cung cấp để xóa.");
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa nhà cung cấp này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            if (!_service.Delete(maNcc, out var thongBao))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }
            MessageHelper.ShowInfo("Xóa nhà cung cấp thành công.");
            LoadData();
            ClearForm();
        }

        private void DgvNCC_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvNCC.Rows[e.RowIndex];
            txtMaNCC.Text = row.Cells["MaNCC"].Value?.ToString() ?? string.Empty;
            txtTenNCC.Text = row.Cells["TenNCC"].Value?.ToString() ?? string.Empty;
            txtSDT.Text = row.Cells["SDTNCC"].Value?.ToString() ?? string.Empty;
            txtDiaChi.Text = row.Cells["DiaChiNCC"].Value?.ToString() ?? string.Empty;
        }

        private bool ValidateForm(out NhaCungCap ncc)
        {
            ncc = new NhaCungCap();
            var ma = txtMaNCC.Text.Trim();
            var ten = txtTenNCC.Text.Trim();
            var sdt = txtSDT.Text.Trim();
            var diaChi = txtDiaChi.Text.Trim();
            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
            {
                MessageHelper.ShowWarning("Mã và tên nhà cung cấp không được để trống.");
                return false;
            }
            if (!ValidationHelper.IsPhoneNumberValid(sdt))
            {
                MessageHelper.ShowWarning("Số điện thoại phải gồm 10 chữ số.");
                return false;
            }
            ncc.MaNCC = ma;
            ncc.TenNCC = ten;
            ncc.SDTNCC = sdt;
            ncc.DiaChiNCC = diaChi;
            return true;
        }

        private void ClearForm()
        {
            txtMaNCC.Text = string.Empty;
            txtTenNCC.Text = string.Empty;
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
