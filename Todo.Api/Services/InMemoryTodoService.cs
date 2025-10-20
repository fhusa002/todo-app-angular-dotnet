using System.Collections.Concurrent;

namespace Todo.Api.Services;

public record TodoItem(Guid Id, string Title, bool IsDone = false);

public interface ITodoService
{
    IEnumerable<TodoItem> GetAll();
    TodoItem Add(string title);
    bool Delete(Guid id);
}

public class InMemoryTodoService : ITodoService
{
    private readonly ConcurrentDictionary<Guid, TodoItem> _store = new();

    public IEnumerable<TodoItem> GetAll() => _store.Values;

    public TodoItem Add(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required", nameof(title));

        var item = new TodoItem(Guid.NewGuid(), title.Trim(), false);
        _store[item.Id] = item;
        return item;
    }

    public bool Delete(Guid id) => _store.TryRemove(id, out _);
}
