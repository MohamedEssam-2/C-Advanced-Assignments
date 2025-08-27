using static Task_4_C__Adv.LibraryEngine;

namespace Task_4_C__Adv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
             



            List<Book> b = new List<Book>
            {
                    new Book("978-3-16-148410-0", "C# Programming", new[] { "Author1", "Author2" }, new DateTime(2022, 1, 12), 49.99m),
                    new Book("978-1-23-456789-0", "Java Programming", new[] { "Author3" }, new DateTime(2021, 5, 23), 39.99m),
                    new Book("978-0-12-345678-9", "Python Programming", new[] { "Author4", "Author5" }, new DateTime(2020, 11, 15), 29.99m)
            };



            #region accept BookFunctions Methods using following cases
            #region A
            //Create User Defined Delegate with the same signature of methods existed in Bookfunctions class.


            //LibraryEngine.BookDelegate bookDelegate1 = BookFunctions.GetTit1e;
            //LibraryEngine.BookDelegate bookDelegate2 = BookFunctions.GetAuthors;
            //LibraryEngine.BookDelegate bookDelegate3 = BookFunctions.GetPrice;

            //Console.WriteLine("Titles");
            //LibraryEngine.ProcessBooks(b, bookDelegate1);
            //Console.WriteLine("==========================");

            //Console.WriteLine("Authors");
            //LibraryEngine.ProcessBooks(b, bookDelegate2);
            //Console.WriteLine("==========================");

            //Console.WriteLine("Prices");
            //LibraryEngine.ProcessBooks(b, bookDelegate3);

            //Console.WriteLine("=========================="); 
            #endregion

            #region B
            //Use the Proper build in delegate. 

            //Func<Book, string> func1 = BookFunctions.GetTit1e;
            //Func<Book, string> func2 = BookFunctions.GetAuthors;
            //var func3 = BookFunctions.GetPrice;
            //Console.WriteLine("Titles");
            //LibraryEngine.ProcessBooks(b, func1);
            //Console.WriteLine("==========================");

            //Console.WriteLine("Authors");
            //LibraryEngine.ProcessBooks(b, func2);
            //Console.WriteLine("==========================");

            //Console.WriteLine("Prices");
            //LibraryEngine.ProcessBooks(b, func3);
            #endregion

            #region C
            //  Anonymous Method(GetISBN).

            //var func =delegate (Book B) 
            //{
            //    if (B is null) return "Books is Null ";
            //    return B.ISBN;
            //};
            //for (int i = 0; i < b.Count; i++)
            //{
            //    Console.WriteLine(func(b[i]));
            //}

            #endregion


            #region D
            //Lambda Expression (GetPublicationDate).
            Func<Book, string> func = (Book B) =>
            {
                if (B is null) return "Books is Null ";
                return B.PublicationDate.ToShortDateString();
            };

            //or 

            Func<Book?, string> func01 = (book) => book?.PublicationDate.ToShortDateString() ?? "Books is Null";

            for (int i = 0; i < b.Count; i++)
            {
                Console.WriteLine(func(b[i]));
            }

            #endregion
            #endregion




        }

    }
}
