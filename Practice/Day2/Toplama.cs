using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2
{
    public class Toplama
    {
        public int TahminAl()
        {
            Console.WriteLine("Bir Sayı Giriniz");
            int tahmin = int.Parse(Console.ReadLine());
            return tahmin;
        }

       public void SonucSoyle(int gercek, int tahmin)
       {
            

            for (tahmin=0; tahmin != gercek;) 
            {
                Console.WriteLine("Tahmin Ediniz");
                tahmin = int.Parse(Console.ReadLine());
                if (tahmin < gercek)
                {
                    Console.WriteLine("Lütfen Daha Büyük Bir Sayı Giriniz");
                }else if(tahmin > gercek)
                {
                    Console.WriteLine("Lütfen Daha Küçük Bir Sayı Giriniz");
                }
                if (tahmin == gercek)
                {
                    Console.WriteLine($"Tebrikler tuttuğum sayı {gercek}!");
                }break;
            }
       }
    }
}
