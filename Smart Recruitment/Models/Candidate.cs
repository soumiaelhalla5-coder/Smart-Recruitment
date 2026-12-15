using System.ComponentModel.DataAnnotations;

namespace Smart_Recruitment.Models;

public class Candidate
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(180)]
    public string Email { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Phone { get; set; }

    public string? Skills { get; set; }

    public int Experience { get; set; }

    [StringLength(200)]
    public string? Education { get; set; }

    [StringLength(300)]
    public string? ResumePath { get; set; }

    public decimal MatchScore { get; set; }

    [StringLength(50)]
    public string? MatchLevel { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Application> Applications { get; set; } = new List<Application>();
}