using Dex.api.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Dex.api.Data
{
    public class AppDbContext: DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Product { get; set; }
        public DbSet<Category> Category { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(e =>
            {
                e.ToTable("Product", "dbo");
                e.HasKey(p => p.ProductID);
                e.Property(p => p.Name).IsRequired().HasMaxLength(150);
                e.HasIndex(p => p.Name).IsUnique();
            });

            modelBuilder.Entity<Category>(e =>
            {
                e.ToTable("Category", "dbo");
                e.HasKey(c => c.CategoryID);
                e.Property(c => c.Name).IsRequired().HasMaxLength(100);
                e.HasIndex(c => c.Name).IsUnique();
            });


            modelBuilder.Entity<Product>()
                    .HasMany(p => p.Categories)
                    .WithMany(c => c.Products)
                    .UsingEntity<Dictionary<string, object>>(
                        "ProductCategory", // nombre de la tabla
                        j => j
                            .HasOne<Category>()
                            .WithMany()
                            .HasForeignKey("CategoryID")
                            .HasConstraintName("FK_ProductCategory_Category")
                            .OnDelete(DeleteBehavior.Cascade),
                        j => j
                            .HasOne<Product>()
                            .WithMany()
                            .HasForeignKey("ProductID")
                            .HasConstraintName("FK_ProductCategory_Product")
                            .OnDelete(DeleteBehavior.Cascade),
                        j =>
                        {
                            j.ToTable("ProductCategory", "dbo");
                            j.HasKey("ProductID", "CategoryID");

                            j.Property<int>("ProductID");
                            j.Property<int>("CategoryID");
                        });

        }
    }
}
