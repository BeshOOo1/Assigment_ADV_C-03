using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_ADV_C_03
{
    public delegate string BookDelegate(Book book);
    public class LibraryEngine
    {
        public static void ProccessBook(List<Book> Blist , BookDelegate fptr)
        {
            foreach (var book in Blist)
            {
                Console.WriteLine(fptr(book));
            }

        }
        public static void ProccessBook2(List<Book> Blist , Func<Book,string> fptr)
        {
            foreach (var book in Blist)
            {
                Console.WriteLine(fptr(book));
            }

        }
    }
}
