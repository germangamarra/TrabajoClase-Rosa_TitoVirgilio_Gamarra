using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class SqlContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Catalog> Catalogs { get; set; }
    
    public DbSet<Item> Items { get; set; } 
    public DbSet<DeteccionResultado> DeteccionResultados { get; set; }
    
    public SqlContext(DbContextOptions<SqlContext> options) : base(options)
    {
       
    }
   


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 🔹 Relación con Catalog
        modelBuilder.Entity<DeteccionResultado>()
            .HasOne(dr => dr.Catalogo)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        // 🔹 Relación con Item1
        modelBuilder.Entity<DeteccionResultado>()
            .HasOne(dr => dr.Item1)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        // 🔹 Relación con Item2
        modelBuilder.Entity<DeteccionResultado>()
            .HasOne(dr => dr.Item2)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        
        base.OnModelCreating(modelBuilder); 

    }
    
 
}