using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*Palindrom Kelime Kontrolü (Dizi + Metot + Döngü) (tersten de aynı olan kelimeler)
Kullanıcıdan bir kelime al.
Metot kullanarak kelimenin baştan ve sondan aynı olup olmadığını kontrol et.
Sonucu ekrana yazdır.
*/
namespace Metotlar6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bir kelime giriniz: ");
            string girilen = Console.ReadLine();
            bool sonuc = dondur(girilen); //// Metodu çağır ve sonucu al, bunu diğer fonksiyondan sonra yapabilirsin
            //girilen → Kullanıcının girdiği kelimeyi metoda parametre olarak gönderdik.
            if (sonuc)
            {
                Console.WriteLine("Kelime Palindromdur");
            }
            else
            {
                Console.WriteLine("Kelime Palindrom Degildir");
            }
            Console.ReadLine();
        }
        private static bool dondur(string kelime)
        {
            char[] karakterler = kelime.ToCharArray();  // Kelimeyi karakter dizisine çevir
            Array.Reverse(karakterler);
            string terskelime = new string(karakterler);// Ters çevrilmiş diziyi stringe çevir
            return kelime == terskelime; // Direkt karşılaştırma yap
        }
    }
}
