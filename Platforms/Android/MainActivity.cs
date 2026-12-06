using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Activity;
using MauiApplication = Microsoft.Maui.Controls.Application;

namespace BuildBudget;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    WindowSoftInputMode = Android.Views.SoftInput.AdjustResize,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation |
        ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize |
        ConfigChanges.Density)]
public sealed class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        OnBackPressedDispatcher.AddCallback(this, new InAppBackCallback());
    }

    private sealed class InAppBackCallback() : OnBackPressedCallback(true)
    {
        public override void HandleOnBackPressed()
        {
            if (MauiApplication.Current?.Windows.FirstOrDefault() is IWindow window)
                window.BackButtonClicked();
        }
    }
}
