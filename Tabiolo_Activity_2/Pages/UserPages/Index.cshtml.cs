using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Tabiolo_Activity_2.Models;

namespace Tabiolo_Activity_2.Pages.UserPages;

public class IndexModel : PageModel
{
    private readonly Tabiolo_Activity_2Context _context;

    public IndexModel(Tabiolo_Activity_2Context context)
    {
        _context = context;
    }

    public new IList<User> User { get; set; } = default!;

    public async Task OnGetAsync()
    {
        User = await _context.User.ToListAsync();
    }
}
