CREATE TABLE Filmler (
    FilmId      INT IDENTITY(1,1) PRIMARY KEY,
    Ad          NVARCHAR(150) NOT NULL,
    Tur         NVARCHAR(50)  NOT NULL,
    SureDakika  INT           NOT NULL CHECK (SureDakika > 0)
);

CREATE TABLE Salonlar (
    SalonId     INT IDENTITY(1,1) PRIMARY KEY,
    Ad          NVARCHAR(50)  NOT NULL UNIQUE
);

CREATE TABLE Koltuklar (
    KoltukId    INT IDENTITY(1,1) PRIMARY KEY,
    SalonId     INT     NOT NULL REFERENCES Salonlar(SalonId),
    Satir       CHAR(1) NOT NULL,
    Numara      INT     NOT NULL CHECK (Numara > 0),
    CONSTRAINT UQ_Koltuk UNIQUE (SalonId, Satir, Numara)
);

CREATE TABLE Seanslar (
    SeansId         INT IDENTITY(1,1) PRIMARY KEY,
    FilmId          INT           NOT NULL REFERENCES Filmler(FilmId),
    SalonId         INT           NOT NULL REFERENCES Salonlar(SalonId),
    BaslangicZamani DATETIME2     NOT NULL,
    Fiyat           DECIMAL(8,2)  NOT NULL CHECK (Fiyat >= 0)
);

CREATE TABLE Musteriler (
    MusteriId   INT IDENTITY(1,1) PRIMARY KEY,
    Ad          NVARCHAR(50)  NOT NULL,
    Soyad       NVARCHAR(50)  NOT NULL,
    Eposta      NVARCHAR(150) NOT NULL UNIQUE
);

CREATE TABLE Biletler (
    BiletId      INT IDENTITY(1,1) PRIMARY KEY,
    SeansId      INT          NOT NULL REFERENCES Seanslar(SeansId),
    KoltukId     INT          NOT NULL REFERENCES Koltuklar(KoltukId),
    MusteriId    INT          NOT NULL REFERENCES Musteriler(MusteriId),
    SatisZamani  DATETIME2    NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT UQ_SeansKoltuk UNIQUE (SeansId, KoltukId)
);

