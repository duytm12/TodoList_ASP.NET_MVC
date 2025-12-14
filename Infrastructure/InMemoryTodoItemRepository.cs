using Entities;
using UseCases;

namespace Infrastructure;

public class InMemoryTodoItemRepository : ITodoItemRepository
{
    private readonly List<TodoItem> _items = new();

    public void Add(TodoItem item)
    {
        _items.Add(item);
    }

    public void Delete(int id)
    {
        var item = _items.FirstOrDefault(i => i.Id == id);
        if (item != null)
        {
            item.IsDeleted = true;
        }
    }

    public TodoItem? GetById(int id)
    {
        return _items.FirstOrDefault(i => i.Id == id);
    }

    public IEnumerable<TodoItem> GetItems()
    {
        return _items;
    }

    public void Update(TodoItem item)
    {
        var index = _items.FindIndex(i => i.Id == item.Id);
        if (index != -1)
        {
            _items[index] = item;
        }
    }
}
