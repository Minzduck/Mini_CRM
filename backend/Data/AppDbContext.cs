using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Lead> Leads { get; set; } = null!;
    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Deal> Deals { get; set; } = null!;
    public DbSet<TaskItem> Tasks { get; set; }
}
