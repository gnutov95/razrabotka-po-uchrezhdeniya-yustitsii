using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace JusticeRegistry
{
    internal enum FieldKind { Text, Int, Double, Date }

    internal class FieldDef
    {
        public string Label;
        public FieldKind Kind;
        public bool ReadOnly;
        public FieldDef(string label, FieldKind kind = FieldKind.Text, bool readOnly = false)
        {
            Label = label; Kind = kind; ReadOnly = readOnly;
        }
    }

    /// <summary>
    /// Универсальная диалоговая форма для ввода/редактирования набора полей.
    /// Возвращает введённые значения как строки; преобразование типов выполняет вызывающий код.
    /// </summary>
    internal class EditDialog : Form
    {
        private readonly List<FieldDef> _defs;
        private readonly List<Control> _inputs = new List<Control>();

        public Dictionary<string, string> Values { get; } = new Dictionary<string, string>();

        public EditDialog(string title, List<FieldDef> defs, Dictionary<string, string> initial = null)
        {
            _defs = defs;
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 9f);
            ClientSize = new Size(520, Math.Max(160, 40 + defs.Count * 30));

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(12),
                AutoScroll = true
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            foreach (var def in defs)
            {
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
                layout.Controls.Add(new Label
                {
                    Text = def.Label,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Dock = DockStyle.Fill
                }, 0, layout.RowStyles.Count - 1);

                Control input;
                if (def.Kind == FieldKind.Date)
                {
                    var dtp = new DateTimePicker
                    {
                        Format = DateTimePickerFormat.Short,
                        Dock = DockStyle.Fill,
                        ShowCheckBox = true,
                        Checked = false
                    };
                    input = dtp;
                }
                else
                {
                    input = new TextBox { Dock = DockStyle.Fill, ReadOnly = def.ReadOnly };
                }

                if (initial != null && initial.ContainsKey(def.Label))
                {
                    SetValue(input, initial[def.Label], def.Kind);
                }

                _inputs.Add(input);
                layout.Controls.Add(input, 1, layout.RowStyles.Count - 1);
            }

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                Height = 46,
                Padding = new Padding(8)
            };
            var btnOk = new Button { Text = "Сохранить", DialogResult = DialogResult.OK, Width = 110 };
            var btnCancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Width = 90 };
            btnOk.Click += (s, e) => { if (Collect()) DialogResult = DialogResult.OK; };
            buttons.Controls.Add(btnOk);
            buttons.Controls.Add(btnCancel);

            Controls.Add(layout);
            Controls.Add(buttons);
            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }

        private static void SetValue(Control input, string text, FieldKind kind)
        {
            if (input is DateTimePicker dtp)
            {
                DateTime d;
                if (DateTime.TryParse(text, out d)) { dtp.Value = d; dtp.Checked = true; }
            }
            else input.Text = text;
        }

        private bool Collect()
        {
            Values.Clear();
            for (int i = 0; i < _defs.Count; i++)
            {
                var def = _defs[i];
                var input = _inputs[i];
                if (input is DateTimePicker dtp)
                {
                    Values[def.Label] = dtp.Checked ? dtp.Value.ToString("yyyy-MM-dd") : "";
                }
                else
                {
                    string txt = input.Text.Trim();
                    if (!def.ReadOnly && txt.Length == 0 &&
                        (def.Kind == FieldKind.Int || def.Kind == FieldKind.Double))
                    {
                        // пустые числовые поля допустимы (NULL)
                    }
                    Values[def.Label] = txt;
                }
            }
            return true;
        }
    }
}
