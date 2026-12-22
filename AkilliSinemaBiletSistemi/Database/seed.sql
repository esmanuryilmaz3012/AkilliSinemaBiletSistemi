-- seed.sql: Demo takvimi yazar. Boş bir SinemaDb üzerinde, schema.sql'den sonra bir kez çalıştırılır.

IF EXISTS (SELECT 1 FROM Sehirler)
    THROW 50000, 'Seed zaten uygulanmış. SinemaDb silinip schema.sql yeniden çalıştırılmalı.', 1;

INSERT INTO Sehirler (Ad) VALUES (N'Malatya'), (N'Elazığ'), (N'Ankara');

INSERT INTO Sinemalar (SehirId, Ad, Adres) VALUES
(1, N'Merkez Sinema', N'Merkez, Malatya'),
(1, N'Park Sinema',   N'Yeşilyurt, Malatya'),
(2, N'Merkez Sinema', N'Merkez, Elazığ'),
(2, N'Park Sinema',   N'Kent Meydanı, Elazığ'),
(3, N'Merkez Sinema', N'Kızılay, Ankara'),
(3, N'Park Sinema',   N'Çankaya, Ankara');

INSERT INTO Salonlar (SinemaId, Ad, SatirSayisi, KoltukSayisi)
SELECT si.SinemaId, v.Ad, d.SatirSayisi, d.KoltukSayisi
FROM Sinemalar si
JOIN (VALUES (1, 4, 12), (2, 5, 10), (3, 6, 8))
     AS d(SehirId, SatirSayisi, KoltukSayisi) ON d.SehirId = si.SehirId
CROSS JOIN (VALUES ('Salon 1'), ('Salon 2')) AS v(Ad);

;WITH Koltuk AS (
    SELECT s.SalonId, 1 AS SatirNo, 1 AS Numara, s.SatirSayisi, s.KoltukSayisi
    FROM Salonlar s
    UNION ALL
    SELECT SalonId,
           CASE WHEN Numara = KoltukSayisi THEN SatirNo + 1 ELSE SatirNo END,
           CASE WHEN Numara = KoltukSayisi THEN 1 ELSE Numara + 1 END,
           SatirSayisi, KoltukSayisi
    FROM Koltuk
    WHERE SatirNo < SatirSayisi OR Numara < KoltukSayisi
)
INSERT INTO Koltuklar (SalonId, Satir, Numara)
SELECT SalonId, CHAR(64 + SatirNo), Numara
FROM Koltuk
OPTION (MAXRECURSION 1000);

-- 36 film: 6 haftalık grup x 6 tür. Her grupta her türden bir film var.
-- FilmId = grup * 6 + tür sırası + 1 (tür sırası: Bilim Kurgu, Aksiyon, Korku, Gerilim, Komedi, Romantik)
INSERT INTO Filmler (Ad, Tur, SureDakika) VALUES
-- Grup 0
(N'Yıldız Tozu',        N'Bilim Kurgu', 142),
(N'Çelik Rüzgâr',       N'Aksiyon',     128),
(N'Gece Sessizliği',    N'Korku',       104),
(N'Sessiz Tanık',       N'Gerilim',     118),
(N'Kahve Molası',       N'Komedi',       96),
(N'Son Mektup',         N'Romantik',    112),
-- Grup 1
(N'Uzay Kapısı',        N'Bilim Kurgu', 136),
(N'Fırtına Kanunu',     N'Aksiyon',     131),
(N'Ayna Odası',         N'Korku',        99),
(N'Üç Dakika',          N'Gerilim',     115),
(N'Yanlış Düğün',       N'Komedi',      101),
(N'Mavi Pencere',       N'Romantik',    109),
-- Grup 2
(N'Zamanın Ötesi',      N'Bilim Kurgu', 147),
(N'Demir Yumruk',       N'Aksiyon',     125),
(N'Kara Orman',         N'Korku',       108),
(N'Kapalı Dosya',       N'Gerilim',     121),
(N'Şakacı Komşular',    N'Komedi',       94),
(N'Ayrılık Mektubu',    N'Romantik',    117),
-- Grup 3
(N'Mars Yolcuları',     N'Bilim Kurgu', 139),
(N'Gölge Tugayı',       N'Aksiyon',     134),
(N'Lanetli Otel',       N'Korku',       102),
(N'Son Şahit',          N'Gerilim',     113),
(N'Tatil Kaosu',        N'Komedi',       92),
(N'İki Kişilik Yol',    N'Romantik',    105),
-- Grup 4
(N'Galaksi Çağrısı',    N'Bilim Kurgu', 130),
(N'Kurşun Vadisi',      N'Aksiyon',     126),
(N'Kan Mehtabı',        N'Korku',        97),
(N'Karanlık Oyun',      N'Gerilim',     119),
(N'Mahalle Maceraları', N'Komedi',       95),
(N'Hatıra Defteri',     N'Romantik',    111),
-- Grup 5
(N'Sonsuz Okyanus',     N'Bilim Kurgu', 141),
(N'Ateş Hattı',         N'Aksiyon',     129),
(N'Taş Mezar',          N'Korku',       106),
(N'İz Sürücü',          N'Gerilim',     116),
(N'Pijama Partisi',     N'Komedi',       98),
(N'Yağmurda Buluşma',   N'Romantik',    110);

-- 6 hafta (bugünden 7 gün önce, 34 gün sonrasına kadar). Hafta grubu her 7 günde bir değişir.
;WITH Gunler AS (
    SELECT 0 AS N, CAST(DATEADD(DAY, -7, CAST(GETDATE() AS DATE)) AS DATETIME2) AS Gun
    UNION ALL
    SELECT N + 1, DATEADD(DAY, 1, Gun) FROM Gunler WHERE N < 41
),
Saatler AS (
    SELECT 0 AS K, 12 AS Saat UNION ALL
    SELECT 1, 15 UNION ALL
    SELECT 2, 18 UNION ALL
    SELECT 3, 21
)
INSERT INTO Seanslar (FilmId, SalonId, BaslangicZamani, Fiyat)
SELECT
    ((g.N / 7) % 6) * 6 + ((g.N + s.SalonId + sa.K) % 6) + 1,
    s.SalonId,
    DATEADD(HOUR, sa.Saat, g.Gun),
    CASE WHEN sa.Saat >= 18 THEN 200.00 ELSE 150.00 END
FROM Gunler g
CROSS JOIN Salonlar s
CROSS JOIN Saatler sa
OPTION (MAXRECURSION 100);