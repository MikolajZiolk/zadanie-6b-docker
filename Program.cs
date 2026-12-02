using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

string instanceId = Process.GetCurrentProcess().Id.ToString();

// Odczyt zmiennej środowiskowej APP_NAME z wartością domyślną
string? appName = Environment.GetEnvironmentVariable("APP_NAME");
if (string.IsNullOrWhiteSpace(appName))
{
    appName = "Domyślna aplikacja";
}

app.MapGet("/", (HttpContext context) =>
{
    var port = context.Connection.LocalPort;
    return Results.Ok(new
    {
        AppName = appName,
        Message = "Odpowiedź z serwera backendowego",
        ServerPort = port,
        ProcessId = instanceId,
        Timestamp = DateTime.Now.ToString("HH:mm:ss.fff")
    });
});

app.MapGet("/heavy", () =>
{
    var result = HashData("Wysoce_kosztowna_operacja_obliczeniowa_dla_demonstracji_skalowania");

    return Results.Ok(new
    {
        AppName = appName,
        ProcessId = instanceId,
        Port = Environment.GetEnvironmentVariable("PORT") ?? "unknown",
        Hash = result
    });
});

app.Run();

static string HashData(string input)
{
    byte[] data = Encoding.UTF8.GetBytes(input);
    for (int i = 0; i < 2000; i++)
    {
        data = SHA256.HashData(data);
    }
    return Convert.ToHexString(data);
}
