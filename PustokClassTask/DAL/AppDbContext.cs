using Microsoft.EntityFrameworkCore;
using PustokClassTask.Models; 

namespace PustokClassTask.DAL
{
    public class AppDbContext : DbContext
    {
        
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Product> Products { get; set; }
    }
}