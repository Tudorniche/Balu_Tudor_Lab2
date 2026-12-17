using Balu_Tudor_Lab2.Models;
using Balu_Tudor_Lab2.ViewModels;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Balu_Tudor_Lab2.Pages.CategoryPages
{
    public class IndexModel : PageModel
    {
        private readonly Balu_Tudor_Lab2Context _context;

        public IndexModel(Balu_Tudor_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get; set; } = default!;
        public CategoryIndexData CategoryData { get; set; }
        public int CategoryID { get; set; }

        public async Task OnGetAsync(int? id)
        {
            CategoryData = new CategoryIndexData();

            CategoryData.Categories = await _context.Category
                .Include(c => c.BookCategories)
                    .ThenInclude(bc => bc.Book)
                        .ThenInclude(b => b.Author)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            if (id != null)
            {
                CategoryID = id.Value;
                Category selectedCategory = CategoryData.Categories
                    .Where(c => c.ID == id.Value)
                    .Single();

                CategoryData.Books = selectedCategory.BookCategories
                    .Where(bc => bc.Book != null)
                    .Select(bc => bc.Book!)
                    .ToList();
            }
        }
    }
}