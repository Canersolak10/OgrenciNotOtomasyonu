using System;
using System.Globalization;

namespace OgrenciNotOtomasyonu
{
    // 1. ÜYE - Not girişi, ağırlıklı ortalama, harf notu ve başarı durumu
    partial class Program
    {
        // Menü 1: Yeni öğrencinin bilgilerini alır ve dizilere kaydeder.
        static void OgrenciEkle()
        {
            BaslikYaz("Öğrenci Ekle");

            if (ogrenciSayisi >= MAKS_OGRENCI)
            {
                Console.WriteLine($"Kapasite dolu! En fazla {MAKS_OGRENCI} öğrenci kaydedilebilir.");
                return;
            }

            string numara = NumaraOku();
            string adSoyad = AdSoyadOku();
            double vize = NotOku("Vize notu (0-100)  : ");
            double final = NotOku("Final notu (0-100) : ");

            OgrenciKaydet(numara, adSoyad, vize, final);

            int i = ogrenciSayisi - 1;   // Az önce eklenen öğrencinin dizideki yeri
            Console.WriteLine();
            Console.WriteLine($"Kaydedildi -> {adSoyadlar[i]} | Ortalama: {ortalamalar[i]:F2} | Harf notu: {harfNotlari[i]} | {BasariDurumu(ortalamalar[i])}");
        }

        // Öğrenciyi dizilerin ilk boş sırasına yazar; ortalamayı ve harf notunu hesaplar.
        static void OgrenciKaydet(string numara, string adSoyad, double vize, double final)
        {
            int i = ogrenciSayisi;
            numaralar[i] = numara;
            adSoyadlar[i] = adSoyad;
            notlar[i, VIZE] = vize;     // Çok boyutlu dizi: i. satır, 0. sütun
            notlar[i, FINAL] = final;   // i. satır, 1. sütun
            ortalamalar[i] = AgirlikliOrtalama(vize, final);
            harfNotlari[i] = HarfNotuBelirle(ortalamalar[i]);
            ogrenciSayisi++;
        }

        // Değer döndüren metot: Ortalama = Vize x 0,40 + Final x 0,60 (iki basamağa yuvarlanır)
        static double AgirlikliOrtalama(double vize, double final)
        {
            double ortalama = vize * VIZE_AGIRLIGI + final * FINAL_AGIRLIGI;
            return Math.Round(ortalama, 2);
        }

        // if - else if zinciri ile harf notu (MCBÜ harf notu aralıkları)
        static string HarfNotuBelirle(double ortalama)
        {
            string harf;
            if (ortalama >= 90) harf = "AA";
            else if (ortalama >= 85) harf = "BA";
            else if (ortalama >= 80) harf = "BB";
            else if (ortalama >= 75) harf = "CB";
            else if (ortalama >= 70) harf = "CC";
            else if (ortalama >= 65) harf = "DC";
            else if (ortalama >= 60) harf = "DD";
            else if (ortalama >= 50) harf = "FD";
            else harf = "FF";
            return harf;
        }

        // Başarı durumu: AA-CC başarılı, DC-DD koşullu, FD-FF başarısız
        static string BasariDurumu(double ortalama)
        {
            if (ortalama >= BASARI_SINIRI)
                return "BAŞARILI";
            else if (ortalama >= KOSULLU_SINIRI)
                return "KOŞULLU";
            else
                return "BAŞARISIZ";
        }

        // 0-100 arasında geçerli bir sayı girilene kadar tekrar sorar (do-while + TryParse).
        static double NotOku(string mesaj)
        {
            double notDegeri;
            bool gecerli;
            do
            {
                // "75,5" ve "75.5" yazımlarının ikisi de kabul edilsin diye virgül noktaya çevrilir.
                string giris = Oku(mesaj).Replace(',', '.');
                gecerli = double.TryParse(giris, NumberStyles.Float, CultureInfo.InvariantCulture, out notDegeri)
                          && notDegeri >= 0 && notDegeri <= 100;

                if (!gecerli)
                    Console.WriteLine("  Hatalı giriş! Not 0 ile 100 arasında bir sayı olmalı.");
            } while (!gecerli);

            return notDegeri;
        }

        // Öğrenci numarası: boş olamaz, yalnızca rakamlardan oluşur, daha önce kayıtlı olamaz.
        static string NumaraOku()
        {
            while (true)
            {
                string numara = Oku("Öğrenci numarası   : ");

                if (numara.Length == 0)
                {
                    Console.WriteLine("  Numara boş bırakılamaz.");
                    continue;
                }

                bool sadeceRakam = true;
                foreach (char karakter in numara)
                {
                    if (!char.IsDigit(karakter))
                    {
                        sadeceRakam = false;
                        break;
                    }
                }

                if (!sadeceRakam)
                    Console.WriteLine("  Numara yalnızca rakamlardan oluşmalı.");
                else if (NumaraKayitliMi(numara))
                    Console.WriteLine("  Bu numara zaten kayıtlı.");
                else
                    return numara;
            }
        }

        static bool NumaraKayitliMi(string numara)
        {
            for (int i = 0; i < ogrenciSayisi; i++)
            {
                if (numaralar[i] == numara)
                    return true;
            }
            return false;
        }

        // Ad soyad: en az 3 karakter. "aYşE   yILMAZ" -> "Ayşe Yılmaz" biçimine getirilir.
        static string AdSoyadOku()
        {
            string adSoyad = Oku("Ad soyad           : ");
            while (adSoyad.Length < 3)
            {
                Console.WriteLine("  Ad soyad en az 3 karakter olmalı.");
                adSoyad = Oku("Ad soyad           : ");
            }

            string[] kelimeler = adSoyad.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int k = 0; k < kelimeler.Length; k++)
            {
                string kelime = kelimeler[k].ToLower();
                kelimeler[k] = kelime.Substring(0, 1).ToUpper() + kelime.Substring(1);
            }
            return string.Join(" ", kelimeler);
        }

        // Program her açıldığında deneme için yüklenen örnek öğrenciler (bellekteki dizilerde tutulur)
        static void OrnekVerileriYukle()
        {
            OgrenciKaydet("26101", "Ayşe Yılmaz", 85, 92);
            OgrenciKaydet("26102", "Mehmet Demir", 45, 58);
            OgrenciKaydet("26103", "Zeynep Kaya", 70, 64);
            OgrenciKaydet("26104", "Can Öztürk", 30, 42);
            OgrenciKaydet("26105", "Şule Erdem", 95, 88);
            OgrenciKaydet("26106", "Burak Çelik", 65, 76);
            OgrenciKaydet("26107", "İrem Aydın", 78, 85);
            OgrenciKaydet("26108", "Oğuz Arslan", 55, 66);
            OgrenciKaydet("26109", "Çağrı Yavuz", 72, 78);
            OgrenciKaydet("26110", "Ömer Kılıç", 68, 73);
        }
    }
}
