using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_Recruitment.Models;
using SmartRecruitment.Filters;

namespace SmartRecruitment.Controllers;

[SessionAuthorize]
public class JobsController : Controller
{
    private const string Fields =
        "Title,Department,Location,ContractType,Description,RequiredSkills,MinExperience,Status";

    private readonly AppDbContext _context;

    public JobsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var jobs = await _context.Jobs
            .AsNoTracking()
            .Include(j => j.Applications)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync();

        return View(jobs);
    }

    [HttpGet]
    public IActionResult Create() => View(new Job());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(Fields)] Job job)
    {
        if (!ModelState.IsValid)
            return View(job);

        job.CreatedAt = DateTime.UtcNow;
        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Offre créée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job == null) return NotFound();

        return View(job);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind(Fields)] Job input)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job == null) return NotFound();

        if (!ModelState.IsValid)
        {
            input.Id = id;
            return View(input);
        }

        job.Title = input.Title;
        job.Department = input.Department;
        job.Location = input.Location;
        job.ContractType = input.ContractType;
        job.Description = input.Description;
        job.RequiredSkills = input.RequiredSkills;
        job.MinExperience = input.MinExperience;
        job.Status = input.Status;

        await _context.SaveChangesAsync();

        TempData["Success"] = "Offre modifiée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job == null) return NotFound();

        _context.Jobs.Remove(job);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Offre supprimée.";
        return RedirectToAction(nameof(Index));
    }
}