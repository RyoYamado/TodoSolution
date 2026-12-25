using System.Text.Json;
using Todo.Core;
using Xunit;

namespace Todo.Core.Tests;

public sealed class PersistenceTests : IDisposable
{
    private readonly string _path = Path.Combine(
        Path.GetTempPath(), $"{Guid.NewGuid():N}.json");

    public void Dispose() => File.Delete(_path);

    [Fact]
    public void SaveAndLoad_RestoresOrderIdsTitlesAndStatus()
    {
        var source = new TodoList();
        source.Add("Сдать \"ПЗ 3\"").MarkDone();
        source.Add("Защитить работу");
        source.Save(_path);

        var copy = new TodoList();
        copy.Add("Заменяемая запись");
        copy.Load(_path);

        Assert.Equal(source.Count, copy.Count);
        for (int i = 0; i < source.Count; i++)
        {
            var a = source.Items[i];
            var b = copy.Items[i];
            Assert.Equal(a.Id, b.Id);
            Assert.Equal(a.Title, b.Title);
            Assert.Equal(a.IsDone, b.IsDone);
        }
    }

    [Fact]
    public void Save_OverwritesFileWithEmptyArray()
    {
        var list = new TodoList();
        list.Add("Первая запись");
        list.Save(_path);
        new TodoList().Save(_path);
        Assert.Equal("[]", File.ReadAllText(_path));
        list.Load(_path);
        Assert.Empty(list.Items);
    }

    [Theory]
    [InlineData("[")]
    [InlineData("null")]
    [InlineData("[null]")]
    [InlineData("""[{"Title":"Без идентификатора","IsDone":false}]""")]
    public void Load_InvalidJsonKeepsCurrentTasks(string json)
    {
        File.WriteAllText(_path, json);
        var list = new TodoList();
        var task = list.Add("Сохранить");
        Assert.Throws<JsonException>(() => list.Load(_path));
        Assert.Same(task, Assert.Single(list.Items));
    }

    [Theory]
    [InlineData(true, "Пустой Id")]
    [InlineData(false, "  ")]
    public void Load_RejectsInvalidTask(bool emptyId, string title)
    {
        Guid id = emptyId ? Guid.Empty : Guid.NewGuid();
        var data = new[] { new { Id = id, Title = title, IsDone = false } };
        File.WriteAllText(_path, JsonSerializer.Serialize(data));
        Assert.Throws<JsonException>(() => new TodoList().Load(_path));
    }

    [Fact]
    public void Load_RejectsRepeatedId()
    {
        var task = new TodoItem("Дубликат");
        var json = JsonSerializer.Serialize(new[] { task, task });
        File.WriteAllText(_path, json);
        Assert.Throws<JsonException>(() => new TodoList().Load(_path));
    }

    [Fact]
    public void Load_MissingFileKeepsCurrentTasks()
    {
        var list = new TodoList();
        var task = list.Add("Сохранить");
        Assert.Throws<FileNotFoundException>(() => list.Load(_path));
        Assert.Same(task, Assert.Single(list.Items));
    }
}
