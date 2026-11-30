using System.Drawing;
using System.Windows.Forms;

namespace JusticeRegistry
{
    /// <summary>
    /// Главное окно приложения: регистрация прав на квартиры.
    /// Вкладки: «Здания» → «Квартиры» → «Записи о праве» → «Собственники».
    /// Реализация разнесена по partial-файлам MainForm.*.cs.
    /// </summary>
    internal partial class MainForm : Form
    {
        private readonly TabControl _tabs = new TabControl { Dock = DockStyle.Fill };

        public MainForm()
        {
            Text = "Учреждение юстиции — регистрация прав на квартиры";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(900, 600);
            Font = new Font("Segoe UI", 9f);

            _tabs.TabPages.Add(BuildBuildingsTab());
            _tabs.TabPages.Add(BuildFlatsTab());
            _tabs.TabPages.Add(BuildRecordsTab());
            _tabs.TabPages.Add(BuildOwnersTab());
            _tabs.SelectedIndexChanged += (s, e) => OnTabChanged();

            Controls.Add(_tabs);
            Load += (s, e) => ReloadAll();
        }

        private void OnTabChanged()
        {
            string name = _tabs.SelectedTab == null ? "" : _tabs.SelectedTab.Text;
            if (name == "Записи о праве") LoadRecords();
            else if (name == "Собственники") LoadOwners();
        }

        private void ReloadAll()
        {
            LoadBuildings();
            LoadOwners();
        }

        // ---------- общие фабричные методы UI ----------

        private static DataGridView NewGrid() => new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            RowHeadersVisible = false,
            BackgroundColor = SystemColors.Window,
            BorderStyle = BorderStyle.None
        };

        private static FlowLayoutPanel NewToolbar() => new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 42,
            Padding = new Padding(6, 6, 6, 0),
            WrapContents = false
        };

        private static Button NewButton(string text, System.EventHandler onClick)
        {
            var b = new Button { Text = text, Width = 120, Height = 28, Margin = new Padding(3) };
            b.Click += onClick;
            return b;
        }

        private static string NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

        private static bool IsYes(string s) =>
            s != null && (s.Trim().Equals("да", System.StringComparison.OrdinalIgnoreCase) || s.Trim() == "1");
    }
}
