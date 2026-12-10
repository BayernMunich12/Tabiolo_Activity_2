using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Tabiolo_Activity_2.Models;

namespace Tabiolo_Activity_2.Pages.UserPages;

public class DeleteModel : PageModel
{
    private readonly Tabiolo_Activity_2Context _context;

    public DeleteModel(Tabiolo_Activity_2Context context)
    {
        _context = context;
    }

    [BindProperty]
    public User User { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? userid)
    {
        if (userid is null)
        {
            return NotFound();
        }

        var user = await _context.User.FirstOrDefaultAsync(m => m.userId == userid);
        if (user is null)
        {
            return NotFound();
        }
        else
        {
            User = user;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? userid)
    {
        if (userid is null)
        {
            return NotFound();
        }

        var user = await _context.User.FindAsync(userid);
        if (user != null)
        {
            User = user;
            _context.User.Remove(User);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
