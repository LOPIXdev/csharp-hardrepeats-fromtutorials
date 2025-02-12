using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 *  Dizi İçindeki En Küçük ve En Büyük Sayıyı Bulma (Dizi + Döngü + Metot)
Kullanıcıdan 7 sayı al. Bu sayıları bir dizi içinde sakla. Bir metot kullanarak dizideki en küçük ve en büyük sayıyı bul ve ekrana yazdır.
*/
namespace Metotlar7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rasgele = new Random(); // bu şekilde random sayı oluşturabilirsin
            int sayi = rasgele.Next(1, 101);
            int tahminsayisi = 0;

            while (true) //Sonsuz döngü (doğru tahmin yapılana kadar)
            { 

                Console.WriteLine("Lutfen bir sayi tahmin ediniz");
                int girilen = int.Parse(Console.ReadLine());
                tahminsayisi++;
                bool kontrolmain = kontrol(girilen, sayi);
                if (kontrolmain)
                {
                    Console.WriteLine("girdiginiz sayi rasgele sayiya esittir. " + tahminsayisi + ". denemede bildiniz.");
                    Console.ReadLine();
                    break;
                }
            }
        }
        private static bool kontrol(int x, int y)
        {

            if (x > y)
            {
                Console.WriteLine("Girdiginiz sayi rasgele sayidan buyuktur");
                return false;
            }
            if (x < y)
            {
                Console.WriteLine("girdiginiz sayi rasgele sayidan kucktur");
                return false;
            }
            return true;
        }
    }
}
