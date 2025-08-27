using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_4_C__Adv
{
    internal class BookFunctions
    {
        public static string GetTit1e(Book B)
        {
            if (B is null)
            {
                return "Books is Null ";
            }
            return B.Title;
        }

        public static string GetAuthors(Book B)
        {
            if (B is null)
            {
                return "Books is Null ";
            }
            return string.Join(", ", B.Authors);
        }

        public static string GetPrice(Book B)
        {
            if (B is null || B.Price <=0)
            {
                return "Books is Null ";
            }
            return B.Price.ToString();
        }
    }
}
