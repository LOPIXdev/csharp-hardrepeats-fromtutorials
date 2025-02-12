using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Metotlar2
{
    internal class Program
    { //Toplama işlemini bir metotla yaptır. Geri dönüşümlü olsun
        static void Main(string[] args)
        {
            //int toplam = toplama(4, 5); //veya:
            //Console.WriteLine(toplam);
            Console.WriteLine("Toplam: " +toplama(4,5));
            Console.WriteLine("Toplam: " + toplama(21,23));
            Console.ReadLine(); 

        }
        static int toplama(int a , int b)
        {
            int t = a + b;
            return t;
        }
    }
}
