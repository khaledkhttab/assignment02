namespace assignment02.Data
{
    using assignment02.Entities;
    using Microsoft.EntityFrameworkCore;
    using System.Reflection.Emit;
    using WebApplication1.Entities;

    namespace WebApplication1.Data
    {
        public class ApplicationDbContext : DbContext
        {
            public ApplicationDbContext(DbContextOptions options) : base(options)
            {
            }

            public DbSet<Product> Products { get; set; }
            public DbSet<Category> Categories { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

                modelBuilder.Entity<Product>()
                    .HasQueryFilter(p => !p.IsDeleted);
            }
        }
    }
}
