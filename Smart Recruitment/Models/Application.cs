using System.ComponentModel.DataAnnotations;

namespace Smart_Recruitment.Models;

public class Application
{
    public int Id { get; set; }

    public int CandidateId { get; set; }
    public Candidate? Candidate { get; set; }

    public int JobId { get; set; }
    public Job? Job { get; set; }

    // New, Shortlisted, Interview, Hired, Rejected
    [StringLength(30)]
    public string Status { get; set; } = "New";

    public decimal MatchScore { get; set; }

    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Interview> Interviews { get; set; } = new List<Interview>();
}