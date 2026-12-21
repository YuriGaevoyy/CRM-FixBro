using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CRM_FixBro.Helpers
{
    public static class UIHelper
    {
        public static Panel CreateScrollableContent()
        {
            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Theme.ContentBg,
                Padding = new Padding(20)
            };
            return scroll;
        }

        public static Label CreateTitle(string text)
        {
            return new Label
            {
                Text = text,
                Font = Theme.TitleFont,
                ForeColor = Theme.TextDark,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 15)
            };
        }

        public static DataGridView CreateGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                BackgroundColor = Theme.CardBg,
                BorderStyle = BorderStyle.None,
                Font = Theme.NormalFont,
                RowTemplate = { Height = 32 },
                ColumnHeadersHeight = 36,
                EnableHeadersVisualStyles = false
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Primary;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.SubtitleFont;
            grid.DefaultCellStyle.SelectionBackColor = Theme.PrimaryDark;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 252);
            return grid;
        }

        public static FlowLayoutPanel CreateButtonPanel()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(0, 10, 0, 10)
            };
        }

        public static Button CreateButton(string text, bool primary = true, int width = 140)
        {
            var btn = new Button { Text = text, Width = width, Height = 36, Margin = new Padding(5) };
            Theme.StyleButton(btn, primary);
            return btn;
        }

        public static Button CreateCloseButton(Form form)
        {
            var btn = CreateButton("✕ Закрыть", false, 120);
            btn.Click += (s, e) => form.Close();
            return btn;
        }

        public static void ShowMessage(string text, string title = "CRM FixBro")
        {
            MessageBox.Show(text, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowError(string text)
        {
            MessageBox.Show(text, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Confirm(string text)
        {
            return MessageBox.Show(text, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void SaveReportToTxt(string content, string defaultName)
        {
            using (var sfd = new SaveFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt",
                FileName = defaultName,
                Title = "Сохранить отчёт"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                    File.WriteAllText(sfd.FileName, content, Encoding.UTF8);
            }
        }

        public static void PrintReport(string title, string content)
        {
            var doc = content;
            var printDialog = new PrintDialog();
            var printDoc = new System.Drawing.Printing.PrintDocument();
            printDoc.DocumentName = title;
            int lineIndex = 0;
            var lines = doc.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            printDoc.PrintPage += (s, e) =>
            {
                float y = e.MarginBounds.Top;
                float lineHeight = Theme.NormalFont.GetHeight(e.Graphics);
                while (lineIndex < lines.Length && y + lineHeight < e.MarginBounds.Bottom)
                {
                    e.Graphics.DrawString(lines[lineIndex], Theme.NormalFont, Brushes.Black,
                        e.MarginBounds.Left, y);
                    y += lineHeight;
                    lineIndex++;
                }
                e.HasMorePages = lineIndex < lines.Length;
            };
            printDialog.Document = printDoc;
            if (printDialog.ShowDialog() == DialogResult.OK)
                printDoc.Print();
        }

        public static Chart CreateChart(string title, SeriesChartType chartType = SeriesChartType.Column)
        {
            var chart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.CardBg,
                MinimumSize = new Size(400, 280)
            };
            var area = new ChartArea("Main") { BackColor = Theme.CardBg };
            area.AxisX.LabelStyle.Font = Theme.SmallFont;
            area.AxisY.LabelStyle.Font = Theme.SmallFont;
            chart.ChartAreas.Add(area);
            var series = new Series("Data") { ChartType = chartType, ChartArea = "Main" };
            chart.Series.Add(series);
            chart.Titles.Add(new Title(title, Docking.Top, Theme.SubtitleFont, Theme.TextDark));
            chart.Legends.Add(new Legend { Docking = Docking.Bottom, Font = Theme.SmallFont });
            return chart;
        }

        // Новая версия CreateDialogForm с поддержкой прокрутки
        public static Form CreateDialogForm(string title, int width = 500, int height = 400)
        {
            var form = new Form
            {
                Text = title,
                Size = new Size(width, height),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Theme.ContentBg,
                Font = Theme.NormalFont,
                KeyPreview = true
            };
            KeyboardNavigation.Enable(form);

            // Основная панель с автопрокруткой
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(10),
                BackColor = Theme.ContentBg
            };
            form.Controls.Add(panel);

            // Перемещаем все элементы, добавляемые на форму, теперь на panel
            // Для этого сохраняем ссылку на panel в свойстве Tag формы (костыль, но работает)
            form.Tag = panel;
            return form;
        }

        // Вспомогательный метод для получения скроллируемой панели формы-диалога
        public static Control GetDialogContent(Form dialogForm)
        {
            return dialogForm.Tag as Control ?? dialogForm;
        }
    }
}