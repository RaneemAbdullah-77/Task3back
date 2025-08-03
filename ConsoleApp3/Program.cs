using System;
using System.Collections.Generic;

public enum BookType
{   unknown,
    Paper,
    EBook
}

public enum BookStatus
{
    Available,
    Borrowed
}

public enum BookCondition
{
    New,
    Good,
    Worn
}
//========================================================================================================================
public class Book
{
    public string Title { get; set; }
    public string ISBN { get; set; }
    public BookType BookType { get; set; }
    public BookStatus Status { get; set; }
    public BookCondition BookCondition { get; set; }

    public Book(string title, string isbn, BookType bookType, BookCondition condition)
    {
        Title = title;
        ISBN = isbn;
        BookType = bookType;
        Status = BookStatus.Available;
        BookCondition = condition;
    }

    public override string ToString()
    {
        return $"Title: {Title,-15}  | ISBN: {ISBN,-5} | BookType: {BookType,-6} | Status: {Status,-10} | BookCondition: {BookCondition}";
    }
}
//====================================================================================================================
public class Library
{
    private List<Book> books = new List<Book>();

    public void AddBook(Book book)
    {
        books.Add(book);
    }

    public void BorrowBook(string isbn, BookType bookType)
    {
        foreach (var book in books)
        {
            if (book.ISBN == isbn && book.BookType == bookType)
            {
                if (book.Status == BookStatus.Available)
                {
                    book.Status = BookStatus.Borrowed;
                    Console.WriteLine($"{bookType} book borrowed successfully.");
                }
                else
                {
                    Console.WriteLine($"{bookType} book already borrowed.");
                }
                return;
            }
        }
        Console.WriteLine("Book not found.");
    }

    public void DisplayBooks()
    {
        foreach (var book in books)
        {
            Console.WriteLine(book);
        }
    }

    public void CompareBooks(string isbn1, string isbn2)
    {
        var book1 = books.Find(b => b.ISBN == isbn1);
        var book2 = books.Find(b => b.ISBN == isbn2);

        if (book1 != null && book2 != null)
        {
            if (book1.Title == book2.Title && book1.ISBN == book2.ISBN)
            {
                Console.WriteLine("Same Book");
            }
            else
            {
                Console.WriteLine("Different Books");
            }
        }
        else
        {
            Console.WriteLine("One or both books not found.");
        }
    }
}
//======================================================================================================
public class Program
{
    public static void Main()
    {
        Library library = new Library();

        // Adding books to the library
        library.AddBook(new Book("C# Basics", "123", BookType.Paper, BookCondition.Good));
        library.AddBook(new Book("OOP Concepts", "456", BookType.EBook, BookCondition.New));
        library.AddBook(new Book("C# Basics", "123", BookType.Paper, BookCondition.Worn));

        // Borrowing books
        library.BorrowBook("123", BookType.Paper); // Should succeed
        library.BorrowBook("456", BookType.EBook); // Should succeed
        library.BorrowBook("123", BookType.Paper); // Should fail (already borrowed)
        library.BorrowBook("456", BookType.EBook); // Should fail (already in use)

        Console.WriteLine("=========================================================");

        // Display all books
        library.DisplayBooks();

        Console.WriteLine("=========================================================");

        // Compare books
        library.CompareBooks("123", "123"); // Same Book
        library.CompareBooks("123", "456"); // Different Books

        Console.WriteLine("=========================================================");
    }
}

