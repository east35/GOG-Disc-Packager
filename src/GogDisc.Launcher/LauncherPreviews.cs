using System.Windows;
using GogDisc.Core;
namespace GogDisc.Launcher;
internal static class LauncherPreviews
{
    public static void Show(bool extras)
    {
        if (extras)
        {
            var names = new[] { "Manual (English)", "Soundtrack — MP3", "Art book", "Wallpaper collection", "Behind the scenes", "Legacy build — English", "French language pack", "German language pack", "Polish language pack", "Bonus soundtrack — lossless audio", "A longer bonus content title that wraps within the picker without hiding its checkbox", "Classic manual" };
            var files = names.Select((name, index) => new GogAccountFile(index.ToString(), name, "", 0, true)).ToList();
            new ExtrasWindow("Extras picker preview", files, new Dictionary<string, bool> { ["5"] = false, ["6"] = false, ["7"] = false, ["8"] = false }).ShowDialog();
        }
        else
        {
            var tasks = new[] { new GogPlayTask("Star Wars: Empire at War", "", "", "", true), new GogPlayTask("Star Wars: Empire at War — Forces of Corruption", "", "", "", false) };
            new PlayTaskWindow("Launch target preview — selections do not start a game", tasks).ShowDialog();
        }
    }
}
