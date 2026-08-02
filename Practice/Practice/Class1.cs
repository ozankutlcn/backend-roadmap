using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class Class1
    {
        public int Topla(int sayi1, int sayi2)
        {
            Console.WriteLine("Toplamak İstediğiniz İlk Sayıyı Giriniz");
            sayi1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Toplamak İstediğiniz İkinci Sayıyı Giriniz");
            sayi2 = int.Parse(Console.ReadLine());

            int sonuc = sayi1 + sayi2;

            return sonuc;




        }


    }
}
