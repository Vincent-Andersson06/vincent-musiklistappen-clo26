using Microsoft.Extensions.Configuration;
using MusikApp;

// Läser inställningar från appsettings.json.
var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var connectionString = config.GetConnectionString("Default")
    ?? throw new InvalidOperationException(
        "Hittar ingen connection string 'Default' i appsettings.json."
    );

// Skapar en koppling till databasen.
var db = new DbHandler(connectionString);

bool running = true;

while (running)
{
    Console.Clear();

    Console.WriteLine("=== MUSIKAPP ===");
    Console.WriteLine();
    Console.WriteLine("1. Visa alla låtar");
    Console.WriteLine("2. Sök låt");
    Console.WriteLine("3. Visa detaljer för en låt");
    Console.WriteLine("4. Lägg till låt");
    Console.WriteLine("5. Ta bort låt");
    Console.WriteLine("6. Avsluta");
    Console.WriteLine();
    Console.Write("Välj ett alternativ: ");

    string? choice = Console.ReadLine();

    Console.Clear();

    switch (choice)
    {
        case "1":
            ShowAllSongs(db);
            break;

        case "2":
            SearchSongs(db);
            break;

        case "3":
            ShowSongDetails(db);
            break;

        case "4":
            AddSong(db);
            break;

        case "5":
            DeleteSong(db);
            break;

        case "6":
            running = false;
            Console.WriteLine("Tack för att du använde Musikappen!");
            break;

        default:
            Console.WriteLine("Ogiltigt val. Försök igen.");
            break;
    }

    if (running)
    {
        Console.WriteLine();
        Console.WriteLine("Tryck Enter för att fortsätta...");
        Console.ReadLine();
    }
}

// Visar alla låtar.
static void ShowAllSongs(DbHandler db)
{
    Console.WriteLine("=== ALLA LÅTAR ===");
    Console.WriteLine();

    var songs = db.GetAllSongs();

    if (songs.Count == 0)
    {
        Console.WriteLine("Det finns inga låtar.");
        return;
    }

    foreach (var song in songs)
    {
        Console.WriteLine(
            $"ID: {song.Id} | {song.Title} | " +
            $"Längd: {song.DurationSec} sek | " +
            $"Spår: {song.TrackNumber}"
        );
    }
}

// Söker efter låtar.
static void SearchSongs(DbHandler db)
{
    Console.WriteLine("=== SÖK LÅT ===");
    Console.WriteLine();

    Console.Write("Skriv en del av låtens titel: ");
    string searchText = Console.ReadLine() ?? "";

    var songs = db.SearchSongs(searchText);

    Console.WriteLine();

    if (songs.Count == 0)
    {
        Console.WriteLine("Ingen låt hittades.");
        return;
    }

    foreach (var song in songs)
    {
        Console.WriteLine(
            $"ID: {song.Id} | {song.Title} | " +
            $"Längd: {song.DurationSec} sek"
        );
    }
}

// Visar detaljer för en specifik låt.
static void ShowSongDetails(DbHandler db)
{
    Console.WriteLine("=== VISA DETALJER ===");
    Console.WriteLine();

    Console.Write("Skriv låtens ID: ");
    string input = Console.ReadLine() ?? "";

    if (!int.TryParse(input, out int id))
    {
        Console.WriteLine("Du måste skriva ett giltigt nummer.");
        return;
    }

    var song = db.GetSongById(id);

    if (song == null)
    {
        Console.WriteLine("Låten kunde inte hittas.");
        return;
    }

    Console.WriteLine();
    Console.WriteLine($"ID:          {song.Id}");
    Console.WriteLine($"Titel:       {song.Title}");
    Console.WriteLine($"Längd:       {song.DurationSec} sekunder");
    Console.WriteLine($"Spårnummer:  {song.TrackNumber}");
    Console.WriteLine($"Album-ID:    {song.AlbumId}");
}

// Lägger till en ny låt.
static void AddSong(DbHandler db)
{
    Console.WriteLine("=== LÄGG TILL LÅT ===");
    Console.WriteLine();

    Console.Write("Titel: ");
    string title = Console.ReadLine() ?? "";

    Console.Write("Längd i sekunder: ");
    string durationInput = Console.ReadLine() ?? "";

    if (!int.TryParse(durationInput, out int duration))
    {
        Console.WriteLine("Längden måste vara ett nummer.");
        return;
    }

    Console.Write("Spårnummer: ");
    string trackInput = Console.ReadLine() ?? "";

    if (!int.TryParse(trackInput, out int trackNumber))
    {
        Console.WriteLine("Spårnumret måste vara ett nummer.");
        return;
    }

    Console.Write("Album-ID: ");
    string albumInput = Console.ReadLine() ?? "";

    if (!int.TryParse(albumInput, out int albumId))
    {
        Console.WriteLine("Album-ID måste vara ett nummer.");
        return;
    }

    var song = new Song
    {
        Title = title,
        DurationSec = duration,
        TrackNumber = trackNumber,
        AlbumId = albumId
    };

    db.AddSong(song);

    Console.WriteLine();
    Console.WriteLine("Låten har lagts till!");
}

// Tar bort en låt efter bekräftelse.
static void DeleteSong(DbHandler db)
{
    Console.WriteLine("=== TA BORT LÅT ===");
    Console.WriteLine();

    Console.Write("Skriv ID på låten som ska tas bort: ");
    string input = Console.ReadLine() ?? "";

    if (!int.TryParse(input, out int id))
    {
        Console.WriteLine("Du måste skriva ett giltigt nummer.");
        return;
    }

    var song = db.GetSongById(id);

    if (song == null)
    {
        Console.WriteLine("Låten kunde inte hittas.");
        return;
    }

    Console.WriteLine();
    Console.WriteLine($"Du vill ta bort: {song.Title}");
    Console.Write("Är du säker? j/n: ");

    string confirmation = Console.ReadLine()?.ToLower() ?? "";

    if (confirmation != "j")
    {
        Console.WriteLine("Låten togs inte bort.");
        return;
    }

    bool deleted = db.DeleteSong(id);

    if (deleted)
    {
        Console.WriteLine("Låten har tagits bort.");
    }
    else
    {
        Console.WriteLine("Låten kunde inte tas bort.");
    }
}