using System.ComponentModel.DataAnnotations;
using BeFitBlazor.Data;

namespace BeFitBlazor.Models;

public class PerformedExercise
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Wybierz sesję treningową.")]
    [Display(Name = "Sesja treningowa", Description = "Sesja, podczas której wykonano ćwiczenie")]
    public int TrainingSessionId { get; set; }

    public TrainingSession? TrainingSession { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Wybierz typ ćwiczenia.")]
    [Display(Name = "Typ ćwiczenia", Description = "Rodzaj wykonywanego ćwiczenia")]
    public int ExerciseTypeId { get; set; }

    public ExerciseType? ExerciseType { get; set; }

    [Range(0, 1000, ErrorMessage = "Obciążenie musi mieścić się w przedziale od 0 do 1000 kg.")]
    [Display(Name = "Obciążenie (kg)", Description = "Użyty ciężar w kilogramach (0 dla ćwiczeń z masą własnego ciała)")]
    public decimal WeightKg { get; set; }

    [Range(1, 100, ErrorMessage = "Liczba serii musi wynosić od 1 do 100.")]
    [Display(Name = "Liczba serii", Description = "Liczba wykonanych serii danego ćwiczenia")]
    public int Sets { get; set; }

    [Range(1, 500, ErrorMessage = "Liczba powtórzeń w serii musi wynosić od 1 do 500.")]
    [Display(Name = "Powtórzenia w serii", Description = "Liczba powtórzeń wykonanych w jednej serii")]
    public int Reps { get; set; }

    public string? UserId { get; set; }

    public ApplicationUser? User { get; set; }
}
