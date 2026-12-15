namespace SmartRecruitment.ViewModels;

public class ReportsViewModel
{
    public int TotalCandidates { get; set; }
    public int TotalJobs { get; set; }
    public int TotalApplications { get; set; }

    public Dictionary<string, int> ApplicationsByStatus { get; set; } = new();
    public List<JobReportItem> Jobs { get; set; } = new();
}

public class JobReportItem
{
    public string Title { get; set; } = string.Empty;
    public int Applications { get; set; }
    public decimal AverageScore { get; set; }
}