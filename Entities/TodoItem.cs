namespace Entities;

public class TodoItem
{
    public int Id { get; set; } = 1;
    public string Name { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsDeleted { get; set; }
}
