using System;
using System.Collections.Generic;
using System.Text;

namespace Generics.Models
{
    public class Book
    {
        private static int _count = 0;

        public string Name { get; set; }
        public string AuthorName { get; set; }
        public int PageCount { get; set; }
        public string Code { get; set; }


        public Book(string name, string authorName, int pageCount)
        {
            _count++;
            Name = name;
            AuthorName = authorName;
            PageCount = pageCount;

            GenerateCode();
        }

        private void GenerateCode()
        {
            string firstTwoLetters = Name.Substring(0, 2).ToUpper();
            Code = firstTwoLetters + _count;
        }

        public override string ToString()
        {
            return $"{Code} - {Name} - {AuthorName} - {PageCount} page";
        }
    }
}
