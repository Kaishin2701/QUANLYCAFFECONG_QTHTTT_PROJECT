using System;
using System.Drawing;
using System.Windows.Forms;

namespace CafeCongManagement.Forms
{
    public class MainForm : Form
    {
        private readonly Panel sidebarPanel;
        private readonly Panel headerPanel;
        private readonly Panel contentPanel;

        public MainForm(string displayName = "Quản trị viên")
        {
            Text = "Hệ thống quản lý bán hàng Cafe Cộng";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1180, 720);
            BackColor = Color.FromArgb(246, 241, 232);

            sidebarPanel = new Panel
            {
                BackColor = Color.FromArgb(44, 76, 52),
                Dock = DockStyle.Left,
                Width = 238
            };

            headerPanel = new Panel
            {
                BackColor = Color.FromArgb(132, 88, 48),
                Dock = DockStyle.Top,
                Height = 72
            };

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(250, 248, 244),
                AutoScroll = true
            };

            var titleLabel = new Label
            {
                Text = $"Hệ thống quản lý bán hàng Cafe Cộng    |    {displayName}",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };
            headerPanel.Controls.Add(titleLabel);

            sidebarPanel.Controls.Add(new Label
            {
                Text = "Cafe Cộng",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 86
            });

            sidebarPanel.Controls.AddRange(new Control[]
            {
                CreateSidebarButton("Dashboard", 100, ShowDashboard),
                CreateSidebarButton("Sản phẩm", 146, ShowSanPham),
                CreateSidebarButton("Loại sản phẩm", 192, ShowLoaiSanPham),
                CreateSidebarButton("Khách hàng", 238, ShowKhachHang),
                CreateSidebarButton("Nhân viên", 284, ShowNhanVien),
                CreateSidebarButton("Nhà cung cấp", 330, ShowNhaCungCap),
                CreateSidebarButton("Nguyên vật liệu", 376, ShowNguyenVatLieu),
                CreateSidebarButton("Bàn", 422, ShowBan),
                CreateSidebarButton("Hóa đơn bán", 468, ShowHoaDonBan),
                CreateSidebarButton("Hóa đơn nhập", 514, ShowHoaDonNhap),
                CreateSidebarButton("Báo cáo", 560, ShowBaoCao)
            });

            Controls.Add(contentPanel);
            Controls.Add(headerPanel);
            Controls.Add(sidebarPanel);

            Load += MainForm_Load;
        }

        private Button CreateSidebarButton(string text, int top, EventHandler onClick)
        {
            var button = new Button
            {
                Text = text,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(44, 76, 52),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                FlatStyle = FlatStyle.Flat,
                Width = 218,
                Height = 38,
                Top = top,
                Left = 10,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(18, 0, 0, 0)
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(61, 98, 69);
            button.Click += onClick;
            return button;
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            ShowDashboard(this, EventArgs.Empty);
        }

        private void ShowDashboard(object? sender, EventArgs e) => ShowForm(new DashboardForm());
        private void ShowSanPham(object? sender, EventArgs e) => ShowForm(new SanPhamForm());
        private void ShowLoaiSanPham(object? sender, EventArgs e) => ShowForm(new LoaiSanPhamForm());
        private void ShowKhachHang(object? sender, EventArgs e) => ShowForm(new KhachHangForm());
        private void ShowNhanVien(object? sender, EventArgs e) => ShowForm(new NhanVienForm());
        private void ShowNhaCungCap(object? sender, EventArgs e) => ShowForm(new NhaCungCapForm());
        private void ShowNguyenVatLieu(object? sender, EventArgs e) => ShowForm(new NguyenVatLieuForm());
        private void ShowBan(object? sender, EventArgs e) => ShowForm(new BanForm());
        private void ShowHoaDonBan(object? sender, EventArgs e) => ShowForm(new HoaDonBanForm());
        private void ShowHoaDonNhap(object? sender, EventArgs e) => ShowForm(new HoaDonNhapForm());
        private void ShowBaoCao(object? sender, EventArgs e) => ShowForm(new BaoCaoForm());

        private void ShowForm(Form form)
        {
            contentPanel.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(form);
            form.Show();
        }
    }
}
