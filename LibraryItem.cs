using System;

public abstract class LibraryItem : IItem
{
    private readonly Guid _id;
    private string _title;
    private int _year;

    public Guid ID => _id;
    public string Title
    {
        get => _title;
        set
        {
            if (!Validator.ValidateTitle(value))
                throw new ArgumentException("Title is invalid.");
            _title = value;
        }
    }
    public int Year
    {
        get => _year;
        set
        {
            if (!Validator.ValidateYear(value))
                throw new ArgumentException("Year is invalid.");
            _year = value;
        }
    }

    protected LibraryItem(string title, int year)
    {
        _id = Guid.NewGuid();
        Title = title;
        Year = year;
    }

    public abstract string GetDetails();

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"[{GetType().Name}] ID: {ID} | Title: {Title} | Year: {Year}");
        Console.WriteLine(GetDetails());
    }
}
