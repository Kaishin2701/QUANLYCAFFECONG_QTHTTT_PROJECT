using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CafeCongManagement.Helpers;
using CafeCongManagement.Models;
using CafeCongManagement.Services;

namespace CafeCongManagement.Forms
{
    public class LoaiSanPhamForm : Form
    {
        private readonly LoaiSanPhamService _service = new();
        private readonly DataGridView dgvLoai;
        private readonly TextBox txtMaLSP;
        private readonly TextBox txtTenLSP;
        private readonly TextBox txtSearch;
        private readonly NumericUpDown nudPageSize;
        private readonly Label lblPageInfo;
        private int currentPage = 1;
        private int totalRows;

        public LoaiSanPhamForm()
        {
            Text = "Quản lý loại sản phẩm";
            BackColor = Color.White;
            Padding = new Padding(20);

            var lblTitle = new Label
            {
                Text = "Quản lý loại sản phẩm",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40
            };

            var panelInputs = new Panel
            {
                Dock = DockStyle.Top,
                Height = 160
            };

            panelInputs.Controls.AddRange(new Control[]
            {
                CreateLabel("Mã LSP", 0, 0),
                txtMaLSP = CreateTextBox(100, 0),
                CreateLabel("Tên LSP", 0, 40),
                txtTenLSP = CreateTextBox(100, 40),
                CreateLabel("Tìm kiếm", 340, 0),
                txtSearch = CreateTextBox(420, 0, 200),
                CreateButton("Tìm kiếm", 340, 80, Search),
                CreateButton("Làm mới", 460, 80, RefreshData),
                CreateButton("Thêm", 340, 120, AddLoai, Color.FromArgb(30, 115, 190)),
                CreateButton("Sửa", 460, 120, UpdateLoai, Color.FromArgb(255, 140, 0)),
                CreateButton("Xóa", 580, 120, DeleteLoai, Color.FromArgb(200, 40, 40)),
            });

            dgvLoai = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
            };
            dgvLoai.CellClick += DgvLoai_CellClick;
            var paginationPanel = CreatePaginationPanel(out nudPageSize, out lblPageInfo, PreviousPage, NextPage);

            Controls.Add(dgvLoai);
            Controls.Add(paginationPanel);
            Controls.Add(panelInputs);
            Controls.Add(lblTitle);
            Load += LoaiSanPhamForm_Load;
        }

        private void LoaiSanPhamForm_Load(object? sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            var pageSize = PaginationHelper.NormalizePageSize(nudPageSize.Value);
            dgvLoai.DataSource = _service.SearchPaged(txtSearch.Text.Trim(), currentPage, pageSize, out totalRows);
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

        private void AddLoai(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaLSP.Text.Trim()) || string.IsNullOrEmpty(txtTenLSP.Text.Trim()))
            {
                MessageHelper.ShowWarning("Mã loại và tên loại không được để trống.");
                return;
            }

            var loai = new LoaiSanPham { MaLSP = txtMaLSP.Text.Trim(), TenLSP = txtTenLSP.Text.Trim() };
            if (!_service.Add(loai, out var thongBao))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }

            MessageHelper.ShowInfo("Thêm loại sản phẩm thành công.");
            LoadData();
            ClearForm();
        }

        private void UpdateLoai(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaLSP.Text.Trim()) || string.IsNullOrEmpty(txtTenLSP.Text.Trim()))
            {
                MessageHelper.ShowWarning("Mã loại và tên loại không được để trống.");
                return;
            }

            var loai = new LoaiSanPham { MaLSP = txtMaLSP.Text.Trim(), TenLSP = txtTenLSP.Text.Trim() };
            if (!_service.Update(loai, out var thongBao))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }

            MessageHelper.ShowInfo("Cập nhật loại sản phẩm thành công.");
            LoadData();
            ClearForm();
        }

        private void DeleteLoai(object? sender, EventArgs e)
        {
            var maLsp = txtMaLSP.Text.Trim();
            if (string.IsNullOrEmpty(maLsp))
            {
                MessageHelper.ShowWarning("Vui lòng chọn loại sản phẩm để xóa.");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa loại sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (!_service.Delete(maLsp, out var thongBao))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }

            MessageHelper.ShowInfo("Xóa loại sản phẩm thành công.");
            LoadData();
            ClearForm();
        }

        private void DgvLoai_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvLoai.Rows[e.RowIndex];
            txtMaLSP.Text = row.Cells["MaLSP"].Value?.ToString() ?? string.Empty;
            txtTenLSP.Text = row.Cells["TenLSP"].Value?.ToString() ?? string.Empty;
        }

        private void ClearForm()
        {
            txtMaLSP.Text = string.Empty;
            txtTenLSP.Text = string.Empty;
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
