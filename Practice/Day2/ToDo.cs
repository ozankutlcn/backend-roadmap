using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Day2
{
    public class ToDo
    {

        public int Id { get; set; }
        public string Title { get; set; }
        public bool IsCompleted { get; set; }

        public bool HasDuplicated(List<int> numbers)
        {
            HashSet<int> seenNumbers = new HashSet<int>();

            foreach (int number in numbers)
            {
                bool result = seenNumbers.Add(number);
                if (!result) 
                {
                    return true; // Tekrar eden eleman var ise true yani evet, HasDupliacted döndürüyoruz (true)
                }
                
                
            } return false; //Tekrar eden eleman yoksa da zaten false yani Hasn'tDupliacted döndürüyoruz (false)
        }

        public List<string> GetCompletedTitles(List<ToDo> toDos)
        {
            List<string> result = new List<string>();

            foreach (ToDo toDo in toDos) 
            {
                if (toDo.IsCompleted)
                {
                    result.Add(toDo.Title);
                }
            }
            return result;
        }

        public List<string> GetCompletedTitlesLinq(List<ToDo> toDos)
        {
             return toDos.Where(x => x.IsCompleted).Select(x => x.Title).ToList();
          
        }

        public bool HasCompletedTask(List<ToDo> toDos)
        {
            return toDos.Any(x => x.IsCompleted);
        }

        public ToDo GetFirstCompletedTask(List<ToDo> toDos)
        {
            return toDos.FirstOrDefault(x => x.IsCompleted);
        }

    }
}
