using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace JusticeRegistry
{
    /// <summary>
    /// Репозиторий для таблиц Owner и OwnershipRecord.
    /// </summary>
    internal static partial class Repository
    {
        // ------------------------- Owner ------------------------

        public static List<Owner> GetOwners(string filter = null)
        {
            var list = new List<Owner>();
            using (var conn = Database.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"SELECT * FROM Owner
                    WHERE (@f IS NULL OR FioHost LIKE @like OR Passport LIKE @like)
                    ORDER BY FioHost;";
                cmd.Parameters.AddWithValue("@f", Sql.N(filter));
                cmd.Parameters.AddWithValue("@like", "%" + (filter ?? "") + "%");
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new Owner
                        {
                            OwnerID = (int)Sql.L(r, "OwnerID"),
                            FioHost = Sql.S(r, "FioHost"),
                            Passport = Sql.S(r, "Passport"),
                            Born = Sql.I(r, "Born")
                        });
            }
            return list;
        }

        public static int InsertOwner(Owner o)
        {
            using (var conn = Database.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"INSERT INTO Owner (FioHost, Passport, Born) VALUES (@Fio, @Pass, @Born);
                                    SELECT last_insert_rowid();";
                FillOwner(cmd, o);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static void UpdateOwner(Owner o)
        {
            using (var conn = Database.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE Owner SET FioHost=@Fio, Passport=@Pass, Born=@Born WHERE OwnerID=@ID;";
                FillOwner(cmd, o);
                cmd.Parameters.AddWithValue("@ID", o.OwnerID);
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteOwner(int ownerId)
        {
            using (var conn = Database.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Owner WHERE OwnerID=@ID;";
                cmd.Parameters.AddWithValue("@ID", ownerId);
                cmd.ExecuteNonQuery();
            }
        }

        private static void FillOwner(SQLiteCommand cmd, Owner o)
        {
            cmd.Parameters.AddWithValue("@Fio", o.FioHost);
            cmd.Parameters.AddWithValue("@Pass", Sql.N(o.Passport));
            cmd.Parameters.AddWithValue("@Born", Sql.N(o.Born));
        }

        // --------------------- OwnershipRecord ------------------

        public static List<OwnershipView> GetOwnershipView(int? ownerId = null, bool activeOnly = false,
            string kadastr = null, int? flatNumber = null)
        {
            var list = new List<OwnershipView>();
            using (var conn = Database.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT o.RecordID, o.Kadastr, o.Flat, b.Address, ow.FioHost,
                           o.Record, o.Document, o.DateDoc, o.Part, o.DateTerminated
                    FROM OwnershipRecord o
                    JOIN Building b ON b.Kadastr = o.Kadastr
                    JOIN Owner ow   ON ow.OwnerID = o.OwnerID
                    WHERE (@owner  IS NULL OR o.OwnerID = @owner)
                      AND (@kad    IS NULL OR o.Kadastr  = @kad)
                      AND (@flat   IS NULL OR o.Flat     = @flat)
                      AND (@active = 0 OR o.DateTerminated IS NULL)
                    ORDER BY b.Address, o.Flat, o.DateDoc;";
                cmd.Parameters.AddWithValue("@owner", Sql.N(ownerId));
                cmd.Parameters.AddWithValue("@kad", Sql.N(kadastr));
                cmd.Parameters.AddWithValue("@flat", Sql.N(flatNumber));
                cmd.Parameters.AddWithValue("@active", activeOnly ? 1 : 0);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new OwnershipView
                        {
                            RecordID = (int)Sql.L(r, "RecordID"),
                            Kadastr = Sql.S(r, "Kadastr"),
                            FlatNumber = (int)Sql.L(r, "Flat"),
                            Address = Sql.S(r, "Address"),
                            OwnerName = Sql.S(r, "FioHost"),
                            Record = Sql.I(r, "Record"),
                            Document = Sql.S(r, "Document"),
                            DateDoc = Sql.Dt(r, "DateDoc"),
                            Part = Sql.D(r, "Part"),
                            DateTerminated = Sql.Dt(r, "DateTerminated")
                        });
            }
            return list;
        }

        public static OwnershipRecord GetRecord(int recordId)
        {
            using (var conn = Database.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM OwnershipRecord WHERE RecordID=@ID;";
                cmd.Parameters.AddWithValue("@ID", recordId);
                using (var r = cmd.ExecuteReader())
                    if (r.Read())
                        return new OwnershipRecord
                        {
                            RecordID = (int)Sql.L(r, "RecordID"),
                            Kadastr = Sql.S(r, "Kadastr"),
                            FlatNumber = (int)Sql.L(r, "Flat"),
                            OwnerID = (int)Sql.L(r, "OwnerID"),
                            Record = Sql.I(r, "Record"),
                            Document = Sql.S(r, "Document"),
                            DateDoc = Sql.Dt(r, "DateDoc"),
                            Part = Sql.D(r, "Part"),
                            DateTerminated = Sql.Dt(r, "DateTerminated")
                        };
            }
            return null;
        }

        public static void InsertRecord(OwnershipRecord rec) => SaveRecord(rec, true);
        public static void UpdateRecord(OwnershipRecord rec) => SaveRecord(rec, false);

        private static void SaveRecord(OwnershipRecord rec, bool insert)
        {
            using (var conn = Database.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = insert
                    ? @"INSERT INTO OwnershipRecord
                        (Kadastr, Flat, OwnerID, Record, Document, DateDoc, Part, DateTerminated)
                        VALUES (@K, @F, @O, @Rec, @Doc, @DateDoc, @Part, @Term);"
                    : @"UPDATE OwnershipRecord SET
                        Record=@Rec, Document=@Doc, DateDoc=@DateDoc, Part=@Part, DateTerminated=@Term
                        WHERE RecordID=@ID;";
                cmd.Parameters.AddWithValue("@K", rec.Kadastr);
                cmd.Parameters.AddWithValue("@F", rec.FlatNumber);
                cmd.Parameters.AddWithValue("@O", rec.OwnerID);
                cmd.Parameters.AddWithValue("@Rec", Sql.N(rec.Record));
                cmd.Parameters.AddWithValue("@Doc", Sql.N(rec.Document));
                cmd.Parameters.AddWithValue("@DateDoc", Sql.N(Sql.DtToStr(rec.DateDoc)));
                cmd.Parameters.AddWithValue("@Part", Sql.N(rec.Part));
                cmd.Parameters.AddWithValue("@Term", Sql.N(Sql.DtToStr(rec.DateTerminated)));
                if (!insert)
                    cmd.Parameters.AddWithValue("@ID", rec.RecordID);
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteRecord(int recordId)
        {
            using (var conn = Database.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM OwnershipRecord WHERE RecordID=@ID;";
                cmd.Parameters.AddWithValue("@ID", recordId);
                cmd.ExecuteNonQuery();
            }
        }

    }
}
