using AspRazorPagesP33.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspRazorPagesP33.Pages;

public class PersonSkillEditModel(IPersonDataProvider dataProvider) : PageModel
{
    [BindProperty]
    public Skill Skill { get; set; } = new();

    // нужен для возврата на список навыков конкретной персоны
    public int PersonId { get; private set; }

    public IActionResult OnGet(int id)
    {
        // Находим персону, которая содержит этот навык
        var person = dataProvider
            .GetAll()
            .FirstOrDefault(p => p.Skills.Any(s => s.Id == id));

        if (person is null)
        {
            return NotFound();
        }

        var skill = person.Skills.First(s => s.Id == id);
        Skill = new Skill
        {
            Id = skill.Id,
            Title = skill.Title,
            Level = skill.Level
        };

        PersonId = person.Id;
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        if (!ModelState.IsValid)
        {
            // При ошибках валидации нам всё ещё нужен PersonId для кнопки Cancel
            var personForCancel = dataProvider
                .GetAll()
                .FirstOrDefault(p => p.Skills.Any(s => s.Id == id));
            if (personForCancel != null)
            {
                PersonId = personForCancel.Id;
            }

            return Page();
        }

        var person = dataProvider
            .GetAll()
            .FirstOrDefault(p => p.Skills.Any(s => s.Id == id));

        if (person is null)
        {
            return NotFound();
        }

        var skill = person.Skills.First(s => s.Id == id);
        skill.Title = Skill.Title;
        skill.Level = Skill.Level;

        dataProvider.SaveChanges();

        return RedirectToPage("/PersonSkills", new { id = person.Id });
    }
}