using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace JusticeRegistry
{
    internal partial class MainForm
    {
        private DataGridView _gridFlats;
        private Label _lblSelectedBuilding;
        private List<Flat> _flats = new List<Flat>();
        private Building _currentBuilding;

        private TabPage BuildFlatsTab()
        {
            var page = new TabPage("Квартиры") { Padding = new Padding(4) };

            _lblSelectedBuilding = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                Padding = new Padding(6, 8, 0, 0),
                Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold)
            };

            var toolbar = NewToolbar();
            toolbar.Controls.Add(NewButton("Добавить", (s, e) => AddFlat()));
            toolbar.Controls.Add(NewButton("Изменить", (s, e) => EditSelectedFlat()));
            toolbar.Controls.Add(NewButton("Удалить", (s, e) => DeleteSelectedFlat()));
            toolbar.Controls.Add(NewButton("Права на квартиру", (s, e) => ShowFlatRights()));

            _gridFlats = NewGrid();
            _gridFlats.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelectedFlat(); };

            page.Controls.Add(_gridFlats);
            page.Controls.Add(toolbar);
            page.Controls.Add(_lblSelectedBuilding);
            return page;
        }

        private void OnBuildingSelectionChanged()
        {
            _currentBuilding = SelectedBuilding();
            _lblSelectedBuilding.Text = _currentBuilding == null
                ? "Здание не выбрано"
                : "Здание: " + _currentBuilding.Kadastr + " — " + _currentBuilding.Address;
            LoadFlats();
        }

        private void LoadFlats()
        {
            try
            {
                _flats = _currentBuilding == null ? new List<Flat>() : Repository.GetFlats(_currentBuilding.Kadastr);
                _gridFlats.DataSource = null;
                _gridFlats.DataSource = _flats;
                if (_gridFlats.Columns.Count > 0)
                {
                    _gridFlats.Columns["Kadastr"].Visible = false;
                    _gridFlats.Columns["FlatNumber"].HeaderText = "№ квартиры";
                    _gridFlats.Columns["Storey"].HeaderText = "Этаж";
                    _gridFlats.Columns["Rooms"].HeaderText = "Комнат";
                    _gridFlats.Columns["SquareFlat"].HeaderText = "Общая, м²";
                    _gridFlats.Columns["Dwell"].HeaderText = "Жилая, м²";
                    _gridFlats.Columns["Branch"].HeaderText = "Вспомог., м²";
                    _gridFlats.Columns["Balcony"].HeaderText = "Балкон, м²";
                    _gridFlats.Columns["Height"].HeaderText = "Высота, м";
                }
            }
            catch (Exception ex) { UiHelp.Error("Не удалось загрузить квартиры: " + ex.Message); }
        }

        private Flat SelectedFlat()
        {
            return _gridFlats.CurrentRow == null ? null : _gridFlats.CurrentRow.DataBoundItem as Flat;
        }

        private static List<FieldDef> FlatFields() => new List<FieldDef>
        {
            new FieldDef("Номер квартиры", FieldKind.Int),
            new FieldDef("Этаж", FieldKind.Int),
            new FieldDef("Количество комнат", FieldKind.Int),
            new FieldDef("Общая площадь", FieldKind.Double),
            new FieldDef("Жилая площадь", FieldKind.Double),
            new FieldDef("Вспомогательная площадь", FieldKind.Double),
            new FieldDef("Площадь балкона", FieldKind.Double),
            new FieldDef("Высота", FieldKind.Double)
        };

        private void ShowFlatRights()
        {
            var sel = SelectedFlat();
            if (sel == null) { UiHelp.Warn("Выберите квартиру."); return; }
            _tabs.SelectedTab = _tabs.TabPages[2]; // «Записи о праве»
            LoadRecords(sel.Kadastr, sel.FlatNumber);
        }

        private void AddFlat()
        {
            if (_currentBuilding == null) { UiHelp.Warn("Сначала выберите здание на вкладке «Здания»."); return; }
            var dlg = new EditDialog("Новая квартира", FlatFields());
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            int? num = UiHelp.ParseInt(dlg.Values["Номер квартиры"]);
            if (!num.HasValue) { UiHelp.Warn("Укажите № квартиры."); return; }
            if (_flats.Exists(x => x.FlatNumber == num.Value)) { UiHelp.Warn("Такая квартира уже существует."); return; }
            var f = new Flat
            {
                Kadastr = _currentBuilding.Kadastr,
                FlatNumber = num.Value,
                Storey = UiHelp.ParseInt(dlg.Values["Этаж"]),
                Rooms = UiHelp.ParseInt(dlg.Values["Количество комнат"]),
                SquareFlat = UiHelp.ParseDouble(dlg.Values["Общая площадь"]),
                Dwell = UiHelp.ParseDouble(dlg.Values["Жилая площадь"]),
                Branch = UiHelp.ParseDouble(dlg.Values["Вспомогательная площадь"]),
                Balcony = UiHelp.ParseDouble(dlg.Values["Площадь балкона"]),
                Height = UiHelp.ParseDouble(dlg.Values["Высота"])
            };
            try { Repository.InsertFlat(f); LoadFlats(); }
            catch (Exception ex) { UiHelp.Error("Не удалось сохранить: " + ex.Message); }
        }

        private void EditSelectedFlat()
        {
            var sel = SelectedFlat();
            if (sel == null) { UiHelp.Warn("Выберите квартиру."); return; }
            var initial = new Dictionary<string, string>
            {
                ["Номер квартиры"] = UiHelp.Str(sel.FlatNumber),
                ["Этаж"] = UiHelp.Str(sel.Storey),
                ["Количество комнат"] = UiHelp.Str(sel.Rooms),
                ["Общая площадь"] = UiHelp.Str(sel.SquareFlat),
                ["Жилая площадь"] = UiHelp.Str(sel.Dwell),
                ["Вспомогательная площадь"] = UiHelp.Str(sel.Branch),
                ["Площадь балкона"] = UiHelp.Str(sel.Balcony),
                ["Высота"] = UiHelp.Str(sel.Height)
            };
            var fields = FlatFields();
            fields[0].ReadOnly = true; // номер квартиры — часть первичного ключа
            var dlg = new EditDialog("Квартира № " + sel.FlatNumber, fields, initial);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            sel.Storey = UiHelp.ParseInt(dlg.Values["Этаж"]);
            sel.Rooms = UiHelp.ParseInt(dlg.Values["Количество комнат"]);
            sel.SquareFlat = UiHelp.ParseDouble(dlg.Values["Общая площадь"]);
            sel.Dwell = UiHelp.ParseDouble(dlg.Values["Жилая площадь"]);
            sel.Branch = UiHelp.ParseDouble(dlg.Values["Вспомогательная площадь"]);
            sel.Balcony = UiHelp.ParseDouble(dlg.Values["Площадь балкона"]);
            sel.Height = UiHelp.ParseDouble(dlg.Values["Высота"]);
            try { Repository.UpdateFlat(sel); LoadFlats(); }
            catch (Exception ex) { UiHelp.Error("Не удалось сохранить: " + ex.Message); }
        }

        private void DeleteSelectedFlat()
        {
            var sel = SelectedFlat();
            if (sel == null) return;
            if (!UiHelp.Confirm("Удалить квартиру № " + sel.FlatNumber + " и все записи о правах на неё?")) return;
            try { Repository.DeleteFlat(sel.Kadastr, sel.FlatNumber); LoadFlats(); }
            catch (Exception ex) { UiHelp.Error("Не удалось удалить: " + ex.Message); }
        }

    }
}
