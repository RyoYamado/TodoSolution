using System.Text.Json.Serialization;

namespace Todo.Core;

public sealed class TodoItem
{
    [JsonInclude, JsonRequired]
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Title { get; private set; }

    [JsonInclude, JsonRequired]
    public bool IsDone { get; private set; }

    // System.Text.Json передаёт поле Title в этот же конструктор.
    public TodoItem(string title) => Title = Normalize(title);

    public void MarkDone() => IsDone = true;
    public void MarkUndone() => IsDone = false;
    public void Rename(string newTitle) => Title = Normalize(newTitle);

    private static string Normalize(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        return title.Trim();
    }
}
