-- seed.sql: Demo takvimi yazar. Yalnızca schema.sql'i yeni çalıştırdıktan sonra bir kez çalıştır.

IF EXISTS (SELECT 1 FROM Sehirler)
    THROW 50000, 'Seed zaten uygulanmış. SinemaDb silinip schema.sql yeniden çalıştırılmalı.', 1;

INSERT INTO Sehirler (Ad) VALUES ('Malatya'), ('Elazığ'), ('Ankara');

INSERT INTO Sinemalar (SehirId, Ad, Adres) VALUES
(1, 'Merkez Sinema',  'Merkez, Malatya'),
(1, 'Park Sinema',    'Yeşilyurt, Malatya'),
(2, 'Merkez Sinema',  'Merkez, Elazığ'),
(2, 'Park Sinema',    'Kent Meydanı, Elazığ'),
(3, 'Merkez Sinema',  'Kızılay, Ankara'),
(3, 'Park Sinema',    'Çankaya, Ankara');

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

INSERT INTO Filmler (Ad, Tur, SureDakika) VALUES
('Yıldızlar Arası',  'Bilim Kurgu', 169),
('Karanlık Şövalye', 'Aksiyon',     152),
('Kayıp Kent',       'Macera',      118),
('Gece Yolcuları',   'Gerilim',     112),
('Kahkaha Kulübü',   'Komedi',       98),
('Aşkın Rengi',      'Romantik',    124);

;WITH Gunler AS (
    SELECT 0 AS N, CAST(DATEADD(DAY, -7, CAST(GETDATE() AS DATE)) AS DATETIME2) AS Gun
    UNION ALL
    SELECT N + 1, DATEADD(DAY, 1, Gun) FROM Gunler WHERE N < 35
),
Saatler AS (
    SELECT 0 AS K, 12 AS Saat UNION ALL
    SELECT 1, 15 UNION ALL
    SELECT 2, 18 UNION ALL
    SELECT 3, 21
)
INSERT INTO Seanslar (FilmId, SalonId, BaslangicZamani, Fiyat)
SELECT
    ((g.N + s.SalonId + sa.K) % 6) + 1,
    s.SalonId,
    DATEADD(HOUR, sa.Saat, g.Gun),
    CASE WHEN sa.Saat >= 18 THEN 200.00 ELSE 150.00 END
FROM Gunler g
CROSS JOIN Salonlar s
CROSS JOIN Saatler sa;