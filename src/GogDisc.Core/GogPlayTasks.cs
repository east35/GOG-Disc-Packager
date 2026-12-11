using System.Text.Json;

namespace GogDisc.Core;

public sealed record GogPlayTask(string Name, string Path, string Arguments, string WorkingDirectory, bool IsPrimary);

public static class GogPlayTasks
{
    public static IReadOnlyList<GogPlayTask> Read(string? installDirectory)
    {
        if (string.IsNullOrWhiteSpace(installDirectory) || !Directory.Exists(installDirectory)) return [];
        var tasks = new List<GogPlayTask>();
        try
        {
            foreach (var file in Directory.EnumerateFiles(installDirectory, "goggame-*.info", SearchOption.AllDirectories))
            {
                try
                {
                    using var document = JsonDocument.Parse(File.ReadAllText(file));
                    if (!document.RootElement.TryGetProperty("playTasks", out var entries) || entries.ValueKind != JsonValueKind.Array) continue;
                    var root = System.IO.Path.GetDirectoryName(file)!;
                    foreach (var entry in entries.EnumerateArray())
                    {
                        try
                        {
                            string Text(string key) => entry.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : "";
                            if (!Text("category").Equals("game", StringComparison.OrdinalIgnoreCase) || !Text("type").Equals("FileTask", StringComparison.OrdinalIgnoreCase)) continue;
                            var path = SafePaths.ResolveUnderRoot(root, Text("path").Replace('\\', '/'));
                            if (!File.Exists(path) || !System.IO.Path.GetExtension(path).Equals(".exe", StringComparison.OrdinalIgnoreCase)) continue;
                            var working = Text("workingDir");
                            var directory = string.IsNullOrWhiteSpace(working) || working == "." ? root : SafePaths.ResolveUnderRoot(root, working.Replace('\\', '/'));
                            if (!Directory.Exists(directory)) continue;
                            var primary = entry.TryGetProperty("isPrimary", out var flag) && flag.ValueKind == JsonValueKind.True;
                            var name = Text("name");
                            tasks.Add(new(string.IsNullOrWhiteSpace(name) ? System.IO.Path.GetFileNameWithoutExtension(path) : name, path, Text("arguments"), directory, primary));
                        }
                        catch (Exception ex) when (ex is InvalidDataException or ArgumentException or InvalidOperationException) { }
                    }
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        return tasks.DistinctBy(task => (task.Path.ToLowerInvariant(), task.Arguments, task.WorkingDirectory.ToLowerInvariant())).OrderByDescending(task => task.IsPrimary).ThenBy(task => task.Name).ToList();
    }
}
