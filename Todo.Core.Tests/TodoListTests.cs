using Todo.Core;
using Xunit;

namespace Todo.Core.Tests;

public sealed class TodoListTests
{
    [Fact]
    public void Add_TrimsTitleAndCreatesPendingTask()
    {
        var list = new TodoList();
        var task = list.Add("  Отчёт  ");
        Assert.Equal(1, list.Count);
        Assert.Same(task, Assert.Single(list.Items));
        Assert.Equal("Отчёт", task.Title);
        Assert.NotEqual(Guid.Empty, task.Id);
        Assert.False(task.IsDone);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void InvalidTitle_LeavesListUnchanged(string? title)
    {
        var list = new TodoList();
        var task = list.Add("План");
        Assert.ThrowsAny<ArgumentException>(() => list.Add(title!));
        Assert.ThrowsAny<ArgumentException>(() => task.Rename(title!));
        Assert.Equal("План", Assert.Single(list.Items).Title);
    }

    [Fact]
    public void Edit_PreservesIdentityAndTogglesStatus()
    {
        var task = new TodoItem("План");
        var id = task.Id;
        task.MarkDone();
        task.Rename("  План на день ");
        Assert.Equal(id, task.Id);
        Assert.Equal("План на день", task.Title);
        Assert.True(task.IsDone);
        task.MarkUndone();
        Assert.False(task.IsDone);
    }

    [Fact]
    public void Remove_UsesIdEvenWhenTitlesMatch()
    {
        var list = new TodoList();
        var first = list.Add("Задача");
        var second = list.Add("Задача");
        Assert.True(list.Remove(first.Id));
        Assert.False(list.Remove(first.Id));
        Assert.Same(second, Assert.Single(list.Items));
    }

    [Fact]
    public void Find_IgnoresCaseAndKeepsOrder()
    {
        var list = new TodoList();
        var a = list.Add("Купить молоко");
        list.Add("Отправить письмо");
        var b = list.Add("Купить хлеб");
        Assert.Equal(new[] { a, b }, list.Find("УПИТЬ"));
        Assert.Empty(list.Find("кофе"));
        Assert.Equal(list.Items, list.Find(null));
    }
}
