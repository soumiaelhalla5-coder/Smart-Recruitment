using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_Recruitment.Models;
using SmartRecruitment.Filters;
using SmartRecruitment.ViewModels;

namespace SmartRecruitment.Controllers;

[SessionAuthorize]
public class DashboardController : Controller
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var apps = _context.Applications.AsNoTracking();
        var candidates = _context.Candidates.AsNoTracking();

        var model = new DashboardViewModel
        {
            TotalCandidates = await candidates.CountAsync(),
            TotalJobs = await _context.Jobs.CountAsync(),
            TotalApplications = await apps.CountAsync(),
            TotalInterviews = await _context.Interviews.CountAsync(),

            NewApplications = await apps.CountAsync(a => a.Status == "New"),
            ShortlistedCandidates = await apps.CountAsync(a => a.Status == "Shortlisted"),
            InterviewCandidates = await apps.CountAsync(a => a.Status == "Interview"),
            HiredCandidates = await apps.CountAsync(a => a.Status == "Hired"),
            RejectedCandidates = await apps.CountAsync(a => a.Status == "Rejected"),

            ExcellentMatches = await candidates.CountAsync(c => c.MatchScore >= 80)
        };

        model.PendingApplications = model.NewApplications;

        model.AverageMatchScore = await candidates.AnyAsync()
            ? await candidates.AverageAsync(c => c.MatchScore)
            : 0;

        model.TopCandidates = await candidates
            .OrderByDescending(c => c.MatchScore)
            .Take(5)
            .Select(c => new TopCandidateViewModel
            {
                Id = c.Id,
                FullName = c.FullName,
                MatchScore = c.MatchScore,
                Skills = c.Skills,
                JobTitle = c.Applications
                    .OrderByDescending(a => a.MatchScore)
                    .Select(a => a.Job!.Title)
                    .FirstOrDefault() ?? "-"
            })
            .ToListAsync();

        model.UpcomingInterviews = await _context.Interviews
            .AsNoTracking()
            .Where(i => i.InterviewDate >= DateTime.Now)
            .OrderBy(i => i.InterviewDate)
            .Take(5)
            .Select(i => new UpcomingInterviewViewModel
            {
                Id = i.Id,
                CandidateName = i.Application!.Candidate!.FullName,
                JobTitle = i.Application.Job!.Title,
                InterviewDate = i.InterviewDate,
                Location = i.Location
            })
            .ToListAsync();

        var recent = await apps
            .OrderByDescending(a => a.AppliedAt)
            .Take(5)
            .Select(a => new
            {
                Name = a.Candidate!.FullName,
                Job = a.Job!.Title,
                a.AppliedAt
            })
            .ToListAsync();

        model.RecentActivities = recent.Select(r => new RecentActivityViewModel
        {
            Title = "Nouvelle candidature",
            Description = $"{r.Name} a postulé à {r.Job}",
            Date = r.AppliedAt,
            Type = "application"
        }).ToList();

        return View(model);
    }
}