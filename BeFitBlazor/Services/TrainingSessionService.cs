using BeFitBlazor.Data;
using BeFitBlazor.Models;
using Microsoft.EntityFrameworkCore;

namespace BeFitBlazor.Services;

public class TrainingSessionService(ApplicationDbContext context)
{
    public async Task<List<TrainingSession>> GetUserSessionsAsync(string userId)
    {
        return await context.TrainingSessions
            .AsNoTracking()
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.StartTime)
            .ToListAsync();
    }

    public async Task<TrainingSession?> GetUserSessionByIdAsync(int id, string userId)
    {
        return await context.TrainingSessions
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);
    }

    public async Task CreateAsync(TrainingSession model, string userId)
    {
        var entity = new TrainingSession
        {
            StartTime = model.StartTime,
            EndTime = model.EndTime,
            Notes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim(),
            UserId = userId
        };

        context.TrainingSessions.Add(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TrainingSession model, string userId)
    {
        var entity = await context.TrainingSessions
            .FirstOrDefaultAsync(s => s.Id == model.Id && s.UserId == userId)
            ?? throw new UnauthorizedAccessException("Brak dostępu do tej sesji treningowej.");

        entity.StartTime = model.StartTime;
        entity.EndTime = model.EndTime;
        entity.Notes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim();

        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var entity = await context.TrainingSessions
            .Include(s => s.PerformedExercises)
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

        if (entity == null)
            throw new UnauthorizedAccessException("Brak dostępu do tej sesji treningowej.");

        if (entity.PerformedExercises.Any())
            context.PerformedExercises.RemoveRange(entity.PerformedExercises);

        context.TrainingSessions.Remove(entity);
        await context.SaveChangesAsync();
    }
}
