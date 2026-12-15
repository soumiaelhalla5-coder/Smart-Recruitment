using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_Recruitment.Models;
using SmartRecruitment.Filters;
using SmartRecruitment.Services;
using SmartRecruitment.ViewModels;

namespace SmartRecruitment.Controllers;

[SessionAuthorize]
public class SettingsController : Controller
{
    private readonly AppDbContext _context;
    private readonly PasswordHasherService _hasher;

    public SettingsController(AppDbContext context, PasswordHasherService hasher)
    {
        _context = context;
        _hasher = hasher;
    }

    [HttpGet]
    public IActionResult Index()
    {
        LoadUserInfo();
        return View(new ChangePasswordViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        LoadUserInfo();

        if (!ModelState.IsValid)
            return View("Index", model);

        var email = HttpContext.Session.GetString("UserEmail");

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null)
            return RedirectToAction("Login", "Account");

        if (!_hasher.Verify(model.CurrentPassword, user.PasswordHash))
        {
            ModelState.AddModelError(nameof(model.CurrentPassword), "Mot de passe actuel incorrect.");
            return View("Index", model);
        }

        user.PasswordHash = _hasher.Hash(model.NewPassword);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Mot de passe modifié avec succès.";
        return RedirectToAction(nameof(Index));
    }

    private void LoadUserInfo()
    {
        ViewData["UserName"] = HttpContext.Session.GetString("UserName");
        ViewData["UserEmail"] = HttpContext.Session.GetString("UserEmail");
        ViewData["UserRole"] = HttpContext.Session.GetString("UserRole");
    }
}