using Microsoft.Data.Sqlite;

namespace MusikApp;

public class DbHandler
{
    private readonly string _connectionString;

    public DbHandler(string connectionString)
    {
        _connectionString = connectionString;
    }

    // Hämtar alla låtar och sorterar dem efter titel.
    public List<Song> GetAllSongs()
    {
        var songs = new List<Song>();

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT id, title, duration_sec, track_number, album_id
            FROM songs
            ORDER BY title
            """;

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var song = new Song
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                DurationSec = reader.GetInt32(2),
                TrackNumber = reader.GetInt32(3),
                AlbumId = reader.GetInt32(4)
            };

            songs.Add(song);
        }

        return songs;
    }

    // Hämtar en låt med hjälp av dess ID.
    public Song? GetSongById(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT id, title, duration_sec, track_number, album_id
            FROM songs
            WHERE id = @id
            """;

        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            return new Song
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                DurationSec = reader.GetInt32(2),
                TrackNumber = reader.GetInt32(3),
                AlbumId = reader.GetInt32(4)
            };
        }

        return null;
    }

    // Söker efter låtar vars titel innehåller söktexten.
    public List<Song> SearchSongs(string searchText)
    {
        var songs = new List<Song>();

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT id, title, duration_sec, track_number, album_id
            FROM songs
            WHERE title LIKE @search
            ORDER BY title
            """;

        command.Parameters.AddWithValue("@search", "%" + searchText + "%");

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            songs.Add(new Song
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                DurationSec = reader.GetInt32(2),
                TrackNumber = reader.GetInt32(3),
                AlbumId = reader.GetInt32(4)
            });
        }

        return songs;
    }

    // Lägger till en ny låt i databasen.
    public void AddSong(Song song)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            INSERT INTO songs (title, duration_sec, track_number, album_id)
            VALUES (@title, @duration, @trackNumber, @albumId)
            """;

        command.Parameters.AddWithValue("@title", song.Title);
        command.Parameters.AddWithValue("@duration", song.DurationSec);
        command.Parameters.AddWithValue("@trackNumber", song.TrackNumber);
        command.Parameters.AddWithValue("@albumId", song.AlbumId);

        command.ExecuteNonQuery();
    }

    // Tar bort en låt med hjälp av dess ID.
    public bool DeleteSong(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            DELETE FROM songs
            WHERE id = @id
            """;

        command.Parameters.AddWithValue("@id", id);

        int rowsAffected = command.ExecuteNonQuery();

        return rowsAffected > 0;
    }
}