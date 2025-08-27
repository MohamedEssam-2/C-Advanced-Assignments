using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_4_C__Adv
{
    internal class LibraryEngine
    {
        public delegate string BookDelegate(Book B);

        public static void ProcessBooks(List<Book> blist, BookDelegate B)
        {
            foreach (var book in blist)
            {
                Console.WriteLine(B(book));
            }
        }

        public static void ProcessBooks(List<Book> blist, Func<Book, string> func)
        {
            foreach (var book in blist)
            {
                Console.WriteLine(func(book));
            }
        }
    }
}
