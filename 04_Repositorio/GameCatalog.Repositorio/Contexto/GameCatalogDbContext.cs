using GameCatalog.Modelo.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Repositorio.Contexto
{
    public class GameCatalogDbContext : DbContext
    {
        public GameCatalogDbContext(DbContextOptions<GameCatalogDbContext> options)
            : base(options)
        {
        }

        public DbSet<Videojuego> Videojuegos { get; set; }
        public DbSet<Genero> Generos { get; set; }
        public DbSet<Plataforma> Plataformas { get; set; }
        public DbSet<Publisher> Publishers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Videojuego>()
                .Property(v => v.NaSales).HasPrecision(10, 2);

            modelBuilder.Entity<Videojuego>()
                .Property(v => v.EuSales).HasPrecision(10, 2);

            modelBuilder.Entity<Videojuego>()
                .Property(v => v.JpSales).HasPrecision(10, 2);

            modelBuilder.Entity<Videojuego>()
                .Property(v => v.OtherSales).HasPrecision(10, 2);

            modelBuilder.Entity<Videojuego>()
                .Property(v => v.GlobalSales).HasPrecision(10, 2);
        }
    }
}

