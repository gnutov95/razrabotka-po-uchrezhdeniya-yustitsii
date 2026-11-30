using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace JusticeRegistry
{
    internal partial class MainForm
    {
        private DataGridView _gridBuildings;
        private TextBox _txtBuildingFilter;
        private List<Building> _buildings = new List<Building>();

        private TabPage BuildBuildingsTab()
        {
            var page = new TabPage("Здания") { Padding = new Padding(4) };
            var toolbar = NewToolbar();

            toolbar.Controls.Add(new Label { Text = "Поиск:", AutoSize = true, Padding = new Padding(3, 8, 3, 0) });
            _txtBuildingFilter = new TextBox { Width = 260, Margin = new Padding(3, 6, 3, 3) };
            _txtBuildingFilter.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; LoadBuildings(); } };
            toolbar.Controls.Add(_txtBuildingFilter);
            toolbar.Controls.Add(NewButton("Найти", (s, e) => LoadBuildings()));
            toolbar.Controls.Add(NewButton("Добавить", (s, e) => AddBuilding()));
            toolbar.Controls.Add(NewButton("Изменить", (s, e) => EditSelectedBuilding()));
            toolbar.Controls.Add(NewButton("Удалить", (s, e) => DeleteSelectedBuilding()));
            toolbar.Controls.Add(NewButton("Обновить", (s, e) => ReloadAll()));

            _gridBuildings = NewGrid();
            _gridBuildings.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelectedBuilding(); };
            _gridBuildings.SelectionChanged += (s, e) => OnBuildingSelectionChanged();

            page.Controls.Add(_gridBuildings);
            page.Controls.Add(toolbar);
            return page;
        }

        private Building SelectedBuilding()
        {
            return _gridBuildings.CurrentRow == null ? null : _gridBuildings.CurrentRow.DataBoundItem as Building;
        }

        private void LoadBuildings()
        {
            try
            {
                string f = string.IsNullOrWhiteSpace(_txtBuildingFilter.Text) ? null : _txtBuildingFilter.Text.Trim();
                _buildings = Repository.GetBuildings(f);
                _gridBuildings.DataSource = null;
                _gridBuildings.DataSource = _buildings;
                ConfigureBuildingColumns();
                if (_gridBuildings.Rows.Count > 0) _gridBuildings.Rows[0].Selected = true;
            }
            catch (Exception ex) { UiHelp.Error("Не удалось загрузить здания: " + ex.Message); }
        }

        private void ConfigureBuildingColumns()
        {
            var g = _gridBuildings;
            if (g.Columns.Count == 0) return;
            g.Columns["Kadastr"].HeaderText = "Кадастровый номер";
            g.Columns["Address"].HeaderText = "Адрес";
            g.Columns["District"].HeaderText = "Район";
            g.Columns["Year"].HeaderText = "Год";
            g.Columns["Material"].HeaderText = "Материал стен";
            g.Columns["Flow"].HeaderText = "Этажей";
            g.Columns["Flats"].HeaderText = "Квартир";
            g.Columns["Elevator"].HeaderText = "Лифт";
            foreach (string hidden in new[] { "Land", "Base", "Wear", "Line", "Square", "Picture", "Comment" })
                g.Columns[hidden].Visible = false;
        }

        private void AddBuilding()
        {
            var dlg = new EditDialog("Новое здание", BuildingFields());
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            var b = DictToBuilding(dlg.Values);
            if (b == null) return;
            try
            {
                if (_buildings.Exists(x => x.Kadastr == b.Kadastr))
                { UiHelp.Warn("Здание с таким кадастровым номером уже есть."); return; }
                Repository.InsertBuilding(b);
                ReloadAll();
            }
            catch (Exception ex) { UiHelp.Error("Не удалось сохранить: " + ex.Message); }
        }

        private void EditSelectedBuilding()
        {
            var sel = SelectedBuilding();
            if (sel == null) { UiHelp.Warn("Сначала выберите здание."); return; }
            var dlg = new EditDialog("Здание " + sel.Kadastr, BuildingFields(), BuildingToDict(sel));
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            var b = DictToBuilding(dlg.Values);
            if (b == null) return;
            try { Repository.UpdateBuilding(b); ReloadAll(); }
            catch (Exception ex) { UiHelp.Error("Не удалось сохранить: " + ex.Message); }
        }

        private void DeleteSelectedBuilding()
        {
            var sel = SelectedBuilding();
            if (sel == null) return;
            if (!UiHelp.Confirm("Удалить здание " + sel.Kadastr + " и все его квартиры с историей прав?")) return;
            try { Repository.DeleteBuilding(sel.Kadastr); ReloadAll(); }
            catch (Exception ex) { UiHelp.Error("Не удалось удалить: " + ex.Message); }
        }

        private static List<FieldDef> BuildingFields() => new List<FieldDef>
        {
            new FieldDef("Кадастровый номер"),
            new FieldDef("Адрес"),
            new FieldDef("Район"),
            new FieldDef("Площадь участка", FieldKind.Double),
            new FieldDef("Год постройки", FieldKind.Int),
            new FieldDef("Материал стен"),
            new FieldDef("Материал фундамента"),
            new FieldDef("Износ, %", FieldKind.Int),
            new FieldDef("Число этажей", FieldKind.Int),
            new FieldDef("Расстояние от центра", FieldKind.Double),
            new FieldDef("Площадь нежилых, м²", FieldKind.Double),
            new FieldDef("Количество квартир", FieldKind.Int),
            new FieldDef("Наличие лифта (да/нет)"),
            new FieldDef("Примечания")
        };

        private static Dictionary<string, string> BuildingToDict(Building b) => new Dictionary<string, string>
        {
            ["Кадастровый номер"] = b.Kadastr,
            ["Адрес"] = b.Address,
            ["Район"] = b.District,
            ["Площадь участка"] = UiHelp.Str(b.Land),
            ["Год постройки"] = UiHelp.Str(b.Year),
            ["Материал стен"] = b.Material,
            ["Материал фундамента"] = b.Base,
            ["Износ, %"] = UiHelp.Str(b.Wear),
            ["Число этажей"] = UiHelp.Str(b.Flow),
            ["Расстояние от центра"] = UiHelp.Str(b.Line),
            ["Площадь нежилых, м²"] = UiHelp.Str(b.Square),
            ["Количество квартир"] = UiHelp.Str(b.Flats),
            ["Наличие лифта (да/нет)"] = b.Elevator ? "да" : "нет",
            ["Примечания"] = b.Comment
        };

        private Building DictToBuilding(Dictionary<string, string> v)
        {
            string kad = v["Кадастровый номер"].Trim();
            if (kad.Length == 0) { UiHelp.Warn("Кадастровый номер обязателен."); return null; }
            if (v["Адрес"].Trim().Length == 0) { UiHelp.Warn("Адрес обязателен."); return null; }
            return new Building
            {
                Kadastr = kad,
                Address = v["Адрес"].Trim(),
                District = NullIfEmpty(v["Район"]),
                Land = UiHelp.ParseDouble(v["Площадь участка"]),
                Year = UiHelp.ParseInt(v["Год постройки"]),
                Material = NullIfEmpty(v["Материал стен"]),
                Base = NullIfEmpty(v["Материал фундамента"]),
                Wear = UiHelp.ParseInt(v["Износ, %"]),
                Flow = UiHelp.ParseInt(v["Число этажей"]),
                Line = UiHelp.ParseDouble(v["Расстояние от центра"]),
                Square = UiHelp.ParseDouble(v["Площадь нежилых, м²"]),
                Flats = UiHelp.ParseInt(v["Количество квартир"]),
                Elevator = IsYes(v["Наличие лифта (да/нет)"]),
                Comment = NullIfEmpty(v["Примечания"])
            };
        }

    }
}
