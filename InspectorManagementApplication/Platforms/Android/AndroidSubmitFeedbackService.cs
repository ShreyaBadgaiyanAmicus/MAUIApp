using Android.Content;
using Android.OS;
using InspectorManagementApplication.Services;
using Microsoft.Maui.ApplicationModel;

namespace InspectorManagementApplication.Platforms.Android;

public sealed class AndroidSubmitFeedbackService : ISubmitFeedbackService
{
    public void PerformSuccessFeedback()
    {
        Vibrator? vibrator = GetVibrator();
        if (vibrator?.HasVibrator != true)
            return;

        if (OperatingSystem.IsAndroidVersionAtLeast(26))
        {
            vibrator.Vibrate(
                VibrationEffect.CreateOneShot(
                    80,
                    VibrationEffect.DefaultAmplitude));
        }
        else
        {
            vibrator.Vibrate(80);
        }
    }

    private static Vibrator? GetVibrator()
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(31))
        {
            VibratorManager? manager =
                Platform.AppContext.GetSystemService(
                    Context.VibratorManagerService) as VibratorManager;
            return manager?.DefaultVibrator;
        }

        return Platform.AppContext.GetSystemService(Context.VibratorService)
            as Vibrator;
    }
}
