using Android.Content;
using LinkDropper.Logging;
using LinkDropper.Settings;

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
        AppConfig.Initialize(this);
        string? url = intent?.DataString;
        Logger.Debug($"url: {url ?? "null"}");
        
        FinishAndRemoveTask();
    }
}
