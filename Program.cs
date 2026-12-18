
using Microsoft.EntityFrameworkCore;
using PortalShowcase.Data;
using PortalShowcase.Models;

var builder = WebApplication.CreateBuilder(args);

// Configuration de la connexion à SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Services OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Configuration des routes
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Une seule évaluation est autorisée par projet (contrainte unique dans le modèle EF).
app.MapPost("/api/projects/{projectId:int}/evaluation", async (
    int projectId,
    EvaluationInput input,
    ApplicationDbContext db,
    CancellationToken cancellationToken) =>
{
    var validationErrors = ValidateEvaluation(input);
    if (validationErrors.Count > 0)
    {
        return Results.ValidationProblem(validationErrors);
    }

    var projectExists = await db.Projects.AnyAsync(project => project.Id == projectId, cancellationToken);
    if (!projectExists)
    {
        return Results.NotFound(new { message = "Projet introuvable." });
    }

    var alreadyEvaluated = await db.Evaluations.AnyAsync(evaluation => evaluation.ProjectId == projectId, cancellationToken);
    if (alreadyEvaluated)
    {
        return Results.Conflict(new { message = "Ce projet a déjà été évalué. Utilisez la route PUT pour modifier la note." });
    }

    var evaluation = new Evaluation
    {
        ProjectId = projectId,
        Grade = input.Grade,
        Feedback = input.Feedback.Trim(),
        EvaluatedAt = DateTime.UtcNow
    };

    db.Evaluations.Add(evaluation);
    await db.SaveChangesAsync(cancellationToken);

    return Results.Created($"/api/projects/{projectId}/evaluation", ToEvaluationResponse(evaluation));
})
.WithName("CreateProjectEvaluation")
.WithSummary("Attribue une note et une rétroaction à un projet.");

app.MapPut("/api/projects/{projectId:int}/evaluation", async (
    int projectId,
    EvaluationInput input,
    ApplicationDbContext db,
    CancellationToken cancellationToken) =>
{
    var validationErrors = ValidateEvaluation(input);
    if (validationErrors.Count > 0)
    {
        return Results.ValidationProblem(validationErrors);
    }

    var projectExists = await db.Projects.AnyAsync(project => project.Id == projectId, cancellationToken);
    if (!projectExists)
    {
        return Results.NotFound(new { message = "Projet introuvable." });
    }

    var evaluation = await db.Evaluations
        .SingleOrDefaultAsync(item => item.ProjectId == projectId, cancellationToken);

    if (evaluation is null)
    {
        evaluation = new Evaluation { ProjectId = projectId };
        db.Evaluations.Add(evaluation);
    }

    evaluation.Grade = input.Grade;
    evaluation.Feedback = input.Feedback.Trim();
    evaluation.EvaluatedAt = DateTime.UtcNow;

    await db.SaveChangesAsync(cancellationToken);
    return Results.Ok(ToEvaluationResponse(evaluation));
})
.WithName("UpdateProjectEvaluation")
.WithSummary("Crée ou met à jour la note et la rétroaction d'un projet.");

app.MapGet("/api/projects/{projectId:int}/evaluation", async (
    int projectId,
    ApplicationDbContext db,
    CancellationToken cancellationToken) =>
{
    var evaluation = await db.Evaluations
        .AsNoTracking()
        .Where(item => item.ProjectId == projectId)
        .Select(item => new EvaluationResponse(item.Id, item.ProjectId, item.Grade, item.Feedback, item.EvaluatedAt))
        .SingleOrDefaultAsync(cancellationToken);

    return evaluation is null ? Results.NotFound() : Results.Ok(evaluation);
})
.WithName("GetProjectEvaluation")
.WithSummary("Consulte la note et la rétroaction d'un projet.");

app.MapGet("/api/portfolios/{portfolioId:int}/evaluations", async (
    int portfolioId,
    ApplicationDbContext db,
    CancellationToken cancellationToken) =>
{
    var portfolioExists = await db.Portfolios
        .AnyAsync(portfolio => portfolio.Id == portfolioId, cancellationToken);
    if (!portfolioExists)
    {
        return Results.NotFound(new { message = "Portfolio introuvable." });
    }

    var evaluations = await db.Evaluations
        .AsNoTracking()
        .Where(evaluation => evaluation.Project != null && evaluation.Project.PortfolioId == portfolioId)
        .OrderBy(evaluation => evaluation.Project!.Title)
        .Select(evaluation => new
        {
            evaluation.Id,
            evaluation.ProjectId,
            ProjectTitle = evaluation.Project!.Title,
            evaluation.Grade,
            evaluation.Feedback,
            evaluation.EvaluatedAt
        })
        .ToListAsync(cancellationToken);

    return Results.Ok(evaluations);
})
.WithName("GetPortfolioEvaluations")
.WithSummary("Consulte les notes et rétroactions de tous les projets d'un portfolio.");


// Route de démonstration temporaire
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild",
    "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();

    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

static Dictionary<string, string[]> ValidateEvaluation(EvaluationInput input)
{
    var errors = new Dictionary<string, string[]>();
    if (input.Grade is < 0 or > 100)
    {
        errors[nameof(input.Grade)] = ["La note doit être comprise entre 0 et 100."];
    }

    if (string.IsNullOrWhiteSpace(input.Feedback))
    {
        errors[nameof(input.Feedback)] = ["La rétroaction est obligatoire."];
    }
    else if (input.Feedback.Trim().Length > 2000)
    {
        errors[nameof(input.Feedback)] = ["La rétroaction ne peut pas dépasser 2 000 caractères."];
    }

    return errors;
}

static EvaluationResponse ToEvaluationResponse(Evaluation evaluation) =>
    new(evaluation.Id, evaluation.ProjectId, evaluation.Grade, evaluation.Feedback, evaluation.EvaluatedAt);

record EvaluationInput(decimal Grade, string Feedback);

record EvaluationResponse(int Id, int ProjectId, decimal Grade, string Feedback, DateTime EvaluatedAt);

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF =>
        32 + (int)(TemperatureC / 0.5556);
}