using Entities;

namespace UseCases;

public class TodoListManager(ITodoItemRepository todoItemRepository)
{
    private readonly ITodoItemRepository _todoItemRepository = todoItemRepository;

    public IEnumerable<TodoItem> GetItems(bool includeDeleted = false)
    {
        var items = _todoItemRepository.GetItems();
        if (!includeDeleted)
        {
            items = items.Where(item => !item.IsDeleted);
        }
        return items;
    }

    public void Add(TodoItem item)
    {
        // Generate automatic ID based on existing items
        var existingItems = _todoItemRepository.GetItems();
        var maxId = existingItems.Any() ? existingItems.Max(i => i.Id) : 0;
        item.Id = maxId + 1;
        _todoItemRepository.Add(item);
    }

    public void MarkCompleted(int id)
    {
        var item = _todoItemRepository.GetById(id);
        if (item != null)
        {
            item.IsCompleted = true;
            _todoItemRepository.Update(item);
        }
    }

    public void MarkIncomplete(int id)
    {
        var item = _todoItemRepository.GetById(id);
        if (item != null)
        {
            item.IsCompleted = false;
            _todoItemRepository.Update(item);
        }
    }

    public void Delete(int id)
    {
        _todoItemRepository.Delete(id);
    }
}
