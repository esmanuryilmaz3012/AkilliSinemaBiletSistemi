-- schema.sql: SinemaDb şemasının tek doğru kaynağı.
-- Boş bir SinemaDb üzerinde bir kez çalıştırılır.

CREATE TABLE Sehirler (
    SehirId INT IDENTITY(1,1) PRIMARY KEY,
    Ad      NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Sinemalar (
    SinemaId INT IDENTITY(1,1) PRIMARY KEY,
    SehirId  INT           NOT NULL REFERENCES Sehirler(SehirId),
    Ad       NVARCHAR(100) NOT NULL,
    Adres    NVARCHAR(250) NOT NULL,
    CONSTRAINT UQ_Sinema UNIQUE (SehirId, Ad)
);
CREATE TABLE Salonlar (
    SalonId      INT IDENTITY(1,1) PRIMARY KEY,
    SinemaId     INT          NOT NULL REFERENCES Sinemalar(SinemaId),
    Ad           NVARCHAR(50) NOT NULL,
    SatirSayisi  INT          NOT NULL CHECK (SatirSayisi BETWEEN 1 AND 26),
    KoltukSayisi INT          NOT NULL CHECK (KoltukSayisi BETWEEN 1 AND 30),
    CONSTRAINT UQ_Salon UNIQUE (SinemaId, Ad)
);

CREATE TABLE Koltuklar (
    KoltukId INT IDENTITY(1,1) PRIMARY KEY,
    SalonId  INT     NOT NULL REFERENCES Salonlar(SalonId),
    Satir    CHAR(1) NOT NULL,
    Numara   INT     NOT NULL CHECK (Numara > 0),
    CONSTRAINT UQ_Koltuk UNIQUE (SalonId, Satir, Numara)
);

CREATE TABLE Filmler (
    FilmId     INT IDENTITY(1,1) PRIMARY KEY,
    Ad         NVARCHAR(150) NOT NULL,
    Tur        NVARCHAR(50)  NOT NULL,
    SureDakika INT           NOT NULL CHECK (SureDakika > 0),
    PosterUrl  NVARCHAR(300) NULL
);

CREATE TABLE Seanslar (
    SeansId         INT IDENTITY(1,1) PRIMARY KEY,
    FilmId          INT          NOT NULL REFERENCES Filmler(FilmId),
    SalonId         INT          NOT NULL REFERENCES Salonlar(SalonId),
    BaslangicZamani DATETIME2    NOT NULL,
    Fiyat           DECIMAL(8,2) NOT NULL CHECK (Fiyat >= 0),
    CONSTRAINT UQ_SalonSaat UNIQUE (SalonId, BaslangicZamani)
);

CREATE TABLE Musteriler (
    MusteriId  INT IDENTITY(1,1) PRIMARY KEY,
    Ad         NVARCHAR(50)  NOT NULL,
    Soyad      NVARCHAR(50)  NOT NULL,
    Eposta     NVARCHAR(150) NOT NULL UNIQUE,
    SifreHash  NVARCHAR(200) NULL,  -- şifrenin kendisi değil, geri döndürülemeyen özeti
    YoneticiMi BIT           NOT NULL DEFAULT 0
);

CREATE TABLE Biletler (
    BiletId     INT IDENTITY(1,1) PRIMARY KEY,
    SeansId     INT       NOT NULL REFERENCES Seanslar(SeansId),
    KoltukId    INT       NOT NULL REFERENCES Koltuklar(KoltukId),
    MusteriId   INT       NOT NULL REFERENCES Musteriler(MusteriId),
    SatisZamani DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT UQ_SeansKoltuk UNIQUE (SeansId, KoltukId)
);