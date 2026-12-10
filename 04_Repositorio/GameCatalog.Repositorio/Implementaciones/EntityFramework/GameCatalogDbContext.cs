using GameCatalog.Repositorio.Implementaciones.EntityFramework.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Repositorio.Implementaciones.EntityFramework;

public sealed class GameCatalogDbContext : DbContext
{
    public GameCatalogDbContext(
        DbContextOptions<GameCatalogDbContext> options)
        : base(options)
    {
    }

    public DbSet<Videojuego> Videojuegos => Set<Videojuego>();

    public DbSet<Genero> Generos => Set<Genero>();

    public DbSet<Plataforma> Plataformas => Set<Plataforma>();

    public DbSet<Publisher> Publishers => Set<Publisher>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genero>(entity =>
        {
            entity.ToTable("Generos");

            entity.HasKey(genero => genero.Id);

            entity.Property(genero => genero.Name)
                .HasColumnName("Name")
                .IsRequired()
                .HasMaxLength(200);
        });

        modelBuilder.Entity<Plataforma>(entity =>
        {
            entity.ToTable("Plataformas");

            entity.HasKey(plataforma => plataforma.Id);

            entity.Property(plataforma => plataforma.Name)
                .HasColumnName("Name")
                .IsRequired()
                .HasMaxLength(200);
        });

        modelBuilder.Entity<Publisher>(entity =>
        {
            entity.ToTable("Publishers");

            entity.HasKey(publisher => publisher.Id);

            entity.Property(publisher => publisher.Name)
                .HasColumnName("Name")
                .IsRequired()
                .HasMaxLength(200);
        });

        modelBuilder.Entity<Videojuego>(entity =>
        {
            entity.ToTable("Videojuegos");

            entity.HasKey(videojuego => videojuego.Id);

            entity.Property(videojuego => videojuego.Name)
                .HasMaxLength(300)
                .IsRequired();

            entity.Property(videojuego => videojuego.NaSales)
                .HasColumnName("NaSales")
                .HasPrecision(10, 2);

            entity.Property(videojuego => videojuego.EuSales)
                .HasColumnName("EuSales")
                .HasPrecision(10, 2);

            entity.Property(videojuego => videojuego.JpSales)
                .HasColumnName("JpSales")
                .HasPrecision(10, 2);

            entity.Property(videojuego => videojuego.OtherSales)
                .HasColumnName("OtherSales")
                .HasPrecision(10, 2);

            entity.Property(videojuego => videojuego.GlobalSales)
                .HasColumnName("GlobalSales")
                .HasPrecision(10, 2);

            entity.HasOne(videojuego => videojuego.Genero)
                .WithMany(genero => genero.Videojuegos)
                .HasForeignKey(videojuego => videojuego.GeneroId);

            entity.HasOne(videojuego => videojuego.Plataforma)
                .WithMany(plataforma => plataforma.Videojuegos)
                .HasForeignKey(videojuego => videojuego.PlataformaId);

            entity.HasOne(videojuego => videojuego.Publisher)
                .WithMany(publisher => publisher.Videojuegos)
                .HasForeignKey(videojuego => videojuego.PublisherId)
                .IsRequired(false);
        });
    }
}