using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Temp2;
/*
 * Film Arşiv Sistemi 🎬
Bir film koleksiyonu yapacağız. Kullanıcı filmleri ekleyebilecek ve bunları türlerine göre sıralayabilecek.

Gereksinimler:
✅ Filmler bir dizide tutulacak.
✅ Kullanıcı yeni film ekleyebilecek.
✅ Belirli türdeki filmleri listeleyebilecek.

Metotlar:
1️- FilmEkle(): Kullanıcıdan film bilgilerini alır ve diziye ekler.
2️- FilmleriListele(): Tüm filmleri gösterir.
3️- FilmleriTuruneGoreListele(): Kullanıcının seçtiği türe göre filmleri sıralar.

Menü:
1️- Yeni film ekle
2️- Tüm filmleri göster
3️- Belirli türdeki filmleri göster
4️- Çıkış // C# kodunu en basit şekilde yaz
*/
namespace Temp2
{
    namespace Temp2
    {
        class filmlerclass
        {
            public string[] filmler;
            public string[] turler;

            // Constructor (Yapıcı Metot)
            public filmlerclass(int filmsayisi)
            {
                filmler = new string[filmsayisi];
                turler = new string[filmsayisi];
            }

            // Yeni film ekleme metodu
            public void yenifilmeklemetot()
            {
                for (int i = 0; i < filmler.Length; i++)
                {
                    Console.WriteLine("Filmi ekleyiniz: ");
                    filmler[i] = Console.ReadLine();
                    Console.WriteLine("Filmin Turunu giriniz: ");
                    turler[i] = Console.ReadLine();
                }
            }

            // Tüm filmleri gösterme metodu
            public void filmlerigostermetot()
            {
                for (int i = 0; i < filmler.Length; i++)
                {
                    Console.WriteLine("Film: {0}, Tür: {1}", filmler[i], turler[i]);
                }
            }

            // Türüne göre film listeleme metodu
            public void filmleriturunegorelistelemetot()
            {
                Console.WriteLine("Lutfen turu seciniz: ");
                string alinantur = Console.ReadLine();

                Console.WriteLine("Seçtiğiniz türdeki filmler:");
                bool bulundu = false;
                for (int i = 0; i < turler.Length; i++)
                {
                    if (alinantur.ToLower() == turler[i].ToLower())  // Büyük küçük harf farkını yok saymak için ToLower kullanıyoruz.
                    {
                        Console.WriteLine("Film: {0}, Tür: {1}", filmler[i], turler[i]);
                        bulundu = true;
                    }
                }

                if (!bulundu)
                {
                    Console.WriteLine("Bu türde film bulunamadı.");
                }
            }
        }

        internal class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("Film sistemimize hoşgeldiniz...");
                int filmsayisigirilen = 0;
                filmlerclass filmmain = null;  // Başlangıçta null, sonradan başlatılacak

                while (true)
                {
                    Console.WriteLine("Yapmak istediğiniz işlemi seçiniz: ");
                    Console.WriteLine("1️- Yeni film ekle\r\n2️- Tüm filmleri göster\r\n3️- Belirli türdeki filmleri göster\r\n4️- Çıkış");
                    char girilensayi = Convert.ToChar(Console.ReadLine());

                    switch (girilensayi)
                    {
                        case '1':
                            Console.WriteLine("Kaç adet film girmek istiyorsunuz?");
                            filmsayisigirilen = int.Parse(Console.ReadLine());
                            filmmain = new filmlerclass(filmsayisigirilen);  // filmlerclass nesnesi burada oluşturuluyor.
                            filmmain.yenifilmeklemetot();
                            break;

                        case '2':
                            if (filmmain != null)  // Eğer filmlerclass nesnesi oluşturulmuşsa
                            {
                                filmmain.filmlerigostermetot();
                            }
                            else
                            {
                                Console.WriteLine("Öncelikle film ekleyin.");
                            }
                            break;

                        case '3':
                            if (filmmain != null)  // Eğer filmlerclass nesnesi oluşturulmuşsa
                            {
                                filmmain.filmleriturunegorelistelemetot();
                            }
                            else
                            {
                                Console.WriteLine("Öncelikle film ekleyin.");
                            }
                            break;

                        case '4':
                            Environment.Exit(0);  // Uygulamayı sonlandır
                            break;

                        default:
                            Console.WriteLine("Geçersiz seçenek. Lütfen tekrar deneyin.");
                            break;
                    }
                }
            }
        }
    }
}

