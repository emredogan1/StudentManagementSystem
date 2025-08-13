using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagementSystem
{
    class Ogrenci
    {
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public int Vize1 { get; set; }
        public int Vize2 { get; set; }
        public int Final { get; set; }
        public double Notu { get; set; }
        public string Harf { get; set; }
        public string Durumu { get; set; }
    }

    internal class Program
    {
        static List<Ogrenci> kayitListesi = new List<Ogrenci>();

        static void KayitEkle()
        {
            Console.WriteLine("--- Kayıt Ekle ---");

            int sayac = 0;
            int maxKayit = 2; // Kaç kayıt alınacağı

            while (sayac < maxKayit)
            {
                Ogrenci ogr = new Ogrenci();

                Console.Write("Ad: ");
                ogr.Ad = Console.ReadLine();

                Console.Write("Soyad: ");
                ogr.Soyad = Console.ReadLine();

                ogr.Vize1 = OkuIntDeger("1. Vize Notu: ");
                ogr.Vize2 = OkuIntDeger("2. Vize Notu: ");
                ogr.Final = OkuIntDeger("Final Notu: ");

                // Notu hesapla
                ogr.Notu = ogr.Vize1 * 0.2 + ogr.Vize2 * 0.3 + ogr.Final * 0.5;

                // Harf notunu belirle
                if (ogr.Notu >= 90)
                    ogr.Harf = "AA";
                else if (ogr.Notu >= 85)
                    ogr.Harf = "BA";
                else if (ogr.Notu >= 80)
                    ogr.Harf = "BB";
                else if (ogr.Notu >= 75)
                    ogr.Harf = "CB";
                else if (ogr.Notu >= 70)
                    ogr.Harf = "CC";
                else if (ogr.Notu >= 65)
                    ogr.Harf = "DC";
                else if (ogr.Notu >= 60)
                    ogr.Harf = "DD";
                else if (ogr.Notu >= 50)
                    ogr.Harf = "FD";
                else
                    ogr.Harf = "FF";

                // Durumu belirle
                if (ogr.Notu >= 60)
                    ogr.Durumu = "Geçti";
                else if (ogr.Notu >= 50)
                    ogr.Durumu = "Şartlı Geçti";
                else
                    ogr.Durumu = "Kaldı";

                kayitListesi.Add(ogr);
                sayac++;
                Console.WriteLine($"{sayac}. kayıt başarıyla eklendi.\n");
            }

            Console.WriteLine("Sınıf mevcudu doldu!\n");
            KayitlariGoster();
            Console.ReadKey();
        }

        // Yardımcı fonksiyon: integer değer okuma ve doğrulama
        static int OkuIntDeger(string mesaj)
        {
            int sayi;
            Console.Write(mesaj);
            while (!int.TryParse(Console.ReadLine(), out sayi))
            {
                Console.Write("Geçersiz giriş! Lütfen sayı girin: ");
            }
            return sayi;
        }

        static void KayitlariGoster()
        {
            Console.WriteLine("{0,-10}{1,-10}{2,-7}{3,-7}{4,-7}", "Ad", "Soyad", "Vize1", "Vize2", "Final");
            foreach (var ogr in kayitListesi)
            {
                string adFormatted = char.ToUpper(ogr.Ad[0]) + ogr.Ad.Substring(1).ToLower();
                string soyadFormatted = char.ToUpper(ogr.Soyad[0]) + ".";
                Console.WriteLine("{0,-10}{1,-10}{2,-7}{3,-7}{4,-7}",
                    adFormatted, soyadFormatted, ogr.Vize1, ogr.Vize2, ogr.Final);
            }
        }

        static void KayitLariListele()
        {
            Console.WriteLine("--- Kayıtları Listele ---");
            Console.WriteLine("{0,-10}{1,-10}{2,-7}{3,-7}{4,-7}{5,-7}{6,-7}{7,-10}",
                "Ad", "Soyad", "Vize1", "Vize2", "Final", "Notu", "Harf", "Durumu");

            foreach (var ogr in kayitListesi)
            {
                string adFormatted = char.ToUpper(ogr.Ad[0]) + ogr.Ad.Substring(1).ToLower();
                string soyadFormatted = char.ToUpper(ogr.Soyad[0]) + ogr.Soyad.Substring(1).ToLower();

                Console.WriteLine("{0,-10}{1,-10}{2,-7}{3,-7}{4,-7}{5,-7:F2}{6,-7}{7,-10}",
                    adFormatted, soyadFormatted, ogr.Vize1, ogr.Vize2, ogr.Final, ogr.Notu, ogr.Harf, ogr.Durumu);
            }
            Console.ReadKey();
        }

        static void BasariNotu()
        {
            Console.WriteLine("--- Sınıf Başarı Notlarını Hesapla ---");
            Console.WriteLine("{0,-10}{1,-10}{2,-7}", "Ad", "Soyad", "Notu");
            foreach (var ogr in kayitListesi)
            {
                string adFormatted = char.ToUpper(ogr.Ad[0]) + ogr.Ad.Substring(1).ToLower();
                string soyadFormatted = char.ToUpper(ogr.Soyad[0]) + ogr.Soyad.Substring(1).ToLower();

                Console.WriteLine("{0,-10}{1,-10}{2,-7:F2}",
                    adFormatted, soyadFormatted, ogr.Notu);
            }
            Console.ReadKey();
        }

        static void BasariNotunaGoreSirala()
        {
            Console.WriteLine("--- Kayıtları Başarı Notuna Göre Sırala ---");
            var siraliListe = kayitListesi.OrderByDescending(ogr => ogr.Notu).ToList();

            Console.WriteLine("{0,-10}{1,-10}{2,-7}{3,-7}{4,-7}{5,-7}{6,-7}{7,-10}",
                "Ad", "Soyad", "Vize1", "Vize2", "Final", "Notu", "Harf", "Durumu");

            foreach (var ogr in siraliListe)
            {
                string adFormatted = char.ToUpper(ogr.Ad[0]) + ogr.Ad.Substring(1).ToLower();
                string soyadFormatted = char.ToUpper(ogr.Soyad[0]) + ogr.Soyad.Substring(1).ToLower();

                Console.WriteLine("{0,-10}{1,-10}{2,-7}{3,-7}{4,-7}{5,-7:F2}{6,-7}{7,-10}",
                    adFormatted, soyadFormatted, ogr.Vize1, ogr.Vize2, ogr.Final, ogr.Notu, ogr.Harf, ogr.Durumu);
            }
            Console.ReadKey();
        }

        static void IstatikiBilgiler()
        {
            if (!kayitListesi.Any())
            {
                Console.WriteLine("Henüz kayıt yok, önce kayıt ekleyin.");
                return;
            }

            double enYuksekNot = kayitListesi.Max(ogr => ogr.Notu);
            double enDusukNot = kayitListesi.Min(ogr => ogr.Notu);
            double sinifOrt = kayitListesi.Average(ogr => ogr.Notu);

            Console.WriteLine("--- İstatistik Bilgiler ---");
            Console.WriteLine($"En Yüksek Not: {enYuksekNot:F2}");
            Console.WriteLine($"En Düşük Not: {enDusukNot:F2}");
            Console.WriteLine($"Sınıf Ortalaması: {sinifOrt:F2}");

            int ortalamayiGecenSayisi = kayitListesi.Count(ogr => ogr.Notu > sinifOrt);
            Console.WriteLine($"Ortalamanın Üzerinde Not Alan Öğrenci Sayısı: {ortalamayiGecenSayisi}");

            var notlar = kayitListesi.Select(ogr => ogr.Notu).ToList();
            double kareToplam = notlar.Sum(not => Math.Pow(not - sinifOrt, 2));
            double standartSapma = Math.Sqrt(kareToplam / (kayitListesi.Count - 1));
            Console.WriteLine($"Standart Sapma: {standartSapma:F2}");

            Console.ReadKey();
        }

        static void Main(string[] args)
        {
            int secim;

            do
            {
                Console.Clear();
                Console.WriteLine("MENU");
                Console.WriteLine("1 - Kayıt Ekle");
                Console.WriteLine("2 - Kayıtları Listele");
                Console.WriteLine("3 - Sınıf Başarı Notlarını Göster");
                Console.WriteLine("4 - Kayıtları Başarı Notuna Göre Sırala");
                Console.WriteLine("5 - İstatistik Bilgiler");
                Console.WriteLine("6 - Çıkış");
                Console.Write("Bir işlem seçiniz: ");

                bool sayiMi = int.TryParse(Console.ReadLine(), out secim);

                if (!sayiMi)
                {
                    Console.WriteLine("Geçersiz giriş! Lütfen sayı girin.");
                    Console.ReadKey();
                    continue;
                }

                switch (secim)
                {
                    case 1:
                        KayitEkle();
                        break;
                    case 2:
                        KayitLariListele();
                        break;
                    case 3:
                        BasariNotu();
                        break;
                    case 4:
                        BasariNotunaGoreSirala();
                        break;
                    case 5:
                        IstatikiBilgiler();
                        break;
                    case 6:
                        Console.WriteLine("Çıkış işleminiz yapıldı.");
                        Console.WriteLine("------------------------------------------------------------");
                        Console.WriteLine("Bu program Emre Doğan tarafından yazılmıştır.");
                        Console.WriteLine("Tarih: 12.08.2025");
                        Console.WriteLine("------------------------------------------------------------");
                        break;
                    default:
                        Console.WriteLine("Yanlış seçim yaptınız.");
                        Console.ReadKey();
                        break;
                }
            } while (secim != 6);
        }
    }
}
