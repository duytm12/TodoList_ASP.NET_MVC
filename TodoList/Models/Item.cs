namespace TodoList.Models
{
    public class Item
    {
        public int Id { get; set; } = 1;
        public required string Name { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? DueDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}
