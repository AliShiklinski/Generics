using Generics.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Generics.Services
{
    public class Library
    {
        public Book[] Books = new Book[0];

        public void AddBook(Book book)
        {
            Array.Resize(ref Books, Books.Length + 1);
            Books[Books.Length - 1] = book;
        }

        public Book[] FindAllBooksByName(string value)
        {
            Book[] result = new Book[0];

            foreach (var book in Books)
            {
                if (book.Name.ToLower().Contains(value.ToLower()))
                {
                    Array.Resize(ref result, result.Length + 1);
                    result[result.Length + 1] = book;
                }
            }
            return result;
        }

        public Book FindBookByCode(string code)
        {
            foreach (var book in Books)
            {
                if (book.Code.ToLower() == code.ToLower())
                {
                    return book;
                }
            }

            return null;
        }

        public Book[] FindAllBooksByPageCountRange(int min, int max)
        {
            Book[] result = new Book[0];

            foreach (var book in Books)
            {
                if (book.PageCount >= min && book.PageCount <= max)
                {
                    Array.Resize(ref result, result.Length + 1);
                    result[result.Length - 1] = book;
                }
            }

            return result;
        }

        public void RemoveBookByCode(string code)
        {
            for (int i = 0; i < Books.Length; i++)
            {
                if (Books[i].Code.ToLower() == code.ToLower())
                {
                    for (int j = 0; j < Books.Length - 1; j++)
                    {
                        Books[j] = Books[j + 1];
                    }

                    Array.Resize(ref Books, Books.Length - 1);
                    return;
                }
            }

            Console.WriteLine("Book not found!");
        }
    }
}
