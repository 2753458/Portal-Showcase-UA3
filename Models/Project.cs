
using System.ComponentModel.DataAnnotations;

namespace PortalShowcase.Models;

public class Project
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    public string? GitHubUrl { get; set; }

    public string? ScreenshotPath { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int PortfolioId { get; set; }

    public Portfolio? Portfolio { get; set; }

    public Evaluation? Evaluation { get; set; }
}
