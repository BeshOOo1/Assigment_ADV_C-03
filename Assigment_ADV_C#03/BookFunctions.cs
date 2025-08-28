using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_ADV_C_03
{
    public class BookFunctions
    {
        public static string GetTitle(Book book)
        {
            if(book is not null)
                return$"Title : {book.Title}";
            return "Not Found";
        }

        public static string GetAuthor(Book book)
        {
            if(book is not null)
            {
                string author = string.Join(", ", book.Authors);
                return $"Authors : {book.Authors}";
            }   
            return "Not Found";
        }

        public static string GetPrice(Book book)
        {
            if(book is not null)
                return$"Price : {book.Price}";
            return "Not Found";
        }
    }
}
