using BlazorApp.Infrasturcture.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp.Infrasturcture.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
                : base(options) { }

        public DbSet<Employee> Employees { get; set; }
    }
}
