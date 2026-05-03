using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

namespace TodoApi.Data;

public class TodoDbContext : DbContext
{
    public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options) { }

    public DbSet<TodoItem> Todos => Set<TodoItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var todo = modelBuilder.Entity<TodoItem>();

        todo.HasKey(x => x.Id);
        todo.Property(x => x.Title).HasMaxLength(120).IsRequired();
        todo.Property(x => x.Description).HasMaxLength(1000);
        todo.Property(x => x.Priority).HasConversion<string>().HasMaxLength(20).IsRequired();
        todo.Property(x => x.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        todo.Property(x => x.CreatedAt).IsRequired();
        todo.Property(x => x.UpdatedAt).IsRequired();

        todo.HasIndex(x => new { x.IsDeleted, x.Status, x.Priority });
        todo.HasIndex(x => x.DueDate);
    }
}
