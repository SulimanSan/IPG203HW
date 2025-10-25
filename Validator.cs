public static class Validator
{
    public static bool ValidateTitle(string title)
    {
        return !string.IsNullOrWhiteSpace(title) && title.Length <= 200;
    }

    public static bool ValidateYear(int year)
    {
        return year >= 1500 && year <= 2100;
    }
}
