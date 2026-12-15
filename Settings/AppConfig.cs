using System.IO;
using Android.Content;

namespace LinkDropper.Settings;

public static class AppConfig
{
    /// <summary>
    /// LinkDropper
    /// </summary>
    public static string AppName { get; private set; } = string.Empty;
    /// <summary>
    /// com.companyname.LinkDropper
    /// </summary>
    public static string AppId { get; private set; } = string.Empty;

    /// <summary>
    /// /data/user/0/com.companyname.LinkDropper/files/Logging/Log.txt
    /// App-private internal storage log file:
    /// <c>context.FilesDir/Logging/Log.txt</c> (no special Android permission required).
    /// Set by <see cref="Initialize"/>; empty until then.
    /// </summary>
    public static string LogPath { get; private set; } = string.Empty;

    /// <summary>
    /// Call `AppConfig.Initialize(this);` in MainActivity.OnCreate(Bundle? state)
    /// </summary>
    /// <param name="context">MainActivity mainActivity</param>
    public static void Initialize(Context context)
    {
        if (!string.IsNullOrEmpty(AppName)) return;
        AppName = context.GetString(Resource.String.app_name);
        AppId = context.PackageName ?? $"com.companyname.{AppName}";

        LogPath = Path.Combine(context.FilesDir?.AbsolutePath ?? string.Empty, $"{nameof(Logging)}/Log.txt");
        string? logDir = Path.GetDirectoryName(LogPath);
        if (!string.IsNullOrEmpty(logDir))
        {
            Directory.CreateDirectory(logDir);
        }
    }
}