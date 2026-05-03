using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CafeCongManagement.Helpers;
using CafeCongManagement.Models;
using CafeCongManagement.Services;

namespace CafeCongManagement.Forms
{
    public class SanPhamForm : Form
    {
        private readonly SanPhamService _service = new();
        private readonly LoaiSanPhamService _loaiService = new();
        private readonly DataGridView dgvSanPham;
        private readonly ComboBox cboLoai;
        private readonly TextBox txtMaSP;
        private readonly TextBox txtTenSP;
        private readonly TextBox txtGiaSP;
        private readonly TextBox txtSearch;
        private readonly ComboBox cboFilterLoai;
        private readonly NumericUpDown nudPageSize;
        private readonly Label lblPageInfo;
        private int currentPage = 1;
        private int totalRows;

        public SanPhamForm()
        {
            Text = "Quản lý sản phẩm";
            BackColor = Color.White;
            Padding = new Padding(20);

            var lblTitle = new Label
            {
                Text = "Quản lý sản phẩm",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40
            };

            dgvSanPham = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
            };
            dgvSanPham.CellClick += DgvSanPham_CellClick;
            var paginationPanel = CreatePaginationPanel(out nudPageSize, out lblPageInfo, PreviousPage, NextPage);

            var panelInputs = new Panel
            {
                Dock = DockStyle.Top,
                Height = 180
            };

            panelInputs.Controls.AddRange(new Control[]
            {
                CreateLabel("Mã SP", 0, 0),
                txtMaSP = CreateTextBox(100, 0),
                CreateLabel("Tên SP", 0, 40),
                txtTenSP = CreateTextBox(100, 40),
                CreateLabel("Loại SP", 0, 80),
                cboLoai = new ComboBox { Left = 100, Top = 80, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList },
                CreateLabel("Giá bán", 0, 120),
                txtGiaSP = CreateTextBox(100, 120),
                CreateLabel("Tìm kiếm", 340, 0),
                txtSearch = CreateTextBox(420, 0, 200),
                CreateLabel("Lọc loại", 340, 40),
                cboFilterLoai = new ComboBox { Left = 420, Top = 40, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList },
                CreateButton("Tìm kiếm", 340, 80, Search),
                CreateButton("Làm mới", 460, 80, RefreshData),
                CreateButton("Thêm", 340, 120, AddProduct, Color.FromArgb(30, 115, 190)),
                CreateButton("Sửa", 460, 120, UpdateProduct, Color.FromArgb(255, 140, 0)),
                CreateButton("Xóa", 580, 120, DeleteProduct, Color.FromArgb(200, 40, 40)),
            });

            Controls.Add(dgvSanPham);
            Controls.Add(paginationPanel);
            Controls.Add(panelInputs);
            Controls.Add(lblTitle);

            Load += SanPhamForm_Load;
        }

        private void SanPhamForm_Load(object? sender, EventArgs e)
        {
            LoadLoaiSanPham();
            LoadData();
        }

        private void LoadLoaiSanPham()
        {
            var data = _loaiService.GetAll();
            var table = data.Copy();
            var itemAll = table.NewRow();
            itemAll["MaLSP"] = string.Empty;
            itemAll["TenLSP"] = "-- Tất cả --";
            table.Rows.InsertAt(itemAll, 0);
            cboFilterLoai.DataSource = table;
            cboFilterLoai.DisplayMember = "TenLSP";
            cboFilterLoai.ValueMember = "MaLSP";

            var comboLoai = data.Copy();
            var chooseRow = comboLoai.NewRow();
            chooseRow["MaLSP"] = string.Empty;
            chooseRow["TenLSP"] = "-- Chọn loại --";
            comboLoai.Rows.InsertAt(chooseRow, 0);
            cboLoai.DataSource = comboLoai;
            cboLoai.DisplayMember = "TenLSP";
            cboLoai.ValueMember = "MaLSP";
        }

        private void LoadData()
        {
            var keyword = txtSearch.Text.Trim();
            var maLsp = cboFilterLoai.SelectedValue?.ToString() ?? string.Empty;
            var pageSize = PaginationHelper.NormalizePageSize(nudPageSize.Value);
            dgvSanPham.DataSource = _service.SearchPaged(keyword, maLsp, currentPage, pageSize, out totalRows);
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
            cboFilterLoai.SelectedIndex = 0;
            currentPage = 1;
            LoadData();
        }

        private void PreviousPage(object? sender, EventArgs e)
        {
            if (currentPage <= 1)
                return;

            currentPage--;
            LoadData();
        }

        private void NextPage(object? sender, EventArgs e)
        {
            var pageSize = PaginationHelper.NormalizePageSize(nudPageSize.Value);
            if (currentPage >= PaginationHelper.GetTotalPages(totalRows, pageSize))
                return;

            currentPage++;
            LoadData();
        }

        private void UpdatePageInfo(int pageSize)
        {
            var totalPages = PaginationHelper.GetTotalPages(totalRows, pageSize);
            if (currentPage > totalPages)
                currentPage = totalPages;
            lblPageInfo.Text = $"Trang {currentPage}/{totalPages} - {totalRows} dòng";
        }

        private void AddProduct(object? sender, EventArgs e)
        {
            if (!ValidateForm(out var product))
                return;

            if (!_service.Add(product, out var thongBao, out var isOk))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }

            MessageHelper.ShowInfo(thongBao);
            if (isOk)
            {
                LoadData();
                ClearForm();
            }
        }

        private void UpdateProduct(object? sender, EventArgs e)
        {
            if (!ValidateForm(out var product))
                return;

            if (!_service.Update(product, out var thongBao, out var isOk))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }

            MessageHelper.ShowInfo(thongBao);
            if (isOk)
            {
                LoadData();
                ClearForm();
            }
        }

        private void DeleteProduct(object? sender, EventArgs e)
        {
            var maSp = txtMaSP.Text.Trim();
            if (string.IsNullOrEmpty(maSp))
            {
                MessageHelper.ShowWarning("Vui lòng chọn sản phẩm để xóa.");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (!_service.Delete(maSp, out var thongBao, out var isOk))
            {
                MessageHelper.ShowError(thongBao);
                return;
            }

            MessageHelper.ShowInfo(thongBao);
            if (isOk)
            {
                LoadData();
                ClearForm();
            }
        }

        private void DgvSanPham_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var row = dgvSanPham.Rows[e.RowIndex];
            txtMaSP.Text = row.Cells["MaSP"].Value?.ToString() ?? string.Empty;
            txtTenSP.Text = row.Cells["TenSP"].Value?.ToString() ?? string.Empty;
            txtGiaSP.Text = row.Cells["GiaSP"].Value?.ToString() ?? string.Empty;
            cboLoai.SelectedValue = row.Cells["MaLSP"].Value?.ToString() ?? string.Empty;
        }

        private bool ValidateForm(out SanPham product)
        {
            product = new SanPham();
            var maSp = txtMaSP.Text.Trim();
            var tenSp = txtTenSP.Text.Trim();
            var loai = cboLoai.SelectedValue?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(maSp) || string.IsNullOrEmpty(tenSp))
            {
                MessageHelper.ShowWarning("Mã và tên sản phẩm không được để trống.");
                return false;
            }

            if (!decimal.TryParse(txtGiaSP.Text.Trim(), out var gia) || !ValidationHelper.IsNonNegativeDecimal(gia))
            {
                MessageHelper.ShowWarning("Giá bán phải là số và không được âm.");
                return false;
            }

            if (string.IsNullOrEmpty(loai))
            {
                MessageHelper.ShowWarning("Vui lòng chọn loại sản phẩm.");
                return false;
            }

            product.MaSP = maSp;
            product.TenSP = tenSp;
            product.MaLSP = loai;
            product.GiaSP = gia;
            return true;
        }

        private void ClearForm()
        {
            txtMaSP.Text = string.Empty;
            txtTenSP.Text = string.Empty;
            txtGiaSP.Text = string.Empty;
            cboLoai.SelectedIndex = 0;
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
                Font = new Font("Segoe UI", 9F, FontStyle.Regular)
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
            pageSizeInput = new NumericUpDown
            {
                Left = 98,
                Top = 8,
                Width = 70,
                Minimum = 1,
                Maximum = PaginationHelper.MaxPageSize,
                Value = PaginationHelper.DefaultPageSize
            };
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
