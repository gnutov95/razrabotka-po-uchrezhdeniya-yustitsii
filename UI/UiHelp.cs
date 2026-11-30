using System;
using System.Windows.Forms;

namespace JusticeRegistry
{
    /// <summary>Вспомогательные методы для интерфейса.</summary>
    internal static class UiHelp
    {
        public static void Info(string msg) =>
            MessageBox.Show(msg, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Warn(string msg) =>
            MessageBox.Show(msg, "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void Error(string msg) =>
            MessageBox.Show(msg, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool Confirm(string msg) =>
            MessageBox.Show(msg, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        public static string Str(object v) => v == null ? "" : v.ToString();

        public static int? ParseInt(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            int v;
            return int.TryParse(s.Trim(), out v) ? v : (int?)null;
        }

        public static double? ParseDouble(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            double v;
            return double.TryParse(s.Trim().Replace(',', '.'), System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out v) ? v : (double?)null;
        }

        public static DateTime? ParseDate(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            DateTime v;
            return DateTime.TryParse(s.Trim(), out v) ? v : (DateTime?)null;
        }
    }
}
