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
    public class HoaDonNhapForm : Form
    {
        private readonly HoaDonNhapService _receiptService = new();
        private readonly NguyenVatLieuService _materialService = new();
        private readonly NhanVienService _employeeService = new();
        private readonly NhaCungCapService _supplierService = new();

        private readonly ComboBox cboNhanVien;
        private readonly ComboBox cboNhaCungCap;
        private readonly ComboBox cboThanhToan;
        private readonly DateTimePicker dtpNgayLap;
        private readonly NumericUpDown nudVat;
        private readonly NumericUpDown nudSoLuong;
        private readonly NumericUpDown nudDonGia;
        private readonly DateTimePicker dtpHsd;
        private readonly DataGridView dgvMaterials;
        private readonly DataGridView dgvDetails;
        private readonly Label lblCurrentReceipt;
        private readonly Label lblTotal;

        private string currentReceipt = string.Empty;

        public HoaDonNhapForm()
        {
            Text = "Hóa đơn nhập";
            BackColor = Color.FromArgb(250, 248, 244);
            Padding = new Padding(18);

            var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43));
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57));

            dgvMaterials = CreateGrid();
            dgvMaterials.CellClick += SelectMaterial;
            var materialPanel = CreateSection("Nguyên vật liệu", dgvMaterials);
            var materialActions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 82, FlowDirection = FlowDirection.LeftToRight };
            materialActions.Controls.Add(new Label { Text = "SL", Width = 28, Height = 30, TextAlign = ContentAlignment.MiddleLeft });
            nudSoLuong = new NumericUpDown { Width = 70, Minimum = 1, Maximum = 999999, Value = 1 };
            materialActions.Controls.Add(nudSoLuong);
            materialActions.Controls.Add(new Label { Text = "Đơn giá", Width = 58, Height = 30, TextAlign = ContentAlignment.MiddleLeft });
            nudDonGia = new NumericUpDown { Width = 110, Minimum = 0, Maximum = 999999999, Increment = 1000, DecimalPlaces = 0 };
            materialActions.Controls.Add(nudDonGia);
            materialActions.Controls.Add(new Label { Text = "HSD", Width = 38, Height = 30, TextAlign = ContentAlignment.MiddleLeft });
            dtpHsd = new DateTimePicker { Width = 126, Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddMonths(6) };
            materialActions.Controls.Add(dtpHsd);
            materialActions.Controls.Add(CreateButton("Thêm NVL", AddItem, Color.FromArgb(44, 76, 52), 110));
            materialPanel.Controls.Add(materialActions);
            main.Controls.Add(materialPanel, 0, 0);

            var rightPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10), BackColor = Color.White };
            lblCurrentReceipt = new Label
            {
                Text = "Chưa tạo phiếu nhập",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 76, 52)
            };

            var inputPanel = new TableLayoutPanel { Dock = DockStyle.Top, Height = 164, ColumnCount = 4, RowCount = 4 };
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            cboNhanVien = CreateCombo();
            cboNhaCungCap = CreateCombo();
            cboThanhToan = CreateCombo();
            cboThanhToan.Items.AddRange(new object[] { "TM", "CK" });
            cboThanhToan.SelectedIndex = 0;
            dtpNgayLap = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short };
            nudVat = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0, Maximum = 1, DecimalPlaces = 2, Increment = 0.01M, Value = 0.10M };

            AddInput(inputPanel, "Nhân viên", cboNhanVien, 0, 0);
            AddInput(inputPanel, "NCC", cboNhaCungCap, 0, 2);
            AddInput(inputPanel, "Ngày lập", dtpNgayLap, 1, 0);
            AddInput(inputPanel, "Thanh toán", cboThanhToan, 1, 2);
            AddInput(inputPanel, "VAT", nudVat, 2, 0);
            inputPanel.Controls.Add(CreateButton("Tạo phiếu nhập", CreateReceipt, Color.FromArgb(132, 88, 48), 140), 3, 2);

            dgvDetails = CreateGrid();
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
            bottomActions.Controls.Add(CreateButton("Hủy phiếu", CancelReceipt, Color.FromArgb(180, 54, 54), 110));
            bottomActions.Controls.Add(CreateButton("Xóa dòng", RemoveItem, Color.FromArgb(210, 130, 42), 110));
            bottomActions.Controls.Add(CreateButton("Làm mới", RefreshAll, Color.FromArgb(58, 96, 130), 110));

            rightPanel.Controls.Add(dgvDetails);
            rightPanel.Controls.Add(bottomActions);
            rightPanel.Controls.Add(lblTotal);
            rightPanel.Controls.Add(inputPanel);
            rightPanel.Controls.Add(lblCurrentReceipt);
            main.Controls.Add(rightPanel, 1, 0);

            Controls.Add(main);
            Controls.Add(CreateTitle());
            Load += HoaDonNhapForm_Load;
        }

        private Label CreateTitle()
        {
            return new Label
            {
                Text = "Hóa đơn nhập hàng",
                Dock = DockStyle.Top,
                Height = 42,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(58, 46, 37)
            };
        }

        private void HoaDonNhapForm_Load(object? sender, EventArgs e) => LoadAll();

        private void LoadAll()
        {
            dgvMaterials.DataSource = _materialService.SearchPaged(string.Empty, 1, PaginationHelper.MaxPageSize, out _);
            cboNhanVien.DataSource = DbHelper.ExecuteSelectCommand("SELECT MaNV, TenNV FROM NHANVIEN ORDER BY MaNV OFFSET 0 ROWS FETCH NEXT 100 ROWS ONLY");
            cboNhanVien.DisplayMember = "TenNV";
            cboNhanVien.ValueMember = "MaNV";
            cboNhaCungCap.DataSource = DbHelper.ExecuteSelectCommand("SELECT MaNCC, TenNCC FROM NCC ORDER BY MaNCC OFFSET 0 ROWS FETCH NEXT 100 ROWS ONLY");
            cboNhaCungCap.DisplayMember = "TenNCC";
            cboNhaCungCap.ValueMember = "MaNCC";
            LoadDetails();
        }

        private void CreateReceipt(object? sender, EventArgs e)
        {
            var receipt = new HoaDonNhap
            {
                MaNV = GetSelectedValue(cboNhanVien),
                MaNCC = GetSelectedValue(cboNhaCungCap),
                NgayLap = dtpNgayLap.Value,
                PTThanhToan = cboThanhToan.Text,
                ThueVAT = nudVat.Value
            };

            if (string.IsNullOrWhiteSpace(receipt.MaNV) || string.IsNullOrWhiteSpace(receipt.MaNCC))
            {
                MessageHelper.ShowWarning("Vui lòng chọn nhân viên và nhà cung cấp.");
                return;
            }

            if (_receiptService.CreateReceipt(receipt, out var maHdOut, out var thongBao))
            {
                currentReceipt = maHdOut.Trim();
                lblCurrentReceipt.Text = "Phiếu nhập hiện tại: " + currentReceipt;
                MessageHelper.ShowInfo(thongBao);
                LoadDetails();
                return;
            }

            MessageHelper.ShowError(thongBao);
        }

        private void AddItem(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(currentReceipt))
            {
                MessageHelper.ShowWarning("Vui lòng tạo phiếu nhập trước.");
                return;
            }

            if (dgvMaterials.CurrentRow == null)
            {
                MessageHelper.ShowWarning("Vui lòng chọn nguyên vật liệu.");
                return;
            }

            var item = new ChiTietHoaDonNhap
            {
                MaHD_NH = currentReceipt,
                MaNVL = GetCell(dgvMaterials.CurrentRow, "MaNVL"),
                SoLuong = (int)nudSoLuong.Value,
                DonGiaNVL = nudDonGia.Value,
                HSD = dtpHsd.Value
            };

            if (_receiptService.AddItem(item, out var thongBao))
            {
                MessageHelper.ShowInfo(thongBao);
                LoadDetails();
                return;
            }

            MessageHelper.ShowError(thongBao);
        }

        private void RemoveItem(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(currentReceipt) || dgvDetails.CurrentRow == null)
            {
                MessageHelper.ShowWarning("Vui lòng chọn dòng chi tiết.");
                return;
            }

            var maNvl = GetCell(dgvDetails.CurrentRow, "MaNVL");
            if (_receiptService.RemoveItem(currentReceipt, maNvl, out var thongBao))
            {
                MessageHelper.ShowInfo(thongBao);
                LoadDetails();
                return;
            }

            MessageHelper.ShowError(thongBao);
        }

        private void CancelReceipt(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(currentReceipt))
            {
                MessageHelper.ShowWarning("Chưa có phiếu nhập để hủy.");
                return;
            }

            if (MessageBox.Show("Hủy phiếu nhập hiện tại?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (_receiptService.CancelReceipt(currentReceipt, out var thongBao))
            {
                currentReceipt = string.Empty;
                lblCurrentReceipt.Text = "Chưa tạo phiếu nhập";
                MessageHelper.ShowInfo(thongBao);
                LoadDetails();
                return;
            }

            MessageHelper.ShowError(thongBao);
        }

        private void RefreshAll(object? sender, EventArgs e) => LoadAll();

        private void LoadDetails()
        {
            if (string.IsNullOrWhiteSpace(currentReceipt))
            {
                dgvDetails.DataSource = null;
                lblTotal.Text = "Tổng tiền: 0 đ";
                return;
            }

            var table = _receiptService.GetReceiptDetails(currentReceipt);
            dgvDetails.DataSource = table;
            decimal total = 0;
            foreach (DataRow row in table.Rows)
            {
                if (decimal.TryParse(row["ThanhTien"]?.ToString(), out var value))
                    total += value;
            }
            lblTotal.Text = "Tổng tiền: " + FormatHelper.ToVnd(total);
        }

        private void SelectMaterial(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                dgvMaterials.Rows[e.RowIndex].Selected = true;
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

        private static void AddInput(TableLayoutPanel panel, string label, Control input, int row, int col)
        {
            panel.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, col, row);
            panel.Controls.Add(input, col + 1, row);
        }

        private static string GetSelectedValue(ComboBox combo)
        {
            return combo.SelectedValue?.ToString()?.Trim() ?? string.Empty;
        }

        private static string GetCell(DataGridViewRow row, string name)
        {
            return row.Cells[name].Value?.ToString()?.Trim() ?? string.Empty;
        }
    }
}
