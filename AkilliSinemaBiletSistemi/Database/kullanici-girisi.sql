-- kullanici-girisi.sql: Eski SinemaDb veritabanına giriş sistemi alanlarını ekler, mevcut kayıtlar silinmez.
-- schema.sql ile sıfırdan kurulan veritabanında bu alanlar zaten vardır.

IF COL_LENGTH('Musteriler', 'SifreHash') IS NULL
    ALTER TABLE Musteriler ADD SifreHash NVARCHAR(200) NULL;

IF COL_LENGTH('Musteriler', 'YoneticiMi') IS NULL
    ALTER TABLE Musteriler ADD YoneticiMi BIT NOT NULL DEFAULT 0;

-- Bir hesabı yönetici yapmak için önce uygulamadan kayıt olun, sonra e-postayı yazıp çalıştırın:
-- UPDATE Musteriler SET YoneticiMi = 1 WHERE Eposta = N'admin@ornek.com';
