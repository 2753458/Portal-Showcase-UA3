
using System.ComponentModel.DataAnnotations;

namespace PortalShowcase.Models;

public class Portfolio
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    public bool IsPublished { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int StudentId { get; set; }

    public Student? Student { get; set; }

    public ICollection<Project> Projects { get; set; } = new List<Project>();
}

