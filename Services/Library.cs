using System.Text;
using LibraryManager.Models;
using Newtonsoft.Json;

namespace LibraryManager.Services;

public class Library
{
    private List<Book> _books;
    private readonly string _filePath;
    private int _nextId;

    public Library(string filePath)
    {
        _filePath = filePath;
        _books = [];

        try
        {
            string? directory = Path.GetDirectoryName(_filePath);

            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine("Ошибка создания папки Data. Данные могут не сохраниться.");
        }

        _nextId = 1;
    }

    public async Task LoadAsync()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                _books = [];
                UpdateNextId();
                return;
            }

            string json = await File.ReadAllTextAsync(_filePath, Encoding.UTF8);

            if (string.IsNullOrWhiteSpace(json))
            {
                _books = [];
                UpdateNextId();
                return;
            }

            _books = JsonConvert.DeserializeObject<List<Book>>(json) ?? [];
            UpdateNextId();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            Console.WriteLine("Ошибка чтения файла. Будет создана новая пустая библиотека.");
            _books = [];
            UpdateNextId();
        }
    }

    public async Task<Book> AddBookAsync(string title, string author, int? year)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Название не может быть пустым", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException("Автор не может быть пустым", nameof(author));
        }

        Book book = new()
        {
            Id = _nextId++,
            Title = title.Trim(),
            Author = author.Trim(),
            Year = year
        };

        _books.Add(book);
        await SaveAsync();

        return book;
    }

    public async Task<bool> RemoveBookAsync(int id)
    {
        Book? book = _books.FirstOrDefault(item => item.Id == id);

        if (book is null)
        {
            return false;
        }

        _books.Remove(book);
        await SaveAsync();

        return true;
    }

    public IReadOnlyList<Book> GetAllBooks()
    {
        return FindAllBooks();
    }

    public IReadOnlyList<Book> FindAllBooks()
    {
        return _books
            .OrderBy(book => book.Id)
            .ToList();
    }

    public IReadOnlyList<Book> FindBooksByTitle(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return [];
        }

        return _books
            .Where(book => book.Title.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderBy(book => book.Id)
            .ToList();
    }

    public IReadOnlyList<Book> FindBooksByAuthor(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return [];
        }

        return _books
            .Where(book => book.Author.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderBy(book => book.Id)
            .ToList();
    }

    private async Task SaveAsync()
    {
        try
        {
            string json = JsonConvert.SerializeObject(_books, Formatting.Indented);
            await File.WriteAllTextAsync(_filePath, json, Encoding.UTF8);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine("Ошибка записи файла. Проверьте права доступа к папке Data.");
        }
    }

    private void UpdateNextId()
    {
        _nextId = _books.Count == 0 ? 1 : _books.Max(book => book.Id) + 1;
    }
}
