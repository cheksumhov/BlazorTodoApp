using System.ComponentModel.DataAnnotations.Schema;

namespace TodoApp.Data
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public bool IsDone { get; set; }

        [NotMapped]
        public bool IsEditing { get; set; }
    }
}
