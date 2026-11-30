using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Balu_Tudor_Lab2.Models;

namespace Balu_Tudor_Lab2.Pages.AuthorsPages;

public class IndexModel : PageModel
{
    private readonly Balu_Tudor_Lab2Context _context;

    public IndexModel(Balu_Tudor_Lab2Context context)
    {
        _context = context;
    }

    public IList<Authors> Authors { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Authors = await _context.Set<Authors>().ToListAsync();
    }
}
