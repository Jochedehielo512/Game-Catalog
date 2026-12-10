using System.Globalization;
using System.Text;

namespace GameCatalog.McpCliente.Enrutamiento;

public sealed class RouterConsultas
{
    public string? ObtenerHerramienta(string consulta)
    {
        string texto = Normalizar(consulta);

        if (texto.Contains("top") ||
            texto.Contains("mas vendido") ||
            texto.Contains("mas vendidos"))
        {
            return "obtener_top10_videojuegos";
        }

        if (texto.Contains("venta") && texto.Contains("genero"))
        {
            return "obtener_ventas_por_genero";
        }

        if (texto.Contains("plataforma"))
        {
            return "obtener_juegos_por_plataforma";
        }

        if (texto.Contains("publisher") ||
            texto.Contains("editor"))
        {
            return "obtener_top10_publishers";
        }

        if (texto.Contains("venta") &&
            (texto.Contains("region") ||
             texto.Contains("norteamerica") ||
             texto.Contains("europa") ||
             texto.Contains("japon")))
        {
            return "obtener_ventas_por_region";
        }

        if (texto.Contains("total") ||
            texto.Contains("cuantos videojuegos") ||
            texto.Contains("numero de videojuegos"))
        {
            return "obtener_total_videojuegos";
        }

        return null;
    }

    private static string Normalizar(string texto)
    {
        string descompuesto = texto.Normalize(NormalizationForm.FormD);

        string sinAcentos = new(
            descompuesto
                .Where(caracter =>
                    CharUnicodeInfo.GetUnicodeCategory(caracter) !=
                    UnicodeCategory.NonSpacingMark)
                .ToArray());

        return sinAcentos
            .Normalize(NormalizationForm.FormC)
            .ToLowerInvariant();
    }
}