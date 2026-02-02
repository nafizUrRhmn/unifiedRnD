using UnifiedRnD.Models;
using Microsoft.EntityFrameworkCore;

namespace UnifiedRnD.Data
{
    public class AppDbContext : DbContext
   { 
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { } 
        public DbSet<Product> Products { get; set; } 
        protected override void OnModelCreating(ModelBuilder modelBuilder) { 
            modelBuilder.Entity<Product>(entity => { 
                entity.ToTable("PRODUCT");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id) .HasColumnName("ID");
                entity.Property(e => e.Name) .HasColumnName("NAME") .HasMaxLength(100) .IsRequired(); 
                entity.Property(e => e.Price) .HasColumnName("PRICE"); 
                entity.Property(e => e.Stock) .HasColumnName("STOCK"); 
            });

            modelBuilder.Entity<Order>(entity => {
                entity.ToTable("SOMETHING");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.Name).HasColumnName("NAME").HasMaxLength(100).IsRequired();
            });
            //modelBuilder.HasSequence<int>("product_seq"); 
            //modelBuilder.Entity<Product>() .Property(p => p.Id) .HasDefaultValueSql("product_seq.NEXTVAL"); 
        } 
    }
}
