using System.ComponentModel.DataAnnotations;

namespace CommandTrackerApp.Data
{
    public class ProjectItem
    {
        public int Id { get; set; }

        [Required]
        public string? Title { get; set; }

        public string? Description { get; set; }

        public DateTime? CreatedDate { get; set; }

        [Required]
        public int? Status { get; set; }

        [Required]
        public int? PrivateStatus { get; set; }

        public List<Person> Members { get; set; } = new List<Person>();

        public List<TaskItem> Tasks { get; set; } = new List<TaskItem>();

    }
}
