using BeFitBlazor.Data;
using Microsoft.EntityFrameworkCore;

namespace BeFitBlazor.Services;

public class ExerciseStatisticDto
{
    public int ExerciseTypeId { get; set; }
    public string ExerciseTypeName { get; set; } = string.Empty;
    public int TimesPerformed { get; set; }
    public int TotalReps { get; set; }
    public double AverageWeightKg { get; set; }
    public double MaxWeightKg { get; set; }
}

public class StatisticsService
{
    private readonly ApplicationDbContext _context;

    public StatisticsService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ExerciseStatisticDto>> GetLastFourWeeksStatsAsync(string userId)
    {
        var fourWeeksAgo = DateTime.Now.AddDays(-28);

        var items = await _context.PerformedExercises
            .AsNoTracking()
            .Include(pe => pe.ExerciseType)
            .Include(pe => pe.TrainingSession)
            .Where(pe => pe.UserId == userId
                         && pe.TrainingSession != null
                         && pe.TrainingSession.StartTime >= fourWeeksAgo)
            .ToListAsync();

        return items
            .GroupBy(pe => new
            {
                pe.ExerciseTypeId,
                Name = pe.ExerciseType != null ? pe.ExerciseType.Name : "Nieznane ćwiczenie"
            })
            .Select(g => new ExerciseStatisticDto
            {
                ExerciseTypeId = g.Key.ExerciseTypeId,
                ExerciseTypeName = g.Key.Name,
                TimesPerformed = g.Count(),
                TotalReps = g.Sum(x => x.Sets * x.Reps),
                AverageWeightKg = Math.Round((double)g.Average(x => x.WeightKg), 2),
                MaxWeightKg = Math.Round((double)g.Max(x => x.WeightKg), 2)
            })
            .OrderByDescending(s => s.TimesPerformed)
            .ThenBy(s => s.ExerciseTypeName)
            .ToList();
    }
}
