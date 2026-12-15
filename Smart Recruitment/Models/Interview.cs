using System.ComponentModel.DataAnnotations;

namespace Smart_Recruitment.Models;

public class Interview
{
    public int Id { get; set; }

    public int ApplicationId { get; set; }
    public Application? Application { get; set; }

    public DateTime InterviewDate { get; set; }

    [StringLength(150)]
    public string? Location { get; set; }

    public string? Notes { get; set; }

    // Scheduled, Done, Cancelled
    [StringLength(30)]
    public string Status { get; set; } = "Scheduled";
}