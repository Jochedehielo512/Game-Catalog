// Devuelve información al cliente (GET)

namespace GameCatalog.Backend.DTOs
{
    public class VideojuegoDto
    {
        public int Id { get; set; }
        public int Rank { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? Year { get; set; }

        public decimal NaSales { get; set; }
        public decimal EuSales { get; set; }
        public decimal JpSales { get; set; }
        public decimal OtherSales { get; set; }
        public decimal GlobalSales { get; set; }

        public string Genero { get; set; } = string.Empty;
        public string Plataforma { get; set; } = string.Empty;
        public string? Publisher { get; set; }
    }
}