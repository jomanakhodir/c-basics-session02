using System;

class Book
{
    public string Title { get; set; } = "";
    public int Pages { get; set; }
}

class Program
{
    static void Main()
    {
        // Q01
        Book book = new Book { Title = "C# Basics", Pages = 464 };
        object obj = book;
        Console.WriteLine(obj);

        // Q02
        Console.WriteLine(book.ToString());
        Console.WriteLine(book.Equals(book));
        Console.WriteLine(book.GetHashCode());
        Console.WriteLine(book.GetType());

        // Q03
        // Compile-time error: a string cannot be stored in an int variable.
        // Fix: remove the quotes.
        {
            int pages = 464;
            Console.WriteLine(pages);
        }

        // Q04
        try
        {
            int zero = 0;
            int result = 10 / zero;
            Console.WriteLine(result);
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero");
        }
        finally
        {
            Console.WriteLine("Done");
        }

        // Q05
        {
            int pages = 300;
            double pagesDouble = pages; // implicit conversion
            Console.WriteLine(pagesDouble);
        }

        // Q06
        double price = 49.99;
        int priceInt = (int)price; // the decimal part is removed
        Console.WriteLine(priceInt);

        // Q07
        string pagesText = "464";
        int convertedPages = Convert.ToInt32(pagesText);
        Console.WriteLine(convertedPages);

        // Q08
        string yearText = "2023";
        int year = int.Parse(yearText);
        Console.WriteLine(year);

        string badText = "abc";
        if (int.TryParse(badText, out int number))
            Console.WriteLine(number);
        else
            Console.WriteLine("Invalid number");

        // Q09
        {
            int pages = 464;
            string text = pages.ToString();
            Console.WriteLine(text);
            Console.WriteLine(text.GetType());
        }

        // Q10
        int copies = 100;
        object boxed = copies;       // boxing
        int unboxed = (int)boxed;    // unboxing
        Console.WriteLine(boxed);
        Console.WriteLine(unboxed);
    }
}