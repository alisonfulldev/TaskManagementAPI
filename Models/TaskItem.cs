namespace TaskManagerApi.Models
{
    public class TaskItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; }

        public string? Description { get; set; }

        public string Priority { get; set; }

        public DateTime DueDate { get; set; }

        public string Status { get; set; }
    }
}