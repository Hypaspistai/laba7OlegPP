using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba7OlegPP
{
    internal class Book
    {
        public String title = "Неизвестно";
        public String author = "Олег Щегольков";
        public int year = 1992;

        public string DisplayInfo()
        {
            return $"Название: «{title}», Автор: {author}, Год: {year}";
        }
    }
}
