using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Balu_Tudor_Lab2.Models;

namespace Balu_Tudor_Lab2.Pages.AuthorsPages;

public class DetailsModel : PageModel
{
    private readonly Balu_Tudor_Lab2Context _context;
    public DetailsModel(Balu_Tudor_Lab2Context context)
    {
        _context = context;
    }

    public Authors Authors { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var authors = await _context.Set<Authors>().FirstOrDefaultAsync(m => m.Id == id);
        if (authors is null)
        {
            return NotFound();
        }
        else
        {
            Authors = authors;
        }

        return Page();
    }
}
