
namespace InspectorManagementApplication.Views;

public partial class InspectorProfilePage : ContentPage
{
    public InspectorProfilePage()
    {
        InitializeComponent();
    }

    private async void OnAboutClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AboutPage));
    }

    private async void OnDiagnosticsClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(DiagnosticsPage));
    }

    private async void OnTestErrorClicked(object? sender, EventArgs e)
    {
        await Shell.Current.Navigation.PushAsync(
            Application.Current!.Handler!.MauiContext!
                .Services.GetRequiredService<ErrorPage>());
    }
}
