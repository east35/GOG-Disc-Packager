namespace GogDisc.Core;

public static class LauncherMusic
{
    public static long GetSize(string? source)
    {
        if (string.IsNullOrWhiteSpace(source)) return 0;
        if (Path.GetExtension(source).ToLowerInvariant() is not (".mp3" or ".wav"))
            throw new InvalidDataException("Launcher music must be an MP3 or WAV file.");
        if (!File.Exists(source)) throw new FileNotFoundException("Launcher music was not found.", source);
        return new FileInfo(source).Length;
    }

    public static string Copy(string? source, string destinationRoot, long availableBytes = long.MaxValue)
    {
        if (string.IsNullOrWhiteSpace(source)) return "";
        var extension = Path.GetExtension(source).ToLowerInvariant();
        if (extension is not (".mp3" or ".wav")) throw new InvalidDataException("Launcher music must be an MP3 or WAV file.");
        if (!File.Exists(source)) throw new FileNotFoundException("Launcher music was not found.", source);
        if (new FileInfo(source).Length > availableBytes)
            throw new InvalidDataException("The launcher music exceeds the remaining disc space. Choose a smaller audio file or larger disc.");
        var name = "launcher-music" + extension;
        File.Copy(source, Path.Combine(destinationRoot, name), true);
        return name;
    }
}
