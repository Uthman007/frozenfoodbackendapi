using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Sabel.Api.Models;

namespace Sabel.Api.Data;

public sealed class SabelDbContext(DbContextOptions<SabelDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<ProductGroup> ProductGroups => Set<ProductGroup>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<ProductGroup>().HasKey(x => x.Id);
        builder.Entity<ProductGroup>().Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Entity<Product>().HasKey(x => x.Id);
        builder.Entity<Product>().Property(x => x.Name).HasMaxLength(160).IsRequired();
        builder.Entity<Product>().Property(x => x.Price).HasPrecision(12, 2);
        builder.Entity<Product>().Property(x => x.ImageUrl).HasMaxLength(1000);
        builder.Entity<Product>().HasIndex(x => new { x.GroupId, x.SortOrder });
        builder.Entity<Product>().HasOne(x => x.Group).WithMany(x => x.Products).HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Restrict);
    }
}
