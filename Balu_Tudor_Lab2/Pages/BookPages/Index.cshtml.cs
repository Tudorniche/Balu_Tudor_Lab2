using System;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Balu_Tudor_Lab2.Models;

namespace Balu_Tudor_Lab2.Pages.BookPages
{
    public class IndexModel : PageModel
    {
        private readonly Balu_Tudor_Lab2Context _context;

        public IndexModel(Balu_Tudor_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; } = default!;
        public BookData BookD { get; set; }
        public int BookID { get; set; }
        public int CategoryID { get; set; }
        public string TitleSort { get; set; }
        public string AuthorSort { get; set; }

        public string CurrentFilter { get; set; }

        public async Task OnGetAsync(int? id, int? categoryID, string sortOrder, string searchString)
        {
            BookD = new BookData();

            TitleSort = String.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            AuthorSort = sortOrder == "author" ? "author_desc" : "author";
            CurrentFilter = searchString;

            var books = await _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories)
                    .ThenInclude(b => b.Category)
                .AsNoTracking()
                .ToListAsync();

            if (!String.IsNullOrEmpty(searchString))
            {
                books = books.Where(s =>
                    (s.Author != null && !String.IsNullOrEmpty(s.Author.FirstName) && s.Author.FirstName.Contains(searchString, StringComparison.OrdinalIgnoreCase)) ||
                    (s.Author != null && !String.IsNullOrEmpty(s.Author.LastName) && s.Author.LastName.Contains(searchString, StringComparison.OrdinalIgnoreCase)) ||
                    (!String.IsNullOrEmpty(s.Title) && s.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                ).ToList();
            }

            switch (sortOrder)
            {
                case "title_desc":
                    books = books.OrderByDescending(s => s.Title).ToList();
                    break;
                case "author_desc":
                    books = books.OrderByDescending(s => s.Author?.FullName).ToList();
                    break;
                case "author":
                    books = books.OrderBy(s => s.Author?.FullName).ToList();
                    break;
                default:
                    books = books.OrderBy(s => s.Title).ToList();
                    break;
            }

            BookD.Books = books;

            if (id != null)
            {
                BookID = id.Value;
                Book book = BookD.Books
                    .Where(i => i.ID == id.Value).Single();
                BookD.Categories = book.BookCategories.Select(s => s.Category);
            }
        }
    }
}