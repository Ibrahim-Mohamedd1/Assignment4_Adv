namespace Assignment4_Adv
{
    public delegate string BookStringDelegate(Book b);
    internal class Program
    {
        public static void ProcessBooks<T>(List<Book> books, Func<Book, T> func)
        {
            foreach (var book in books)
            {
                Console.WriteLine(func(book));
            }
        }
        static void Main(string[] args)
        {
            var books = new List<Book>
        {
            new Book("C#", "Bemo", "123456", new DateTime(2025, 8, 16)),
            new Book("java", "Ana", "789101112", new DateTime(2008, 8, 15))
        };

            var bf = new BookFunctions();

            Console.WriteLine(" Using (GetTitle) ");
            ProcessBooks(books, (Func<Book, string>)bf.GetTitle);

            Console.WriteLine("\n Using (GetAuthor) ");
            ProcessBooks(books, bf.GetAuthor);

            Console.WriteLine("\n Using (GetISBN) ");
            ProcessBooks(books, delegate (Book b) { return b.ISBN; });

            Console.WriteLine("\n Using (GetPublicationDate) ");
            ProcessBooks(books, b => b.PublicationDate.ToShortDateString());
        }
    }
}
