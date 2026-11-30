using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace JusticeRegistry
{
    internal partial class MainForm
    {
        private DataGridView _gridOwners;
        private TextBox _txtOwnerFilter;
        private List<Owner> _owners = new List<Owner>();

        private TabPage BuildOwnersTab()
        {
            var page = new TabPage("Собственники") { Padding = new Padding(4) };
            var toolbar = NewToolbar();

            toolbar.Controls.Add(new Label { Text = "Поиск:", AutoSize = true, Padding = new Padding(3, 8, 3, 0) });
            _txtOwnerFilter = new TextBox { Width = 260, Margin = new Padding(3, 6, 3, 3) };
            _txtOwnerFilter.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; LoadOwners(); } };
            toolbar.Controls.Add(_txtOwnerFilter);
            toolbar.Controls.Add(NewButton("Найти", (s, e) => LoadOwners()));
            toolbar.Controls.Add(NewButton("Добавить", (s, e) => AddOwner()));
            toolbar.Controls.Add(NewButton("Изменить", (s, e) => EditSelectedOwner()));
            toolbar.Controls.Add(NewButton("Удалить", (s, e) => DeleteSelectedOwner()));
            toolbar.Controls.Add(NewButton("Права собственника", (s, e) => ShowOwnerRights()));

            _gridOwners = NewGrid();
            _gridOwners.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelectedOwner(); };

            page.Controls.Add(_gridOwners);
            page.Controls.Add(toolbar);
            return page;
        }

        private void LoadOwners()
        {
            try
            {
                string f = string.IsNullOrWhiteSpace(_txtOwnerFilter.Text) ? null : _txtOwnerFilter.Text.Trim();
                _owners = Repository.GetOwners(f);
                _gridOwners.DataSource = null;
                _gridOwners.DataSource = _owners;
                if (_gridOwners.Columns.Count > 0)
                {
                    _gridOwners.Columns["OwnerID"].Visible = false;
                    _gridOwners.Columns["FioHost"].HeaderText = "ФИО собственника";
                    _gridOwners.Columns["Passport"].HeaderText = "Паспортные данные";
                    _gridOwners.Columns["Born"].HeaderText = "Год рождения";
                }
            }
            catch (Exception ex) { UiHelp.Error("Не удалось загрузить собственников: " + ex.Message); }
        }

        private Owner SelectedOwner()
        {
            return _gridOwners.CurrentRow == null ? null : _gridOwners.CurrentRow.DataBoundItem as Owner;
        }

        private static List<FieldDef> OwnerFields() => new List<FieldDef>
        {
            new FieldDef("ФИО собственника"),
            new FieldDef("Паспортные данные"),
            new FieldDef("Год рождения", FieldKind.Int)
        };

        private static Dictionary<string, string> OwnerToDict(Owner o) => new Dictionary<string, string>
        {
            ["ФИО собственника"] = o.FioHost,
            ["Паспортные данные"] = o.Passport,
            ["Год рождения"] = UiHelp.Str(o.Born)
        };

        private void AddOwner()
        {
            var dlg = new EditDialog("Новый собственник", OwnerFields());
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            if (dlg.Values["ФИО собственника"].Trim().Length == 0) { UiHelp.Warn("ФИО обязательно."); return; }
            var o = new Owner
            {
                FioHost = dlg.Values["ФИО собственника"].Trim(),
                Passport = NullIfEmpty(dlg.Values["Паспортные данные"]),
                Born = UiHelp.ParseInt(dlg.Values["Год рождения"])
            };
            try { Repository.InsertOwner(o); LoadOwners(); }
            catch (Exception ex) { UiHelp.Error("Не удалось сохранить: " + ex.Message); }
        }

        private void EditSelectedOwner()
        {
            var sel = SelectedOwner();
            if (sel == null) { UiHelp.Warn("Выберите собственника."); return; }
            var dlg = new EditDialog("Собственник", OwnerFields(), OwnerToDict(sel));
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            if (dlg.Values["ФИО собственника"].Trim().Length == 0) { UiHelp.Warn("ФИО обязательно."); return; }
            sel.FioHost = dlg.Values["ФИО собственника"].Trim();
            sel.Passport = NullIfEmpty(dlg.Values["Паспортные данные"]);
            sel.Born = UiHelp.ParseInt(dlg.Values["Год рождения"]);
            try { Repository.UpdateOwner(sel); LoadOwners(); }
            catch (Exception ex) { UiHelp.Error("Не удалось сохранить: " + ex.Message); }
        }

        private void DeleteSelectedOwner()
        {
            var sel = SelectedOwner();
            if (sel == null) return;
            if (!UiHelp.Confirm("Удалить собственника «" + sel.FioHost + "»? При наличии зарегистрированных прав удаление запрещено.")) return;
            try { Repository.DeleteOwner(sel.OwnerID); LoadOwners(); }
            catch (Exception ex) { UiHelp.Error("Не удалось удалить: " + ex.Message); }
        }

        private void ShowOwnerRights()
        {
            var sel = SelectedOwner();
            if (sel == null) { UiHelp.Warn("Выберите собственника."); return; }
            _tabs.SelectedTab = _tabs.TabPages[2]; // «Записи о праве»
            ShowOwnerRecords(sel.OwnerID);
        }

        /// <summary>Показывает на вкладке «Записи о праве» все права выбранного собственника.</summary>
        private void ShowOwnerRecords(int ownerId)
        {
            _recordFilterKadastr = null;
            _recordFilterFlat = null;
            _chkActiveOnly.Checked = false;
            try
            {
                _records = Repository.GetOwnershipView(ownerId, false);
                _gridRecords.DataSource = null;
                _gridRecords.DataSource = _records;
            }
            catch (Exception ex) { UiHelp.Error("Не удалось загрузить записи: " + ex.Message); }
        }
    }
}
