using System.ComponentModel.DataAnnotations;

namespace Smart_Recruitment.Models;

public class Job
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Department { get; set; }

    [StringLength(100)]
    public string? Location { get; set; }

    [StringLength(50)]
    public string ContractType { get; set; } = "CDI";

    public string? Description { get; set; }

    public string? RequiredSkills { get; set; }

    public int MinExperience { get; set; }

    [StringLength(30)]
    public string Status { get; set; } = "Open";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Application> Applications { get; set; } = new List<Application>();
}