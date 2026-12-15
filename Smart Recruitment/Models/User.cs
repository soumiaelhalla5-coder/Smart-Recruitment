using System.ComponentModel.DataAnnotations;

namespace Smart_Recruitment.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(180)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string PasswordHash { get; set; } = string.Empty;

    [StringLength(50)]
    public string Role { get; set; } = "Recruiter";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}