using BeFitBlazor.Data;
using BeFitBlazor.Models;
using Microsoft.EntityFrameworkCore;

namespace BeFitBlazor.Services;

public class PerformedExerciseService
{
    private readonly ApplicationDbContext _context;

    public PerformedExerciseService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<PerformedExercise>> GetUserExercisesAsync(string userId)
    {
        return await _context.PerformedExercises
            .AsNoTracking()
            .Include(pe => pe.TrainingSession)
            .Include(pe => pe.ExerciseType)
            .Where(pe => pe.UserId == userId)
            .OrderByDescending(pe => pe.TrainingSession != null ? pe.TrainingSession.StartTime : DateTime.MinValue)
            .ThenByDescending(pe => pe.Id)
            .ToListAsync();
    }

    public async Task CreateAsync(PerformedExercise model, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException("Musisz być zalogowana, aby dodać ćwiczenie.");

        var sessionOwned = await _context.TrainingSessions
            .AnyAsync(s => s.Id == model.TrainingSessionId && s.UserId == userId);

        if (!sessionOwned)
            throw new InvalidOperationException("Wybrana sesja treningowa nie należy do Twojego konta.");

        var typeExists = await _context.ExerciseTypes
            .AnyAsync(t => t.Id == model.ExerciseTypeId);

        if (!typeExists)
            throw new InvalidOperationException("Wybrany typ ćwiczenia nie istnieje.");

        var entity = new PerformedExercise
        {
            TrainingSessionId = model.TrainingSessionId,
            ExerciseTypeId = model.ExerciseTypeId,
            WeightKg = Convert.ToDecimal(model.WeightKg),
            Sets = model.Sets,
            Reps = model.Reps,
            UserId = userId
        };

        _context.PerformedExercises.Add(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(PerformedExercise model, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException("Musisz być zalogowana, aby edytować ćwiczenie.");

        var entity = await _context.PerformedExercises
            .FirstOrDefaultAsync(pe => pe.Id == model.Id && pe.UserId == userId);

        if (entity == null)
            throw new InvalidOperationException("Nie znaleziono ćwiczenia lub nie masz do niego uprawnień.");

        var sessionOwned = await _context.TrainingSessions
            .AnyAsync(s => s.Id == model.TrainingSessionId && s.UserId == userId);

        if (!sessionOwned)
            throw new InvalidOperationException("Wybrana sesja treningowa nie należy do Twojego konta.");

        var typeExists = await _context.ExerciseTypes
            .AnyAsync(t => t.Id == model.ExerciseTypeId);

        if (!typeExists)
            throw new InvalidOperationException("Wybrany typ ćwiczenia nie istnieje.");

        entity.TrainingSessionId = model.TrainingSessionId;
        entity.ExerciseTypeId = model.ExerciseTypeId;
        entity.WeightKg = Convert.ToDecimal(model.WeightKg);
        entity.Sets = model.Sets;
        entity.Reps = model.Reps;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException("Musisz być zalogowana, aby usunąć ćwiczenie.");

        var entity = await _context.PerformedExercises
            .FirstOrDefaultAsync(pe => pe.Id == id && pe.UserId == userId);

        if (entity == null)
            throw new InvalidOperationException("Nie znaleziono ćwiczenia lub nie masz do niego uprawnień.");

        _context.PerformedExercises.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
