using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SmartRecruitment.ViewModels;

public class CandidateViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom complet est obligatoire.")]
    [StringLength(150)]
    [Display(Name = "Nom complet")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Email invalide.")]
    [StringLength(180)]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Numéro de téléphone invalide.")]
    [StringLength(30)]
    public string? Phone { get; set; }

    [Display(Name = "Compétences")]
    public string? Skills { get; set; }

    [Range(0, 50, ErrorMessage = "Expérience invalide.")]
    public int Experience { get; set; }

    [StringLength(200)]
    public string? Education { get; set; }

    [Display(Name = "CV")]
    public IFormFile? ResumeFile { get; set; }

    public string? ResumePath { get; set; }

    [Range(0, 100)]
    public decimal MatchScore { get; set; }

    public string? MatchLevel { get; set; }

    public DateTime? CreatedAt { get; set; }
}