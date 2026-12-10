using ModelContextProtocol.Client;
using System.Text.Json;

HttpClientTransportOptions transportOptions = new()
{
    Endpoint = new Uri("http://localhost:5089/mcp")
};

await using var cliente = await McpClient.CreateAsync(
    new HttpClientTransport(transportOptions));

string opcion;

do
{
    Console.WriteLine();
    Console.WriteLine("========== GAME CATALOG MCP ==========");
    Console.WriteLine("1. Top 10 videojuegos más vendidos");
    Console.WriteLine("2. Ventas totales por género");
    Console.WriteLine("3. Videojuegos por plataforma");
    Console.WriteLine("4. Top 10 publishers");
    Console.WriteLine("5. Ventas por región");
    Console.WriteLine("6. Total de videojuegos");
    Console.WriteLine("0. Salir");
    Console.WriteLine("======================================");
    Console.Write("Selecciona una opción: ");

    opcion = Console.ReadLine() ?? string.Empty;

    string? nombreHerramienta = opcion switch
    {
        "1" => "obtener_top10_videojuegos",
        "2" => "obtener_ventas_por_genero",
        "3" => "obtener_juegos_por_plataforma",
        "4" => "obtener_top10_publishers",
        "5" => "obtener_ventas_por_region",
        "6" => "obtener_total_videojuegos",
        _ => null
    };

    if (opcion == "0")
    {
        Console.WriteLine("¡Hasta pronto!");
    }
    else if (nombreHerramienta is null)
    {
        Console.WriteLine("Opción no válida.");
    }
    else
    {
        var resultado = await cliente.CallToolAsync(
            nombreHerramienta,
            new Dictionary<string, object?>());

        Console.WriteLine();
        Console.WriteLine($"Resultado de {nombreHerramienta}:");
        Console.WriteLine(JsonSerializer.Serialize(
            resultado.Content,
            new JsonSerializerOptions
            {
                WriteIndented = true
            }));
    }
}
while (opcion != "0");