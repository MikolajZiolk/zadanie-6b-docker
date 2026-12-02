using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

string instanceId = Process.GetCurrentProcess().Id.ToString();

// Odczyt zmiennej środowiskowej APP_NAME z zadania 6b
string? appName = Environment.GetEnvironmentVariable("APP_NAME");
if (string.IsNullOrWhiteSpace(appName))
{
    appName = "Domyślna aplikacja";
}

// Konfiguracja ścieżki dla notatek (Zadanie 6c)
string dataDir = "/app/data";
string notesFile = Path.Combine(dataDir, "notes.json");

void EnsureNotesStorageExists()
{
    if (!Directory.Exists(dataDir))
    {
        Directory.CreateDirectory(dataDir);
    }
    if (!File.Exists(notesFile))
    {
        File.WriteAllText(notesFile, "[]");
    }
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

// Endpoint GET /notes - zwraca zapisane notatki
app.MapGet("/notes", () =>
{
    EnsureNotesStorageExists();
    var json = File.ReadAllText(notesFile);
    var notes = JsonSerializer.Deserialize<List<NoteItem>>(json) ?? new List<NoteItem>();
    return Results.Ok(notes);
});

// Endpoint POST /notes - dopisuje nową notatkę do pliku
app.MapPost("/notes", (NoteInput input) =>
{
    if (string.IsNullOrWhiteSpace(input.Text))
    {
        return Results.BadRequest(new { Error = "Pole 'text' jest wymagane." });
    }

    EnsureNotesStorageExists();
    var json = File.ReadAllText(notesFile);
    var notes = JsonSerializer.Deserialize<List<NoteItem>>(json) ?? new List<NoteItem>();

    var newNote = new NoteItem(
        Id: notes.Count + 1,
        Text: input.Text,
        CreatedAt: DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
    );

    notes.Add(newNote);
    File.WriteAllText(notesFile, JsonSerializer.Serialize(notes, new JsonSerializerOptions { WriteIndented = true }));

    return Results.Created($"/notes/{newNote.Id}", newNote);
});

app.Run();

// Modele pomocnicze dla notatek
record NoteInput(string Text);
record NoteItem(int Id, string Text, string CreatedAt);