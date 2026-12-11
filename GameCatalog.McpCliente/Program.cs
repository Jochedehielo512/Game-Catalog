using ModelContextProtocol.Client;
using Microsoft.Extensions.Configuration;
using System.Reflection;
using System.Text.Json;
using GameCatalog.McpCliente.Enrutamiento;

IConfiguration configuration = new ConfigurationBuilder()
    .AddUserSecrets(Assembly.GetExecutingAssembly())
    .Build();

string apiKey = configuration["OpenAI:ApiKey"]
    ?? throw new InvalidOperationException(
        "No se encontró el secreto OpenAI:ApiKey.");

OpenAI.Chat.ChatClient chatClient = new(
    model: "gpt-4o-mini",
    apiKey: apiKey);

HttpClientTransportOptions transportOptions = new()
{
    Endpoint = new Uri("http://localhost:5089/mcp")
};

await using var cliente = await McpClient.CreateAsync(
    new HttpClientTransport(transportOptions));

var herramientasDisponibles = await cliente.ListToolsAsync();

var nombresHerramientas = herramientasDisponibles
    .Select(herramienta => herramienta.Name)
    .ToHashSet(StringComparer.Ordinal);

string herramientasPermitidas = string.Join(
    ", ",
    nombresHerramientas);


    RouterConsultas router = new();

Console.WriteLine("Elige el origen de datos:");
Console.WriteLine("1. DataSet");
Console.WriteLine("2. EntityFramework");
Console.Write("Opción: ");

string origenDatosSeleccionado = Console.ReadLine() switch
{
    "1" => "DataSet",
    "2" => "EntityFramework",
    _ => throw new InvalidOperationException(
        "Selecciona 1 para DataSet o 2 para EntityFramework.")
};

while (true)
    {
        Console.WriteLine();
        Console.WriteLine("\n=== Consultas disponibles ===");
        Console.WriteLine("1. Top 10 de videojuegos más vendidos");
        Console.WriteLine("2. Ventas agrupadas por género");
        Console.WriteLine("3. Número de videojuegos por plataforma");
        Console.WriteLine("4. Top 10 publishers por número de videojuegos");
        Console.WriteLine("5. Ventas agrupadas por región");
        Console.WriteLine("6. Total de videojuegos");
        Console.WriteLine("==============================\n");
        Console.WriteLine();
        Console.Write("Escribe tu consulta (o 'salir'): ");

        string consulta = Console.ReadLine() ?? string.Empty;

        if (consulta.Equals("salir", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("¡Hasta pronto!");
            break;
        }

        string? nombreHerramienta = router.ObtenerHerramienta(consulta);

    if (nombreHerramienta is null)
    {
        var completion = await chatClient.CompleteChatAsync(
            new OpenAI.Chat.ChatMessage[]
            {
            new OpenAI.Chat.SystemChatMessage(
                $"""
                Eres un router de consultas para un catálogo de videojuegos.
                Elige la herramienta más adecuada de esta lista:
                {herramientasPermitidas}

                Responde únicamente con el nombre exacto de una herramienta.
                Si ninguna corresponde a la consulta, responde unica y exactamente:
                NONE
                """),
            new OpenAI.Chat.UserChatMessage(consulta)
            });

        var respuesta = completion.Value;

        string? eleccion = respuesta.Content.Count > 0
            ? respuesta.Content[0].Text.Trim()
            : null;

        if (string.IsNullOrWhiteSpace(eleccion) ||
            eleccion == "NONE" ||
            !nombresHerramientas.Contains(eleccion))
        {
            Console.WriteLine(
                "No encontré una herramienta adecuada para esa consulta.");
            continue;
        }

        nombreHerramienta = eleccion;
    }

    var resultado = await cliente.CallToolAsync(
    nombreHerramienta,
    new Dictionary<string, object?>
    {
        ["origenDatos"] = origenDatosSeleccionado
    });

    Console.WriteLine();
    Console.WriteLine($"Resultado de {nombreHerramienta}:");
    Console.WriteLine(JsonSerializer.Serialize(
        resultado.Content,
        new JsonSerializerOptions
        {
            WriteIndented = true
        }));

}