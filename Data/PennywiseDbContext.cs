using Microsoft.EntityFrameworkCore;
using Pennywise.API.Models;

namespace Pennywise.API.Data
{
    public class PennywiseDbContext : DbContext
    {
        public PennywiseDbContext(DbContextOptions<PennywiseDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
    }
}
