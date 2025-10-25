public class Magazine : LibraryItem
{
    private int _issueNumber;

    public int IssueNumber
    {
        get => _issueNumber;
        set
        {
            if (value <= 0) throw new System.ArgumentException("Issue number must be positive.");
            _issueNumber = value;
        }
    }

    public Magazine(string title, int year, int issueNumber) : base(title, year)
    {
        IssueNumber = issueNumber;
    }

    public override string GetDetails()
    {
        return $"Magazine Issue: {IssueNumber}";
    }

    public override void DisplayInfo()
    {
        System.Console.ForegroundColor = System.ConsoleColor.Yellow;
        base.DisplayInfo();
        System.Console.ResetColor();
    }
}
