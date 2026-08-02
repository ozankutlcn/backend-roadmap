using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2
{
    public class Program
    {
        static void Main(string[] args)
        {
            //Toplama toplama = new Toplama();
            //int tahminAl = toplama.TahminAl();

            //toplama.SonucSoyle(new Random().Next(1,100),toplama.TahminAl());


            #region Foreach ve Liste Örneği
            List<ToDo> toDos = new List<ToDo>()
            {
                new ToDo() { Id = 1, Title = "Spor Yap", IsCompleted = true },
                new ToDo() { Id = 2, Title = "Kitap Yaz", IsCompleted = false },
                new ToDo() { Id = 3, Title = "Algoritma Çalış", IsCompleted = true },
                new ToDo() { Id = 4, Title = "API Yaz", IsCompleted = false },
                new ToDo() { Id = 5, Title = "SQL Öğren", IsCompleted = false }
            };

            //ToDo toDo = new ToDo();
            //List<string> Titles = toDo.GetCompletedTitles(toDos);
            //foreach (string title in Titles)
            //{
            //    Console.WriteLine(title);
            //}



            //ToDo toDo = new ToDo();
            //List<string> title = new List<string>();
            //title = toDo.GetCompletedTitlesLinq(toDos);

            //foreach (var titles in title)
            //{
            //    Console.WriteLine(titles);
            //}

            //ToDo toDo = new ToDo();
            //bool hasCompletedTask = toDo.HasCompletedTask(toDos);
            //Console.WriteLine(hasCompletedTask);


            ToDo toDo = new ToDo();
           
            var result = toDo.GetFirstCompletedTask(toDos);
            Console.WriteLine(result);
            


            //foreach (ToDo toDo in toDos)
            //{
            //    if (toDo.IsCompleted.Equals(false))
            //    {
            //        Console.WriteLine(toDo.Title);
            //    }
            //}

            #endregion

            #region Tekrar Eden Elemanı Bulma
            List<int> numbers = new List<int>()
            {
                5, 8, 2, 1, 9, 8, 4
            };

            //İç İçe For Döngüsü İle Aynı Elemanın Olup Olmadığını Kontrol Etme
            //for (int i = 0; i < numbers.Count; i++) //i=0 
            //{
            //    for (int j = i + 1; j < numbers.Count; j++) //j=1 
            //    { 
            //        if (numbers[i] == numbers[j])
            //        {
            //            Console.WriteLine("Eşitlik Var");
            //            break;
            //        }

            //    }
            //}


            //HashSet Kullanarak Aynı Elemanın Olup Olmadığını Kontrol Etme
            //HashSet<int> seenNumbers = new HashSet<int>();

            //foreach (int number in numbers)
            //{
            //    bool result = seenNumbers.Add(number);
            //    Console.WriteLine(result);
            //}

           
            //bool yanit = toDo.HasDuplicated(numbers);
            //Console.WriteLine(yanit);


            
            #endregion
        }
    }   
}
