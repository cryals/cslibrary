using LibraryManager.Services;
using LibraryManager.UI;
using System.Text;

try
{
    Console.OutputEncoding = Encoding.UTF8;

    if (!Console.IsInputRedirected)
    {
        Console.InputEncoding = Encoding.UTF8;
    }
}
catch (IOException)
{
}

string dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
string filePath = Path.Combine(dataDirectory, "library.json");

Library library = new(filePath);
await library.LoadAsync();
await UserInterface.RunAsync(library);
