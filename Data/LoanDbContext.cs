using LoanForge.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanForge.Data
{
    public class LoanDbContext : DbContext
    {
        public LoanDbContext(DbContextOptions<LoanDbContext> options)
            : base(options)
        {
        }

        public DbSet<LoanModel> Loans { get; set; }
    }
}
