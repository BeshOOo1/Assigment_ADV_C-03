namespace Assigment_ADV_C_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
            { 
                new Book($"ISBN  : 877-23-2-87889-1", "C#Basics",
                    new[] { "ali", "mohamed" }, new DateTime(2022, 3, 5), 55.50m),
                new Book($"ISBN  : 689-90-1-84321-3", "OOP",
                    new[] { "Khalid", "Amira" }, new DateTime(2002, 2, 6), 30.00m),
                new Book($"ISBN  : 650-67-2-07322-6", "DataBase",
                    new[] { "Saly", "Medhat" }, new DateTime(2008, 7, 8), 120.38m),

            };

            BookDelegate titleDelegate = BookFunctions.GetTitle;
            BookDelegate authorDelegate = BookFunctions.GetAuthor;
            BookDelegate priceDelegate = BookFunctions.GetPrice;

            LibraryEngine.ProccessBook(books, priceDelegate);
            Func<Book, string> titleFunc = BookFunctions.GetTitle;
            LibraryEngine.ProccessBook2(books, titleFunc);

            LibraryEngine.ProccessBook2(books, delegate (Book b) { return b.ISBN; });
            LibraryEngine.ProccessBook2(books, b => $"PublicationDate : {b.PublicationDate}");
        }
    }
}
