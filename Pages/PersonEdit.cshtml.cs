using AspRazorPagesP33.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspRazorPagesP33.Pages;

public class PersonEditModel(IPersonDataProvider dataProvider, IWebHostEnvironment env) : PageModel
{
    [BindProperty]
    public Person Person { get; set; }

    [BindProperty]
    public IFormFile? AvatarFile { get; set; }

    [BindProperty]
    public IFormFile? ResumeFile { get; set; }

    public IActionResult OnGet(int id)
    {
        var p = dataProvider.GetById(id);
        if (p is null) return NotFound();

        Person = p;
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        if (!ModelState.IsValid)
            return Page();

        var p = dataProvider.GetById(id);
        if (p is null) return NotFound();

        p.Name = Person.Name;
        p.Description = Person.Description;
        p.Email = Person.Email;
        p.Birthday = Person.Birthday;

        if (AvatarFile is { Length: > 0 })
        {
            if (!IsImage(AvatarFile))
            {
                ModelState.AddModelError(nameof(AvatarFile), "Допустимі лише зображення.");
                return Page();
            }

            DeletePhysicalFile(p.AvatarPath);
            p.AvatarPath = SaveFile(AvatarFile, Path.Combine("uploads", "avatars"));
        }

        if (ResumeFile is { Length: > 0 })
        {
            if (!IsResume(ResumeFile))
            {
                ModelState.AddModelError(nameof(ResumeFile), "Допустимі лише PDF/DOC/DOCX.");
                return Page();
            }

            DeletePhysicalFile(p.ResumePath);
            p.ResumePath = SaveFile(ResumeFile, Path.Combine("uploads", "resumes"));
        }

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

    private void DeletePhysicalFile(string? relPath)
    {
        if (string.IsNullOrWhiteSpace(relPath)) return;

        var full = Path.Combine(env.WebRootPath, relPath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));
        if (System.IO.File.Exists(full))
        {
            System.IO.File.Delete(full);
        }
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
