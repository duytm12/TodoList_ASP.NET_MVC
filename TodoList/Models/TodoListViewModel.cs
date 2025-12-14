namespace TodoList.Models
{
    public class TodoListViewModel
    {
        public required IEnumerable<Item> Items { get; init; }
        public bool ShowDeleted { get; set; } = false;
    }
}
