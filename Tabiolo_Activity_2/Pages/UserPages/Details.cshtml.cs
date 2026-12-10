using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Tabiolo_Activity_2.Models;

namespace Tabiolo_Activity_2.Pages.UserPages;

public class DetailsModel : PageModel
{
    private readonly Tabiolo_Activity_2Context _context;
    public DetailsModel(Tabiolo_Activity_2Context context)
    {
        _context = context;
    }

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
}
