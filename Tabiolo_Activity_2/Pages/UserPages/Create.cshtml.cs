using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Tabiolo_Activity_2.Models;

namespace Tabiolo_Activity_2.Pages.UserPages;

public class CreateModel : PageModel
{
    private readonly Tabiolo_Activity_2Context _context;

    public CreateModel(Tabiolo_Activity_2Context context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public new User User { get; set; } = new()
    {
        DOB = DateTime.Today.AddYears(-18)
    };

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.User.Add(User);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
