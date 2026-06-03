using Microsoft.EntityFrameworkCore;
using BlazorToDO.Models;

namespace BlazorToDO.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }
    }
}
// DbContext configured for Tasks table
