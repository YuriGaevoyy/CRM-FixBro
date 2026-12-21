using System;
using System.Drawing;
using System.Windows.Forms;
using CRM_FixBro.Database;
using CRM_FixBro.Helpers;
using CRM_FixBro.Models;

namespace CRM_FixBro.Forms
{
    public class LoginForm : Form
    {
        private TextBox _txtLogin;
        private TextBox _txtPassword;

        public LoginForm()
        {
            InitializeUi();
            DatabaseHelper.Initialize();
        }

        private void InitializeUi()
        {
            Text = "CRM FixBro — Авторизация";
            Size = new Size(480, 360); // уменьшили высоту, т.к. убрали подсказку
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Theme.ContentBg;
            Font = Theme.NormalFont;
            KeyPreview = true;
            KeyboardNavigation.Enable(this);

            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(40, 30, 40, 30)
            };

            var title = new Label
            {
                Text = "CRM FixBro",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Theme.Primary,
                AutoSize = true,
                Location = new Point(40, 20)
            };
            var subtitle = new Label
            {
                Text = "Выездной компьютерный сервис",
                Font = Theme.NormalFont,
                ForeColor = Theme.TextDark,
                AutoSize = true,
                Location = new Point(40, 60)
            };

            var lblLogin = new Label { Text = "Логин:", Location = new Point(40, 110), AutoSize = true };
            _txtLogin = new TextBox { Location = new Point(40, 135), Width = 380, TabIndex = 0 };
            Theme.StyleTextBox(_txtLogin);

            var lblPass = new Label { Text = "Пароль:", Location = new Point(40, 175), AutoSize = true };
            _txtPassword = new TextBox
            {
                Location = new Point(40, 200),
                Width = 380,
                UseSystemPasswordChar = true,
                TabIndex = 1
            };
            Theme.StyleTextBox(_txtPassword);

            var btnLogin = UIHelper.CreateButton("Войти", true, 180);
            btnLogin.Location = new Point(40, 260);
            btnLogin.TabIndex = 2;
            btnLogin.Click += BtnLogin_Click;

            var btnRegister = UIHelper.CreateButton("Регистрация", false, 180);
            btnRegister.Location = new Point(240, 260);
            btnRegister.TabIndex = 3;
            btnRegister.Click += (s, e) =>
            {
                Hide();
                using (var reg = new RegisterForm())
                {
                    reg.ShowDialog();
                }
                Show();
                _txtLogin.Clear();
                _txtPassword.Clear();
                _txtLogin.Focus();
            };

            panel.Controls.AddRange(new Control[] { title, subtitle, lblLogin, _txtLogin, lblPass, _txtPassword, btnLogin, btnRegister });
            Controls.Add(panel);

            AcceptButton = btnLogin;
            _txtLogin.Focus();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            var login = _txtLogin.Text.Trim();
            var pass = _txtPassword.Text;
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pass))
            {
                UIHelper.ShowError("Введите логин и пароль.");
                return;
            }

            User user = DatabaseHelper.Authenticate(login, pass);
            if (user == null)
            {
                UIHelper.ShowError("Неверный логин или пароль.");
                return;
            }

            Hide();
            Form mainForm = user.Role == "admin"
                ? (Form)new AdminMainForm(user)
                : new ClientMainForm(user);

            mainForm.FormClosed += (s, ev) =>
            {
                Show();
                _txtLogin.Clear();
                _txtPassword.Clear();
                _txtLogin.Focus();
            };
            mainForm.Show();
        }
    }
}