namespace LibraryManager.Models;

public class Book
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;

    public int? Year { get; set; }

    public override string ToString()
    {
        string yearText = Year?.ToString() ?? "Неизвестно";
        return $"{Id}. {Title} - {Author} ({yearText})";
    }
}
