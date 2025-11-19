using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class SqlContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Catalog> Catalogs { get; set; }
    
    public DbSet<Item> Items { get; set; } 
    public DbSet<DetecResult> DeteccionResultados { get; set; }
    
    public DbSet<Audit> Auditories { get; set; }

    public DbSet<Config> Configs { get; set; }
    
    public DbSet<Cluster> Clusters { get; set; }
    public DbSet<Reservation> Reservas { get; set; }
    
    public DbSet<Notification> Notifications { get; set; }
    
    public SqlContext(DbContextOptions<SqlContext> options) : base(options)
    {
       
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DetecResult>()
            .HasOne(dr => dr.Catalogo)
            .WithMany(c => c.DeteccionResultados)
            .HasForeignKey(dr => dr.CatalogoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DetecResult>()
            .HasOne(dr => dr.Item1)
            .WithMany(i => i.DeteccionesComoItem1)
            .HasForeignKey(dr => dr.Item1Id)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DetecResult>()
            .HasOne(dr => dr.Item2)
            .WithMany(i => i.DeteccionesComoItem2)
            .HasForeignKey(dr => dr.Item2Id)
            .OnDelete(DeleteBehavior.Restrict);

        base.OnModelCreating(modelBuilder);
    }

    
 
}