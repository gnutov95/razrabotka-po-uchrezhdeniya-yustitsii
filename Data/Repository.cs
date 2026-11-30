using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace JusticeRegistry
{
    /// <summary>
    /// Репозиторий для работы с таблицами Building и Flat.
    /// </summary>
    internal static partial class Repository
    {
        // ----------------------- Building -----------------------

        public static List<Building> GetBuildings(string filter = null)
        {
            var list = new List<Building>();
            using (var conn = Database.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"SELECT * FROM Building
                    WHERE (@f IS NULL OR Kadastr LIKE @like OR Address LIKE @like)
                    ORDER BY Address;";
                cmd.Parameters.AddWithValue("@f", Sql.N(filter));
                cmd.Parameters.AddWithValue("@like", "%" + (filter ?? "") + "%");
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(MapBuilding(r));
            }
            return list;
        }

        private static Building MapBuilding(SQLiteDataReader r) => new Building
        {
            Kadastr = Sql.S(r, "Kadastr"),
            Address = Sql.S(r, "Address"),
            District = Sql.S(r, "District"),
            Land = Sql.D(r, "Land"),
            Year = Sql.I(r, "Year"),
            Material = Sql.S(r, "Material"),
            Base = Sql.S(r, "Base"),
            Wear = Sql.I(r, "Wear"),
            Flow = Sql.I(r, "Flow"),
            Line = Sql.D(r, "Line"),
            Square = Sql.D(r, "Square"),
            Flats = Sql.I(r, "Flats"),
            Elevator = Sql.B(r, "Elevator"),
            Picture = Sql.S(r, "Picture"),
            Comment = Sql.S(r, "Comment")
        };

        public static void InsertBuilding(Building b) => SaveBuilding(b, true);
        public static void UpdateBuilding(Building b) => SaveBuilding(b, false);

        private static void SaveBuilding(Building b, bool insert)
        {
            using (var conn = Database.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = insert
                    ? @"INSERT INTO Building
                        (Kadastr, Address, District, Land, Year, Material, Base, Wear, Flow, Line, Square, Flats, Elevator, Picture, Comment)
                        VALUES (@Kadastr, @Address, @District, @Land, @Year, @Material, @Base, @Wear, @Flow, @Line, @Square, @Flats, @Elevator, @Picture, @Comment);"
                    : @"UPDATE Building SET
                        Address=@Address, District=@District, Land=@Land, Year=@Year, Material=@Material,
                        Base=@Base, Wear=@Wear, Flow=@Flow, Line=@Line, Square=@Square, Flats=@Flats,
                        Elevator=@Elevator, Picture=@Picture, Comment=@Comment
                        WHERE Kadastr=@Kadastr;";
                cmd.Parameters.AddWithValue("@Kadastr", b.Kadastr);
                cmd.Parameters.AddWithValue("@Address", b.Address);
                cmd.Parameters.AddWithValue("@District", Sql.N(b.District));
                cmd.Parameters.AddWithValue("@Land", Sql.N(b.Land));
                cmd.Parameters.AddWithValue("@Year", Sql.N(b.Year));
                cmd.Parameters.AddWithValue("@Material", Sql.N(b.Material));
                cmd.Parameters.AddWithValue("@Base", Sql.N(b.Base));
                cmd.Parameters.AddWithValue("@Wear", Sql.N(b.Wear));
                cmd.Parameters.AddWithValue("@Flow", Sql.N(b.Flow));
                cmd.Parameters.AddWithValue("@Line", Sql.N(b.Line));
                cmd.Parameters.AddWithValue("@Square", Sql.N(b.Square));
                cmd.Parameters.AddWithValue("@Flats", Sql.N(b.Flats));
                cmd.Parameters.AddWithValue("@Elevator", b.Elevator ? 1 : 0);
                cmd.Parameters.AddWithValue("@Picture", Sql.N(b.Picture));
                cmd.Parameters.AddWithValue("@Comment", Sql.N(b.Comment));
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteBuilding(string kadastr)
        {
            using (var conn = Database.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Building WHERE Kadastr=@K;";
                cmd.Parameters.AddWithValue("@K", kadastr);
                cmd.ExecuteNonQuery();
            }
        }

        // ------------------------- Flat -------------------------

        public static List<Flat> GetFlats(string kadastr)
        {
            var list = new List<Flat>();
            using (var conn = Database.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM Flat WHERE Kadastr=@K ORDER BY Flat;";
                cmd.Parameters.AddWithValue("@K", kadastr);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new Flat
                        {
                            Kadastr = Sql.S(r, "Kadastr"),
                            FlatNumber = (int)Sql.L(r, "Flat"),
                            Storey = Sql.I(r, "Storey"),
                            Rooms = Sql.I(r, "Rooms"),
                            SquareFlat = Sql.D(r, "SquareFlat"),
                            Dwell = Sql.D(r, "Dwell"),
                            Branch = Sql.D(r, "Branch"),
                            Balcony = Sql.D(r, "Balcony"),
                            Height = Sql.D(r, "Height")
                        });
            }
            return list;
        }

        public static void InsertFlat(Flat f) => SaveFlat(f, true);
        public static void UpdateFlat(Flat f) => SaveFlat(f, false);

        private static void SaveFlat(Flat f, bool insert)
        {
            using (var conn = Database.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = insert
                    ? @"INSERT INTO Flat (Kadastr, Flat, Storey, Rooms, SquareFlat, Dwell, Branch, Balcony, Height)
                        VALUES (@Kadastr, @Flat, @Storey, @Rooms, @SquareFlat, @Dwell, @Branch, @Balcony, @Height);"
                    : @"UPDATE Flat SET Storey=@Storey, Rooms=@Rooms, SquareFlat=@SquareFlat,
                        Dwell=@Dwell, Branch=@Branch, Balcony=@Balcony, Height=@Height
                        WHERE Kadastr=@Kadastr AND Flat=@Flat;";
                cmd.Parameters.AddWithValue("@Kadastr", f.Kadastr);
                cmd.Parameters.AddWithValue("@Flat", f.FlatNumber);
                cmd.Parameters.AddWithValue("@Storey", Sql.N(f.Storey));
                cmd.Parameters.AddWithValue("@Rooms", Sql.N(f.Rooms));
                cmd.Parameters.AddWithValue("@SquareFlat", Sql.N(f.SquareFlat));
                cmd.Parameters.AddWithValue("@Dwell", Sql.N(f.Dwell));
                cmd.Parameters.AddWithValue("@Branch", Sql.N(f.Branch));
                cmd.Parameters.AddWithValue("@Balcony", Sql.N(f.Balcony));
                cmd.Parameters.AddWithValue("@Height", Sql.N(f.Height));
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteFlat(string kadastr, int flatNumber)
        {
            using (var conn = Database.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Flat WHERE Kadastr=@K AND Flat=@F;";
                cmd.Parameters.AddWithValue("@K", kadastr);
                cmd.Parameters.AddWithValue("@F", flatNumber);
                cmd.ExecuteNonQuery();
            }
        }

    }
}
