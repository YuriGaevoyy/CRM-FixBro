using System;
using System.Drawing;
using System.Windows.Forms;
using CRM_FixBro.Database;
using CRM_FixBro.Helpers;

namespace CRM_FixBro.Forms
{
    public class RegisterForm : Form
    {
        private TextBox _txtFio, _txtBirth, _txtLogin, _txtPassword, _txtPassword2;

        public RegisterForm()
        {
            Text = "CRM FixBro — Регистрация";
            Size = new Size(500, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Theme.ContentBg;
            Font = Theme.NormalFont;
            KeyPreview = true;
            KeyboardNavigation.Enable(this);

            var panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(30) };
            int y = 10;

            panel.Controls.Add(MakeLabel("Регистрация нового клиента", Theme.TitleFont, ref y, 30));
            y += 10;

            panel.Controls.Add(MakeLabel("ФИО:", Theme.NormalFont, ref y, 30));
            _txtFio = MakeTextBox(ref y, 30);
            panel.Controls.Add(_txtFio);

            panel.Controls.Add(MakeLabel("Дата рождения (ДД.ММ.ГГГГ):", Theme.NormalFont, ref y, 30));
            _txtBirth = MakeTextBox(ref y, 30);
            panel.Controls.Add(_txtBirth);

            panel.Controls.Add(MakeLabel("Логин:", Theme.NormalFont, ref y, 30));
            _txtLogin = MakeTextBox(ref y, 30);
            panel.Controls.Add(_txtLogin);

            panel.Controls.Add(MakeLabel("Пароль:", Theme.NormalFont, ref y, 30));
            _txtPassword = MakeTextBox(ref y, 30, true);
            panel.Controls.Add(_txtPassword);

            panel.Controls.Add(MakeLabel("Повторите пароль:", Theme.NormalFont, ref y, 30));
            _txtPassword2 = MakeTextBox(ref y, 30, true);
            panel.Controls.Add(_txtPassword2);

            y += 15;
            var btnReg = UIHelper.CreateButton("Зарегистрироваться", true, 200);
            btnReg.Location = new Point(30, y);
            btnReg.Click += BtnRegister_Click;
            panel.Controls.Add(btnReg);

            var btnBack = UIHelper.CreateButton("← Назад", false, 120);
            btnBack.Location = new Point(250, y);
            btnBack.Click += (s, e) => Close();
            panel.Controls.Add(btnBack);

            Controls.Add(panel);
        }

        private Label MakeLabel(string text, Font font, ref int y, int x)
        {
            var lbl = new Label { Text = text, Font = font, Location = new Point(x, y), AutoSize = true };
            y += font == Theme.TitleFont ? 40 : 28;
            return lbl;
        }

        private TextBox MakeTextBox(ref int y, int x, bool password = false)
        {
            var tb = new TextBox
            {
                Location = new Point(x, y),
                Width = 420,
                UseSystemPasswordChar = password
            };
            Theme.StyleTextBox(tb);
            y += 35;
            return tb;
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            var fio = _txtFio.Text.Trim();
            var birth = _txtBirth.Text.Trim();
            var login = _txtLogin.Text.Trim();
            var pass = _txtPassword.Text;
            var pass2 = _txtPassword2.Text;

            if (string.IsNullOrEmpty(fio) || string.IsNullOrEmpty(birth) ||
                string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pass))
            {
                UIHelper.ShowError("Заполните все поля.");
                return;
            }
            if (pass != pass2)
            {
                UIHelper.ShowError("Пароли не совпадают.");
                return;
            }
            if (DatabaseHelper.LoginExists(login))
            {
                UIHelper.ShowError("Такой логин уже существует.");
                return;
            }
            if (!DatabaseHelper.RegisterUser(login, pass, fio, birth))
            {
                UIHelper.ShowError("Не удалось зарегистрироваться.");
                return;
            }
            UIHelper.ShowMessage("Регистрация успешна! Теперь вы можете войти.");
            Close();
        }
    }
}
