using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_Recruitment.Models;
using SmartRecruitment.Filters;
using SmartRecruitment.Services;
using SmartRecruitment.ViewModels;

namespace SmartRecruitment.Controllers;

[SessionAuthorize]
public class CandidatesController : Controller
{
    private readonly AppDbContext _context;
    private readonly SmartMatchingService _matching;
    private readonly ResumeStorageService _resume;

    public CandidatesController(AppDbContext context, SmartMatchingService matching, ResumeStorageService resume)
    {
        _context = context;
        _matching = matching;
        _resume = resume;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Candidates.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c =>
                c.FullName.Contains(search) ||
                c.Email.Contains(search) ||
                (c.Skills != null && c.Skills.Contains(search)));
        }

        ViewData["Search"] = search;

        var list = await query.OrderByDescending(c => c.MatchScore).ToListAsync();
        return View(list);
    }

    [HttpGet]
    public IActionResult Create() => View(new CandidateViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CandidateViewModel model)
    {
        if (await _context.Candidates.AnyAsync(c => c.Email == model.Email))
            ModelState.AddModelError(nameof(model.Email), "Cet email existe déjà.");

        if (!ModelState.IsValid)
            return View(model);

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

        var candidate = new Candidate
        {
            FullName = model.FullName.Trim(),
            Email = model.Email.Trim().ToLowerInvariant(),
            Phone = model.Phone,
            Skills = model.Skills,
            Experience = model.Experience,
            Education = model.Education,
            ResumePath = resumePath,
            CreatedAt = DateTime.UtcNow
        };

        await ApplyBestScoreAsync(candidate);

        _context.Candidates.Add(candidate);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Candidat ajouté avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var c = await _context.Candidates.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return NotFound();

        return View(new CandidateViewModel
        {
            Id = c.Id,
            FullName = c.FullName,
            Email = c.Email,
            Phone = c.Phone,
            Skills = c.Skills,
            Experience = c.Experience,
            Education = c.Education,
            ResumePath = c.ResumePath,
            MatchScore = c.MatchScore,
            MatchLevel = c.MatchLevel,
            CreatedAt = c.CreatedAt
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CandidateViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var candidate = await _context.Candidates.FindAsync(id);
        if (candidate == null) return NotFound();

        if (await _context.Candidates.AnyAsync(c => c.Email == model.Email && c.Id != id))
            ModelState.AddModelError(nameof(model.Email), "Cet email existe déjà.");

        if (!ModelState.IsValid)
        {
            model.ResumePath = candidate.ResumePath;
            return View(model);
        }

        if (model.ResumeFile != null)
        {
            try
            {
                var newPath = await _resume.SaveAsync(model.ResumeFile);
                _resume.Delete(candidate.ResumePath);
                candidate.ResumePath = newPath;
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.ResumeFile), ex.Message);
                model.ResumePath = candidate.ResumePath;
                return View(model);
            }
        }

        candidate.FullName = model.FullName.Trim();
        candidate.Email = model.Email.Trim().ToLowerInvariant();
        candidate.Phone = model.Phone;
        candidate.Skills = model.Skills;
        candidate.Experience = model.Experience;
        candidate.Education = model.Education;

        await ApplyBestScoreAsync(candidate);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Candidat modifié avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var candidate = await _context.Candidates.FindAsync(id);
        if (candidate == null) return NotFound();

        _resume.Delete(candidate.ResumePath);
        _context.Candidates.Remove(candidate);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Candidat supprimé.";
        return RedirectToAction(nameof(Index));
    }

    private async Task ApplyBestScoreAsync(Candidate candidate)
    {
        var jobs = await _context.Jobs.AsNoTracking()
            .Where(j => j.Status == "Open")
            .ToListAsync();

        candidate.MatchScore = jobs.Count == 0
            ? 0
            : jobs.Max(j => _matching.CalculateScore(candidate, j));

        candidate.MatchLevel = _matching.GetLevel(candidate.MatchScore);
    }
}