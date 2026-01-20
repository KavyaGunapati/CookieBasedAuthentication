using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DataAccess.Entities;
namespace DataAccess.Context
{
    public class AppDbContext:IdentityDbContext
    {
        public DbSet<AppUser> AppUsers { get; set; }=null!;
        public DbSet<Category> Categories { get; set; }=null!;
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        
    }
}