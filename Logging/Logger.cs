using System.IO;
using LinkDropper.Settings;

namespace LinkDropper.Logging;

public static partial class Logger
{
    private enum LogLevel { Debug, Info, Warn, Error }

    public static void Debug(string msg) => Write(LogLevel.Debug, AppConfig.AppName, msg);
    public static void Info(string msg) => Write(LogLevel.Info, AppConfig.AppName, msg);
    public static void Warn(string msg) => Write(LogLevel.Warn, AppConfig.AppName, msg);
    public static void Error(string msg) => Write(LogLevel.Error, AppConfig.AppName, msg);

    // Optional per-project hook invoked before every log append.
    // Implemented in other partial declarations of this class; when no
    // implementation exists, the compiler erases the call site entirely.
    static partial void BeforeAppend();

    private static void Write(LogLevel level, string tag, string msg)
    {
        BeforeAppend();

        // Android.Util.Log output - use explicit tag for logcat filtering
        // e.g.: adb logcat "LinkDropper:D" "*:S"
        switch (level)
        {
            case LogLevel.Debug: Android.Util.Log.Debug(tag, msg); break;
            case LogLevel.Info: Android.Util.Log.Info(tag, msg); break;
            case LogLevel.Warn: Android.Util.Log.Warn(tag, msg); break;
            case LogLevel.Error: Android.Util.Log.Error(tag, msg); break;
        }

        AppendToFile(level, tag, msg);
        if (level > LogLevel.Debug) ShowToast(level, tag, msg);
    }

    private static void ShowToast(LogLevel level, string tag, string msg)
    {
        // Show toast safely on Main UI thread
        Application.SynchronizationContext.Post(_ =>
        {
            try
            {
                ToastLength length = level == LogLevel.Error ? ToastLength.Long : ToastLength.Short;
                Toast.MakeText(Application.Context, msg, length)?.Show();
            }
            catch (Exception ex)
            {
                // Prevent crashes in case of detached execution context.
                Android.Util.Log.Error(tag, $"ToastErr {ex.GetType().Name}: {ex.Message}");
            }
        }, null);
    }

    private static void AppendToFile(LogLevel level, string tag, string msg)
    {
        string path = AppConfig.LogPath;
        if (string.IsNullOrEmpty(path)) return;

        try
        {
            string output = $"[{DateTime.Now:MM/dd HH:mm:ss} {level}] {msg}";
            File.AppendAllText(path, $"\n{output}");
        }
        catch (Exception ex)
        {
            // Logging must never crash the app (storage full, permission, etc.)
            Android.Util.Log.Error(tag, $"FileLogErr {ex.GetType().Name}: {ex.Message}");
        }
    }

    public static string ReadLog()
    {
        string path = AppConfig.LogPath;
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return string.Empty;

        try
        {
            return File.ReadAllText(path);
        }
        catch (Exception ex)
        {
            Android.Util.Log.Error(AppConfig.AppName, $"ReadLogErr {ex.GetType().Name}: {ex.Message}");
            return string.Empty;
        }
    }

}