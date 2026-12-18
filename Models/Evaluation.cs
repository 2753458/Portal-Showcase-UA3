
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortalShowcase.Models;

public class Evaluation
{
    public int Id { get; set; }

    [Range(0, 100)]
    [Column(TypeName = "decimal(5,2)")]
    public decimal Grade { get; set; }

    [StringLength(2000)]
    public string Feedback { get; set; } = string.Empty;

    public DateTime EvaluatedAt { get; set; } = DateTime.UtcNow;

    public int ProjectId { get; set; }

    public Project? Project { get; set; }
}
