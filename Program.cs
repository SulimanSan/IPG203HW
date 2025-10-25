using System;

class Program
{
    static void Main()
    {
        var library = new Library();
        library.Threshold = 3;

        library.ItemAdded += OnItemAdded;
        library.ThresholdExceeded += OnThresholdExceeded;

        var b1 = new Book("Clean Code", 2008, "Robert C. Martin", 464);
        var b2 = new Book("The Pragmatic Programmer", 1999, "Andrew Hunt", 352);
        var m1 = new Magazine("Nature", 2024, 782);
        var d1 = new DVD("Inception", 2010, 148, "Christopher Nolan");

        library.AddItem(b1);
        library.AddItem(m1);
        library.AddItem(d1);
        library.AddItem(b2);

        Console.WriteLine("\n--- Showing all items (polymorphic display) ---\n");
        library.ShowAll();

        Console.WriteLine($"\nStatic total items (Library.TotalItemsCount) = {Library.TotalItemsCount}");
    }

    static void OnItemAdded(LibraryItem item, string message)
    {
        Console.WriteLine($"[Event - ItemAdded] {message}");
    }

    static void OnThresholdExceeded(LibraryItem item, string message)
    {
        Console.WriteLine($"[Event - ThresholdExceeded] {message}");
    }
}
