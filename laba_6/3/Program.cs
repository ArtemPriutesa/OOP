using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        var firstLine = Console.ReadLine();
        if (!int.TryParse(firstLine ?? string.Empty, out var n))
            return;

        int added = 0;
        long totalSeconds = 0;

        for (int i = 0; i < n; i++)
        {
            string? line = Console.ReadLine();
            try
            {
                var song = ParseSong(line);
                Console.WriteLine("Song added.");
                added++;
                totalSeconds += song.TotalSeconds;
            }
            catch (Exception ex) when (ex is InvalidSongException
                                       || ex is InvalidArtistNameException
                                       || ex is InvalidSongNameException
                                       || ex is InvalidSongLengthException
                                       || ex is InvalidSongMinutesException
                                       || ex is InvalidSongSecondsException)
            {
                Console.WriteLine(ex.Message);
            }
        }

        Console.WriteLine($"Songs added: {added}");
        var hours = totalSeconds / 3600;
        var minutes = (totalSeconds % 3600) / 60;
        var seconds = totalSeconds % 60;
        Console.WriteLine($"Playlist length: {hours}h {minutes}m {seconds}s");
        Console.ReadLine();
    }

    static Song ParseSong(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new InvalidSongException();

        var parts = input.Split(';', StringSplitOptions.None);
        if (parts.Length != 3)
            throw new InvalidSongException();

        var artist = parts[0].Trim();
        var name = parts[1].Trim();
        var length = parts[2].Trim();

        var timeParts = length.Split(':', StringSplitOptions.None);
        if (timeParts.Length != 2)
            throw new InvalidSongLengthException();

        if (!int.TryParse(timeParts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var minutes))
            throw new InvalidSongLengthException();

        if (!int.TryParse(timeParts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var seconds))
            throw new InvalidSongLengthException();

        return new Song(artist, name, minutes, seconds);
    }
}

public class Song
{
    public string Artist { get; }
    public string Name { get; }
    public int Minutes { get; }
    public int Seconds { get; }
    public int TotalSeconds => Minutes * 60 + Seconds;

    public Song(string artist, string name, int minutes, int seconds)
    {
        if (artist == null || artist.Length < 3 || artist.Length > 20)
            throw new InvalidArtistNameException();

        if (name == null || name.Length < 3 || name.Length > 30)
            throw new InvalidSongNameException();

        if (minutes < 0 || minutes > 14)
            throw new InvalidSongMinutesException();

        if (seconds < 0 || seconds > 59)
            throw new InvalidSongSecondsException();

        Artist = artist;
        Name = name;
        Minutes = minutes;
        Seconds = seconds;
    }
}
public class InvalidSongException : Exception
{
    public InvalidSongException() : base("Invalid song.") { }
    public InvalidSongException(string message) : base(message) { }
}

public class InvalidArtistNameException : InvalidSongException
{
    public InvalidArtistNameException() : base("Artist name should be between 3 and 20 symbols.") { }
}

public class InvalidSongNameException : InvalidSongException
{
    public InvalidSongNameException() : base("Song name should be between 3 and 30 symbols.") { }
}

public class InvalidSongLengthException : InvalidSongException
{
    public InvalidSongLengthException() : base("Invalid song length.") { }
    public InvalidSongLengthException(string message) : base(message) { }
}

public class InvalidSongMinutesException : InvalidSongLengthException
{
    public InvalidSongMinutesException() : base("Song minutes should be between 0 and 14.") { }
}

public class InvalidSongSecondsException : InvalidSongLengthException
{
    public InvalidSongSecondsException() : base("Song seconds should be between 0 and 59.") { }
}