using AbsoluteCinemaApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AbsoluteCinemaApp.Data
{
    public class AbsoluteCinemaAppContext : DbContext
    {
        public AbsoluteCinemaAppContext(DbContextOptions<AbsoluteCinemaAppContext> options):base(options) 
        {
        }
        public DbSet<CategoryModel> Categories { get; set; }
        public DbSet<ProductModel> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CategoryModel>().HasKey(c => c.CategoryId);

            modelBuilder.Entity<ProductModel>().HasKey(p => p.ProductId);
        }
    }
}
