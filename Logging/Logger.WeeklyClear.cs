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
        // Calculate start of current week (Monday 00:00 local time)
        int daysSinceMonday = ((int)now.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
        DateTime currentWeekStart = now.Date.AddDays(-daysSinceMonday);

        // Get file's last write time and normalize to local time for consistent comparison
        DateTime fileWriteTime = File.GetLastWriteTime(AppConfig.LogPath);
        if (fileWriteTime.Kind == DateTimeKind.Unspecified)
        {
            // Treat unspecified as local time
            fileWriteTime = new DateTime(fileWriteTime.Ticks, DateTimeKind.Local);
        }

        // If file was last written this week or later, don't clear
        if (fileWriteTime >= currentWeekStart) return;

        // Clear the log file for a new week
        File.WriteAllText(AppConfig.LogPath, string.Empty);
    }
}
