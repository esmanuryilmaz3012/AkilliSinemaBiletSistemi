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

INSERT INTO Salonlar (SinemaId, Ad) 
SELECT SinemaId, v.Ad
FROM Sinemalar
CROSS JOIN (VALUES ('Salon 1'), ('Salon 2')) AS v(Ad);

INSERT INTO Koltuklar (SalonId, Satir, Numara)
SELECT s.SalonId, sat.Satir, n.Numara
FROM Salonlar s
CROSS JOIN (VALUES ('A'), ('B'), ('C'), ('D'), ('E')) AS sat(Satir)
CROSS JOIN (VALUES (1), (2), (3), (4), (5), (6), (7), (8), (9), (10)) AS n(Numara);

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