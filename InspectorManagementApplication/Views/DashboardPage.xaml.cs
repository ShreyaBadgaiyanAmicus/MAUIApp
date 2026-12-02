
using InspectorManagementApplication.ViewModels;

namespace InspectorManagementApplication.Views;

public partial class DashboardPage : ContentPage
{
    private readonly DashboardViewModel _viewModel;

    public DashboardPage(DashboardViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    // Load dashboard statistics whenever the page appears.
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.LoadDashboardAsync();
    }

    // Navigate to the Profile tab.
    private async void OnProfileClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ProfilePage");
    }

    // Navigate to the Inspections tab.
    private async void OnShowAllClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//InspectionListPage");
    }
}
