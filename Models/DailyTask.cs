using System.ComponentModel.DataAnnotations;

namespace the_fitness_assistant.Models;

public class DailyTask
{
    public int DailyTaskId { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    [Required(ErrorMessage = "Please enter a task title.")]
    [StringLength(100, ErrorMessage = "Task title cannot exceed 100 characters.")]
    public string Title { get; set; } = "";

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string Description { get; set; } = "";

    [Range(1, 100, ErrorMessage = "Display order must be between 1 and 100.")]
    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<DailyTaskCompletion> Completions { get; set; }
        = new List<DailyTaskCompletion>();
}