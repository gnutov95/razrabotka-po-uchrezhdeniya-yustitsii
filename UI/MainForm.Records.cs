using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace JusticeRegistry
{
    internal partial class MainForm
    {
        private DataGridView _gridRecords;
        private CheckBox _chkActiveOnly;
        private List<OwnershipView> _records = new List<OwnershipView>();
        private string _recordFilterKadastr;
        private int? _recordFilterFlat;

        private TabPage BuildRecordsTab()
        {
            var page = new TabPage("Записи о праве") { Padding = new Padding(4) };
            var toolbar = NewToolbar();

            _chkActiveOnly = new CheckBox { Text = "Только действующие", AutoSize = true, Padding = new Padding(6, 8, 6, 0), Checked = true };
            _chkActiveOnly.CheckedChanged += (s, e) => LoadRecords();
            toolbar.Controls.Add(_chkActiveOnly);
            toolbar.Controls.Add(NewButton("Регистрация права", (s, e) => AddRecord()));
            toolbar.Controls.Add(NewButton("Изменить", (s, e) => EditSelectedRecord()));
            toolbar.Controls.Add(NewButton("Прекратить право", (s, e) => TerminateSelectedRecord()));
            toolbar.Controls.Add(NewButton("Удалить запись", (s, e) => DeleteSelectedRecord()));
            toolbar.Controls.Add(NewButton("Показать все", (s, e) => { _recordFilterKadastr = null; _recordFilterFlat = null; LoadRecords(); }));

            _gridRecords = NewGrid();
            _gridRecords.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelectedRecord(); };

            page.Controls.Add(_gridRecords);
            page.Controls.Add(toolbar);
            return page;
        }

        private void LoadRecords(string kadastr = null, int? flatNumber = null)
        {
            if (kadastr != null) { _recordFilterKadastr = kadastr; _recordFilterFlat = flatNumber; }
            try
            {
                _records = Repository.GetOwnershipView(null, _chkActiveOnly.Checked, _recordFilterKadastr, _recordFilterFlat);
                _gridRecords.DataSource = null;
                _gridRecords.DataSource = _records;
                if (_gridRecords.Columns.Count > 0)
                {
                    _gridRecords.Columns["RecordID"].Visible = false;
                    _gridRecords.Columns["Kadastr"].Visible = false;
                    _gridRecords.Columns["Address"].HeaderText = "Адрес";
                    _gridRecords.Columns["FlatNumber"].HeaderText = "Кв.";
                    _gridRecords.Columns["OwnerName"].HeaderText = "Собственник";
                    _gridRecords.Columns["Record"].HeaderText = "№ записи";
                    _gridRecords.Columns["Document"].HeaderText = "Документ";
                    _gridRecords.Columns["DateDoc"].HeaderText = "Дата док.";
                    _gridRecords.Columns["Part"].HeaderText = "Доля, %";
                    _gridRecords.Columns["DateTerminated"].HeaderText = "Прекращено";
                    _gridRecords.Columns["Status"].HeaderText = "Статус";
                }
            }
            catch (Exception ex) { UiHelp.Error("Не удалось загрузить записи: " + ex.Message); }
        }

        private OwnershipView SelectedRecord()
        {
            return _gridRecords.CurrentRow == null ? null : _gridRecords.CurrentRow.DataBoundItem as OwnershipView;
        }

        /// <summary>Диалог регистрации права. Квартира и собственник выбираются из справочников.</summary>
        private void AddRecord()
        {
            var owners = Repository.GetOwners();
            if (owners.Count == 0) { UiHelp.Warn("Сначала добавьте собственников на вкладке «Собственники»."); return; }

            var buildings = Repository.GetBuildings();
            if (buildings.Count == 0) { UiHelp.Warn("Сначала добавьте здание."); return; }

            using (var dlg = new RecordDialog(owners, buildings, null))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try { Repository.InsertRecord(dlg.Result); LoadRecords(); }
                catch (Exception ex) { UiHelp.Error("Не удалось зарегистрировать право: " + ex.Message); }
            }
        }

        private void EditSelectedRecord()
        {
            var sel = SelectedRecord();
            if (sel == null) { UiHelp.Warn("Выберите запись."); return; }
            var existing = Repository.GetRecord(sel.RecordID);
            if (existing == null) return;
            var owners = Repository.GetOwners();
            var buildings = Repository.GetBuildings();
            using (var dlg = new RecordDialog(owners, buildings, existing))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                dlg.Result.RecordID = existing.RecordID;
                dlg.Result.Kadastr = existing.Kadastr;
                dlg.Result.FlatNumber = existing.FlatNumber;
                dlg.Result.OwnerID = existing.OwnerID;
                try { Repository.UpdateRecord(dlg.Result); LoadRecords(); }
                catch (Exception ex) { UiHelp.Error("Не удалось сохранить: " + ex.Message); }
            }
        }

        private void TerminateSelectedRecord()
        {
            var sel = SelectedRecord();
            if (sel == null) return;
            if (!sel.IsActiveNow) { UiHelp.Warn("Право уже прекращено."); return; }
            var existing = Repository.GetRecord(sel.RecordID);
            if (existing == null) return;
            var fields = new List<FieldDef> { new FieldDef("Дата прекращения права", FieldKind.Date) };
            var dlg = new EditDialog("Прекращение права № " + sel.Record, fields,
                new Dictionary<string, string> { ["Дата прекращения права"] = DateTime.Today.ToString("yyyy-MM-dd") });
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            var d = UiHelp.ParseDate(dlg.Values["Дата прекращения права"]);
            if (!d.HasValue) { UiHelp.Warn("Укажите дату."); return; }
            existing.DateTerminated = d;
            try { Repository.UpdateRecord(existing); LoadRecords(); }
            catch (Exception ex) { UiHelp.Error("Не удалось сохранить: " + ex.Message); }
        }

        private void DeleteSelectedRecord()
        {
            var sel = SelectedRecord();
            if (sel == null) return;
            if (!UiHelp.Confirm("Удалить запись о праве № " + sel.Record + "? (история будет потеряна)")) return;
            try { Repository.DeleteRecord(sel.RecordID); LoadRecords(); }
            catch (Exception ex) { UiHelp.Error("Не удалось удалить: " + ex.Message); }
        }

    }
}
