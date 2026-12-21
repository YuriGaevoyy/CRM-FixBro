using System;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CRM_FixBro.Database;
using CRM_FixBro.Helpers;
using CRM_FixBro.Models;
using Microsoft.Data.Sqlite;

namespace CRM_FixBro.Forms
{
    public class AdminMainForm : Form
    {
        private readonly User _user;
        private Panel _sidebar;
        private Panel _content;
        private static readonly string[] _menuItems =
            { "Главная", "Заявки", "Расходы", "Доходы", "Услуги", "Сотрудники", "Оценки", "Отчёты" };

        public AdminMainForm(User user)
        {
            _user = user;
            InitializeUi();
            ShowSection(0);
        }

        private void InitializeUi()
        {
            Text = "CRM FixBro — Администратор";
            Size = new Size(1200, 750);
            MinimumSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.ContentBg;
            Font = Theme.NormalFont;
            KeyPreview = true;
            KeyboardNavigation.Enable(this);

            // Сайдбар (левая панель)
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

            // Кнопки меню – каждая задаётся отдельно
            int y = 80;

            var btnMain = new Button
            {
                Text = "Главная",
                Location = new Point(10, y),
                Size = new Size(200, 42),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Theme.TextLight,
                BackColor = Theme.SidebarBg,
                Font = Theme.NormalFont,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            btnMain.FlatAppearance.BorderSize = 0;
            btnMain.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            btnMain.Click += (s, e) => ShowSection(0);
            _sidebar.Controls.Add(btnMain);
            y += 48;

            var btnOrders = new Button
            {
                Text = "Заявки",
                Location = new Point(10, y),
                Size = new Size(200, 42),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Theme.TextLight,
                BackColor = Theme.SidebarBg,
                Font = Theme.NormalFont,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            btnOrders.FlatAppearance.BorderSize = 0;
            btnOrders.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            btnOrders.Click += (s, e) => ShowSection(1);
            _sidebar.Controls.Add(btnOrders);
            y += 48;

            var btnExpenses = new Button
            {
                Text = "Расходы",
                Location = new Point(10, y),
                Size = new Size(200, 42),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Theme.TextLight,
                BackColor = Theme.SidebarBg,
                Font = Theme.NormalFont,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            btnExpenses.FlatAppearance.BorderSize = 0;
            btnExpenses.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            btnExpenses.Click += (s, e) => ShowSection(2);
            _sidebar.Controls.Add(btnExpenses);
            y += 48;

            var btnIncomes = new Button
            {
                Text = "Доходы",
                Location = new Point(10, y),
                Size = new Size(200, 42),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Theme.TextLight,
                BackColor = Theme.SidebarBg,
                Font = Theme.NormalFont,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            btnIncomes.FlatAppearance.BorderSize = 0;
            btnIncomes.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            btnIncomes.Click += (s, e) => ShowSection(3);
            _sidebar.Controls.Add(btnIncomes);
            y += 48;

            var btnServices = new Button
            {
                Text = "Услуги",
                Location = new Point(10, y),
                Size = new Size(200, 42),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Theme.TextLight,
                BackColor = Theme.SidebarBg,
                Font = Theme.NormalFont,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            btnServices.FlatAppearance.BorderSize = 0;
            btnServices.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            btnServices.Click += (s, e) => ShowSection(4);
            _sidebar.Controls.Add(btnServices);
            y += 48;

            var btnEmployees = new Button
            {
                Text = "Сотрудники",
                Location = new Point(10, y),
                Size = new Size(200, 42),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Theme.TextLight,
                BackColor = Theme.SidebarBg,
                Font = Theme.NormalFont,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            btnEmployees.FlatAppearance.BorderSize = 0;
            btnEmployees.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            btnEmployees.Click += (s, e) => ShowSection(5);
            _sidebar.Controls.Add(btnEmployees);
            y += 48;

            var btnRatings = new Button
            {
                Text = "Оценки",
                Location = new Point(10, y),
                Size = new Size(200, 42),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Theme.TextLight,
                BackColor = Theme.SidebarBg,
                Font = Theme.NormalFont,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            btnRatings.FlatAppearance.BorderSize = 0;
            btnRatings.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            btnRatings.Click += (s, e) => ShowSection(6);
            _sidebar.Controls.Add(btnRatings);
            y += 48;

            var btnReports = new Button
            {
                Text = "Отчёты",
                Location = new Point(10, y),
                Size = new Size(200, 42),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Theme.TextLight,
                BackColor = Theme.SidebarBg,
                Font = Theme.NormalFont,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            btnReports.Click += (s, e) => ShowSection(7);
            _sidebar.Controls.Add(btnReports);

            // Информация о пользователе (внизу сайдбара)
            var userPanel = new Panel
            {
                Location = new Point(10, _sidebar.Height - 100),
                Size = new Size(200, 80),
                BackColor = Theme.SidebarBg
            };
            userPanel.Controls.Add(new Label
            {
                Text = "Администратор\n" + _user.Login,
                ForeColor = Theme.TextLight,
                Font = Theme.SmallFont,
                Location = new Point(0, 0),
                Size = new Size(200, 80),
                TextAlign = ContentAlignment.MiddleCenter
            });
            _sidebar.Controls.Add(userPanel);

            // Контентная область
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
            var scroll = UIHelper.CreateScrollableContent();
            _content.Controls.Add(scroll);

            switch (index)
            {
                case 0: BuildHome(scroll); break;
                case 1: BuildOrders(scroll); break;
                case 2: BuildExpenses(scroll); break;
                case 3: BuildIncomes(scroll); break;
                case 4: BuildServices(scroll); break;
                case 5: BuildEmployees(scroll); break;
                case 6: BuildRatings(scroll); break;
                case 7: BuildReports(scroll); break;
            }
        }

        // ==================== ГЛАВНАЯ ====================
        private void BuildHome(Panel scroll)
        {
            scroll.Controls.Add(UIHelper.CreateTitle("Главная панель администратора"));
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight
            };

            AddHomeCard(flow, "Заявки", DatabaseHelper.CountOrders().ToString(),
                "Всего заявок от клиентов. Новых: " + DatabaseHelper.CountOrders("Новая"));
            AddHomeCard(flow, "Расходы", DatabaseHelper.GetTotalExpenses().ToString("N0") + " ₽",
                "Общая сумма расходов компании");
            AddHomeCard(flow, "Доходы", DatabaseHelper.GetTotalIncome().ToString("N0") + " ₽",
                "Общая сумма доходов компании");
            AddHomeCard(flow, "Услуги", DatabaseHelper.CountServices().ToString(),
                "Активных услуг для клиентов");
            AddHomeCard(flow, "Сотрудники", DatabaseHelper.CountEmployees().ToString(),
                "Мастеров в штате");
            AddHomeCard(flow, "Клиенты", DatabaseHelper.CountClients().ToString(),
                "Зарегистрированных клиентов");

            var profit = DatabaseHelper.GetTotalIncome() - DatabaseHelper.GetTotalExpenses();
            var profitCard = Theme.CreateCard(300, 130);
            profitCard.Controls.Add(new Label { Text = "Прибыль", Font = Theme.SubtitleFont, ForeColor = Theme.Primary, Location = new Point(15, 10), AutoSize = true });
            profitCard.Controls.Add(new Label { Text = profit.ToString("N0") + " ₽", Font = new Font("Segoe UI", 20F, FontStyle.Bold), ForeColor = profit >= 0 ? Theme.Accent : Theme.Danger, Location = new Point(15, 40), AutoSize = true });
            profitCard.Controls.Add(new Label { Text = "Доходы минус расходы", Font = Theme.SmallFont, ForeColor = Color.Gray, Location = new Point(15, 85), AutoSize = true });
            flow.Controls.Add(profitCard);
            scroll.Controls.Add(flow);
        }

        private void AddHomeCard(FlowLayoutPanel flow, string title, string value, string desc)
        {
            var card = Theme.CreateCard();
            card.Controls.Add(new Label { Text = title, Font = Theme.SubtitleFont, ForeColor = Theme.Primary, Location = new Point(15, 10), AutoSize = true });
            card.Controls.Add(new Label { Text = value, Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Theme.TextDark, Location = new Point(15, 38), AutoSize = true });
            card.Controls.Add(new Label { Text = desc, Font = Theme.SmallFont, ForeColor = Color.Gray, Location = new Point(15, 80), MaximumSize = new Size(250, 0), AutoSize = true });
            flow.Controls.Add(card);
        }

        // ==================== ЗАЯВКИ ====================
        private void BuildOrders(Panel scroll)
        {
            scroll.Controls.Add(UIHelper.CreateTitle("Заявки клиентов"));
            var grid = UIHelper.CreateGrid();
            grid.Height = 400;
            grid.Dock = DockStyle.Top;
            RefreshOrdersGrid(grid);

            var btns = UIHelper.CreateButtonPanel();
            var btnAdd = UIHelper.CreateButton("Добавить");
            var btnEdit = UIHelper.CreateButton("Редактировать");
            var btnDel = UIHelper.CreateButton("Удалить", false);
            var btnRefresh = UIHelper.CreateButton("Обновить", false);

            btnAdd.Click += (s, e) => { ShowOrderDialog(null); RefreshOrdersGrid(grid); };
            btnEdit.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                var id = (int)grid.CurrentRow.Cells["Номер"].Value;
                ShowOrderDialog(DatabaseHelper.GetOrders().First(o => o.Id == id));
                RefreshOrdersGrid(grid);
            };
            btnDel.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                if (!UIHelper.Confirm("Удалить заявку?")) return;
                DatabaseHelper.DeleteOrder((int)grid.CurrentRow.Cells["Номер"].Value);
                RefreshOrdersGrid(grid);
            };
            btnRefresh.Click += (s, e) => RefreshOrdersGrid(grid);
            btns.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDel, btnRefresh });
            scroll.Controls.Add(grid);
            scroll.Controls.Add(btns);
        }

        private void RefreshOrdersGrid(DataGridView grid)
        {
            grid.DataSource = null;
            grid.DataSource = DatabaseHelper.GetOrders().Select(o => new
            {
                Номер = o.Id,
                Клиент = o.ClientFio,
                Услуга = o.ServiceName,
                Мастер = o.EmployeeFio,
                Адрес = o.Address,
                Статус = o.Status,
                Дата = o.ScheduledDate,
                Время = o.ScheduledTime,
                Прибытие = o.ArrivalTime,
                Цена = o.Price.ToString("N0") + " ₽",
                Описание = o.Description
            }).ToList();
        }

        private void ShowOrderDialog(Order order)
        {
            var form = UIHelper.CreateDialogForm(order == null ? "Новая заявка" : "Редактирование заявки", 500, 670);
            var panel = (Panel)UIHelper.GetDialogContent(form);
            var clients = DatabaseHelper.GetAllClients();
            var services = DatabaseHelper.GetServices();
            var employees = DatabaseHelper.GetEmployees();

            int y = 15;
            var cmbClient = AddCombo(panel, "Клиент:", clients.Select(c => c.Fio).ToArray(), ref y);
            var cmbService = AddCombo(panel, "Услуга:", services.Select(s => s.Name).ToArray(), ref y);
            var cmbEmployee = AddCombo(panel, "Мастер:", new[] { "(не назначен)" }.Concat(employees.Select(e => e.Fio)).ToArray(), ref y);
            var txtAddress = AddField(panel, "Адрес:", ref y);
            var cmbStatus = AddCombo(panel, "Статус:", new[] { "Новая", "Одобрена", "В работе", "Выполнена", "Отменена" }, ref y);
            var txtDate = AddField(panel, "Дата (ГГГГ-ММ-ДД):", ref y);
            var txtTime = AddField(panel, "Время:", ref y);
            var txtArrival = AddField(panel, "Время прибытия:", ref y);
            var txtPrice = AddField(panel, "Цена:", ref y);
            var txtDesc = AddField(panel, "Описание:", ref y, 60);

            if (order != null)
            {
                cmbClient.SelectedItem = order.ClientFio;
                cmbService.SelectedItem = order.ServiceName;
                cmbEmployee.SelectedItem = string.IsNullOrEmpty(order.EmployeeFio) ? "(не назначен)" : order.EmployeeFio;
                txtAddress.Text = order.Address;
                cmbStatus.SelectedItem = order.Status;
                txtDate.Text = order.ScheduledDate;
                txtTime.Text = order.ScheduledTime;
                txtArrival.Text = order.ArrivalTime;
                txtPrice.Text = order.Price.ToString();
                txtDesc.Text = order.Description;
            }

            var btnSave = UIHelper.CreateButton("Сохранить");
            btnSave.Location = new Point(20, y + 10);
            btnSave.Click += (s, e) =>
            {
                var o = order ?? new Order();
                o.ClientId = clients[cmbClient.SelectedIndex].Id;
                o.ServiceId = services[cmbService.SelectedIndex].Id;
                o.EmployeeId = cmbEmployee.SelectedIndex == 0 ? (int?)null : employees[cmbEmployee.SelectedIndex - 1].Id;
                o.Address = txtAddress.Text;
                var oldStatus = o.Status;
                o.Status = cmbStatus.SelectedItem?.ToString() ?? "Новая";
                o.ScheduledDate = txtDate.Text;
                o.ScheduledTime = txtTime.Text;
                o.ArrivalTime = txtArrival.Text;
                decimal.TryParse(txtPrice.Text, out var price);
                o.Price = price;
                o.Description = txtDesc.Text;
                DatabaseHelper.SaveOrder(o);
                if (o.Status == "Одобрена" && oldStatus != "Одобрена")
                    DatabaseHelper.AddNotification(o.ClientId, "Заявка одобрена",
                        $"Ваша заявка #{o.Id} на услугу «{services[cmbService.SelectedIndex].Name}» одобрена.");
                form.Close();
            };
            var btnClose = UIHelper.CreateButton("✕ Закрыть", false);
            btnClose.Location = new Point(180, y + 10);
            btnClose.Click += (s, ev) => form.Close();
            panel.Controls.Add(btnSave);
            panel.Controls.Add(btnClose);
            form.ShowDialog(this);
        }

        // ==================== РАСХОДЫ ====================
        private void BuildExpenses(Panel scroll)
        {
            scroll.Controls.Add(UIHelper.CreateTitle("Расходы компании"));
            var grid = UIHelper.CreateGrid();
            grid.Height = 400;
            grid.Dock = DockStyle.Top;
            RefreshExpensesGrid(grid);
            var btns = UIHelper.CreateButtonPanel();
            var btnAdd = UIHelper.CreateButton("Добавить");
            var btnEdit = UIHelper.CreateButton("Редактировать");
            var btnDel = UIHelper.CreateButton("Удалить", false);
            btnAdd.Click += (s, e) => { ShowExpenseDialog(null); RefreshExpensesGrid(grid); };
            btnEdit.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                var id = (int)grid.CurrentRow.Cells["Номер"].Value;
                ShowExpenseDialog(DatabaseHelper.GetExpenses().First(x => x.Id == id));
                RefreshExpensesGrid(grid);
            };
            btnDel.Click += (s, e) =>
            {
                if (grid.CurrentRow == null || !UIHelper.Confirm("Удалить расход?")) return;
                DatabaseHelper.DeleteExpense((int)grid.CurrentRow.Cells["Номер"].Value);
                RefreshExpensesGrid(grid);
            };
            btns.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDel });
            scroll.Controls.Add(grid);
            scroll.Controls.Add(btns);
        }

        private void RefreshExpensesGrid(DataGridView grid)
        {
            grid.DataSource = DatabaseHelper.GetExpenses().Select(x => new
            {
                Номер = x.Id,
                Название = x.Title,
                Сумма = x.Amount.ToString("N0") + " ₽",
                Дата = x.ExpenseDate,
                Категория = x.Category,
                Описание = x.Description
            }).ToList();
        }

        private void ShowExpenseDialog(Expense exp)
        {
            var form = UIHelper.CreateDialogForm(exp == null ? "Новый расход" : "Редактирование расхода", 480, 450);
            var panel = (Panel)UIHelper.GetDialogContent(form);
            int y = 15;
            var txtTitle = AddField(panel, "Название:", ref y);
            var txtAmount = AddField(panel, "Сумма:", ref y);
            var txtDate = AddField(panel, "Дата:", ref y);
            var txtCat = AddField(panel, "Категория:", ref y);
            var txtDesc = AddField(panel, "Описание:", ref y, 60);
            if (exp != null)
            {
                txtTitle.Text = exp.Title; txtAmount.Text = exp.Amount.ToString();
                txtDate.Text = exp.ExpenseDate; txtCat.Text = exp.Category; txtDesc.Text = exp.Description;
            }
            var btnSave = UIHelper.CreateButton("Сохранить");
            btnSave.Location = new Point(20, y + 10);
            btnSave.Click += (s, e) =>
            {
                var x = exp ?? new Expense();
                x.Title = txtTitle.Text;
                decimal.TryParse(txtAmount.Text, out var a); x.Amount = a;
                x.ExpenseDate = txtDate.Text; x.Category = txtCat.Text; x.Description = txtDesc.Text;
                DatabaseHelper.SaveExpense(x);
                form.Close();
            };
            var btnClose = UIHelper.CreateButton("✕ Закрыть", false);
            btnClose.Location = new Point(180, y + 10);
            btnClose.Click += (s, ev) => form.Close();
            panel.Controls.Add(btnSave);
            panel.Controls.Add(btnClose);
            form.ShowDialog(this);
        }

        // ==================== ДОХОДЫ ====================
        private void BuildIncomes(Panel scroll)
        {
            scroll.Controls.Add(UIHelper.CreateTitle("Доходы компании"));
            var grid = UIHelper.CreateGrid();
            grid.Height = 400;
            grid.Dock = DockStyle.Top;
            RefreshIncomesGrid(grid);
            var btns = UIHelper.CreateButtonPanel();
            var btnAdd = UIHelper.CreateButton("Добавить");
            var btnEdit = UIHelper.CreateButton("Редактировать");
            var btnDel = UIHelper.CreateButton("Удалить", false);
            btnAdd.Click += (s, e) => { ShowIncomeDialog(null); RefreshIncomesGrid(grid); };
            btnEdit.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                var id = (int)grid.CurrentRow.Cells["Номер"].Value;
                ShowIncomeDialog(DatabaseHelper.GetIncomes().First(x => x.Id == id));
                RefreshIncomesGrid(grid);
            };
            btnDel.Click += (s, e) =>
            {
                if (grid.CurrentRow == null || !UIHelper.Confirm("Удалить доход?")) return;
                DatabaseHelper.DeleteIncome((int)grid.CurrentRow.Cells["Номер"].Value);
                RefreshIncomesGrid(grid);
            };
            btns.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDel });
            scroll.Controls.Add(grid);
            scroll.Controls.Add(btns);
        }

        private void RefreshIncomesGrid(DataGridView grid)
        {
            grid.DataSource = DatabaseHelper.GetIncomes().Select(x => new
            {
                Номер = x.Id,
                Название = x.Title,
                Сумма = x.Amount.ToString("N0") + " ₽",
                Дата = x.IncomeDate,
                Заказ = x.OrderId,
                Описание = x.Description
            }).ToList();
        }

        private void ShowIncomeDialog(Income inc)
        {
            var form = UIHelper.CreateDialogForm(inc == null ? "Новый доход" : "Редактирование дохода", 480, 450);
            var panel = (Panel)UIHelper.GetDialogContent(form);
            int y = 15;
            var txtTitle = AddField(panel, "Название:", ref y);
            var txtAmount = AddField(panel, "Сумма:", ref y);
            var txtDate = AddField(panel, "Дата:", ref y);
            var txtOrder = AddField(panel, "ID заявки (необяз.):", ref y);
            var txtDesc = AddField(panel, "Описание:", ref y, 60);
            if (inc != null)
            {
                txtTitle.Text = inc.Title; txtAmount.Text = inc.Amount.ToString();
                txtDate.Text = inc.IncomeDate;
                txtOrder.Text = inc.OrderId?.ToString() ?? "";
                txtDesc.Text = inc.Description;
            }
            var btnSave = UIHelper.CreateButton("Сохранить");
            btnSave.Location = new Point(20, y + 10);
            btnSave.Click += (s, e) =>
            {
                var x = inc ?? new Income();
                x.Title = txtTitle.Text;
                decimal.TryParse(txtAmount.Text, out var a); x.Amount = a;
                x.IncomeDate = txtDate.Text;
                if (int.TryParse(txtOrder.Text, out var oid)) x.OrderId = oid; else x.OrderId = null;
                x.Description = txtDesc.Text;
                DatabaseHelper.SaveIncome(x);
                form.Close();
            };
            var btnClose = UIHelper.CreateButton("✕ Закрыть", false);
            btnClose.Location = new Point(180, y + 10);
            btnClose.Click += (s, ev) => form.Close();
            panel.Controls.Add(btnSave);
            panel.Controls.Add(btnClose);
            form.ShowDialog(this);
        }

        // ==================== УСЛУГИ ====================
        private void BuildServices(Panel scroll)
        {
            scroll.Controls.Add(UIHelper.CreateTitle("Услуги компании"));
            var split = new SplitContainer
            {
                Dock = DockStyle.Top,
                Height = 700,
                Orientation = Orientation.Horizontal
            };
            split.SplitterDistance = 198;

            var grid = UIHelper.CreateGrid();
            RefreshServicesGrid(grid);
            split.Panel1.Controls.Add(grid);

            var slotTitle = new Label
            {
                Text = "Свободные слоты (даты и время)",
                Font = Theme.SubtitleFont,
                Dock = DockStyle.Top,
                Height = 30
            };
            var slotGrid = UIHelper.CreateGrid();
            RefreshSlotsGrid(slotGrid);
            split.Panel2.Controls.Add(slotGrid);
            split.Panel2.Controls.Add(slotTitle);

            var btns = UIHelper.CreateButtonPanel();
            var btnAdd = UIHelper.CreateButton("Добавить услугу");
            var btnEdit = UIHelper.CreateButton("Редактировать");
            var btnDel = UIHelper.CreateButton("Удалить", false);
            var btnSlot = UIHelper.CreateButton("Добавить слот");
            var btnSlotDel = UIHelper.CreateButton("Удалить слот", false);

            btnAdd.Click += (s, e) => { ShowServiceDialog(null); RefreshServicesGrid(grid); };
            btnEdit.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                var id = (int)grid.CurrentRow.Cells["Номер"].Value;
                ShowServiceDialog(DatabaseHelper.GetServices().First(x => x.Id == id));
                RefreshServicesGrid(grid);
            };
            btnDel.Click += (s, e) =>
            {
                if (grid.CurrentRow == null || !UIHelper.Confirm("Удалить услугу?")) return;
                DatabaseHelper.DeleteService((int)grid.CurrentRow.Cells["Номер"].Value);
                RefreshServicesGrid(grid);
                RefreshSlotsGrid(slotGrid);
            };
            btnSlot.Click += (s, e) => { ShowSlotDialog(null); RefreshSlotsGrid(slotGrid); };
            btnSlotDel.Click += (s, e) =>
            {
                if (slotGrid.CurrentRow == null || !UIHelper.Confirm("Удалить слот?")) return;
                DatabaseHelper.DeleteServiceSlot((int)slotGrid.CurrentRow.Cells["Номер"].Value);
                RefreshSlotsGrid(slotGrid);
            };

            btns.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDel, btnSlot, btnSlotDel });
            scroll.Controls.Add(split);
            scroll.Controls.Add(btns);
        }

        private void RefreshServicesGrid(DataGridView grid)
        {
            grid.DataSource = DatabaseHelper.GetServices().Select(s => new
            {
                Номер = s.Id,
                Название = s.Name,
                Описание = s.Description,
                Цена = s.Price.ToString("N0") + " ₽",
                Длительность = s.DurationMinutes + " мин",
                Активна = s.IsActive ? "Да" : "Нет"
            }).ToList();
        }

        private void RefreshSlotsGrid(DataGridView grid, int? serviceId = null)
        {
            grid.DataSource = DatabaseHelper.GetServiceSlots(serviceId).Select(s => new
            {
                Номер = s.Id,
                Услуга = s.ServiceName,
                Дата = s.SlotDate,
                Начало = s.TimeStart,
                Конец = s.TimeEnd,
                Свободен = s.IsAvailable ? "Да" : "Нет",
                Цена = s.Price.ToString("N0") + " ₽"
            }).ToList();
        }

        private void ShowServiceDialog(Service svc)
        {
            var form = UIHelper.CreateDialogForm(svc == null ? "Новая услуга" : "Редактирование услуги", 480, 450);
            var panel = (Panel)UIHelper.GetDialogContent(form);
            int y = 15;
            var txtName = AddField(panel, "Название:", ref y);
            var txtDesc = AddField(panel, "Описание:", ref y, 60);
            var txtPrice = AddField(panel, "Цена:", ref y);
            var txtDur = AddField(panel, "Длительность (мин):", ref y);
            var chkActive = new CheckBox { Text = "Активна", Location = new Point(20, y), Checked = true };
            if (svc != null)
            {
                txtName.Text = svc.Name; txtDesc.Text = svc.Description;
                txtPrice.Text = svc.Price.ToString(); txtDur.Text = svc.DurationMinutes.ToString();
                chkActive.Checked = svc.IsActive;
            }
            panel.Controls.Add(chkActive);
            y += 35;
            var btnSave = UIHelper.CreateButton("Сохранить");
            btnSave.Location = new Point(20, y);
            btnSave.Click += (s, e) =>
            {
                var x = svc ?? new Service();
                x.Name = txtName.Text; x.Description = txtDesc.Text;
                decimal.TryParse(txtPrice.Text, out var p); x.Price = p;
                int.TryParse(txtDur.Text, out var d); x.DurationMinutes = d > 0 ? d : 60;
                x.IsActive = chkActive.Checked;
                DatabaseHelper.SaveService(x);
                form.Close();
            };
            var btnClose = UIHelper.CreateButton("✕ Закрыть", false);
            btnClose.Location = new Point(180, y);
            btnClose.Click += (s, ev) => form.Close();
            panel.Controls.Add(btnSave);
            panel.Controls.Add(btnClose);
            form.ShowDialog(this);
        }

        private void ShowSlotDialog(ServiceSlot slot)
        {
            var services = DatabaseHelper.GetServices(true);
            var form = UIHelper.CreateDialogForm("Слот услуги", 480, 400);
            var panel = (Panel)UIHelper.GetDialogContent(form);
            int y = 15;
            var cmbSvc = AddCombo(panel, "Услуга:", services.Select(s => s.Name).ToArray(), ref y);
            var txtDate = AddField(panel, "Дата (ГГГГ-ММ-ДД):", ref y);
            var txtStart = AddField(panel, "Начало:", ref y);
            var txtEnd = AddField(panel, "Конец:", ref y);
            var chkAvail = new CheckBox { Text = "Свободен", Location = new Point(20, y), Checked = true };
            panel.Controls.Add(chkAvail);
            y += 35;
            var btnSave = UIHelper.CreateButton("Сохранить");
            btnSave.Location = new Point(20, y);
            btnSave.Click += (s, e) =>
            {
                var x = slot ?? new ServiceSlot();
                x.ServiceId = services[cmbSvc.SelectedIndex].Id;
                x.SlotDate = txtDate.Text; x.TimeStart = txtStart.Text; x.TimeEnd = txtEnd.Text;
                x.IsAvailable = chkAvail.Checked;
                DatabaseHelper.SaveServiceSlot(x);
                form.Close();
            };
            var btnClose = UIHelper.CreateButton("✕ Закрыть", false);
            btnClose.Location = new Point(180, y);
            btnClose.Click += (s, ev) => form.Close();
            panel.Controls.Add(btnSave);
            panel.Controls.Add(btnClose);
            form.ShowDialog(this);
        }

        // ==================== СОТРУДНИКИ ====================
        private void BuildEmployees(Panel scroll)
        {
            scroll.Controls.Add(UIHelper.CreateTitle("Сотрудники"));
            var grid = UIHelper.CreateGrid();
            grid.Height = 450;
            grid.Dock = DockStyle.Top;
            RefreshEmployeesGrid(grid);
            var btns = UIHelper.CreateButtonPanel();
            var btnAdd = UIHelper.CreateButton("Добавить");
            var btnEdit = UIHelper.CreateButton("Редактировать");
            var btnDel = UIHelper.CreateButton("Удалить", false);
            btnAdd.Click += (s, e) => { ShowEmployeeDialog(null); RefreshEmployeesGrid(grid); };
            btnEdit.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                var id = (int)grid.CurrentRow.Cells["Номер"].Value;
                ShowEmployeeDialog(DatabaseHelper.GetEmployees().First(x => x.Id == id));
                RefreshEmployeesGrid(grid);
            };
            btnDel.Click += (s, e) =>
            {
                if (grid.CurrentRow == null || !UIHelper.Confirm("Удалить сотрудника?")) return;
                DatabaseHelper.DeleteEmployee((int)grid.CurrentRow.Cells["Номер"].Value);
                RefreshEmployeesGrid(grid);
            };
            btns.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDel });
            scroll.Controls.Add(grid);
            scroll.Controls.Add(btns);
        }

        private void RefreshEmployeesGrid(DataGridView grid)
        {
            grid.DataSource = DatabaseHelper.GetEmployees().Select(e => new
            {
                Номер = e.Id,
                ФИО = e.Fio,
                Должность = e.Position,
                СтавкаЧас = e.RatePerHour.ToString("N0") + " ₽",
                СтавкаУслуга = e.RatePerService.ToString("N0") + " ₽",
                Премия = e.Bonus.ToString("N0") + " ₽",
                Телефон = e.Phone,
                Почта = e.Email,
                Специализация = e.Specialization,
                Активен = e.IsActive ? "Да" : "Нет"
            }).ToList();
        }

        private void ShowEmployeeDialog(Employee emp)
        {
            var form = UIHelper.CreateDialogForm(emp == null ? "Новый сотрудник" : "Редактирование", 480, 550);
            var panel = (Panel)UIHelper.GetDialogContent(form);
            int y = 15;
            var txtFio = AddField(panel, "ФИО:", ref y);
            var txtPos = AddField(panel, "Должность:", ref y);
            var txtRh = AddField(panel, "Ставка/час:", ref y);
            var txtRs = AddField(panel, "Ставка/услуга:", ref y);
            var txtBonus = AddField(panel, "Премия:", ref y);
            var txtPhone = AddField(panel, "Телефон:", ref y);
            var txtEmail = AddField(panel, "Email:", ref y);
            var txtSpec = AddField(panel, "Специализация:", ref y);
            var chkActive = new CheckBox { Text = "Активен", Location = new Point(20, y), Checked = true };
            if (emp != null)
            {
                txtFio.Text = emp.Fio; txtPos.Text = emp.Position;
                txtRh.Text = emp.RatePerHour.ToString(); txtRs.Text = emp.RatePerService.ToString();
                txtBonus.Text = emp.Bonus.ToString(); txtPhone.Text = emp.Phone;
                txtEmail.Text = emp.Email; txtSpec.Text = emp.Specialization;
                chkActive.Checked = emp.IsActive;
            }
            panel.Controls.Add(chkActive);
            y += 35;
            var btnSave = UIHelper.CreateButton("Сохранить");
            btnSave.Location = new Point(20, y);
            btnSave.Click += (s, e) =>
            {
                var x = emp ?? new Employee();
                x.Fio = txtFio.Text; x.Position = txtPos.Text;
                decimal.TryParse(txtRh.Text, out var rh); x.RatePerHour = rh;
                decimal.TryParse(txtRs.Text, out var rs); x.RatePerService = rs;
                decimal.TryParse(txtBonus.Text, out var b); x.Bonus = b;
                x.Phone = txtPhone.Text; x.Email = txtEmail.Text; x.Specialization = txtSpec.Text;
                x.IsActive = chkActive.Checked;
                DatabaseHelper.SaveEmployee(x);
                form.Close();
            };
            var btnClose = UIHelper.CreateButton("✕ Закрыть", false);
            btnClose.Location = new Point(180, y);
            btnClose.Click += (s, ev) => form.Close();
            panel.Controls.Add(btnSave);
            panel.Controls.Add(btnClose);
            form.ShowDialog(this);
        }

        // ==================== ОЦЕНКИ ====================
        private void BuildRatings(Panel scroll)
        {
            scroll.Controls.Add(UIHelper.CreateTitle("Оценки клиентов"));
            var grid = UIHelper.CreateGrid();
            grid.Height = 400;
            grid.Dock = DockStyle.Top;
            RefreshRatingsGrid(grid);

            var btns = UIHelper.CreateButtonPanel();
            var btnReply = UIHelper.CreateButton("Ответить");
            var btnDel = UIHelper.CreateButton("Удалить", false);
            var btnRefresh = UIHelper.CreateButton("Обновить", false);

            btnReply.Click += (s, e) =>
            {
                if (grid.CurrentRow == null)
                {
                    UIHelper.ShowError("Выберите оценку для ответа.");
                    return;
                }
                int ratingId = (int)grid.CurrentRow.Cells["Номер"].Value;
                ReplyToRating(ratingId);
                RefreshRatingsGrid(grid);
            };

            btnDel.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                if (!UIHelper.Confirm("Удалить оценку?")) return;
                int id = (int)grid.CurrentRow.Cells["Номер"].Value;
                DeleteRating(id);
                RefreshRatingsGrid(grid);
            };

            btnRefresh.Click += (s, e) => RefreshRatingsGrid(grid);

            btns.Controls.AddRange(new Control[] { btnReply, btnDel, btnRefresh });
            scroll.Controls.Add(grid);
            scroll.Controls.Add(btns);
        }

        private void ReplyToRating(int ratingId)
        {
            int clientId = 0;
            string serviceName = "";

            using (var conn = new SqliteConnection("Data Source=" + DatabaseHelper.DbPath))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT r.ClientId, s.Name 
                                      FROM Ratings r
                                      JOIN Orders o ON r.OrderId = o.Id
                                      JOIN Services s ON o.ServiceId = s.Id
                                      WHERE r.Id = @id";
                    cmd.Parameters.AddWithValue("@id", ratingId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            clientId = reader.GetInt32(0);
                            serviceName = reader.GetString(1);
                        }
                        else
                        {
                            UIHelper.ShowError("Оценка не найдена.");
                            return;
                        }
                    }
                }
            }

            var form = UIHelper.CreateDialogForm("Ответ на отзыв", 450, 300);
            var panel = (Panel)UIHelper.GetDialogContent(form);
            int y = 15;
            panel.Controls.Add(new Label { Text = "Ваш ответ клиенту:", Location = new Point(20, y), AutoSize = true });
            y += 25;
            var txtReply = new TextBox { Location = new Point(20, y), Width = 400, Height = 120, Multiline = true, ScrollBars = ScrollBars.Vertical };
            Theme.StyleTextBox(txtReply);
            panel.Controls.Add(txtReply);
            y += 130;

            var btnSend = UIHelper.CreateButton("Отправить");
            btnSend.Location = new Point(20, y);
            btnSend.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtReply.Text))
                {
                    UIHelper.ShowError("Введите текст ответа.");
                    return;
                }
                DatabaseHelper.AddNotification(clientId,
                    "Ответ администратора на ваш отзыв",
                    $"Здравствуйте! Мы получили ваш отзыв на услугу «{serviceName}». Ответ администратора: {txtReply.Text}");
                UIHelper.ShowMessage("Ответ отправлен клиенту.");
                form.Close();
            };
            panel.Controls.Add(btnSend);

            var btnCancel = UIHelper.CreateButton("Отмена", false);
            btnCancel.Location = new Point(180, y);
            btnCancel.Click += (s, ev) => form.Close();
            panel.Controls.Add(btnCancel);

            form.ShowDialog(this);
        }

        private void RefreshRatingsGrid(DataGridView grid)
        {
            var list = new System.Collections.Generic.List<object>();
            using (var conn = new SqliteConnection("Data Source=" + DatabaseHelper.DbPath))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT r.Id, r.OrderId, u.Fio, s.Name, r.Score, r.Comment, r.CreatedAt
                                      FROM Ratings r
                                      JOIN Orders o ON r.OrderId = o.Id
                                      JOIN Users u ON r.ClientId = u.Id
                                      JOIN Services s ON o.ServiceId = s.Id
                                      ORDER BY r.Id DESC";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new
                            {
                                Номер = reader.GetInt32(0),
                                Заказ = reader.GetInt32(1),
                                Клиент = reader.GetString(2),
                                Услуга = reader.GetString(3),
                                Оценка = reader.GetInt32(4) + " ★",
                                Комментарий = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                Дата = reader.IsDBNull(6) ? "" : reader.GetString(6)
                            });
                        }
                    }
                }
            }
            grid.DataSource = list;
        }

        private void DeleteRating(int id)
        {
            using (var conn = new SqliteConnection("Data Source=" + DatabaseHelper.DbPath))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM Ratings WHERE Id = @id";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ==================== ОТЧЁТЫ (ручное позиционирование + адаптация) ====================
        private void BuildReports(Panel scroll)
        {
            int y = 0;
            var titleLabel = new Label
            {
                Text = "Отчёты",
                Font = Theme.TitleFont,
                ForeColor = Theme.TextDark,
                Location = new Point(20, y),
                AutoSize = true
            };
            scroll.Controls.Add(titleLabel);
            y += titleLabel.Height + 30;

            var tab = new TabControl
            {
                Location = new Point(20, y),
                Size = new Size(scroll.Width - 60, 550),
                Font = Theme.NormalFont,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            AddReportTab(tab, "Общий", BuildGeneralReport);
            AddReportTab(tab, "Заявки", BuildOrdersReport);
            AddReportTab(tab, "Финансы", BuildFinanceReport);
            AddReportTab(tab, "Клиенты", BuildClientsReport);
            AddReportTab(tab, "Сотрудники", BuildEmployeesReport);
            scroll.Controls.Add(tab);
        }

        private void AddReportTab(TabControl tab, string name, Func<string> reportBuilder)
        {
            var page = new TabPage(name) { BackColor = Theme.ContentBg };
            tab.TabPages.Add(page);

            // Панель для графика с возможностью прокрутки
            var graphPanel = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(page.Width - 40, 250),
                AutoScroll = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            page.Controls.Add(graphPanel);

            var chart = UIHelper.CreateChart("Диаграмма: " + name);
            // График делаем достаточно большим, чтобы при необходимости появлялась прокрутка
            chart.Location = new Point(0, 0);
            chart.Size = new Size(700, 400); // больше размера панели, поэтому появятся полосы
            chart.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            FillChart(name, chart);
            graphPanel.Controls.Add(chart);

            // Разделительная линия
            var separator = new Panel
            {
                Location = new Point(10, graphPanel.Bottom + 5),
                Size = new Size(page.Width - 40, 2),
                BackColor = Color.Gray,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            page.Controls.Add(separator);

            // Текстовое поле с отчётом (начало ниже)
            var txt = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = Theme.SmallFont,
                Location = new Point(10, separator.Bottom + 5), // начинается после разделителя
                Size = new Size(page.Width - 40, page.Height - separator.Bottom - 70), // оставляет место для кнопок
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Text = reportBuilder()
            };
            page.Controls.Add(txt);

            // Кнопки (опущены на 15 пикселей вниз)
            var btnPrint = UIHelper.CreateButton("Печать");
            btnPrint.Location = new Point(10, page.Height - 55);
            btnPrint.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnPrint.Click += (s, e) => UIHelper.PrintReport("Отчёт " + name, txt.Text);
            page.Controls.Add(btnPrint);

            var btnSave = UIHelper.CreateButton("Сохранить TXT", false);
            btnSave.Location = new Point(170, page.Height - 55);
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSave.Click += (s, e) => UIHelper.SaveReportToTxt(txt.Text, "Отчет_" + name + ".txt");
            page.Controls.Add(btnSave);

            // Обработчик изменения размера страницы для пересчёта размеров элементов
            page.SizeChanged += (s, e) =>
            {
                graphPanel.Size = new Size(page.Width - 40, 250);
                separator.Size = new Size(page.Width - 40, 2);
                separator.Location = new Point(10, graphPanel.Bottom + 5);
                txt.Location = new Point(10, separator.Bottom + 5);
                txt.Size = new Size(page.Width - 40, page.Height - separator.Bottom - 70);
            };
        }

        private void FillChart(string name, Chart chart)
        {
            chart.Series["Data"].Points.Clear();
            switch (name)
            {
                case "Общий":
                    chart.Series["Data"].Points.AddXY("Доходы", (double)DatabaseHelper.GetTotalIncome());
                    chart.Series["Data"].Points.AddXY("Расходы", (double)DatabaseHelper.GetTotalExpenses());
                    chart.Series["Data"].Points.AddXY("Заявки", DatabaseHelper.CountOrders());
                    break;
                case "Заявки":
                    foreach (var st in new[] { "Новая", "Одобрена", "В работе", "Выполнена", "Отменена" })
                        chart.Series["Data"].Points.AddXY(st, DatabaseHelper.CountOrders(st));
                    break;
                case "Финансы":
                    chart.Series["Data"].ChartType = SeriesChartType.Pie;
                    chart.Series["Data"].Points.AddXY("Доходы", (double)DatabaseHelper.GetTotalIncome());
                    chart.Series["Data"].Points.AddXY("Расходы", (double)DatabaseHelper.GetTotalExpenses());
                    break;
                case "Клиенты":
                    foreach (var c in DatabaseHelper.GetAllClients())
                        chart.Series["Data"].Points.AddXY(c.Fio, DatabaseHelper.GetOrders(c.Id).Count);
                    break;
                case "Сотрудники":
                    foreach (var e in DatabaseHelper.GetEmployees())
                        chart.Series["Data"].Points.AddXY(e.Fio, DatabaseHelper.GetOrders().Count(o => o.EmployeeId == e.Id));
                    break;
            }
        }

        private string BuildGeneralReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== ОБЩИЙ ОТЧЁТ CRM FIXBRO ===");
            sb.AppendLine("Дата: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
            sb.AppendLine();
            sb.AppendLine("Заявки: " + DatabaseHelper.CountOrders());
            sb.AppendLine("Клиенты: " + DatabaseHelper.CountClients());
            sb.AppendLine("Сотрудники: " + DatabaseHelper.CountEmployees());
            sb.AppendLine("Услуги: " + DatabaseHelper.CountServices());
            sb.AppendLine("Доходы: " + DatabaseHelper.GetTotalIncome().ToString("N2") + " руб.");
            sb.AppendLine("Расходы: " + DatabaseHelper.GetTotalExpenses().ToString("N2") + " руб.");
            sb.AppendLine("Прибыль: " + (DatabaseHelper.GetTotalIncome() - DatabaseHelper.GetTotalExpenses()).ToString("N2") + " руб.");
            return sb.ToString();
        }

        private string BuildOrdersReport()
        {
            var sb = new StringBuilder("=== ОТЧЁТ ПО ЗАЯВКАМ ===\r\n\r\n");
            foreach (var o in DatabaseHelper.GetOrders())
                sb.AppendLine($"№{o.Id} | {o.ClientFio} | {o.ServiceName} | {o.Status} | {o.ScheduledDate} {o.ScheduledTime} | {o.Price:N0} руб. | Мастер: {o.EmployeeFio} | {o.Address}");
            return sb.ToString();
        }

        private string BuildFinanceReport()
        {
            var sb = new StringBuilder("=== ФИНАНСОВЫЙ ОТЧЁТ ===\r\n\r\n--- Доходы ---\r\n");
            foreach (var i in DatabaseHelper.GetIncomes())
                sb.AppendLine($"{i.IncomeDate} | {i.Title} | {i.Amount:N0} руб. | {i.Description}");
            sb.AppendLine("\n--- Расходы ---");
            foreach (var e in DatabaseHelper.GetExpenses())
                sb.AppendLine($"{e.ExpenseDate} | {e.Title} | {e.Amount:N0} руб. | {e.Category} | {e.Description}");
            sb.AppendLine($"\nИтого доход: {DatabaseHelper.GetTotalIncome():N0} руб.");
            sb.AppendLine($"Итого расход: {DatabaseHelper.GetTotalExpenses():N0} руб.");
            return sb.ToString();
        }

        private string BuildClientsReport()
        {
            var sb = new StringBuilder("=== ОТЧЁТ ПО КЛИЕНТАМ ===\r\n\r\n");
            foreach (var c in DatabaseHelper.GetAllClients())
            {
                var orders = DatabaseHelper.GetOrders(c.Id);
                sb.AppendLine($"{c.Fio} | {c.Login} | {c.Phone} | Заявок: {orders.Count}");
                foreach (var o in orders)
                    sb.AppendLine($"  №{o.Id} {o.ServiceName} {o.Status} {o.Price:N0} руб.");
            }
            return sb.ToString();
        }

        private string BuildEmployeesReport()
        {
            var sb = new StringBuilder("=== ОТЧЁТ ПО СОТРУДНИКАМ ===\r\n\r\n");
            foreach (var e in DatabaseHelper.GetEmployees())
            {
                var cnt = DatabaseHelper.GetOrders().Count(o => o.EmployeeId == e.Id);
                sb.AppendLine($"{e.Fio} | {e.Position} | {e.RatePerHour:N0}/час | Премия: {e.Bonus:N0} | Заявок: {cnt}");
            }
            return sb.ToString();
        }

        // Вспомогательные методы
        private ComboBox AddCombo(Control parent, string label, string[] items, ref int y)
        {
            parent.Controls.Add(new Label { Text = label, Location = new Point(20, y), AutoSize = true });
            y += 22;
            var cmb = new ComboBox { Location = new Point(20, y), Width = 420, DropDownStyle = ComboBoxStyle.DropDownList };
            cmb.Items.AddRange(items);
            if (items.Length > 0) cmb.SelectedIndex = 0;
            parent.Controls.Add(cmb);
            y += 35;
            return cmb;
        }

        private TextBox AddField(Control parent, string label, ref int y, int height = 28)
        {
            parent.Controls.Add(new Label { Text = label, Location = new Point(20, y), AutoSize = true });
            y += 22;
            var tb = new TextBox { Location = new Point(20, y), Width = 420, Height = height, Multiline = height > 28 };
            if (height > 28) tb.Height = height;
            Theme.StyleTextBox(tb);
            parent.Controls.Add(tb);
            y += height + 8;
            return tb;
        }
    }
}