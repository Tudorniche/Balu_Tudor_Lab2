using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Balu_Tudor_Lab2.Models;

namespace Balu_Tudor_Lab2.Pages.BookPages;

public class IndexModel : PageModel
{
    private readonly Balu_Tudor_Lab2Context _context;

    public IndexModel(Balu_Tudor_Lab2Context context)
    {
        _context = context;
    }

    public IList<Book> Book { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Book = await _context.Book
    .Include(b => b.Author)
    .Include(b => b.Publisher)
    .ToListAsync();

    }
}
