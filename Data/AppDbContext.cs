using Microsoft.EntityFrameworkCore;
using TushuApi_CLI.Models;

namespace TushuApi_CLI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<TodoItem> TodoItems { get; set; }
    }
}