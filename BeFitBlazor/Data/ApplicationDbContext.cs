using BeFitBlazor.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BeFitBlazor.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<ExerciseType> ExerciseTypes => Set<ExerciseType>();
    public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();
    public DbSet<PerformedExercise> PerformedExercises => Set<PerformedExercise>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ExerciseType>()
            .HasIndex(e => e.Name);

        builder.Entity<TrainingSession>()
            .HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<PerformedExercise>()
            .Property(pe => pe.WeightKg)
            .HasColumnType("decimal(18,2)");

        builder.Entity<PerformedExercise>()
            .HasOne(pe => pe.User)
            .WithMany()
            .HasForeignKey(pe => pe.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<PerformedExercise>()
            .HasOne(pe => pe.TrainingSession)
            .WithMany(s => s.PerformedExercises)
            .HasForeignKey(pe => pe.TrainingSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<PerformedExercise>()
            .HasOne(pe => pe.ExerciseType)
            .WithMany(t => t.PerformedExercises)
            .HasForeignKey(pe => pe.ExerciseTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
