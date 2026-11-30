using System;
using System.Data.SQLite;
using System.IO;

namespace JusticeRegistry
{
    /// <summary>
    /// Точка доступа к базе данных SQLite. Файл БД создаётся рядом с исполняемым файлом.
    /// Схема и демонстрационные данные инициализируются при первом запуске.
    /// </summary>
    internal static class Database
    {
        private static readonly string DbFileName = "justice.db";

        /// <summary>Строка подключения к локальному файлу базы данных.</summary>
        public static string ConnectionString
        {
            get
            {
                var appDir = AppDomain.CurrentDomain.BaseDirectory;
                var builder = new SQLiteConnectionStringBuilder
                {
                    DataSource = Path.Combine(appDir, DbFileName),
                    ForeignKeys = true,
                    FailIfMissing = false,
                    Version = 3
                };
                return builder.ConnectionString;
            }
        }

        /// <summary>Возвращает открытое соединение с БД. Вызывающий код обязан освободить его.</summary>
        public static SQLiteConnection OpenConnection()
        {
            var connection = new SQLiteConnection(ConnectionString);
            connection.Open();
            using (var pragma = connection.CreateCommand())
            {
                pragma.CommandText = "PRAGMA foreign_keys = ON;";
                pragma.ExecuteNonQuery();
            }
            return connection;
        }

        /// <summary>
        /// Создаёт схему БД и заполняет её демонстрационными данными, если таблицы ещё отсутствуют.
        /// </summary>
        public static void Initialize()
        {
            using (var connection = OpenConnection())
            {
                ExecuteScript(connection, SchemaSql);

                long buildings = ScalarLong(connection, "SELECT COUNT(*) FROM Building;");
                if (buildings == 0)
                {
                    ExecuteScript(connection, SeedSql);
                }
            }
        }

        private static void ExecuteScript(SQLiteConnection connection, string sql)
        {
            using (var command = connection.CreateCommand())
            {
                command.CommandText = sql;
                command.ExecuteNonQuery();
            }
        }

        private static long ScalarLong(SQLiteConnection connection, string sql)
        {
            using (var command = connection.CreateCommand())
            {
                command.CommandText = sql;
                object result = command.ExecuteScalar();
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt64(result);
            }
        }

        // ------------------------------------------------------------------
        // Схема базы данных (4 таблицы в 3-й нормальной форме).
        // ------------------------------------------------------------------
        private const string SchemaSql = @"
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Building (
    Kadastr     TEXT    NOT NULL PRIMARY KEY,      -- кадастровый номер здания
    Address     TEXT    NOT NULL,                  -- адрес здания
    District    TEXT        NULL,                  -- район города
    Land        REAL        NULL,                  -- площадь земельного участка
    Year        INTEGER     NULL,                  -- год постройки
    Material    TEXT        NULL,                  -- материал стен
    Base        TEXT        NULL,                  -- материал фундамента
    Wear        INTEGER     NULL,                  -- износ, %
    Flow        INTEGER     NULL,                  -- число этажей
    Line        REAL        NULL,                  -- расстояние от центра города
    Square      REAL        NULL,                  -- площадь нежилых помещений
    Flats       INTEGER     NULL,                  -- количество квартир
    Elevator    INTEGER     NOT NULL DEFAULT 0,    -- наличие лифта (0/1)
    Picture     TEXT        NULL,                  -- фото здания (путь к файлу)
    Comment     TEXT        NULL                   -- примечания
);

CREATE TABLE IF NOT EXISTS Flat (
    Kadastr     TEXT    NOT NULL,                  -- FK -> Building
    Flat        INTEGER NOT NULL,                  -- номер квартиры
    Storey      INTEGER     NULL,                  -- этаж
    Rooms       INTEGER     NULL,                  -- количество комнат
    SquareFlat  REAL        NULL,                  -- общая площадь
    Dwell       REAL        NULL,                  -- жилая площадь
    Branch      REAL        NULL,                  -- вспомогательная площадь
    Balcony     REAL        NULL,                  -- площадь балкона
    Height      REAL        NULL,                  -- высота
    PRIMARY KEY (Kadastr, Flat),
    FOREIGN KEY (Kadastr) REFERENCES Building (Kadastr) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Owner (
    OwnerID     INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    FioHost     TEXT    NOT NULL,                  -- ФИО собственника
    Passport    TEXT        NULL,                  -- паспортные данные
    Born        INTEGER     NULL                   -- год рождения
);

CREATE TABLE IF NOT EXISTS OwnershipRecord (
    RecordID    INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    Kadastr     TEXT    NOT NULL,                  -- FK -> Building
    Flat        INTEGER NOT NULL,                  -- номер квартиры
    OwnerID     INTEGER NOT NULL,                  -- FK -> Owner
    Record      INTEGER     NULL,                  -- номер записи о праве
    Document    TEXT        NULL,                  -- документ-основание
    DateDoc     TEXT        NULL,                  -- дата документа (ISO 8601)
    Part        REAL        NULL,                  -- доля, %
    DateTerminated TEXT     NULL,                  -- дата прекращения права (NULL = действующее)
    FOREIGN KEY (Kadastr, Flat) REFERENCES Flat (Kadastr, Flat) ON DELETE CASCADE,
    FOREIGN KEY (OwnerID) REFERENCES Owner (OwnerID) ON DELETE RESTRICT
);

CREATE INDEX IF NOT EXISTS IX_Flat_FK      ON Flat (Kadastr);
CREATE INDEX IF NOT EXISTS IX_Record_Flat  ON OwnershipRecord (Kadastr, Flat);
CREATE INDEX IF NOT EXISTS IX_Record_Owner ON OwnershipRecord (OwnerID);
";

        // ------------------------------------------------------------------
        // Демонстрационные данные.
        // ------------------------------------------------------------------
        private const string SeedSql = @"
INSERT INTO Building (Kadastr, Address, District, Land, Year, Material, Base, Wear, Flow, Line, Square, Flats, Elevator, Picture, Comment) VALUES
 ('77:01:0001001:1001', 'ул. Ленина, д. 10',          'Центральный', 1200.5, 1985, 'Кирпич', 'Бетон', 23, 9,  1.2, 340.0, 36, 1, NULL, 'Жилой дом серии II-49'),
 ('77:01:0001001:1002', 'пр. Мира, д. 25',            'Северный',     980.0, 2001, 'Панель', 'Бетон', 12, 12, 3.4, 210.5, 48, 1, NULL, 'Монолитно-панельный'),
 ('77:01:0001001:1003', 'ул. Садовая, д. 7, корп. 2', 'Западный',     640.0, 1968, 'Кирпич', 'Бетон', 41, 5,  5.1,  95.0, 20, 0, NULL, 'Дом без лифта');

INSERT INTO Flat (Kadastr, Flat, Storey, Rooms, SquareFlat, Dwell, Branch, Balcony, Height) VALUES
 ('77:01:0001001:1001',  1, 1, 2, 54.2, 30.1, 18.0, 6.1, 2.70),
 ('77:01:0001001:1001',  2, 1, 3, 72.8, 45.3, 20.5, 7.0, 2.70),
 ('77:01:0001001:1001', 15, 5, 1, 33.5, 18.0, 12.0, 3.5, 2.70),
 ('77:01:0001001:1002',  5, 2, 2, 61.0, 36.4, 19.2, 5.4, 2.75),
 ('77:01:0001001:1002',  8, 3, 3, 88.4, 54.0, 26.0, 8.4, 2.75),
 ('77:01:0001001:1003',  3, 2, 2, 49.6, 28.9, 16.2, 4.5, 2.65);

INSERT INTO Owner (FioHost, Passport, Born) VALUES
 ('Иванов Иван Иванович',       '45 10 123456, выд. ОВД Тверского р-на, 12.03.2005',   1978),
 ('Петрова Анна Сергеевна',     '45 11 654321, выд. ОВД Бабушкинского р-на, 07.09.2009', 1985),
 ('Сидоров Пётр Алексеевич',    '50 08 777888, выд. ОУФМС г. Химки, 22.01.2008',      1962),
 ('Кузнецова Мария Викторовна', '45 12 111223, выд. ОВД района Ясенево, 18.11.2012',   1990),
 ('ООО ""Ромашка""',            'ОГРН 1027700132195, ИНН 7701234567',                  NULL);

INSERT INTO OwnershipRecord (Kadastr, Flat, OwnerID, Record, Document, DateDoc, Part, DateTerminated) VALUES
 ('77:01:0001001:1001',  1, 1, 101, 'Договор купли-продажи № 15-1',                      '2010-05-12', 100, NULL),
 ('77:01:0001001:1001',  2, 2, 102, 'Договор дарения № 44',                              '2015-02-20', 60,  NULL),
 ('77:01:0001001:1001',  2, 3, 103, 'Свидетельство о праве на наследство',               '2015-02-20', 40,  NULL),
 ('77:01:0001001:1001', 15, 1, 104, 'Договор купли-продажи № 77',                        '2018-09-01', 100, '2021-04-10'),
 ('77:01:0001001:1001', 15, 4, 105, 'Договор купли-продажи № 77-A',                      '2021-04-10', 100, NULL),
 ('77:01:0001001:1002',  5, 4, 106, 'Договор участия в долевом строительстве № 9',       '2001-06-30', 100, NULL),
 ('77:01:0001001:1002',  8, 5, 107, 'Договор купли-продажи № 200',                       '2019-03-15', 100, NULL),
 ('77:01:0001001:1003',  3, 3, 108, 'Договор приватизации № 12',                         '1993-11-05', 100, NULL);
";


    }
}
