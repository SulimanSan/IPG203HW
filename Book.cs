public class Book : LibraryItem
{
    private string _author;
    private int _pages;

    public string Author
    {
        get => _author;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new System.ArgumentException("Author cannot be empty.");
            _author = value;
        }
    }

    public int Pages
    {
        get => _pages;
        set
        {
            if (value <= 0) throw new System.ArgumentException("Pages must be positive.");
            _pages = value;
        }
    }

    public Book(string title, int year, string author, int pages) : base(title, year)
    {
        Author = author;
        Pages = pages;
    }

    public override string GetDetails()
    {
        return $"Book by {Author}, Pages: {Pages}";
    }

    public override void DisplayInfo()
    {
        System.Console.ForegroundColor = System.ConsoleColor.Cyan;
        base.DisplayInfo();
        System.Console.ResetColor();
    }
}
