using BeFitBlazor.Data;
using BeFitBlazor.Models;
using Microsoft.EntityFrameworkCore;

namespace BeFitBlazor.Services;

public class ExerciseTypeService(ApplicationDbContext context)
{
    public async Task<List<ExerciseType>> GetAllAsync()
    {
        return await context.ExerciseTypes
            .AsNoTracking()
            .OrderBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<ExerciseType?> GetByIdAsync(int id)
    {
        return await context.ExerciseTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task CreateAsync(ExerciseType model, bool isAdmin)
    {
        if (!isAdmin)
            throw new UnauthorizedAccessException("Tylko administrator może dodawać typy ćwiczeń.");

        var entity = new ExerciseType
        {
            Name = model.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim()
        };

        context.ExerciseTypes.Add(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ExerciseType model, bool isAdmin)
    {
        if (!isAdmin)
            throw new UnauthorizedAccessException("Tylko administrator może edytować typy ćwiczeń.");

        var entity = await context.ExerciseTypes.FindAsync(model.Id)
            ?? throw new KeyNotFoundException("Nie znaleziono typu ćwiczenia.");

        entity.Name = model.Name.Trim();
        entity.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();

        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, bool isAdmin)
    {
        if (!isAdmin)
            throw new UnauthorizedAccessException("Tylko administrator może usuwać typy ćwiczeń.");

        var entity = await context.ExerciseTypes
            .Include(e => e.PerformedExercises)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (entity == null)
            return;

        if (entity.PerformedExercises.Any())
            throw new InvalidOperationException("Nie można usunąć typu ćwiczenia, który został już użyty w treningach.");

        context.ExerciseTypes.Remove(entity);
        await context.SaveChangesAsync();
    }
}
