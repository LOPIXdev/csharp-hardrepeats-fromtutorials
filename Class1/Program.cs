using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Class1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ev evmain = new Ev(); //Ev sınıfından bir nesne oluşturur.// evmain adında bir değişken tanımlar //evmain değişkenine new Ev(); ile oluşturulan nesnenin referansını atar.
            evmain.penceresayisi = 8;
            evmain.duvarrengi = "gri";
            evmain.odasayisi = 6;
            evmain.kacmetrekare = 150;
            Console.WriteLine("pencere sayisi: " +evmain.penceresayisi);
            Console.WriteLine("Duvar rengi: "+ evmain.duvarrengi);
            Console.WriteLine("Oda sayısı: "+ evmain.odasayisi);
            Console.WriteLine("Kaç metre kare: "+ evmain.kacmetrekare);
            Console.ReadLine();

        }
    }
    
    
    
    
    class Ev //önce class hallemek daha faydalı olabilir
    {
        public int penceresayisi;
        public string duvarrengi;
        public int odasayisi;
        public int kacmetrekare;
        
    }
}
