using System;
using System.Drawing;
using System.Windows.Forms;
using CafeCongManagement.Helpers;
using CafeCongManagement.Models;
using CafeCongManagement.Services;

namespace CafeCongManagement.Forms
{
    public class NguyenVatLieuForm : Form
    {
        private readonly NguyenVatLieuService _service = new();
        private readonly DataGridView dgvNVL;
        private readonly TextBox txtMaNVL;
        private readonly TextBox txtTenNVL;
        private readonly TextBox txtDVT;
        private readonly TextBox txtSearch;
        private readonly NumericUpDown nudPageSize;
        private readonly Label lblPageInfo;
        private int currentPage = 1;
        private int totalRows;

        public NguyenVatLieuForm()
        {
            Text = "Quản lý nguyên vật liệu";
            BackColor = Color.White;
            Padding = new Padding(20);

            var lblTitle = new Label
            {
                Text = "Quản lý nguyên vật liệu",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40
            };

            var panelInputs = new Panel { Dock = DockStyle.Top, Height = 180 };

            panelInputs.Controls.AddRange(new Control[]
            {
                CreateLabel("Mã NVL", 0, 0),
                txtMaNVL = CreateTextBox(100, 0),
                CreateLabel("Tên NVL", 0, 40),
                txtTenNVL = CreateTextBox(100, 40),
                CreateLabel("ĐVT", 0, 80),
                txtDVT = CreateTextBox(100, 80),
                CreateLabel("Tìm kiếm", 340, 0),
                txtSearch = CreateTextBox(420, 0, 200),
                CreateButton("Tìm kiếm", 340, 40, Search),
                CreateButton("Làm mới", 460, 40, RefreshData),
                CreateButton("Thêm", 340, 80, AddNVL, Color.FromArgb(30, 115, 190)),
                CreateButton("Sửa", 460, 80, UpdateNVL, Color.FromArgb(255, 140, 0)),
                CreateButton("Xóa", 580, 80, DeleteNVL, Color.FromArgb(200, 40, 40)),
            });

            dgvNVL = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
            };
            dgvNVL.CellClick += DgvNVL_CellClick;
            var paginationPanel = CreatePaginationPanel(out nudPageSize, out lblPageInfo, PreviousPage, NextPage);

            Controls.Add(dgvNVL);
            Controls.Add(paginationPanel);
            Controls.Add(panelInputs);
            Controls.Add(lblTitle);
            Load += NguyenVatLieuForm_Load;
        }

        private void NguyenVatLieuForm_Load(object? sender, EventArgs e) => LoadData();

        private void LoadData()
        {
            var pageSize = PaginationHelper.NormalizePageSize(nudPageSize.Value);
            dgvNVL.DataSource = _service.SearchPaged(txtSearch.Text.Trim(), currentPage, pageSize, out totalRows);
            UpdatePageInfo(pageSize);
        }

        private void Search(object? sender, EventArgs e)
        {
            currentPage = 1;
            LoadData();
        }

        private void RefreshData(object? sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            currentPage = 1;
            LoadData();
        }

        private void PreviousPage(object? sender, EventArgs e)
        {
            if (currentPage <= 1) return;
            currentPage--;
            LoadData();
        }

        private void NextPage(object? sender, EventArgs e)
        {
            var pageSize = PaginationHelper.NormalizePageSize(nudPageSize.Value);
            if (currentPage >= PaginationHelper.GetTotalPages(totalRows, pageSize)) return;
            currentPage++;
            LoadData();
        }

        private void UpdatePageInfo(int pageSize)
        {
            lblPageInfo.Text = $"Trang {currentPage}/{PaginationHelper.GetTotalPages(totalRows, pageSize)} - {totalRows} dòng";
        }

        private void AddNVL(object? sender, EventArgs e)
        {
            if (!ValidateForm(out var nvl)) return;
            if (!_service.Add(nvl, out var thongBao))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }
            MessageHelper.ShowInfo("Thêm nguyên vật liệu thành công.");
            LoadData();
            ClearForm();
        }

        private void UpdateNVL(object? sender, EventArgs e)
        {
            if (!ValidateForm(out var nvl)) return;
            if (!_service.Update(nvl, out var thongBao))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }
            MessageHelper.ShowInfo("Cập nhật nguyên vật liệu thành công.");
            LoadData();
            ClearForm();
        }

        private void DeleteNVL(object? sender, EventArgs e)
        {
            var maNvl = txtMaNVL.Text.Trim();
            if (string.IsNullOrEmpty(maNvl))
            {
                MessageHelper.ShowWarning("Vui lòng chọn nguyên vật liệu để xóa.");
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa nguyên vật liệu này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            if (!_service.Delete(maNvl, out var thongBao))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }
            MessageHelper.ShowInfo("Xóa nguyên vật liệu thành công.");
            LoadData();
            ClearForm();
        }

        private void DgvNVL_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvNVL.Rows[e.RowIndex];
            txtMaNVL.Text = row.Cells["MaNVL"].Value?.ToString() ?? string.Empty;
            txtTenNVL.Text = row.Cells["TenNVL"].Value?.ToString() ?? string.Empty;
            txtDVT.Text = row.Cells["DVT"].Value?.ToString() ?? string.Empty;
        }

        private bool ValidateForm(out NguyenVatLieu nvl)
        {
            nvl = new NguyenVatLieu();
            var ma = txtMaNVL.Text.Trim();
            var ten = txtTenNVL.Text.Trim();
            var dvt = txtDVT.Text.Trim();
            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(dvt))
            {
                MessageHelper.ShowWarning("Mã, tên và đơn vị tính không được để trống.");
                return false;
            }
            nvl.MaNVL = ma;
            nvl.TenNVL = ten;
            nvl.DVT = dvt;
            return true;
        }

        private void ClearForm()
        {
            txtMaNVL.Text = string.Empty;
            txtTenNVL.Text = string.Empty;
            txtDVT.Text = string.Empty;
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
            pageSizeInput.ValueChanged += (_, _) => { currentPage = 1; LoadData(); };
            panel.Controls.Add(pageSizeInput);
            panel.Controls.Add(CreateButton("Trước", 188, 7, previous, Color.FromArgb(90, 90, 90)));
            panel.Controls.Add(CreateButton("Sau", 296, 7, next, Color.FromArgb(90, 90, 90)));
            pageInfo = new Label { Left = 414, Top = 11, Width = 260, Height = 24, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            panel.Controls.Add(pageInfo);
            return panel;
        }
    }
}
