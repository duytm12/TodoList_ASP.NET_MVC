using System.Collections.Generic;
using System.Linq;
using Entities;
using UseCases;

namespace TestProject;

public class TodoListManagerTests
{
    [Fact]
    public void GetItems_ReturnsRepositoryItems()
    {
        var repository = new FakeTodoItemRepository();
        repository.Items.AddRange(
        [
            new TodoItem { Id = 1, IsCompleted = false },
            new TodoItem { Id = 2, IsCompleted = true }
        ]);
        var manager = new TodoListManager(repository);

        var result = manager.GetItems().ToList();

        Assert.Equal(repository.Items, result);
    }

    [Fact]
    public void Add_GeneratesAutomaticIdAndForwardsToRepository()
    {
        var repository = new FakeTodoItemRepository();
        var manager = new TodoListManager(repository);
        var item = new TodoItem { Name = "Test", IsCompleted = false, IsDeleted = false };

        manager.Add(item);

        Assert.Contains(item, repository.AddedItems);
        // ID should be auto-generated (1 if no items exist)
        Assert.True(item.Id > 0);
    }

    [Fact]
    public void Add_GeneratesIncrementalIds()
    {
        var repository = new FakeTodoItemRepository();
        repository.Items.Add(new TodoItem { Id = 1, Name = "First" });
        repository.Items.Add(new TodoItem { Id = 5, Name = "Fifth" });
        var manager = new TodoListManager(repository);
        var item = new TodoItem { Name = "New", IsCompleted = false, IsDeleted = false };

        manager.Add(item);

        // Should generate ID as maxId + 1 = 5 + 1 = 6
        Assert.Equal(6, item.Id);
    }

    [Fact]
    public void MarkCompleted_WhenItemExists_SetsCompletedAndUpdatesRepository()
    {
        var repository = new FakeTodoItemRepository();
        var manager = new TodoListManager(repository);
        var existing = new TodoItem { Id = 5, IsCompleted = false };
        repository.ItemToReturn = existing;

        manager.MarkCompleted(existing.Id);

        Assert.True(existing.IsCompleted);
        Assert.Contains(existing, repository.UpdatedItems);
    }

    [Fact]
    public void MarkCompleted_WhenItemDoesNotExist_DoesNotUpdateRepository()
    {
        var repository = new FakeTodoItemRepository();
        var manager = new TodoListManager(repository);

        manager.MarkCompleted(99);

        Assert.Empty(repository.UpdatedItems);
    }

    [Fact]
    public void Delete_ForwardsCallToRepository()
    {
        var repository = new FakeTodoItemRepository();
        var manager = new TodoListManager(repository);

        manager.Delete(42);

        Assert.Contains(42, repository.DeletedIds);
    }

    [Fact]
    public void MarkIncomplete_WhenItemExists_SetsIncompleteAndUpdatesRepository()
    {
        var repository = new FakeTodoItemRepository();
        var manager = new TodoListManager(repository);
        var existing = new TodoItem { Id = 5, IsCompleted = true, IsDeleted = false };
        repository.ItemToReturn = existing;

        manager.MarkIncomplete(existing.Id);

        Assert.False(existing.IsCompleted);
        Assert.Contains(existing, repository.UpdatedItems);
    }

    [Fact]
    public void MarkIncomplete_WhenItemDoesNotExist_DoesNotUpdateRepository()
    {
        var repository = new FakeTodoItemRepository();
        var manager = new TodoListManager(repository);

        manager.MarkIncomplete(99);

        Assert.Empty(repository.UpdatedItems);
    }

    [Fact]
    public void GetItems_WhenIncludeDeletedIsFalse_ShouldFilterDeletedItems()
    {
        var repository = new FakeTodoItemRepository();
        repository.Items.AddRange(
        [
            new TodoItem { Id = 1, IsCompleted = false, IsDeleted = false },
            new TodoItem { Id = 2, IsCompleted = true, IsDeleted = true },
            new TodoItem { Id = 3, IsCompleted = false, IsDeleted = false }
        ]);
        var manager = new TodoListManager(repository);

        var result = manager.GetItems(includeDeleted: false).ToList();

        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.False(item.IsDeleted));
    }

    [Fact]
    public void GetItems_WhenIncludeDeletedIsTrue_ShouldReturnAllItems()
    {
        var repository = new FakeTodoItemRepository();
        repository.Items.AddRange(
        [
            new TodoItem { Id = 1, IsCompleted = false, IsDeleted = false },
            new TodoItem { Id = 2, IsCompleted = true, IsDeleted = true },
            new TodoItem { Id = 3, IsCompleted = false, IsDeleted = false }
        ]);
        var manager = new TodoListManager(repository);

        var result = manager.GetItems(includeDeleted: true).ToList();

        Assert.Equal(3, result.Count);
    }

    private sealed class FakeTodoItemRepository : ITodoItemRepository
    {
        public List<TodoItem> Items { get; } = new();
        public List<TodoItem> AddedItems { get; } = new();
        public List<TodoItem> UpdatedItems { get; } = new();
        public List<int> DeletedIds { get; } = new();
        public TodoItem? ItemToReturn { get; set; }

        public IEnumerable<TodoItem> GetItems() => Items;

        public void Add(TodoItem item)
        {
            AddedItems.Add(item);
        }

        public TodoItem? GetById(int id)
        {
            return ItemToReturn ?? Items.FirstOrDefault(item => item.Id == id);
        }

        public void Update(TodoItem item)
        {
            UpdatedItems.Add(item);
        }

        public void Delete(int id)
        {
            DeletedIds.Add(id);
        }
    }
}
