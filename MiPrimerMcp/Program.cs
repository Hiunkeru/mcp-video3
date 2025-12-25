
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;

var builder = Host.CreateApplicationBuilder(args);

// MUY IMPORTANTE: Los logs van a stderr, NO a stdout
builder.Logging.ClearProviders();
builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();

[McpServerToolType]
public static class HerramientasSaludo
{
    [McpServerTool, Description("Saluda al usuario por su nombre")]
    public static string Saludar(string nombre)
        => $"¡Hola {nombre}! Saludos desde el corazón de .NET!";
}

[McpServerToolType]
public static class HerramientasUtiles
{
    [McpServerTool, Description("Obtiene la fecha y hora actual del sistema")]
    public static string ObtenerFechaHora()
        => $"La fecha y hora actual es: {DateTime.Now:dddd, dd MMMM yyyy HH:mm:ss}";

    [McpServerTool, Description("Calcula cuántos días faltan para una fecha específica")]
    public static string DiasHastaFecha(
        [Description("Fecha en formato YYYY-MM-DD")] string fecha)
    {
        if (DateTime.TryParse(fecha, out var fechaObjetivo))
        {
            var dias = (fechaObjetivo - DateTime.Today).Days;
            if (dias < 0)
                return $"Esa fecha ya pasó hace {Math.Abs(dias)} días.";
            if (dias == 0)
                return "¡Esa fecha es hoy!";
            return $"Faltan {dias} días para el {fechaObjetivo:dd MMMM yyyy}.";
        }
        return "No pude entender esa fecha. Usa el formato YYYY-MM-DD, por ejemplo: 2025-12-31";
    }

    [McpServerTool, Description("Realiza operaciones matemáticas básicas")]
    public static string Calcular(
        [Description("Primer número")] double numero1,
        [Description("Operación: suma, resta, multiplica, divide")] string operacion,
        [Description("Segundo número")] double numero2)
    {
        var resultado = operacion.ToLower() switch
        {
            "suma" or "+" => numero1 + numero2,
            "resta" or "-" => numero1 - numero2,
            "multiplica" or "*" or "x" => numero1 * numero2,
            "divide" or "/" when numero2 != 0 => numero1 / numero2,
            "divide" or "/" => double.NaN,
            _ => double.NaN
        };

        if (double.IsNaN(resultado))
            return operacion.ToLower().Contains("div") && numero2 == 0
                ? "Error: No se puede dividir entre cero."
                : "Operación no reconocida. Usa: suma, resta, multiplica o divide.";

        return $"El resultado de {numero1} {operacion} {numero2} = {resultado}";
    }

    [McpServerTool, Description("Genera una contraseña aleatoria segura")]
    public static string GenerarPassword(
        [Description("Longitud de la contraseña (mínimo 8)")] int longitud = 16)
    {
        if (longitud < 8) longitud = 8;

        const string caracteres = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%&*";
        var random = new Random();
        var password = new string(Enumerable.Range(0, longitud)
            .Select(_ => caracteres[random.Next(caracteres.Length)])
            .ToArray());

        return $"Tu contraseña segura es: {password}";
    }
}