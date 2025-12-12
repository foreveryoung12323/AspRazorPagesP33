using AspRazorPagesP33.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspRazorPagesP33.Pages;

public class PersonCreateModel(IPersonDataProvider dataProvider, IWebHostEnvironment env) : PageModel
{
    [BindProperty]
    public Person Person { get; set; } = new();

    [BindProperty]
    public IFormFile? AvatarFile { get; set; }

    [BindProperty]
    public IFormFile? ResumeFile { get; set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        if (AvatarFile is { Length: > 0 })
        {
            if (!IsImage(AvatarFile))
            {
                ModelState.AddModelError(nameof(AvatarFile), "Допустимі лише зображення.");
                return Page();
            }

            Person.AvatarPath = SaveFile(AvatarFile, Path.Combine("uploads", "avatars"));
        }

        if (ResumeFile is { Length: > 0 })
        {
            if (!IsResume(ResumeFile))
            {
                ModelState.AddModelError(nameof(ResumeFile), "Допустимі лише PDF/DOC/DOCX.");
                return Page();
            }

            Person.ResumePath = SaveFile(ResumeFile, Path.Combine("uploads", "resumes"));
        }

        dataProvider.Add(Person);
        dataProvider.SaveChanges();
        return RedirectToPage("/Persons");
    }

    private string SaveFile(IFormFile file, string relDir)
    {
        var webroot = env.WebRootPath;
        var dir = Path.Combine(webroot, relDir);
        Directory.CreateDirectory(dir);

        var safeFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var fullPath = Path.Combine(dir, safeFileName);

        using var stream = System.IO.File.Create(fullPath);
        file.CopyTo(stream);

        return "/" + Path.Combine(relDir, safeFileName).Replace("\\", "/");
    }

    private static bool IsImage(IFormFile f)
    {
        var allowed = new[] { "image/jpeg", "image/png", "image/webp", "image/jpg" };
        return allowed.Contains(f.ContentType.ToLowerInvariant());
    }

    private static bool IsResume(IFormFile f)
    {
        var allowed = new[] { "application/pdf", "application/msword", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" };
        return allowed.Contains(f.ContentType.ToLowerInvariant());
    }
}
