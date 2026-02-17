using Microsoft.EntityFrameworkCore;
using LibrarySystem.Entities;

namespace LibrarySystem;

public class LibraryContext : DbContext
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<User> Users => Set<User>();
    public DbSet<LoanHistory> LoanHistories => Set<LoanHistory>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseNpgsql("Host=localhost;Port=5432;Database=C#_HW_28;Username=postgres;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>()
            .HasMany(b => b.LoanHistories)
            .WithOne(l => l.Book)
            .HasForeignKey(l => l.BookId);

        modelBuilder.Entity<User>()
            .HasMany(u => u.LoanHistories)
            .WithOne(l => l.User)
            .HasForeignKey(l => l.UserId);
    }
}