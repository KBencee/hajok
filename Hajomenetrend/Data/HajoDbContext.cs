using Hajomenetrend.Models;
using Microsoft.EntityFrameworkCore;

namespace Hajomenetrend.Data
{
    public class HajoDbContext : DbContext
    {
        public HajoDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Hajo> hajok {  get; set; }
    }
}
