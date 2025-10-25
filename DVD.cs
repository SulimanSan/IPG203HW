public class DVD : LibraryItem
{
    private double _durationMinutes;
    private string _director;

    public double DurationMinutes
    {
        get => _durationMinutes;
        set
        {
            if (value <= 0) throw new System.ArgumentException("Duration must be positive.");
            _durationMinutes = value;
        }
    }

    public string Director
    {
        get => _director;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new System.ArgumentException("Director cannot be empty.");
            _director = value;
        }
    }

    public DVD(string title, int year, double durationMinutes, string director) : base(title, year)
    {
        DurationMinutes = durationMinutes;
        Director = director;
    }

    public override string GetDetails()
    {
        return $"DVD directed by {Director}, Duration: {DurationMinutes} min";
    }

    public override void DisplayInfo()
    {
        System.Console.ForegroundColor = System.ConsoleColor.Magenta;
        base.DisplayInfo();
        System.Console.ResetColor();
    }
}
