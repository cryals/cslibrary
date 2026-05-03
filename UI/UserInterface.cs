using LibraryManager.Models;
using LibraryManager.Services;

namespace LibraryManager.UI;

public static class UserInterface
{
    public static async Task RunAsync(Library library)
    {
        while (true)
        {
            SafeClear();
            ShowMenu();

            string? choice = ReadInput();

            if (choice is null)
            {
                return;
            }

            Console.WriteLine();

            switch (choice.Trim())
            {
                case "1":
                    await HandleAddBookAsync(library);
                    Pause();
                    break;
                case "2":
                    HandleShowAllBooks(library);
                    Pause();
                    break;
                case "3":
                    HandleFindByTitle(library);
                    Pause();
                    break;
                case "4":
                    HandleFindByAuthor(library);
                    Pause();
                    break;
                case "5":
                    await HandleRemoveBookAsync(library);
                    Pause();
                    break;
                case "6":
                    HandleSortBooks(library);
                    Pause();
                    break;
                case "0":
                    WriteSuccess("До свидания!");
                    return;
                default:
                    WriteError("Неизвестная команда. Попробуйте еще раз.");
                    Pause();
                    break;
            }
        }
    }

    private static void ShowMenu()
    {
        WriteHeader("==============================");
        WriteHeader("      LIBRARY MANAGER");
        WriteHeader("==============================");
        Console.WriteLine("1. Добавить книгу");
        Console.WriteLine("2. Показать все книги");
        Console.WriteLine("3. Найти книгу по названию");
        Console.WriteLine("4. Найти книгу по автору");
        Console.WriteLine("5. Удалить книгу по ID");
        Console.WriteLine("6. Сортировать книги");
        Console.WriteLine("0. Выход");
        WriteHeader("==============================");
        Console.Write("Выберите действие: ");
    }

    private static async Task HandleAddBookAsync(Library library)
    {
        string title = ReadRequiredText("Введите название книги: ", "Название не может быть пустым");
        string author = ReadRequiredText("Введите автора книги: ", "Автор не может быть пустым");
        int? year = ReadYear();

        try
        {
            Book book = await library.AddBookAsync(title, author, year);
            WriteSuccess($"Книга добавлена: {book.Title}");
        }
        catch (ArgumentException ex)
        {
            WriteError(ex.Message);
        }
    }

    private static void HandleShowAllBooks(Library library)
    {
        IReadOnlyList<Book> books = library.FindAllBooks();

        if (books.Count == 0)
        {
            Console.WriteLine("Каталог пуст");
            return;
        }

        PrintBooks(books);
    }

    private static void HandleFindByTitle(Library library)
    {
        Console.Write("Введите название или часть названия: ");
        string query = ReadInput() ?? string.Empty;

        IReadOnlyList<Book> books = library.FindBooksByTitle(query);
        PrintBooks(books);
    }

    private static void HandleFindByAuthor(Library library)
    {
        Console.Write("Введите автора или часть имени автора: ");
        string query = ReadInput() ?? string.Empty;

        IReadOnlyList<Book> books = library.FindBooksByAuthor(query);
        PrintBooks(books);
    }

    private static async Task HandleRemoveBookAsync(Library library)
    {
        Console.Write("Введите ID книги для удаления: ");
        string input = ReadInput() ?? string.Empty;

        if (!int.TryParse(input, out int id))
        {
            WriteError("ID должен быть числом");
            return;
        }

        Console.Write("Вы точно хотите удалить книгу? y/n: ");
        string confirmation = (ReadInput() ?? string.Empty).Trim();

        if (!IsConfirmed(confirmation))
        {
            Console.WriteLine("Удаление отменено.");
            return;
        }

        bool removed = await library.RemoveBookAsync(id);

        if (removed)
        {
            WriteSuccess("Книга удалена");
        }
        else
        {
            WriteError("Книга с таким ID не найдена");
        }
    }

    private static void HandleSortBooks(Library library)
    {
        IReadOnlyList<Book> books = library.FindAllBooks();

        if (books.Count == 0)
        {
            Console.WriteLine("Каталог пуст");
            return;
        }

        Console.WriteLine("1. По названию");
        Console.WriteLine("2. По автору");
        Console.WriteLine("3. По году");
        Console.Write("Выберите сортировку: ");

        string choice = (ReadInput() ?? string.Empty).Trim();

        IEnumerable<Book> sortedBooks = choice switch
        {
            "1" => books.OrderBy(book => book.Title, StringComparer.OrdinalIgnoreCase),
            "2" => books.OrderBy(book => book.Author, StringComparer.OrdinalIgnoreCase),
            "3" => books.OrderBy(book => book.Year ?? int.MaxValue).ThenBy(book => book.Title, StringComparer.OrdinalIgnoreCase),
            _ => []
        };

        if (!sortedBooks.Any())
        {
            WriteError("Неизвестная команда сортировки.");
            return;
        }

        PrintBooks(sortedBooks);
    }

    private static void PrintBooks(IEnumerable<Book> books)
    {
        List<Book> bookList = books.ToList();

        if (bookList.Count == 0)
        {
            Console.WriteLine("Ничего не найдено");
            return;
        }

        int idWidth = Math.Max("ID".Length, bookList.Max(book => book.Id.ToString().Length));
        int titleWidth = Math.Max("Название".Length, bookList.Max(book => book.Title.Length));
        int authorWidth = Math.Max("Автор".Length, bookList.Max(book => book.Author.Length));
        int yearWidth = Math.Max("Год".Length, bookList.Max(book => GetYearText(book).Length));

        string header = $"{PadRight("ID", idWidth)} | {PadRight("Название", titleWidth)} | {PadRight("Автор", authorWidth)} | {PadRight("Год", yearWidth)}";

        WriteHeader(header);
        Console.WriteLine(new string('-', header.Length));

        foreach (Book book in bookList)
        {
            Console.WriteLine(
                $"{PadRight(book.Id.ToString(), idWidth)} | " +
                $"{PadRight(book.Title, titleWidth)} | " +
                $"{PadRight(book.Author, authorWidth)} | " +
                $"{PadRight(GetYearText(book), yearWidth)}");
        }
    }

    private static string ReadRequiredText(string prompt, string errorMessage)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = ReadInput() ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            WriteError(errorMessage);
        }
    }

    private static int? ReadYear()
    {
        while (true)
        {
            Console.Write("Введите год издания (Enter, если неизвестен): ");
            string input = ReadInput() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(input))
            {
                return null;
            }

            if (int.TryParse(input, out int year))
            {
                return year;
            }

            WriteError("Год должен быть числом");
        }
    }

    private static string GetYearText(Book book)
    {
        return book.Year?.ToString() ?? "Неизвестно";
    }

    private static string PadRight(string value, int totalWidth)
    {
        return value.PadRight(totalWidth);
    }

    private static bool IsConfirmed(string input)
    {
        return input.Equals("y", StringComparison.OrdinalIgnoreCase)
            || input.Equals("yes", StringComparison.OrdinalIgnoreCase)
            || input.Equals("д", StringComparison.OrdinalIgnoreCase)
            || input.Equals("да", StringComparison.OrdinalIgnoreCase);
    }

    private static void SafeClear()
    {
        try
        {
            Console.Clear();
        }
        catch (Exception ex) when (ex is IOException or PlatformNotSupportedException)
        {
        }
    }

    private static void Pause()
    {
        Console.WriteLine();
        Console.Write("Нажмите Enter, чтобы продолжить...");
        ReadInput();
    }

    private static string? ReadInput()
    {
        return Console.ReadLine()?.Trim('\uFEFF', '\u0000');
    }

    private static void WriteHeader(string message)
    {
        WriteColored(message, ConsoleColor.Cyan);
    }

    private static void WriteSuccess(string message)
    {
        WriteColored(message, ConsoleColor.Green);
    }

    private static void WriteError(string message)
    {
        WriteColored(message, ConsoleColor.Red);
    }

    private static void WriteColored(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}
