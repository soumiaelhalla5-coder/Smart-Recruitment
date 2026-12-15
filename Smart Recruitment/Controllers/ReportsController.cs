using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_Recruitment.Models;
using SmartRecruitment.Filters;
using SmartRecruitment.ViewModels;

namespace SmartRecruitment.Controllers;

[SessionAuthorize]
public class ReportsController : Controller
{
    private readonly AppDbContext _context;

    public ReportsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new ReportsViewModel
        {
            TotalCandidates = await _context.Candidates.CountAsync(),
            TotalJobs = await _context.Jobs.CountAsync(),
            TotalApplications = await _context.Applications.CountAsync(),

            ApplicationsByStatus = await _context.Applications
                .GroupBy(a => a.Status)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count),

            Jobs = await _context.Jobs
                .AsNoTracking()
                .Select(j => new JobReportItem
                {
                    Title = j.Title,
                    Applications = j.Applications.Count,
                    AverageScore = j.Applications.Any()
                        ? j.Applications.Average(a => a.MatchScore)
                        : 0
                })
                .OrderByDescending(j => j.Applications)
                .ToListAsync()
        };

        return View(model);
    }
}