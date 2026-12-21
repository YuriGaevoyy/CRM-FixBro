using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CRM_FixBro.Helpers
{
    public static class KeyboardNavigation
    {
        public static void Enable(Control container)
        {
            container.KeyDown -= OnKeyDown;
            container.KeyDown += OnKeyDown;
            if (!container.Focused && container.CanFocus)
                container.Focus();
        }

        private static void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Up && e.KeyCode != Keys.Down &&
                e.KeyCode != Keys.Left && e.KeyCode != Keys.Right)
                return;

            var container = sender as Control;
            if (container == null) return;

            var controls = GetNavigableControls(container).ToList();
            if (controls.Count == 0) return;

            var current = Form.ActiveForm?.ActiveControl;
            if (current == null || !IsDescendantOf(current, container))
                current = controls[0];
            int index = controls.IndexOf(current);
            if (index < 0) index = 0;

            int next = index;
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Right)
                next = (index + 1) % controls.Count;
            else if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Left)
                next = (index - 1 + controls.Count) % controls.Count;

            controls[next]?.Focus();
            if (controls[next] is TextBox tb)
                tb.SelectAll();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private static bool IsDescendantOf(Control child, Control parent)
        {
            while (child != null)
            {
                if (child == parent) return true;
                child = child.Parent;
            }
            return false;
        }

        private static IEnumerable<Control> GetNavigableControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox || c is Button || c is ComboBox ||
                    c is DateTimePicker || c is NumericUpDown || c is CheckBox ||
                    c is RadioButton || c is ListBox || c is DataGridView)
                {
                    if (c.Visible && c.Enabled && c.TabStop)
                        yield return c;
                }
                foreach (var child in GetNavigableControls(c))
                    yield return child;
            }
        }
    }
}
