using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Smart_Recruitment.Models;
using SmartRecruitment.Filters;

namespace SmartRecruitment.Controllers;

[SessionAuthorize]
public class InterviewsController : Controller
{
    private readonly AppDbContext _context;

    public InterviewsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var interviews = await _context.Interviews
            .AsNoTracking()
            .Include(i => i.Application).ThenInclude(a => a!.Candidate)
            .Include(i => i.Application).ThenInclude(a => a!.Job)
            .OrderBy(i => i.InterviewDate)
            .ToListAsync();

        return View(interviews);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadApplicationsAsync();
        return View(new Interview { InterviewDate = DateTime.Now.AddDays(1) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("ApplicationId,InterviewDate,Location,Notes")] Interview interview)
    {
        if (!await _context.Applications.AnyAsync(a => a.Id == interview.ApplicationId))
            ModelState.AddModelError(nameof(interview.ApplicationId), "Candidature invalide.");

        if (!ModelState.IsValid)
        {
            await LoadApplicationsAsync();
            return View(interview);
        }

        interview.Status = "Scheduled";
        _context.Interviews.Add(interview);

        var application = await _context.Applications.FindAsync(interview.ApplicationId);
        if (application != null)
            application.Status = "Interview";

        await _context.SaveChangesAsync();

        TempData["Success"] = "Entretien planifié.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var interview = await _context.Interviews.FindAsync(id);
        if (interview == null) return NotFound();

        _context.Interviews.Remove(interview);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Entretien supprimé.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadApplicationsAsync()
    {
        var items = await _context.Applications
            .AsNoTracking()
            .OrderByDescending(a => a.AppliedAt)
            .Select(a => new
            {
                a.Id,
                Text = a.Candidate!.FullName + " - " + a.Job!.Title
            })
            .ToListAsync();

        ViewBag.Applications = new SelectList(items, "Id", "Text");
    }
}