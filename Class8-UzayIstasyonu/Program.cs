using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 Proje Adı: Uzay Keşif Simülasyonu
Konsept: Bir uzay gemisiyle gezegenleri keşfedip kaynak toplayan basit bir simülasyon oyunu.
Yapman Gerekenler:
Gemi Sınıfı (UzayGemisi):
Özellikler: Yakıt (fuel), Kargo Kapasitesi (maxKargo), Mevcut Kargo (string[] kargoDizisi), Para (credits)
Metotlar: Yakıt Kontrolü, Kargo Ekle/Çıkar, Kargo Listele
Gezegen Sınıfı (Gezegen):
Özellikler: Ad (name), Keşfedilecek Kaynaklar (string[] kaynaklar), Tehlike Seviyesi (1-5 arası)
Metotlar: Rastgele Kaynak Üret (Her gezegende farklı kaynaklar olsun)
Ana Program:
Menü Sistemi:
Gezegene Git
Kargoyu Göster
Kaynakları Sat
Yakıt Al
Çıkış
Her gezegen seçiminde rastgele olaylar (Ör: Uzaylı saldırısı, meteor yağmuru – yakıt/kargo kaybı)
Diziler:
Gezegenler dizisi (Önceden tanımlı 5 farklı gezegen)
Her gezegenin kendi kaynak dizisi (Ör: "Altın", "Su", "Anti-Madde", "Kristal")
Geminin kargo dizisi (max 10 elemanlı başlangıç)
Örnek Senaryo:
Mars Gezegeni: Kaynaklar = ["Demir", "Su", "Methan"], Tehlike Seviyesi = 2
Alpha Centauri: Kaynaklar = ["Anti-Madde", "Kristal"], Tehlike Seviyesi = 4
Oyuncu bir gezegen seçer → Kaynak toplama şansı → Tehlike seviyesine göre zarar görme ihtimali → Toplanan kaynaklar kargoya eklenir → Satış yaparak para kazanılır → Gemi yükseltilebilir.
*/





/*
 namespace UzayKesifSimulasyonu
{
    // Uzay Gemisi Sınıfı
    public class UzayGemisi
    {
        public int Yakıt { get; set; }
        public int MaxKargo { get; }
        public string[] KargoDizisi;
        public int Credits { get; set; }

        public UzayGemisi()
        {
            Yakıt = 100;
            MaxKargo = 10;
            KargoDizisi = new string[MaxKargo];
            Credits = 50;
        }

        public bool YakıtKontrol(int gerekliYakıt)
        {
            return Yakıt >= gerekliYakıt;
        }

        public void KargoEkle(string kaynak)
        {
            for (int i = 0; i < KargoDizisi.Length; i++)
            {
                if (KargoDizisi[i] == null)
                {
                    KargoDizisi[i] = kaynak;
                    return;
                }
            }
            Console.WriteLine("Kargo dolu!");
        }

        public void KargoListele()
        {
            Console.WriteLine("\n--- Kargo Deponu ---");
            foreach (var item in KargoDizisi)
            {
                if (item != null) Console.Write($"[{item}] ");
            }
            Console.WriteLine($"\nBoş alan: {MaxKargo - KargoDizisi.Count(x => x != null)}");
        }
    }

    // Gezegen Sınıfı
    public class Gezegen
    {
        public string Ad { get; }
        public string[] Kaynaklar { get; }
        public int TehlikeSeviye { get; }

        public Gezegen(string ad, string[] kaynaklar, int tehlikeSeviye)
        {
            Ad = ad;
            Kaynaklar = kaynaklar;
            TehlikeSeviye = tehlikeSeviye;
        }

        public string RastgeleKaynakUret()
        {
            Random rnd = new Random();
            return Kaynaklar[rnd.Next(Kaynaklar.Length)];
        }
    }

    class Program
    {
        static UzayGemisi gemi = new UzayGemisi();
        static Gezegen[] galaksi = {
            new Gezegen("Mars", new string[]{"Demir", "Su", "Metan"}, 2),
            new Gezegen("Alpha Centauri", new string[]{"Anti-Madde", "Kristal"}, 4),
            new Gezegen("Pandora", new string[]{"Unobtainium", "Değerli Taşlar"}, 3),
            new Gezegen("Vulkan", new string[]{"Dilithium", "Plazma"}, 5)
        };

        static void Main(string[] args)
        {
            Console.Title = "Uzay Keşif Simülasyonu";
            Console.ForegroundColor = ConsoleColor.Cyan;

            while (true)
            {
                Console.WriteLine($"\nYakıt: {gemi.Yakıt}% | Kredi: {gemi.Credits}₺");
                Console.WriteLine("\n=== UZAY TERMİNALİ ===");
                Console.WriteLine("1) Gezegene Git");
                Console.WriteLine("2) Kargoyu Göster");
                Console.WriteLine("3) Kaynakları Sat");
                Console.WriteLine("4) Yakıt Al (10₺/1%)");
                Console.WriteLine("5) Çıkış");
                Console.Write("Seçim: ");

                switch (Console.ReadLine())
                {
                    case "1": GezegenSec(); break;
                    case "2": gemi.KargoListele(); break;
                    case "3": KaynakSat(); break;
                    case "4": YakıtAl(); break;
                    case "5": return;
                    default: HataYaz("Geçersiz seçim!"); break;
                }
            }
        }

        static void GezegenSec()
        {
            Console.WriteLine("\nKeşfedilecek Gezegenler:");
            for (int i = 0; i < galaksi.Length; i++)
            {
                Console.WriteLine($"{i + 1}) {galaksi[i].Ad} (Tehlike: {galaksi[i].TehlikeSeviye}/5)");
            }

            Console.Write("Hedef numarası: ");
            if (int.TryParse(Console.ReadLine(), out int secim) && secim >= 1 && secim <= galaksi.Length)
            {
                GezegenHazirlik(galaksi[secim - 1]);
            }
            else
            {
                HataYaz("Geçersiz gezegen!");
            }
        }

        static void GezegenHazirlik(Gezegen hedef)
        {
            Random rnd = new Random();
            int gerekliYakıt = 20 + (hedef.TehlikeSeviye * 5);

            if (!gemi.YakıtKontrol(gerekliYakıt))
            {
                HataYaz($"Yeterli yakıt yok! Gerekli: {gerekliYakıt}%");
                return;
            }

            // Uzay macerası başlıyor!
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n>>> {hedef.Ad} gezegenine yaklaşıyor...");
            gemi.Yakıt -= gerekliYakıt;

            // Rastgele olay kontrolü
            if (rnd.Next(10) < hedef.TehlikeSeviye)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                string[] olaylar = { "Meteor yağmuru!", "Uzay korsanları!", "Sistem arızası!" };
                Console.WriteLine($"\nKRİTİK OLAY: {olaylar[rnd.Next(olaylar.Length)]}");

                int kayıp = rnd.Next(1, 4);
                if (rnd.Next(2) == 0)
                {
                    gemi.Yakıt -= kayıp * 5;
                    Console.WriteLine($"Yakıt kaybı: {kayıp * 5}%");
                }
                else
                {
                    Console.WriteLine($"{kayıp} kargo kaybı!");
                    for (int i = 0; i < kayıp; i++)
                    {
                        int pos = Array.FindIndex(gemi.KargoDizisi, x => x != null);
                        if (pos != -1) gemi.KargoDizisi[pos] = null;
                    }
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                string kaynak = hedef.RastgeleKaynakUret();
                Console.WriteLine($"\nKeşif başarılı! Bulunan kaynak: {kaynak}");
                gemi.KargoEkle(kaynak);
            }

            Console.ResetColor();
        }

        static void KaynakSat()
        {
            int toplam = gemi.KargoDizisi.Count(x => x != null) * 15;
            gemi.Credits += toplam;
            gemi.KargoDizisi = new string[gemi.MaxKargo];
            Console.WriteLine($"\nToplam {toplam}₺ kazandınız!");
        }

        static void YakıtAl()
        {
            Console.Write("Alınacak yakıt miktarı (%): ");
            if (int.TryParse(Console.ReadLine(), out int miktar) && miktar > 0)
            {
                int tutar = miktar * 10;
                if (gemi.Credits >= tutar)
                {
                    gemi.Yakıt = Math.Min(100, gemi.Yakıt + miktar);
                    gemi.Credits -= tutar;
                    Console.WriteLine($"Yeni yakıt: {gemi.Yakıt}%");
                }
                else
                {
                    HataYaz("Yeterli kredi yok!");
                }
            }
            else
            {
                HataYaz("Geçersiz miktar!");
            }
        }

        static void HataYaz(string mesaj)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nHata: {mesaj}");
            Console.ResetColor();
        }
    }
}
*/