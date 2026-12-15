using Android.Content;
using LinkDropper.Logging;

namespace LinkDropper.Handlers;

[Activity(Exported = true, NoHistory = true, ExcludeFromRecents = true, Theme = "@android:style/Theme.Material.NoActionBar")]
[IntentFilter([Intent.ActionView], Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable }, DataSchemes = new[] { "http", "https", "market" })]
public sealed class LinkSinkActivity : Activity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        HandleIncomingIntent(Intent);
    }

    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        HandleIncomingIntent(intent);
    }

    private void HandleIncomingIntent(Intent? intent)
    {
        string? url = intent?.DataString;
        Logger.Debug($"intent?.DataString: ${url ?? "null"}");
        // SettingsStore settingsStore = new(this);
        // AppSettings settings = settingsStore.Load();

        // if (settings.Enabled)
        // {
        //     BlockedUrlEntry? match = UrlMatcher.FindMatch(url, settings.BlockedUrls);
        //     if (match is not null)
        //     {
        //         Logger.Debug($"BLOCKED pattern={match.Pattern}; url={url ?? "(empty)"}");
        //     }
        //     else
        //     {
        //         Logger.Debug($"IGNORED url={url ?? "(empty)"}");
        //     }
        // }
        // else
        // {
        //     Logger.Debug($"DISABLED url={url ?? "(empty)"}");
        // }

        FinishAndRemoveTask();
    }
}
