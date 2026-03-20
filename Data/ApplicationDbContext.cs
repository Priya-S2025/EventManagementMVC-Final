using Microsoft.EntityFrameworkCore;
using EventManagementMVC.Models;

namespace EventManagementMVC.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Event> Events => Set<Event>();
}
