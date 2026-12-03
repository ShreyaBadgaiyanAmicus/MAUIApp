
using System.ComponentModel;
using InspectorManagementApplication.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace InspectorManagementApplication.Views;

public partial class LoginPage : ContentPage
{
    private readonly LoginViewModel _viewModel;
    private readonly IServiceProvider _serviceProvider;

    public LoginPage(
        LoginViewModel viewModel,
        IServiceProvider serviceProvider)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _serviceProvider = serviceProvider;

        _viewModel.PropertyChanged += OnViewModelPropertyChanged;

        BindingContext = _viewModel;
    }

    private void OnTogglePasswordVisibilityClicked(
        object? sender,
        EventArgs e)
    {
        PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
        PasswordVisibilityButton.Text =
            PasswordEntry.IsPassword ? "Show" : "Hide";
    }

    private void OnViewModelPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(LoginViewModel.LoginMessage) &&
            _viewModel.LoginMessage == "Login successful!")
        {
            _viewModel.PropertyChanged -= OnViewModelPropertyChanged;

            var window = Application.Current?.Windows.FirstOrDefault();

            if (window != null)
            {
                window.Page =
                    _serviceProvider.GetRequiredService<AppShell>();
            }
        }
    }
}
