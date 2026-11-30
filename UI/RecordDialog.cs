using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace JusticeRegistry
{
    /// <summary>
    /// Диалог регистрации/редактирования записи о праве собственности.
    /// Квартира и собственник выбираются из выпадающих списков.
    /// </summary>
    internal class RecordDialog : Form
    {
        private readonly List<Building> _buildings;
        private readonly List<Flat> _allFlats;
        private readonly List<Owner> _owners;

        private ComboBox _cmbBuilding, _cmbFlat, _cmbOwner;
        private NumericUpDown _numRecord, _numPart;
        private TextBox _txtDocument;
        private DateTimePicker _dtDoc, _dtTerm;

        public OwnershipRecord Result { get; private set; }

        public RecordDialog(List<Owner> owners, List<Building> buildings, OwnershipRecord existing)
        {
            _buildings = buildings;
            _owners = owners;
            _allFlats = new List<Flat>();
            foreach (var b in buildings) _allFlats.AddRange(Repository.GetFlats(b.Kadastr));

            Text = existing == null ? "Регистрация права" : "Изменение записи о праве";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false;
            Font = new Font("Segoe UI", 9f);
            ClientSize = new Size(560, 390);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(12) };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            _cmbBuilding = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            _cmbBuilding.DisplayMember = "Address";
            _cmbBuilding.DataSource = _buildings;
            _cmbBuilding.SelectedIndexChanged += (s, e) => ReloadFlats();

            _cmbFlat = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            _cmbFlat.DisplayMember = "FlatNumberLabel";

            _cmbOwner = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            _cmbOwner.DisplayMember = "FioHost";
            _cmbOwner.DataSource = _owners;

            _numRecord = new NumericUpDown { Dock = DockStyle.Fill, Maximum = 1000000 };
            _txtDocument = new TextBox { Dock = DockStyle.Fill };
            _dtDoc = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = true };
            _dtTerm = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            _numPart = new NumericUpDown { Dock = DockStyle.Fill, Maximum = 100, DecimalPlaces = 2, Value = 100 };

            AddRow(layout, "Здание", _cmbBuilding);
            AddRow(layout, "Квартира", _cmbFlat);
            AddRow(layout, "Собственник", _cmbOwner);
            AddRow(layout, "№ записи о праве", _numRecord);
            AddRow(layout, "Документ-основание", _txtDocument);
            AddRow(layout, "Дата документа", _dtDoc);
            AddRow(layout, "Доля, %", _numPart);
            AddRow(layout, "Дата прекращения права", _dtTerm);

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Height = 46, Padding = new Padding(8) };
            var btnOk = new Button { Text = "Сохранить", Width = 110 };
            var btnCancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Width = 90 };
            btnOk.Click += (s, e) => { if (SaveResult()) DialogResult = DialogResult.OK; };
            buttons.Controls.Add(btnOk);
            buttons.Controls.Add(btnCancel);

            Controls.Add(layout);
            Controls.Add(buttons);
            AcceptButton = btnOk;
            CancelButton = btnCancel;

            if (existing != null) FillFrom(existing);
            else if (_buildings.Count > 0) _cmbBuilding.SelectedIndex = 0;
        }

        private static void AddRow(TableLayoutPanel layout, string label, Control control)
        {
            int row = layout.RowStyles.Count;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.Controls.Add(new Label { Text = label, TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, row);
            layout.Controls.Add(control, 1, row);
        }

        private void ReloadFlats()
        {
            var b = _cmbBuilding.SelectedItem as Building;
            var flats = b == null ? new List<Flat>() : _allFlats.FindAll(f => f.Kadastr == b.Kadastr);
            _cmbFlat.DataSource = null;
            _cmbFlat.DataSource = flats;
            _cmbFlat.DisplayMember = "FlatNumberLabel";
        }

        private void FillFrom(OwnershipRecord existing)
        {
            for (int i = 0; i < _buildings.Count; i++)
                if (_buildings[i].Kadastr == existing.Kadastr) { _cmbBuilding.SelectedIndex = i; break; }
            ReloadFlats();
            for (int i = 0; i < _cmbFlat.Items.Count; i++)
                if ((_cmbFlat.Items[i] as Flat)?.FlatNumber == existing.FlatNumber) { _cmbFlat.SelectedIndex = i; break; }
            for (int i = 0; i < _owners.Count; i++)
                if (_owners[i].OwnerID == existing.OwnerID) { _cmbOwner.SelectedIndex = i; break; }

            if (existing.Record.HasValue) _numRecord.Value = existing.Record.Value;
            _txtDocument.Text = existing.Document;
            if (existing.DateDoc.HasValue) { _dtDoc.Value = existing.DateDoc.Value; _dtDoc.Checked = true; }
            if (existing.Part.HasValue) _numPart.Value = (decimal)Math.Min(100, Math.Max(0, existing.Part.Value));
            if (existing.DateTerminated.HasValue) { _dtTerm.Value = existing.DateTerminated.Value; _dtTerm.Checked = true; }
        }

        private bool SaveResult()
        {
            var b = _cmbBuilding.SelectedItem as Building;
            var f = _cmbFlat.SelectedItem as Flat;
            var o = _cmbOwner.SelectedItem as Owner;
            if (b == null || f == null || o == null)
            { UiHelp.Warn("Выберите здание, квартиру и собственника."); return false; }
            if (!_dtDoc.Checked)
            { UiHelp.Warn("Укажите дату документа."); return false; }
            if (_dtTerm.Checked && _dtTerm.Value.Date < _dtDoc.Value.Date)
            { UiHelp.Warn("Дата прекращения не может быть раньше даты документа."); return false; }

            Result = new OwnershipRecord
            {
                Kadastr = b.Kadastr,
                FlatNumber = f.FlatNumber,
                OwnerID = o.OwnerID,
                Record = (int)_numRecord.Value,
                Document = _txtDocument.Text.Trim(),
                DateDoc = _dtDoc.Value.Date,
                Part = (double)_numPart.Value,
                DateTerminated = _dtTerm.Checked ? _dtTerm.Value.Date : (DateTime?)null
            };
            return true;
        }

    }
}
