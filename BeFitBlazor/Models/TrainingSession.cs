using System.ComponentModel.DataAnnotations;
using BeFitBlazor.Data;

namespace BeFitBlazor.Models;

public class TrainingSession : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Data i godzina rozpoczęcia treningu są wymagane.")]
    [Display(Name = "Rozpoczęcie sesji", Description = "Data i godzina rozpoczęcia treningu")]
    public DateTime StartTime { get; set; }

    [Required(ErrorMessage = "Data i godzina zakończenia treningu są wymagane.")]
    [Display(Name = "Zakończenie sesji", Description = "Data i godzina zakończenia treningu")]
    public DateTime EndTime { get; set; }

    [StringLength(300, ErrorMessage = "Notatka może zawierać maksymalnie 300 znaków.")]
    [Display(Name = "Notatka", Description = "Opcjonalne uwagi do przebiegu treningu")]
    public string? Notes { get; set; }

    public string? UserId { get; set; }

    public ApplicationUser? User { get; set; }

    public ICollection<PerformedExercise> PerformedExercises { get; set; } = new List<PerformedExercise>();

    public string DisplayLabel => $"{StartTime:dd.MM.yyyy HH:mm} – {EndTime:HH:mm}";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTime <= StartTime)
        {
            yield return new ValidationResult(
                "Czas zakończenia sesji musi być późniejszy niż czas jej rozpoczęcia.",
                new[] { nameof(EndTime) });
        }
    }
}
