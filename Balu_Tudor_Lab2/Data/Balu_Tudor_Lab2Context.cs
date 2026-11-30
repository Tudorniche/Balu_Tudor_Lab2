using Microsoft.EntityFrameworkCore;

public class Balu_Tudor_Lab2Context(DbContextOptions<Balu_Tudor_Lab2Context> options) : DbContext(options)
{
    public DbSet<Balu_Tudor_Lab2.Models.Book> Book { get; set; } = default!;
}
