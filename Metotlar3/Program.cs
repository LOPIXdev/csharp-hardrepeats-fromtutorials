using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Metotlar3
{
    internal class Program
    {
        //klavyeden girilen sayının küpünü bulduran programı giriniz
        static void Main(string[] args)
        {
            Console.Write("Klavyeden bir sayi giriniz: ");
            int girilen = Convert.ToInt16(Console.ReadLine()); //16 bit yer kaplar max 32k deger alır max
            Console.WriteLine("kupu : "+ dondur(girilen));
            Console.ReadLine();
        }
        private static int dondur(int a) //once buradan da baslayabilirsin 
        {
            int kare = a * a * a;
            return kare;
        }
}
}
