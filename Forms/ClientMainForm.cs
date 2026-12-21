using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CRM_FixBro.Database;
using CRM_FixBro.Helpers;
using CRM_FixBro.Models;

namespace CRM_FixBro.Forms
{
    public class ClientMainForm : Form
    {
        private readonly User _user;
        private Panel _sidebar;
        private Panel _content;
        private static readonly string[] _menuItems = { "Главная", "Уведомления", "Услуги", "Заявки", "Оценка заказа" };

        public ClientMainForm(User user)
        {
            _user = user;
            InitializeUi();
            ShowSection(0);
        }

        private void InitializeUi()
        {
            Text = "CRM FixBro — Клиент";
            Size = new Size(1100, 700);
            MinimumSize = new Size(850, 550);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.ContentBg;
            Font = Theme.NormalFont;
            KeyPreview = true;
            KeyboardNavigation.Enable(this);

            // --- Сайдбар ---
            _sidebar = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(220, this.ClientSize.Height),
                BackColor = Theme.SidebarBg,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };
            Controls.Add(_sidebar);

            // Логотип
            var logo = new Label
            {
                Text = "CRM FixBro",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(10, 20),
                Size = new Size(200, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            _sidebar.Controls.Add(logo);

            // Кнопки меню
            int yPos = 80;
            for (int i = 0; i < _menuItems.Length; i++)
            {
                int idx = i;
                var btn = new Button
                {
                    Text = _menuItems[i],
                    Location = new Point(10, yPos),
                    Size = new Size(200, 42),
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Theme.TextLight,
                    BackColor = Theme.SidebarBg,
                    Font = Theme.NormalFont,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
                btn.Click += (s, e) => ShowSection(idx);
                _sidebar.Controls.Add(btn);
                yPos += 48;
            }

            // Информация о пользователе
            var userPanel = new Panel
            {
                Location = new Point(10, _sidebar.Height - 100),
                Size = new Size(200, 80),
                BackColor = Theme.SidebarBg
            };
            userPanel.Controls.Add(new Label
            {
                Text = _user.Fio + "\n" + _user.Login,
                ForeColor = Theme.TextLight,
                Font = Theme.SmallFont,
                Location = new Point(0, 0),
                Size = new Size(200, 80),
                TextAlign = ContentAlignment.MiddleCenter
            });
            _sidebar.Controls.Add(userPanel);

            // --- Контент ---
            _content = new Panel
            {
                Location = new Point(220, 0),
                Size = new Size(this.ClientSize.Width - 220, this.ClientSize.Height),
                BackColor = Theme.ContentBg,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            Controls.Add(_content);
        }

        private void ShowSection(int index)
        {
            _content.Controls.Clear();
            var scroll = new Panel
            {
                Location = new Point(0, 0),
                Size = _content.ClientSize,
                AutoScroll = true,
                BackColor = Theme.ContentBg
            };
            _content.Controls.Add(scroll);

            int startY = 30;
            switch (index)
            {
                case 0: BuildHome(scroll, startY); break;
                case 1: BuildNotifications(scroll, startY); break;
                case 2: BuildServices(scroll, startY); break;
                case 3: BuildOrders(scroll, startY); break;
                case 4: BuildRatings(scroll, startY); break;
            }
        }

        // ===================== ГЛАВНАЯ =====================
        private void BuildHome(Panel scroll, int startY)
        {
            int y = startY;
            AddTitle(scroll, "Обзор", ref y);

            var orders = DatabaseHelper.GetOrders(_user.Id);
            var notifications = DatabaseHelper.GetNotifications(_user.Id).Where(n => !n.IsRead).ToList();

            int cardW = 250, cardH = 120;
            int[] xs = { 20, 290, 20, 290 };
            int[] ys = { y, y, y + cardH + 15, y + cardH + 15 };
            string[][] info = new string[][]
            {
                new[] { "Всего заявок", orders.Count.ToString(), "Все ваши обращения в сервис" },
                new[] { "Активные", orders.Count(o => o.Status != "Выполнена" && o.Status != "Отменена").ToString(), "Заявки в обработке или ожидании" },
                new[] { "Выполнено", orders.Count(o => o.Status == "Выполнена").ToString(), "Успешно завершённые заказы" },
                new[] { "Уведомления", notifications.Count.ToString(), "Непрочитанных сообщений от администратора" }
            };

            for (int i = 0; i < 4; i++)
            {
                var card = Theme.CreateCard();
                card.Location = new Point(xs[i], ys[i]);
                card.Size = new Size(cardW, cardH);
                card.Controls.Add(new Label { Text = info[i][0], Font = Theme.SubtitleFont, ForeColor = Theme.Primary, Location = new Point(15, 10), AutoSize = true });
                card.Controls.Add(new Label { Text = info[i][1], Font = new Font("Segoe UI", 18F, FontStyle.Bold), Location = new Point(15, 38), AutoSize = true });
                card.Controls.Add(new Label { Text = info[i][2], Font = Theme.SmallFont, ForeColor = Color.Gray, Location = new Point(15, 80), MaximumSize = new Size(cardW - 30, 0), AutoSize = true });
                scroll.Controls.Add(card);
            }
            y += 2 * cardH + 30;

            AddSubtitle(scroll, "Последние заявки:", ref y);
            foreach (var o in orders.Take(5))
            {
                var panel = new Panel
                {
                    Location = new Point(20, y),
                    Size = new Size(scroll.Width - 60, 70),
                    BackColor = Theme.CardBg,
                    Padding = new Padding(12)
                };
                panel.Controls.Add(new Label
                {
                    Text = $"№{o.Id} — {o.ServiceName} | {o.Status} | {o.ScheduledDate} {o.ScheduledTime}",
                    Font = Theme.NormalFont,
                    Location = new Point(12, 8),
                    AutoSize = true
                });
                panel.Controls.Add(new Label
                {
                    Text = $"Мастер: {o.EmployeeFio} | {o.Price:N0} ₽ | {o.Address}",
                    Font = Theme.SmallFont,
                    ForeColor = Color.Gray,
                    Location = new Point(12, 40),
                    AutoSize = true
                });
                scroll.Controls.Add(panel);
                y += 80;
            }
        }

        // ===================== УВЕДОМЛЕНИЯ =====================
        private void BuildNotifications(Panel scroll, int startY)
        {
            scroll.AutoScroll = true;
            int y = startY;
            AddTitle(scroll, "Уведомления", ref y);

            var list = DatabaseHelper.GetNotifications(_user.Id);
            if (list.Count == 0)
            {
                scroll.Controls.Add(new Label { Text = "Уведомлений пока нет.", Location = new Point(20, y), AutoSize = true });
                return;
            }

            foreach (var n in list)
            {
                var card = new Panel
                {
                    Location = new Point(20, y),
                    Size = new Size(scroll.Width - 60, 90),
                    BackColor = n.IsRead ? Theme.CardBg : Color.FromArgb(230, 240, 255),
                    BorderStyle = BorderStyle.FixedSingle
                };
                card.Controls.Add(new Label { Text = n.Title, Font = Theme.SubtitleFont, ForeColor = Theme.Primary, Location = new Point(12, 8), AutoSize = true });
                card.Controls.Add(new Label { Text = n.Message, Font = Theme.NormalFont, Location = new Point(12, 32), MaximumSize = new Size(card.Width - 24, 0), AutoSize = true });
                card.Controls.Add(new Label { Text = n.CreatedAt, Font = Theme.SmallFont, ForeColor = Color.Gray, Location = new Point(12, 65), AutoSize = true });
                if (!n.IsRead)
                {
                    var btnRead = UIHelper.CreateButton("Прочитано", false, 100);
                    btnRead.Location = new Point(card.Width - 115, 55);
                    int nid = n.Id;
                    btnRead.Click += (s, e) => { DatabaseHelper.MarkNotificationRead(nid); ShowSection(1); };
                    card.Controls.Add(btnRead);
                }
                scroll.Controls.Add(card);
                y += 100;
            }
        }

        // ===================== УСЛУГИ =====================
        private static void BuildServices(Panel scroll, int startY)
        {
            scroll.AutoScroll = true;
            int y = startY;
            AddTitle(scroll, "Услуги и свободные даты", ref y);
            var services = DatabaseHelper.GetServices(true);
            var slots = DatabaseHelper.GetServiceSlots().Where(s => s.IsAvailable).ToList();

            foreach (var svc in services)
            {
                var card = new Panel
                {
                    Location = new Point(20, y),
                    Size = new Size(scroll.Width - 60, 100),
                    BackColor = Theme.CardBg,
                    BorderStyle = BorderStyle.FixedSingle
                };
                card.Controls.Add(new Label { Text = svc.Name, Font = Theme.SubtitleFont, ForeColor = Theme.Primary, Location = new Point(15, 10), AutoSize = true });
                card.Controls.Add(new Label
                {
                    Text = $"{svc.Description}\nЦена: {svc.Price:N0} ₽ | Длительность: {svc.DurationMinutes} мин",
                    Font = Theme.NormalFont,
                    Location = new Point(15, 35),
                    MaximumSize = new Size(card.Width - 30, 0),
                    AutoSize = true
                });

                var svcSlots = slots.Where(s => s.ServiceId == svc.Id).ToList();
                if (svcSlots.Count > 0)
                {
                    var slotText = "Свободные слоты: " + string.Join(", ", svcSlots.Select(s => $"{s.SlotDate} {s.TimeStart}-{s.TimeEnd}"));
                    card.Controls.Add(new Label
                    {
                        Text = slotText,
                        Font = Theme.SmallFont,
                        ForeColor = Theme.Accent,
                        Location = new Point(15, 75),
                        MaximumSize = new Size(card.Width - 30, 0),
                        AutoSize = true
                    });
                }
                scroll.Controls.Add(card);
                y += 110;
            }
        }

        // ===================== ЗАЯВКИ =====================
        private void BuildOrders(Panel scroll, int startY)
        {
            scroll.AutoScroll = false;
            int y = startY;
            AddTitle(scroll, "Мои заявки", ref y);
            y += 20;

            var grid = UIHelper.CreateGrid();
            grid.Dock = DockStyle.None;
            grid.Location = new Point(20, y);
            grid.Size = new Size(scroll.Width - 60, 380);
            grid.ScrollBars = ScrollBars.Both;
            RefreshOrdersGrid(grid);
            scroll.Controls.Add(grid);
            y += 390;

            var btnNew = UIHelper.CreateButton("Создать заявку");
            btnNew.Location = new Point(20, y);
            btnNew.Click += (s, e) => { ShowCreateOrderDialog(); RefreshOrdersGrid(grid); };
            scroll.Controls.Add(btnNew);

            var btnDetails = UIHelper.CreateButton("Подробнее", false);
            btnDetails.Location = new Point(170, y);
            btnDetails.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                var id = (int)grid.CurrentRow.Cells["Номер_заявки"].Value;
                ShowOrderDetails(DatabaseHelper.GetOrders(_user.Id).First(o => o.Id == id));
            };
            scroll.Controls.Add(btnDetails);

            var btnRefresh = UIHelper.CreateButton("Обновить", false);
            btnRefresh.Location = new Point(320, y);
            btnRefresh.Click += (s, e) => RefreshOrdersGrid(grid);
            scroll.Controls.Add(btnRefresh);
        }

        private void RefreshOrdersGrid(DataGridView grid)
        {
            grid.DataSource = DatabaseHelper.GetOrders(_user.Id)
                .Select(o => new
                {
                    Номер_заявки = o.Id,
                    Услуга = o.ServiceName,
                    Статус = o.Status,
                    Дата_визита = o.ScheduledDate,
                    Время_визита = o.ScheduledTime,
                    Назначенный_мастер = o.EmployeeFio,
                    Стоимость = o.Price.ToString("N0") + " ₽",
                    Адрес_выполнения = o.Address,
                    Время_прибытия = o.ArrivalTime
                })
                .ToList();
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void ShowCreateOrderDialog()
        {
            var services = DatabaseHelper.GetServices(true);
            var slots = DatabaseHelper.GetServiceSlots().Where(s => s.IsAvailable).ToList();
            var form = UIHelper.CreateDialogForm("Новая заявка", 500, 550);
            var panel = (Panel)UIHelper.GetDialogContent(form);
            int y = 15;

            panel.Controls.Add(new Label { Text = "Услуга:", Location = new Point(20, y), AutoSize = true }); y += 22;
            var cmbSvc = new ComboBox { Location = new Point(20, y), Width = 440, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSvc.Items.AddRange(services.Select(s => s.Name).ToArray());
            if (services.Count > 0) cmbSvc.SelectedIndex = 0;
            panel.Controls.Add(cmbSvc); y += 35;

            panel.Controls.Add(new Label { Text = "Свободный слот (необязательно):", Location = new Point(20, y), AutoSize = true }); y += 22;
            var cmbSlot = new ComboBox { Location = new Point(20, y), Width = 440, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSlot.Items.Add("(выбрать вручную)");
            foreach (var sl in slots) cmbSlot.Items.Add($"{sl.ServiceName} | {sl.SlotDate} {sl.TimeStart}-{sl.TimeEnd}");
            cmbSlot.SelectedIndex = 0;
            panel.Controls.Add(cmbSlot); y += 35;

            panel.Controls.Add(new Label { Text = "Адрес:", Location = new Point(20, y), AutoSize = true }); y += 22;
            var txtAddr = new TextBox { Location = new Point(20, y), Width = 440, Text = _user.Address ?? "" };
            Theme.StyleTextBox(txtAddr);
            panel.Controls.Add(txtAddr); y += 35;

            panel.Controls.Add(new Label { Text = "Дата (ГГГГ-ММ-ДД):", Location = new Point(20, y), AutoSize = true }); y += 22;
            var txtDate = new TextBox { Location = new Point(20, y), Width = 440 };
            Theme.StyleTextBox(txtDate);
            panel.Controls.Add(txtDate); y += 35;

            panel.Controls.Add(new Label { Text = "Время:", Location = new Point(20, y), AutoSize = true }); y += 22;
            var txtTime = new TextBox { Location = new Point(20, y), Width = 440 };
            Theme.StyleTextBox(txtTime);
            panel.Controls.Add(txtTime); y += 35;

            panel.Controls.Add(new Label { Text = "Описание проблемы:", Location = new Point(20, y), AutoSize = true }); y += 22;
            var txtDesc = new TextBox { Location = new Point(20, y), Width = 440, Height = 60, Multiline = true };
            Theme.StyleTextBox(txtDesc);
            panel.Controls.Add(txtDesc); y += 70;

            cmbSlot.SelectedIndexChanged += (s, e) =>
            {
                if (cmbSlot.SelectedIndex > 0)
                {
                    var sl = slots[cmbSlot.SelectedIndex - 1];
                    txtDate.Text = sl.SlotDate;
                    txtTime.Text = sl.TimeStart;
                    for (int i = 0; i < services.Count; i++)
                        if (services[i].Id == sl.ServiceId) cmbSvc.SelectedIndex = i;
                }
            };

            var btnSave = UIHelper.CreateButton("Отправить заявку");
            btnSave.Location = new Point(20, y);
            btnSave.Click += (s, e) =>
            {
                if (cmbSvc.SelectedIndex < 0 || string.IsNullOrWhiteSpace(txtAddr.Text)) { UIHelper.ShowError("Заполните услугу и адрес."); return; }
                var svc = services[cmbSvc.SelectedIndex];
                var order = new Order
                {
                    ClientId = _user.Id,
                    ServiceId = svc.Id,
                    Address = txtAddr.Text,
                    Status = "Новая",
                    ScheduledDate = txtDate.Text,
                    ScheduledTime = txtTime.Text,
                    Price = svc.Price,
                    Description = txtDesc.Text
                };
                DatabaseHelper.SaveOrder(order);
                DatabaseHelper.AddNotification(_user.Id, "Заявка принята", $"Заявка на услугу «{svc.Name}» принята в обработку. Ожидайте подтверждения.");
                UIHelper.ShowMessage("Заявка успешно создана!");
                form.Close();
            };
            panel.Controls.Add(btnSave);

            var btnClose = UIHelper.CreateButton("Закрыть", false);
            btnClose.Location = new Point(200, y);
            btnClose.Click += (s, ev) => form.Close();
            panel.Controls.Add(btnClose);

            form.ShowDialog(this);
        }

        private void ShowOrderDetails(Order o)
        {
            var form = UIHelper.CreateDialogForm($"Подробная информация о заявке №{o.Id}", 750, 700);
            var panel = (Panel)UIHelper.GetDialogContent(form);
            var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            panel.Controls.Add(scroll);

            int y = 20;
            AddDetailField(scroll, "Номер заявки:", o.Id.ToString(), ref y);
            AddDetailField(scroll, "Услуга:", o.ServiceName, ref y);
            AddDetailField(scroll, "Текущий статус:", o.Status, ref y);
            AddDetailField(scroll, "Дата выполнения:", o.ScheduledDate, ref y);
            AddDetailField(scroll, "Время выполнения:", o.ScheduledTime, ref y);
            AddDetailField(scroll, "Время прибытия мастера:", string.IsNullOrWhiteSpace(o.ArrivalTime) ? "Не назначено" : o.ArrivalTime, ref y);
            AddDetailField(scroll, "ФИО мастера:", string.IsNullOrWhiteSpace(o.EmployeeFio) ? "Не назначен" : o.EmployeeFio, ref y);
            AddDetailField(scroll, "Адрес выполнения:", o.Address, ref y);
            AddDetailField(scroll, "Стоимость работ:", $"{o.Price:N0} ₽", ref y);
            AddDetailField(scroll, "Описание заявки:", string.IsNullOrWhiteSpace(o.Description) ? "Описание отсутствует" : o.Description, ref y);
            AddDetailField(scroll, "Дата создания:", o.CreatedAt, ref y);
            AddDetailField(scroll, "Дата завершения:", string.IsNullOrWhiteSpace(o.CompletedAt) ? "Заявка ещё не завершена" : o.CompletedAt, ref y);

            y += 20;
            var btnClose = UIHelper.CreateButton("Закрыть", false, 120);
            btnClose.Location = new Point(scroll.Width / 2 - 60, y);
            btnClose.Click += (s, e) => form.Close();
            scroll.Controls.Add(btnClose);

            form.ShowDialog(this);
        }

        private static void AddDetailField(Control parent, string label, string value, ref int y)
        {
            var lblTitle = new Label
            {
                Text = label,
                Font = new Font(Theme.NormalFont, FontStyle.Bold),
                ForeColor = Theme.Primary,
                Location = new Point(10, y),
                AutoSize = true
            };
            parent.Controls.Add(lblTitle);
            y += 22;

            var lblValue = new Label
            {
                Text = value,
                Font = Theme.NormalFont,
                ForeColor = Theme.TextDark,
                Location = new Point(20, y),
                AutoSize = true,
                MaximumSize = new Size(parent.Width - 40, 0)
            };
            parent.Controls.Add(lblValue);
            y += lblValue.Height + 15;
        }

        // ===================== ОЦЕНКА ЗАКАЗА (сдвинуто вниз) =====================
        private void BuildRatings(Panel scroll, int startY)
        {
            scroll.AutoScroll = false;
            int y = startY;
            AddTitle(scroll, "Оценка заказов", ref y);
            y += 10;   // <-- дополнительный отступ, чтобы всё было ниже заголовка

            // Блок неоценённых заявок
            var unrated = DatabaseHelper.GetCompletedOrdersWithoutRating(_user.Id);
            if (unrated.Count > 0)
            {
                AddSubtitle(scroll, "Заявки без оценки — оставьте отзыв:", ref y);
                foreach (var o in unrated)
                {
                    var card = new Panel
                    {
                        Location = new Point(20, y),
                        Size = new Size(scroll.Width - 60, 55),
                        BackColor = Color.FromArgb(255, 248, 220)
                    };
                    card.Controls.Add(new Label { Text = $"№{o.Id} {o.ServiceName} — {o.ScheduledDate}", Location = new Point(10, 15), AutoSize = true });
                    var btnRate = UIHelper.CreateButton("Оценить", true, 100);
                    btnRate.Location = new Point(card.Width - 120, 10);
                    int oid = o.Id;
                    btnRate.Click += (s, e) => { ShowRatingDialog(oid); ShowSection(4); };
                    card.Controls.Add(btnRate);
                    scroll.Controls.Add(card);
                    y += 65;
                }
                y += 10;
            }
            else
            {
                var lbl = new Label { Text = "Заявок для оценки нет.", Font = Theme.NormalFont, ForeColor = Color.Gray, Location = new Point(20, y), AutoSize = true };
                scroll.Controls.Add(lbl);
                y += 40;
            }

            // История оценок
            AddSubtitle(scroll, "История оценок:", ref y);

            var ratings = DatabaseHelper.GetRatings(_user.Id);
            if (ratings.Count == 0)
            {
                scroll.Controls.Add(new Label { Text = "Оценок пока нет.", Location = new Point(20, y), AutoSize = true });
                return;
            }

            var grid = UIHelper.CreateGrid();
            grid.Dock = DockStyle.None;
            grid.Location = new Point(20, y);
            grid.Size = new Size(scroll.Width - 60, 300);
            grid.ScrollBars = ScrollBars.Both;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.RowTemplate.Height = 60;
            grid.DataSource = ratings.Select(r => new
            {
                Номер_заказа = r.OrderId,
                Наименование_услуги = r.ServiceName,
                Дата_заказа = r.OrderDate,
                Оценка = r.Score + " ★",
                Комментарий_клиента = r.Comment,
                Дата_отзыва = r.CreatedAt
            }).ToList();
            scroll.Controls.Add(grid);
        }

        private void ShowRatingDialog(int orderId)
        {
            var form = UIHelper.CreateDialogForm("Оценить заказ №" + orderId, 420, 320);
            var panel = (Panel)UIHelper.GetDialogContent(form);
            int y = 20;
            panel.Controls.Add(new Label { Text = "Оценка (1-5):", Location = new Point(20, y), AutoSize = true }); y += 25;
            var numScore = new NumericUpDown { Location = new Point(20, y), Width = 80, Minimum = 1, Maximum = 5, Value = 5 };
            panel.Controls.Add(numScore); y += 40;
            panel.Controls.Add(new Label { Text = "Комментарий:", Location = new Point(20, y), AutoSize = true }); y += 25;
            var txtComment = new TextBox { Location = new Point(20, y), Width = 360, Height = 80, Multiline = true };
            Theme.StyleTextBox(txtComment);
            panel.Controls.Add(txtComment); y += 95;

            var btnSave = UIHelper.CreateButton("Сохранить оценку");
            btnSave.Location = new Point(20, y);
            btnSave.Click += (s, e) =>
            {
                DatabaseHelper.SaveRating(new Rating { OrderId = orderId, ClientId = _user.Id, Score = (int)numScore.Value, Comment = txtComment.Text });
                UIHelper.ShowMessage("Спасибо за оценку!");
                form.Close();
            };
            panel.Controls.Add(btnSave);

            var btnClose = UIHelper.CreateButton("Закрыть", false);
            btnClose.Location = new Point(210, y);
            btnClose.Click += (s, ev) => form.Close();
            panel.Controls.Add(btnClose);

            form.ShowDialog(this);
        }

        // ===================== ОБЩИЕ ХЕЛПЕРЫ =====================
        private static void AddTitle(Panel scroll, string text, ref int y)
        {
            var lbl = new Label { Text = text, Font = Theme.TitleFont, ForeColor = Theme.TextDark, Location = new Point(20, y), AutoSize = true };
            scroll.Controls.Add(lbl);
            y += lbl.Height + 20;
        }

        private static void AddSubtitle(Panel scroll, string text, ref int y)
        {
            var lbl = new Label { Text = text, Font = Theme.SubtitleFont, Location = new Point(20, y), AutoSize = true };
            scroll.Controls.Add(lbl);
            y += lbl.Height + 15;
        }
    }
}