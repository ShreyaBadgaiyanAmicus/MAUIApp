
using InspectorManagementApplication.Configuration;
using InspectorManagementApplication.Repositories;
using InspectorManagementApplication.Services;
using InspectorManagementApplication.ViewModels;
using InspectorManagementApplication.Views;
using Microsoft.Extensions.Logging;

namespace InspectorManagementApplication
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("Poppins-Regular.ttf", "PoppinsRegular");
                    fonts.AddFont("Poppins-SemiBold.ttf", "PoppinsSemiBold");
                });

            // ------------------------------------
            // Database registrations
            // ------------------------------------

            // Singleton shares one database connection and initialization lifecycle.
            builder.Services.AddSingleton<InspectionDatabase>();

            // Do not register InspectionDatabase as Transient.
            // Multiple instances could create separate connections to the same
            // database, increasing resource usage and locking contention.

            // ------------------------------------
            // Repository registrations
            // ------------------------------------

            // SQLite repository provides persistent inspection storage.
            builder.Services.AddSingleton<
                IInspectionRepository,
                SqliteInspectionRepository>();

            // To switch back to in-memory data, replace the registration above with:
            // builder.Services.AddSingleton<
            //     IInspectionRepository,
            //     FakeInspectionRepository>();

            // ------------------------------------
            // Service registrations
            // ------------------------------------

            // Shared authentication session service.
            builder.Services.AddSingleton<AuthSessionService>();

            // Shared connectivity listener across the application.
            builder.Services.AddSingleton<
                IConnectivityService,
                ConnectivityService>();

            // Shared synchronization service.
            builder.Services.AddSingleton<InspectionSyncService>();

            // Handles JSON export and import operations.
            builder.Services.AddTransient<InspectionFileService>();

            // ------------------------------------
            // API service registrations
            // ------------------------------------

            // Typed HttpClient provides the configured API base URL.
            builder.Services.AddHttpClient<IApiService, ApiService>(
                client =>
                {
                    client.BaseAddress = new Uri(ApiSettings.BaseUrl);
                    client.Timeout = TimeSpan.FromSeconds(30);
                });

            // ------------------------------------
            // ViewModel registrations
            // ------------------------------------

            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<InspectionListViewModel>();
            builder.Services.AddTransient<InspectionDetailViewModel>();
            builder.Services.AddTransient<NewInspectionViewModel>();

            // ------------------------------------
            // Page registrations
            // ------------------------------------

            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<InspectionListPage>();
            builder.Services.AddTransient<InspectionDetailPage>();
            builder.Services.AddTransient<NewInspectionPage>();
            builder.Services.AddTransient<InspectorProfilePage>();

            // ------------------------------------
            // Shell registration
            // ------------------------------------

            builder.Services.AddSingleton<AppShell>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
