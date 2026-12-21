using System;

namespace OgrenciNotOtomasyonu
{
    // 1. ÜYE - Öğrencileri tablo halinde listeleme
    partial class Program
    {
        // Menü 2: Kayıtlı bütün öğrencileri eklenme sırasıyla listeler.
        static void OgrencileriListele()
        {
            BaslikYaz("Öğrenci Listesi");

            if (ogrenciSayisi == 0)
            {
                Console.WriteLine("Henüz kayıtlı öğrenci yok.");
                return;
            }

            TabloBasligiYaz();
            for (int i = 0; i < ogrenciSayisi; i++)
            {
                OgrenciSatiriYaz(i, i + 1);
            }
            Console.WriteLine();
            Console.WriteLine($"Toplam {ogrenciSayisi} öğrenci listelendi.");
        }

        // Tablo başlığı (arama ve sıralama ekranları da bu metodu kullanır)
        static void TabloBasligiYaz()
        {
            Console.WriteLine($"{"Sıra",-5}{"Numara",-12}{"Ad Soyad",-20}{"Vize",6}{"Final",7}{"Ortalama",10}   {"Harf",-6}{"Durum"}");
            Console.WriteLine(new string('-', 78));
        }

        // i. öğrenciyi tek satırda yazar; başarı durumu renklidir.
        static void OgrenciSatiriYaz(int i, int siraNo)
        {
            string ad = adSoyadlar[i];
            if (ad.Length > 19)
                ad = ad.Substring(0, 18) + ".";   // Uzun adlar tablo düzenini bozmasın

            Console.Write($"{siraNo,-5}{numaralar[i],-12}{ad,-20}{notlar[i, VIZE],6:F1}{notlar[i, FINAL],7:F1}{ortalamalar[i],10:F2}   {harfNotlari[i],-6}");

            string durum = BasariDurumu(ortalamalar[i]);
            switch (durum)
            {
                case "BAŞARILI": Console.ForegroundColor = ConsoleColor.Green; break;
                case "KOŞULLU": Console.ForegroundColor = ConsoleColor.Yellow; break;
                default: Console.ForegroundColor = ConsoleColor.Red; break;
            }
            Console.WriteLine(durum);
            Console.ResetColor();
        }
    }
}
