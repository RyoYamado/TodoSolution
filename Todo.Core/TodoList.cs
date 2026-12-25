using System.Text.Encodings.Web;
using System.Text.Unicode;
using System.Text.Json;

namespace Todo.Core;

public sealed class TodoList
{
    private readonly List<TodoItem> _items = new();

    public IReadOnlyList<TodoItem> Items { get; }
    public int Count => _items.Count;

    public TodoList() => Items = _items.AsReadOnly();

    public TodoItem Add(string title)
    {
        var item = new TodoItem(title);
        _items.Add(item);
        return item;
    }

    public bool Remove(Guid id) => _items.RemoveAll(x => x.Id == id) > 0;

    public IEnumerable<TodoItem> Find(string? substring) =>
        _items.Where(x => x.Title.Contains(substring ?? string.Empty,
            StringComparison.OrdinalIgnoreCase));

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(
            UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
    };

    public void Save(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        string target = Path.GetFullPath(path);
        string temp = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = new FileStream(temp, FileMode.CreateNew))
                JsonSerializer.Serialize(stream, Items, Options);

            File.Move(temp, target, overwrite: true);
        }
        finally
        {
            File.Delete(temp);
        }
    }

    public void Load(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        using var stream = File.OpenRead(path);
        List<TodoItem>? loaded;
        try
        {
            loaded = JsonSerializer.Deserialize<List<TodoItem>>(stream);
        }
        catch (ArgumentException ex)
        {
            throw new JsonException("Недопустимое название задачи.", ex);
        }

        if (loaded is null)
            throw new JsonException("Ожидается массив задач.");

        var ids = new HashSet<Guid>();
        foreach (var item in loaded)
        {
            if (item is null || item.Id == Guid.Empty || !ids.Add(item.Id))
                throw new JsonException("Некорректная задача или повтор Id.");
        }

        // Заменяем список только после полной проверки файла.
        _items.Clear();
        _items.AddRange(loaded);
    }
}
