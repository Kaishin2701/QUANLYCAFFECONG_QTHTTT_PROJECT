using System;
using System.Drawing;
using System.Windows.Forms;
using CafeCongManagement.DataAccess;
using CafeCongManagement.Helpers;

namespace CafeCongManagement.Forms
{
    public class LoginForm : Form
    {
        private readonly TextBox txtUserName;
        private readonly TextBox txtPassword;
        private readonly Label lblDbStatus;

        public string DisplayName { get; private set; } = "Quản trị viên";

        public LoginForm()
        {
            Text = "Đăng nhập - Cafe Cộng";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(460, 420);
            BackColor = Color.FromArgb(246, 241, 232);

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 118,
                BackColor = Color.FromArgb(44, 76, 52)
            };

            header.Controls.Add(new Label
            {
                Text = "Cafe Cộng",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 62,
                TextAlign = ContentAlignment.BottomCenter
            });

            header.Controls.Add(new Label
            {
                Text = "Hệ thống quản lý bán hàng",
                ForeColor = Color.FromArgb(235, 222, 197),
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Bottom,
                Height = 40,
                TextAlign = ContentAlignment.TopCenter
            });

            var body = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(42, 30, 42, 26)
            };

            body.Controls.Add(CreateLabel("Tài khoản", 0, 0));
            txtUserName = CreateTextBox(0, 26, false);
            txtUserName.Text = "admin";
            body.Controls.Add(txtUserName);

            body.Controls.Add(CreateLabel("Mật khẩu", 0, 78));
            txtPassword = CreateTextBox(0, 104, true);
            txtPassword.Text = "123456";
            body.Controls.Add(txtPassword);

            var btnLogin = CreateButton("Đăng nhập", 0, 164, Color.FromArgb(44, 76, 52));
            btnLogin.Click += Login;
            body.Controls.Add(btnLogin);

            var btnTestDb = CreateButton("Kiểm tra kết nối DB", 0, 214, Color.FromArgb(132, 88, 48));
            btnTestDb.Click += TestDatabase;
            body.Controls.Add(btnTestDb);

            lblDbStatus = new Label
            {
                Left = 0,
                Top = 266,
                Width = 376,
                Height = 42,
                ForeColor = Color.FromArgb(84, 84, 84),
                Font = new Font("Segoe UI", 9F),
                Text = "Tài khoản demo: admin / 123456"
            };
            body.Controls.Add(lblDbStatus);

            Controls.Add(body);
            Controls.Add(header);

            AcceptButton = btnLogin;
        }

        private static Label CreateLabel(string text, int left, int top)
        {
            return new Label
            {
                Text = text,
                Left = left,
                Top = top,
                Width = 376,
                Height = 22,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(58, 46, 37)
            };
        }

        private static TextBox CreateTextBox(int left, int top, bool password)
        {
            return new TextBox
            {
                Left = left,
                Top = top,
                Width = 376,
                Height = 32,
                Font = new Font("Segoe UI", 11F),
                UseSystemPasswordChar = password
            };
        }

        private static Button CreateButton(string text, int left, int top, Color backColor)
        {
            var button = new Button
            {
                Text = text,
                Left = left,
                Top = top,
                Width = 376,
                Height = 38,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private void Login(object? sender, EventArgs e)
        {
            var userName = txtUserName.Text.Trim();
            var password = txtPassword.Text;

            if ((userName == "admin" && password == "123456") ||
                (userName == "manager" && password == "cafecong"))
            {
                DisplayName = userName == "admin" ? "Quản trị viên" : "Quản lý";
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            MessageHelper.ShowWarning("Tài khoản hoặc mật khẩu không đúng.");
        }

        private void TestDatabase(object? sender, EventArgs e)
        {
            if (DatabaseConnection.TestConnection(out var errorMessage))
            {
                lblDbStatus.Text = "Kết nối database QLY_CONGCAFFE thành công.";
                lblDbStatus.ForeColor = Color.FromArgb(44, 110, 65);
                return;
            }

            lblDbStatus.Text = errorMessage;
            lblDbStatus.ForeColor = Color.FromArgb(170, 45, 45);
        }
    }
}
