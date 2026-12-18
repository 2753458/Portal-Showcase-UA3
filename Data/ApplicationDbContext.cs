
using Microsoft.EntityFrameworkCore;
using PortalShowcase.Models;

namespace PortalShowcase.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }
    public DbSet<Portfolio> Portfolios { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<Evaluation> Evaluations { get; set; }
}
