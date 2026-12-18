
using System;
using System.Collections;

namespace NonGenericLibraryApp
{
    // Class to store book and borrower information
    class BookBorrower
    {
        public string bookTitle;
        public string borrowerName;

        public BookBorrower(string bookTitle, string borrowerName)
        {
            this.bookTitle = bookTitle;
            this.borrowerName = borrowerName;
        }
    }

    class NonGenericLibrary
    {
        ArrayList books = new ArrayList();
        public void AddBookBorrower(string bookTitle, string borrowerName)
        {
            BookBorrower b = new BookBorrower(bookTitle, borrowerName);

            books.Add(b);
        }

        public BookBorrower GetBookBorrower(int index)
        {
            if (index >= 0 && index < books.Count)
            {
                return (BookBorrower)books[index];
            }
            else
            {
                return null;
            }
        }

        public void DisplayAll()
        {
            foreach (BookBorrower b in books)
            {
                Console.WriteLine("Book Title: " + b.bookTitle);
                Console.WriteLine("Borrower Name: " + b.borrowerName);
                Console.WriteLine("-------------------------");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            NonGenericLibrary library = new NonGenericLibrary();

            library.AddBookBorrower("Harry Potter", "Ubaid");
            library.AddBookBorrower("The Alchemist", "Ahmad");
            library.AddBookBorrower("Rich Dad Poor Dad", "GUllab");

            Console.WriteLine("All Book Borrower Records:");
            library.DisplayAll();

            Console.WriteLine("\nBook at Index 1:");

            BookBorrower b = library.GetBookBorrower(1);

            if (b != null)
            {
                Console.WriteLine("Book Title: " + b.bookTitle);
                Console.WriteLine("Borrower Name: " + b.borrowerName);
            }

            Console.ReadKey();
        }
    }
}
