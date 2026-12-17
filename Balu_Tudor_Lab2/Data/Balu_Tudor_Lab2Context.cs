using Microsoft.EntityFrameworkCore;

public class Balu_Tudor_Lab2Context(DbContextOptions<Balu_Tudor_Lab2Context> options) : DbContext(options)
{
    public DbSet<Balu_Tudor_Lab2.Models.Book> Book { get; set; } = default!;
    public DbSet<Balu_Tudor_Lab2.Models.Category> Category { get; set; } = default!;
    public DbSet<Balu_Tudor_Lab2.Models.Publisher> Publisher { get; set; } = default!;
    public DbSet<Balu_Tudor_Lab2.Models.Publisher> Author { get; set; } = default!;
    public DbSet<Balu_Tudor_Lab2.Models.Publisher> BookCategory { get; set; } = default!;
}
