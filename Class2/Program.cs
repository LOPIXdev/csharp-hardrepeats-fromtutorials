using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//hesap makinesi yap metot+class kullanaarak
namespace Class2HesapMakinesi
{
    class HesapMakinesi
    {
        public int toplama(int a, int b) //Eğer bir metot static olarak tanımlandıysa, onu nesne üzerinden değil, doğrudan sınıf üzerinden çağırmalıyız.
        {
            return a + b;
        }
        public int cikarma(int a, int b) { return a - b; }
        public int carpma(int a, int b) { return a * b; }
        public int bolme(int a, int b)
        {
            if (b == 0)
            {
                Console.WriteLine("0 bolunemez");
            }
            return a / b;
        }
    }



    internal class Program
    {
        static void Main(string[] args)
        {
            HesapMakinesi MainHesap = new HesapMakinesi();
            Console.WriteLine("ilk rakami giriniz: ");
            int ilkalinan = int.Parse(Console.ReadLine());
            Console.WriteLine("ikinci rakami giriniz");
            int ikincialinan = int.Parse(Console.ReadLine());
            double sonuc = 0;
            Console.WriteLine("Yapmak istediğiniz işlemi seçin (+, -, *, /): ");
            char islem = Convert.ToChar(Console.ReadLine());
            switch (islem)
            {
                case '+':
                   sonuc =  MainHesap.toplama(ilkalinan, ikincialinan);
                    break;
                case '-':
                    {
                        sonuc = MainHesap.cikarma(ilkalinan, ikincialinan);
                        break;
                    }
                case '*':
                    {
                        sonuc = MainHesap.carpma(ilkalinan, ikincialinan);
                        break;

                    }
                case '/':
                    {
                        sonuc = MainHesap.bolme(ilkalinan, ikincialinan);
                        break;
                    }

            }
            Console.WriteLine($"Sonuç: {sonuc}");

            Console.ReadLine();
        }
    }
}
