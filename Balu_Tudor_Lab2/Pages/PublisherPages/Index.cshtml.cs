using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Balu_Tudor_Lab2.Models;

namespace Balu_Tudor_Lab2.Pages.PublisherPages;

public class IndexModel : PageModel
{
    private readonly Balu_Tudor_Lab2Context _context;

    public IndexModel(Balu_Tudor_Lab2Context context)
    {
        _context = context;
    }

    public IList<Publisher> Publisher { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Publisher = await _context.Set<Publisher>().ToListAsync();
    }
}
