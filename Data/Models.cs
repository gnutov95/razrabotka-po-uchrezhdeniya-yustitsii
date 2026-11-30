using System;
using System.Data.SQLite;

namespace JusticeRegistry
{
    internal static class Sql
    {
        public static object N(object value) => value ?? DBNull.Value;

        public static string S(SQLiteDataReader r, string name)
        {
            int i = r.GetOrdinal(name);
            return r.IsDBNull(i) ? null : r.GetString(i);
        }

        public static int? I(SQLiteDataReader r, string name)
        {
            int i = r.GetOrdinal(name);
            return r.IsDBNull(i) ? (int?)null : (int)Convert.ToInt32(r.GetValue(i));
        }

        public static long L(SQLiteDataReader r, string name) => r.GetInt64(r.GetOrdinal(name));

        public static double? D(SQLiteDataReader r, string name)
        {
            int i = r.GetOrdinal(name);
            return r.IsDBNull(i) ? (double?)null : r.GetDouble(i);
        }

        public static bool B(SQLiteDataReader r, string name)
        {
            int i = r.GetOrdinal(name);
            return !r.IsDBNull(i) && Convert.ToInt64(r.GetValue(i)) != 0;
        }

        public static DateTime? Dt(SQLiteDataReader r, string name)
        {
            string s = S(r, name);
            return string.IsNullOrEmpty(s) ? (DateTime?)null : DateTime.Parse(s);
        }

        public static string DtToStr(DateTime? d) => d.HasValue ? d.Value.ToString("yyyy-MM-dd") : null;
    }

    internal class Building
    {
        public string Kadastr { get; set; }
        public string Address { get; set; }
        public string District { get; set; }
        public double? Land { get; set; }
        public int? Year { get; set; }
        public string Material { get; set; }
        public string Base { get; set; }
        public int? Wear { get; set; }
        public int? Flow { get; set; }
        public double? Line { get; set; }
        public double? Square { get; set; }
        public int? Flats { get; set; }
        public bool Elevator { get; set; }
        public string Picture { get; set; }
        public string Comment { get; set; }

        public override string ToString() => Kadastr + " — " + Address;
    }

    internal class Flat
    {
        public string Kadastr { get; set; }
        public int FlatNumber { get; set; }
        public int? Storey { get; set; }
        public int? Rooms { get; set; }
        public double? SquareFlat { get; set; }
        public double? Dwell { get; set; }
        public double? Branch { get; set; }
        public double? Balcony { get; set; }
        public double? Height { get; set; }

        public override string ToString() => "Кв. " + FlatNumber + (SquareFlat.HasValue ? " (" + SquareFlat + " м²)" : "");

        public string FlatNumberLabel => "Кв. " + FlatNumber + (SquareFlat.HasValue ? " (" + SquareFlat + " м²)" : "");
    }

    internal class Owner
    {
        public int OwnerID { get; set; }
        public string FioHost { get; set; }
        public string Passport { get; set; }
        public int? Born { get; set; }

        public override string ToString() => FioHost;
    }

    internal class OwnershipRecord
    {
        public int RecordID { get; set; }
        public string Kadastr { get; set; }
        public int FlatNumber { get; set; }
        public int OwnerID { get; set; }
        public int? Record { get; set; }
        public string Document { get; set; }
        public DateTime? DateDoc { get; set; }
        public double? Part { get; set; }
        public DateTime? DateTerminated { get; set; }

        public bool IsActive => !DateTerminated.HasValue;
    }

    /// <summary>Строка сводного списка прав для таблицы на главной форме.</summary>
    internal class OwnershipView
    {
        public int RecordID { get; set; }
        public string Kadastr { get; set; }
        public int FlatNumber { get; set; }
        public string Address { get; set; }
        public string OwnerName { get; set; }
        public int? Record { get; set; }
        public string Document { get; set; }
        public DateTime? DateDoc { get; set; }
        public double? Part { get; set; }
        public DateTime? DateTerminated { get; set; }
        public string Status => DateTerminated.HasValue ? "прекращено" : "действует";

        public bool IsActiveNow => !DateTerminated.HasValue;
    }
}
