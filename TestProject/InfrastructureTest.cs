using System.Linq;
using Entities;
using Infrastructure;
using Xunit;

namespace TestProject;

public class InfrastructureTest
{
    [Fact]
    public void Add_ShouldStoreItem()
    {
        var repository = new InMemoryTodoItemRepository();
        var item = new TodoItem { Id = 1, Name = "Test Add" };

        repository.Add(item);

        var storedItems = repository.GetItems().ToList();
        Assert.Single(storedItems);
        Assert.Equal(item, storedItems[0]);
    }

    [Fact]
    public void GetItems_ShouldReturnAllItems()
    {
        var repository = new InMemoryTodoItemRepository();
        repository.Add(new TodoItem { Id = 1, Name = "First" });
        repository.Add(new TodoItem { Id = 2, Name = "Second" });

        var items = repository.GetItems().ToList();

        Assert.Equal(2, items.Count);
        Assert.Contains(items, i => i.Id == 1);
        Assert.Contains(items, i => i.Id == 2);
    }

    [Fact]
    public void GetById_ShouldReturnCorrectItem()
    {
        var repository = new InMemoryTodoItemRepository();
        repository.Add(new TodoItem { Id = 1, Name = "First" });
        repository.Add(new TodoItem { Id = 2, Name = "Second" });

        var result = repository.GetById(2);

        Assert.NotNull(result);
        Assert.Equal(2, result!.Id);
        Assert.Equal("Second", result.Name);
    }

    [Fact]
    public void Update_ShouldReplaceExistingItem()
    {
        var repository = new InMemoryTodoItemRepository();
        repository.Add(new TodoItem { Id = 1, Name = "Original" });

        repository.Update(new TodoItem { Id = 1, Name = "Updated" });

        var result = repository.GetById(1);
        Assert.NotNull(result);
        Assert.Equal("Updated", result!.Name);
    }

    [Fact]
    public void Delete_ShouldMarkItemAsDeleted()
    {
        var repository = new InMemoryTodoItemRepository();
        var item = new TodoItem { Id = 1, Name = "ToDelete", IsDeleted = false };
        repository.Add(item);

        repository.Delete(1);

        var deletedItem = repository.GetById(1);
        Assert.NotNull(deletedItem);
        Assert.True(deletedItem!.IsDeleted);
        // Item should still exist in the repository (soft delete)
        Assert.Single(repository.GetItems());
    }

    [Fact]
    public void Delete_WhenItemDoesNotExist_ShouldNotThrow()
    {
        var repository = new InMemoryTodoItemRepository();

        repository.Delete(999);

        Assert.Empty(repository.GetItems());
    }

    [Fact]
    public void GetItems_ShouldReturnItemsWithDueDate()
    {
        var repository = new InMemoryTodoItemRepository();
        var dueDate = DateTime.Now.AddDays(1);
        var item = new TodoItem 
        { 
            Id = 1, 
            Name = "Test", 
            DueDate = dueDate,
            IsDeleted = false 
        };
        repository.Add(item);

        var items = repository.GetItems().ToList();

        Assert.Single(items);
        Assert.Equal(dueDate, items[0].DueDate);
    }
}
