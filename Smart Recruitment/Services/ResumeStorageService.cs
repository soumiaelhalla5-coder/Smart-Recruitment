using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace SmartRecruitment.Services;

public class ResumeStorageService
{
    private static readonly string[] AllowedExtensions = { ".pdf", ".doc", ".docx" };
    private const long MaxSize = 5 * 1024 * 1024; // 5 Mo

    private readonly IWebHostEnvironment _env;

    public ResumeStorageService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<string?> SaveAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0)
            return null;

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension))
            throw new InvalidOperationException("Format invalide. Utilisez PDF, DOC ou DOCX.");

        if (file.Length > MaxSize)
            throw new InvalidOperationException("Le fichier dépasse 5 Mo.");

        var folder = Path.Combine(_env.WebRootPath, "uploads", "resumes");
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(folder, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/resumes/{fileName}";
    }

    public void Delete(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return;

        var fullPath = Path.Combine(
            _env.WebRootPath,
            relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
}