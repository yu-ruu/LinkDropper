using LinkDropper.Settings;

namespace LinkDropper.Logging;

// Implements the template's optional BeforeAppend hook for this project only:
// clears Log.txt on the first write on or after each Monday 00:00.
// Stateless: derives the last active week from the file's own LastWriteTime,
// so it self-corrects after sleep, reboot, or days without logs.
public static partial class Logger
{
    static partial void BeforeAppend()
    {
        if (!File.Exists(AppConfig.LogPath)) return;
        DateTime now = DateTime.Now;
        int daysSinceMonday = ((int)now.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
        DateTime currentWeekStart = now.Date.AddDays(-daysSinceMonday);
        if (File.GetLastWriteTime(AppConfig.LogPath) >= currentWeekStart) return;
        File.WriteAllText(AppConfig.LogPath, string.Empty);
    }
}
