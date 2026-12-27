using Android.Views;
using LinkDropper.Settings;

namespace LinkDropper;

/* dotnet publish -c Release /p:AndroidKeyStore=false\
&& adb install -r ./bin/Release/net10.0-android/publish/com.companyname.$(basename "$PWD")-Signed.apk

adb logcat "$(basename "$PWD"):D" "*:S"
*/

/*
dotnet publish -c Debug /p:AndroidKeyStore=false \
&& adb install -r ./bin/Debug/net10.0-android/publish/com.companyname.$(basename "$PWD")-Signed.apk \
&& adb shell run-as com.companyname.LinkDropper cat files/Logging/Log.txt
*/

[Activity(Label = "@string/app_name", MainLauncher = true)]
public class MainActivity : Activity
{
    protected override void OnCreate(Bundle? state)
    {
        base.OnCreate(state);
        AppConfig.Initialize(this);
        SetContentView(Resource.Layout.activity_main);
        CreateUI();
    }

    private void CreateUI()
    {
        LinearLayout? root = FindViewById<LinearLayout>(Resource.Id.rootLayout);
        if (root == null) return;
        // ~~  ~~ //
    }
}