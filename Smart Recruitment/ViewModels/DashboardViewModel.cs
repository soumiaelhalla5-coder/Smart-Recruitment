namespace SmartRecruitment.ViewModels;

public class DashboardViewModel
{
    // KPI
    public int TotalCandidates { get; set; }
    public int TotalJobs { get; set; }
    public int TotalApplications { get; set; }
    public int TotalInterviews { get; set; }
    public int PendingApplications { get; set; }
    public int HiredCandidates { get; set; }

    // AI Matching
    public decimal AverageMatchScore { get; set; }
    public int ExcellentMatches { get; set; }

    // Pipeline
    public int NewApplications { get; set; }
    public int ShortlistedCandidates { get; set; }
    public int InterviewCandidates { get; set; }
    public int RejectedCandidates { get; set; }

    // Listes
    public List<RecentActivityViewModel> RecentActivities { get; set; } = new();
    public List<UpcomingInterviewViewModel> UpcomingInterviews { get; set; } = new();
    public List<TopCandidateViewModel> TopCandidates { get; set; } = new();
}

public class RecentActivityViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Type { get; set; } = string.Empty;
}

public class UpcomingInterviewViewModel
{
    public int Id { get; set; }
    public string CandidateName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public DateTime InterviewDate { get; set; }
    public string? Location { get; set; }
}

public class TopCandidateViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public decimal MatchScore { get; set; }
    public string? Skills { get; set; }
}