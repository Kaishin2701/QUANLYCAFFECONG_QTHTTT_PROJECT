using System;
using System.Drawing;
using System.Windows.Forms;
using CafeCongManagement.Helpers;
using CafeCongManagement.Services;

namespace CafeCongManagement.Forms
{
    public class BanForm : Form
    {
        private readonly BanService _service = new();
        private readonly DataGridView dgvBan;
        private readonly TextBox txtSearch;
        private readonly ComboBox cboKhuVuc;
        private readonly ComboBox cboTrangThai;
        private readonly NumericUpDown nudPageSize;
        private readonly Label lblPageInfo;
        private int currentPage = 1;
        private int totalRows;

        public BanForm()
        {
            Text = "Quản lý bàn";
            BackColor = Color.White;
            Padding = new Padding(20);

            var lblTitle = new Label
            {
                Text = "Quản lý bàn",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40
            };

            var panelInputs = new Panel { Dock = DockStyle.Top, Height = 120 };

            panelInputs.Controls.AddRange(new Control[]
            {
                CreateLabel("Tìm kiếm", 0, 0),
                txtSearch = CreateTextBox(100, 0, 200),
                CreateLabel("Khu vực", 0, 40),
                cboKhuVuc = new ComboBox { Left = 100, Top = 60, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList },
                CreateLabel("Trạng thái", 320, 0),
                cboTrangThai = new ComboBox { Left = 420, Top = 20, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList },
                CreateButton("Tìm kiếm", 0, 40, Search),
                CreateButton("Làm mới", 120, 40, RefreshData),
            });

            cboKhuVuc.Items.AddRange(new object[] { "-- Tất cả --", "Ngoài sân", "Tầng 1", "Tầng 2" });
            cboKhuVuc.SelectedIndex = 0;

            cboTrangThai.Items.AddRange(new object[] { "-- Tất cả --", "Trống", "Có khách", "Đã đặt" });
            cboTrangThai.SelectedIndex = 0;

            dgvBan = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
            };
            var paginationPanel = CreatePaginationPanel(out nudPageSize, out lblPageInfo, PreviousPage, NextPage);

            Controls.Add(dgvBan);
            Controls.Add(paginationPanel);
            Controls.Add(panelInputs);
            Controls.Add(lblTitle);
            Load += BanForm_Load;
        }

        private void BanForm_Load(object? sender, EventArgs e) => LoadData();

        private void LoadData()
        {
            var pageSize = PaginationHelper.NormalizePageSize(nudPageSize.Value);
            dgvBan.DataSource = _service.SearchPaged(txtSearch.Text.Trim(), GetKhuVuc(), GetTrangThai(), currentPage, pageSize, out totalRows);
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
            cboKhuVuc.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;
            currentPage = 1;
            LoadData();
        }

        private string GetKhuVuc() => cboKhuVuc.SelectedIndex > 0 ? cboKhuVuc.SelectedItem?.ToString() ?? string.Empty : string.Empty;

        private string GetTrangThai() => cboTrangThai.SelectedIndex > 0 ? cboTrangThai.SelectedItem?.ToString() ?? string.Empty : string.Empty;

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

        private Button CreateButton(string text, int left, int top, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = text,
                Left = left,
                Top = top,
                Width = 100,
                Height = 30,
                BackColor = Color.FromArgb(30, 115, 190),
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
            panel.Controls.Add(CreateButton("Trước", 188, 7, previous));
            panel.Controls.Add(CreateButton("Sau", 296, 7, next));
            pageInfo = new Label { Left = 414, Top = 11, Width = 260, Height = 24, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            panel.Controls.Add(pageInfo);
            return panel;
        }
    }
}
