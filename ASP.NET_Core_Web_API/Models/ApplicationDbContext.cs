using Microsoft.EntityFrameworkCore;

namespace ASP.NET_Core_Web_API.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) 
        {

        } 
        public DbSet<Students> students { get; set; }
    }
}
