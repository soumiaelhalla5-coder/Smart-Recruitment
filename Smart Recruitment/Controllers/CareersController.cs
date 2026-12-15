using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_Recruitment.Models;
using SmartRecruitment.Services;
using SmartRecruitment.ViewModels;

namespace SmartRecruitment.Controllers;

public class CareersController : Controller
{
    private readonly AppDbContext _context;
    private readonly SmartMatchingService _matching;
    private readonly ResumeStorageService _resume;

    public CareersController(AppDbContext context, SmartMatchingService matching, ResumeStorageService resume)
    {
        _context = context;
        _matching = matching;
        _resume = resume;
    }

    public async Task<IActionResult> Index()
    {
        var jobs = await _context.Jobs
            .AsNoTracking()
            .Where(j => j.Status == "Open")
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync();

        return View(jobs);
    }

    [HttpGet]
    public async Task<IActionResult> Apply(int id)
    {
        var job = await _context.Jobs.AsNoTracking()
            .FirstOrDefaultAsync(j => j.Id == id && j.Status == "Open");
        if (job == null) return NotFound();

        ViewBag.Job = job;
        return View(new CandidateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(int id, CandidateViewModel model)
    {
        var job = await _context.Jobs.FirstOrDefaultAsync(j => j.Id == id && j.Status == "Open");
        if (job == null) return NotFound();

        ViewBag.Job = job;

        if (!ModelState.IsValid)
            return View(model);

        var email = model.Email.Trim().ToLowerInvariant();
        var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.Email == email);

        if (candidate != null &&
            await _context.Applications.AnyAsync(a => a.CandidateId == candidate.Id && a.JobId == id))
        {
            ModelState.AddModelError(string.Empty, "Vous avez déjà postulé à cette offre.");
            return View(model);
        }

        string? resumePath;
        try
        {
            resumePath = await _resume.SaveAsync(model.ResumeFile);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.ResumeFile), ex.Message);
            return View(model);
        }

        if (candidate == null)
        {
            candidate = new Candidate
            {
                FullName = model.FullName.Trim(),
                Email = email,
                Phone = model.Phone,
                Skills = model.Skills,
                Experience = model.Experience,
                Education = model.Education,
                ResumePath = resumePath,
                CreatedAt = DateTime.UtcNow
            };
            _context.Candidates.Add(candidate);
        }
        else if (resumePath != null)
        {
            _resume.Delete(candidate.ResumePath);
            candidate.ResumePath = resumePath;
        }

        var score = _matching.CalculateScore(candidate, job);

        if (score > candidate.MatchScore)
        {
            candidate.MatchScore = score;
            candidate.MatchLevel = _matching.GetLevel(score);
        }

        _context.Applications.Add(new Application
        {
            Candidate = candidate,
            JobId = job.Id,
            MatchScore = score,
            Status = "New",
            AppliedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        TempData["Success"] = "Votre candidature a été envoyée. Merci !";
        return RedirectToAction(nameof(Index));
    }
}