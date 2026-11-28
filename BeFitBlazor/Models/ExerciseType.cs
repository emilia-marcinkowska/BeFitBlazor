using System.ComponentModel.DataAnnotations;

namespace BeFitBlazor.Models;

public class ExerciseType
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nazwa ćwiczenia jest wymagana.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Nazwa musi mieć od 2 do 100 znaków.")]
    [Display(Name = "Nazwa ćwiczenia", Description = "Np. Przysiad ze sztangą, Wyciskanie na ławce")]
    public string Name { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Opis może mieć maksymalnie 300 znaków.")]
    [Display(Name = "Opis ćwiczenia", Description = "Opcjonalny opis techniki lub angażowanych partii mięśniowych")]
    public string? Description { get; set; }

    public ICollection<PerformedExercise> PerformedExercises { get; set; } = new List<PerformedExercise>();
}