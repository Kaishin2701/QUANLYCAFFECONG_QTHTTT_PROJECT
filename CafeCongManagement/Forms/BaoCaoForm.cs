using System;
using System.Drawing;
using System.Windows.Forms;
using CafeCongManagement.Helpers;
using CafeCongManagement.Services;

namespace CafeCongManagement.Forms
{
    public class BaoCaoForm : Form
    {
        private readonly BaoCaoService _service = new();
        private readonly DateTimePicker dtpFromDate;
        private readonly DateTimePicker dtpToDate;
        private readonly DataGridView dgvBaoCao;

        public BaoCaoForm()
        {
            Text = "Báo cáo doanh thu";
            BackColor = Color.White;
            Padding = new Padding(20);

            var lblTitle = new Label
            {
                Text = "Báo cáo doanh thu sản phẩm",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40
            };

            var panelInputs = new Panel { Dock = DockStyle.Top, Height = 100 };

            panelInputs.Controls.AddRange(new Control[]
            {
                CreateLabel("Từ ngày", 0, 0),
                dtpFromDate = new DateTimePicker { Left = 100, Top = 20, Width = 150, Format = System.Windows.Forms.DateTimePickerFormat.Short },
                CreateLabel("Đến ngày", 280, 0),
                dtpToDate = new DateTimePicker { Left = 380, Top = 20, Width = 150, Format = System.Windows.Forms.DateTimePickerFormat.Short },
                CreateButton("Thống kê", 580, 20, GetReport),
                CreateButton("Xuất Excel (Đề xuất)", 700, 20, ExportExcel),
            });

            dtpFromDate.Value = DateTime.Now.AddMonths(-1);
            dtpToDate.Value = DateTime.Now;

            dgvBaoCao = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
            };

            Controls.Add(dgvBaoCao);
            Controls.Add(panelInputs);
            Controls.Add(lblTitle);
            Load += BaoCaoForm_Load;
        }

        private void BaoCaoForm_Load(object? sender, EventArgs e)
        {
            GetReport(this, EventArgs.Empty);
        }

        private void GetReport(object? sender, EventArgs e)
        {
            var table = _service.GetDoanhThuTheoSanPham(dtpFromDate.Value, dtpToDate.Value, out var thongBao, out var isOk);
            if (!isOk)
            {
                MessageHelper.ShowWarning(thongBao);
            }
            dgvBaoCao.DataSource = table;
        }

        private void ExportExcel(object? sender, EventArgs e)
        {
            MessageHelper.ShowInfo("Chức năng xuất Excel đề xuất bổ sung (cần thêm thư viện EPPlus hoặc ClosedXML)");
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
    }
}
