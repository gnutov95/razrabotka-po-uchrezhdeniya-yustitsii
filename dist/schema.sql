-- Схема базы данных «Учреждение юстиции — регистрация прав на квартиры».
-- СУБД: SQLite 3. Используется приложением и приведена здесь для отчётности.

PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Building (
    Kadastr     TEXT    NOT NULL PRIMARY KEY,
    Address     TEXT    NOT NULL,
    District    TEXT        NULL,
    Land        REAL        NULL,
    Year        INTEGER     NULL,
    Material    TEXT        NULL,
    Base        TEXT        NULL,
    Wear        INTEGER     NULL,
    Flow        INTEGER     NULL,
    Line        REAL        NULL,
    Square      REAL        NULL,
    Flats       INTEGER     NULL,
    Elevator    INTEGER     NOT NULL DEFAULT 0,
    Picture     TEXT        NULL,
    Comment     TEXT        NULL
);

CREATE TABLE IF NOT EXISTS Flat (
    Kadastr     TEXT    NOT NULL,
    Flat        INTEGER NOT NULL,
    Storey      INTEGER     NULL,
    Rooms       INTEGER     NULL,
    SquareFlat  REAL        NULL,
    Dwell       REAL        NULL,
    Branch      REAL        NULL,
    Balcony     REAL        NULL,
    Height      REAL        NULL,
    PRIMARY KEY (Kadastr, Flat),
    FOREIGN KEY (Kadastr) REFERENCES Building (Kadastr) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Owner (
    OwnerID     INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    FioHost     TEXT    NOT NULL,
    Passport    TEXT        NULL,
    Born        INTEGER     NULL
);

CREATE TABLE IF NOT EXISTS OwnershipRecord (
    RecordID       INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    Kadastr        TEXT    NOT NULL,
    Flat           INTEGER NOT NULL,
    OwnerID        INTEGER NOT NULL,
    Record         INTEGER     NULL,
    Document       TEXT        NULL,
    DateDoc        TEXT        NULL,
    Part           REAL        NULL,
    DateTerminated TEXT        NULL,
    FOREIGN KEY (Kadastr, Flat) REFERENCES Flat (Kadastr, Flat) ON DELETE CASCADE,
    FOREIGN KEY (OwnerID) REFERENCES Owner (OwnerID) ON DELETE RESTRICT
);

CREATE INDEX IF NOT EXISTS IX_Flat_FK      ON Flat (Kadastr);
CREATE INDEX IF NOT EXISTS IX_Record_Flat  ON OwnershipRecord (Kadastr, Flat);
CREATE INDEX IF NOT EXISTS IX_Record_Owner ON OwnershipRecord (OwnerID);
