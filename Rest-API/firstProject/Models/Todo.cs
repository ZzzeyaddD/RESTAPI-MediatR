namespace firstProject.Models
{
    public class Todo
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public Boolean IsCompleted { get; set; }
    }
}
