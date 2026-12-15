using Microsoft.EntityFrameworkCore;
using SmartRecruitment.Data;
using SmartRecruitment.Services;
using Smart_Recruitment.Models;

var builder = WebApplication.CreateBuilder(args);

// ================= Database =================
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// ================= MVC =================
builder.Services.AddControllersWithViews();

// ================= Session =================
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ================= Services =================
builder.Services.AddScoped<DatabaseConnection>();
builder.Services.AddScoped<SmartMatchingService>();
builder.Services.AddScoped<PasswordHasherService>();
builder.Services.AddScoped<ResumeStorageService>();

var app = builder.Build();

// ================= Error handling =================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// ================= Seed (admin par défaut) =================
try
{
    await DbInitializer.SeedAsync(app.Services);
}
catch (Exception ex)
{
    Console.WriteLine($"[Seed] Erreur : {ex.Message}");
}

// ================= Middleware =================
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// ================= Routes =================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();