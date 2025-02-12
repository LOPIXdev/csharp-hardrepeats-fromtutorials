using System;
namespace FilmArsivSistemi
{
    class Film
    {
        public string Ad { get; set; }
        public string Tur { get; set; }

        public Film(string ad, string tur)
        {
            Ad = ad;
            Tur = tur;
        }
    }

    class FilmArsiv
    {
        private Film[] filmler;
        private int filmSayisi;

        public FilmArsiv(int kapasite)
        {
            filmler = new Film[kapasite];
            filmSayisi = 0;
        }

        public void FilmEkle()
        {
            if (filmSayisi >= filmler.Length)
            {
                Console.WriteLine("Arşiv dolu! Daha fazla film eklenemez.");
                return;
            }

            Console.Write("Film adı: ");
            string ad = Console.ReadLine();

            Console.Write("Film türü: ");
            string tur = Console.ReadLine();

            filmler[filmSayisi] = new Film(ad, tur);
            filmSayisi++;

            Console.WriteLine(" Film başarıyla eklendi!\n");
        }

        public void FilmleriListele()
        {
            if (filmSayisi == 0)
            {
                Console.WriteLine(" Henüz hiç film eklenmedi.");
                return;
            }

            Console.WriteLine("\n Tüm Filmler ");
            for (int i = 0; i < filmSayisi; i++)
            {
                Console.WriteLine($" {filmler[i].Ad} - Tür: {filmler[i].Tur}");
            }
        }

        public void FilmleriTuruneGoreListele()
        {
            Console.Write("Görmek istediğiniz film türünü girin: ");
            string secilenTur = Console.ReadLine();

            bool bulundu = false;
            Console.WriteLine($"\n {secilenTur} Türündeki Filmler ");

            for (int i = 0; i < filmSayisi; i++)
            {
                if (filmler[i].Tur.ToLower() == secilenTur.ToLower())
                {
                    Console.WriteLine($" {filmler[i].Ad}");
                    bulundu = true;
                }
            }

            if (!bulundu)
            {
                Console.WriteLine(" Bu türde film bulunamadı.");
            }
        }
    }

    class Program
    {
        // Film dizisi
        static Film[] filmler = new Film[10];  // 10 film kapasitesiyle başlıyoruz
        static int filmSayisi = 0;  // Eklenen film sayısını takip eder

        static void Main()
        {
            while (true)
            {
                // Menü
                Console.WriteLine("1. Yeni film ekle");
                Console.WriteLine("2. Tüm filmleri göster");
                Console.WriteLine("3. Belirli türdeki filmleri göster");
                Console.WriteLine("4. Çıkış");
                Console.Write("Seçiminizi yapın: ");
                int secim = Convert.ToInt32(Console.ReadLine());

                if (secim == 1)
                {
                    FilmEkle();
                }
                else if (secim == 2)
                {
                    FilmleriListele();
                }
                else if (secim == 3)
                {
                    FilmleriTuruneGoreListele();
                }
                else if (secim == 4)
                {
                    break; // Çıkış
                }
                else
                {
                    Console.WriteLine("Geçersiz seçim. Lütfen tekrar deneyin.");
                }
            }
        }

        // Film ekleme metodu
        static void FilmEkle()
        {
            if (filmSayisi >= filmler.Length)
            {
                Console.WriteLine("Film kapasitesi doldu.");
                return;
            }

            Console.Write("Film adı: ");
            string ad = Console.ReadLine();
            Console.Write("Film türü: ");
            string tur = Console.ReadLine();

            Film yeniFilm = new Film(ad, tur);
            filmler[filmSayisi] = yeniFilm;
            filmSayisi++;

            Console.WriteLine("Film başarıyla eklendi.");
        }

        // Tüm filmleri listeleme metodu
        static void FilmleriListele()
        {
            if (filmSayisi == 0)
            {
                Console.WriteLine("Henüz film eklenmedi.");
            }
            else
            {
                for (int i = 0; i < filmSayisi; i++)
                {
                    Console.WriteLine($"Film Adı: {filmler[i].Ad}, Türü: {filmler[i].Tur}");
                }
            }
        }

        // Türüne göre film listeleme metodu
        static void FilmleriTuruneGoreListele()
        {
            Console.Write("Listelemek istediğiniz film türü: ");
            string tur = Console.ReadLine();

            bool bulundu = false;
            for (int i = 0; i < filmSayisi; i++)
            {
                if (filmler[i].Tur.Equals(tur, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Film Adı: {filmler[i].Ad}, Türü: {filmler[i].Tur}");
                    bulundu = true;
                }
            }

            if (!bulundu)
            {
                Console.WriteLine("Belirttiğiniz türde film bulunamadı.");
            }
        }
    }
}
}


