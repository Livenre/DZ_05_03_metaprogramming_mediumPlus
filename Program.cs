using System;
using System.Collections.Generic;
using System.Text;

class Book : IComparable<Book>
{
    public string Title;
    public string Author;
    public int Year;

    public Book( string author, string title, int year)
    {
        Author = author;
        Title = title;
        Year = year;
    }

    public int CompareTo(Book other)
    {
        if (other == null) return 1;

        int byAuthor = string.Compare(Author, other.Author, StringComparison.Ordinal);
        if (byAuthor != 0) return byAuthor;

        int byTitle = string.Compare(Title, other.Title, StringComparison.Ordinal);
        if (byTitle != 0) return byTitle;

        return Year.CompareTo(other.Year);
    }

    public bool Equals(Book other)
    {
        return other != null &&
               string.Equals(Title, other.Title, StringComparison.Ordinal) &&
               string.Equals(Author, other.Author, StringComparison.Ordinal);
    }

    public override bool Equals(object obj) => Equals(obj as Book);

    public override int GetHashCode()
    {
        int h1 = Title == null ? 0 : Title.GetHashCode();
        int h2 = Author == null ? 0 : Author.GetHashCode();
        return h1 ^ h2;
    }

    public override string ToString() => $"{Author}, \"{Title}\", ({Year})";
}


class TitleLengthComparer : IComparer<Book>
{
    public int Compare(Book x, Book y)
    {

        if (ReferenceEquals(x, y)) return 0;
        if (x == null) return -1;
        if (y == null) return 1;

        int lx = x.Title == null ? -1 : x.Title.Length;
        int ly = y.Title == null ? -1 : y.Title.Length;
        int byLen = lx.CompareTo(ly);
        if (byLen != 0) 
            return byLen;

        return string.Compare(x.Title, y.Title, StringComparison.Ordinal);
    }
}

class YearDescComparer : IComparer<Book>
{
    public int Compare(Book x, Book y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x == null) return -1;
        if (y == null) return 1;

        int byYear = y.Year.CompareTo(x.Year);
        if (byYear != 0) 
            return byYear;

        return string.Compare(x.Author, y.Author, StringComparison.Ordinal);
    }
}

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        List<Book> books = new List<Book>
        {
            new Book("Brody", "The hell Vaas", 2013),
            new Book("Chipski", "Wear", 2017),
            new Book("Sapkowski", "Ostatnie życzenie", 1990),
            new Book("Sapkowski", "Ostatnie życzenie", 1991),
            new Book("Sapkowski", "życzenie Ostatnie", 1990),
            new Book("Tolkien", "Hobbit", 1977),
        };

        Console.WriteLine("TitleLengthComparer: ");
        books.Sort(new TitleLengthComparer());
        foreach (var b in books)
            Console.WriteLine($" {b}");

        Console.WriteLine("\nYearDescComparer: ");
        books.Sort(new YearDescComparer());
        foreach (var b in books)
            Console.WriteLine($" {b}");

        Console.WriteLine("\nSortedSet з TitleLengthComparer :");
        var setByTitle = new SortedSet<Book>(new TitleLengthComparer());
        foreach (var b in books)
            setByTitle.Add(b);
        foreach (var b in setByTitle)
            Console.WriteLine($" {b}");

        Console.WriteLine("\nSortedSet з YearDescComparer :");
        var setByYear = new SortedSet<Book>(new YearDescComparer());
        foreach (var b in books)
            setByYear.Add(b);
        foreach (var b in setByYear)
            Console.WriteLine($" {b}");

        Console.WriteLine("\nBinarySearch з TitleLengthComparer :");
        var tlc = new TitleLengthComparer();
        Book bookCheck = new Book("Sapkowski", "Ostatnie życzenie",  1990);
        books.Sort(tlc);
        int idx = books.BinarySearch(bookCheck, tlc);

        if (idx >= 0)
            Console.WriteLine($"Індекс книги \"{bookCheck.Title}\" в books: {idx}");
        else
            Console.WriteLine($"Книгу \"{bookCheck.Title}\" в books не знайдено");
    }
}
