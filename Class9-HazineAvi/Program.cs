using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*
 * 🚀 Alıştırma: Hazine Avcısı
Senaryo:
Bir hazine avcısı, rastgele bir alana gizlenmiş hazineyi bulmaya çalışıyor. Senin görevin, küçük bir sistem yazmak:

✅ Hazine Avcısı ve Hazineyi temsil eden sınıflar oluştur
✅ Hazine rastgele bir konuma yerleştirilsin
✅ Avcı farklı yönlere hareket edebilsin (yukarı, aşağı, sağa, sola)
✅ Avcı hazineyi bulduğunda oyun sona ersin
✅ Kalan hamle sayısını ekrana yazdır

Detaylar:

Hazine sınıfı: Gizli bir X ve Y koordinatı var.
Avcı sınıfı: Başlangıçta (0,0) konumunda başlıyor.
Metotlar:
Avcıyı hareket ettir
Hazineyi kontrol et (bulundu mu?)
Kalan hamle sayısını göster
🎯 Amaç: Minimum hamlede hazineyi bulmak!

Bu alıştırma hem sınıflar, metotlar, diziler olmadan nesne kullanımı gibi temel konuları içeriyor ama karmaşık değil. Ne dersin?

*/

namespace HazineAvi
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}

































/*
class Hazine
{
    public int X { get; private set; }
    public int Y { get; private set; }

    private static Random rnd = new Random();

    public Hazine()
    {
        X = rnd.Next(0, 5); // 0 ile 4 arasında rastgele X konumu
        Y = rnd.Next(0, 5); // 0 ile 4 arasında rastgele Y konumu
    }
}

class Avci
{
    public int X { get; private set; } = 0;
    public int Y { get; private set; } = 0;
    public int HamleSayisi { get; private set; } = 0;

    public void HareketEt(string yon)
    {
        switch (yon.ToLower())
        {
            case "w": Y--; break; // Yukarı
            case "s": Y++; break; // Aşağı
            case "a": X--; break; // Sola
            case "d": X++; break; // Sağa
            default: Console.WriteLine("Geçersiz tuş!"); return;
        }

        HamleSayisi++;
        Console.WriteLine($"Yeni konum: ({X}, {Y})");
    }

    public bool HazineyiBulduMu(Hazine hazine)
    {
        return X == hazine.X && Y == hazine.Y;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("🎯 Hazine Avı Başladı! (W: Yukarı, S: Aşağı, A: Sol, D: Sağ)");

        Hazine hazine = new Hazine();
        Avci avci = new Avci();

        while (true)
        {
            Console.Write("Hareket yönünü gir (W/S/A/D): ");
            string hareket = Console.ReadLine();

            avci.HareketEt(hareket);

            if (avci.HazineyiBulduMu(hazine))
            {
                Console.WriteLine($"🎉 Tebrikler! Hazineyi {avci.HamleSayisi} hamlede buldun!");
                break;
            }
        }
        Console.ReadLine();
    }
}
*/