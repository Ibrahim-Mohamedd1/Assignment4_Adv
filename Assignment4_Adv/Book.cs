using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4_Adv
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public DateTime PublicationDate { get; set; }

        public Book(string title, string author, string isbn, DateTime pubDate)
        {
            Title = title;
            Author = author;
            ISBN = isbn;
            PublicationDate = pubDate;
        }
    }

    public class BookFunctions
    {
        public string GetTitle(Book b) => b.Title;
        public string GetAuthor(Book b) => b.Author;
        public string GetISBN(Book b) => b.ISBN;
        public DateTime GetPublicationDate(Book b) => b.PublicationDate;
    }
}

