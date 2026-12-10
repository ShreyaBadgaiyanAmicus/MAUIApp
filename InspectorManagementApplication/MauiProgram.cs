
using InspectorManagementApplication.Configuration;
using InspectorManagementApplication.Repositories;
using InspectorManagementApplication.Services;
using InspectorManagementApplication.ViewModels;
using InspectorManagementApplication.Views;
using Microsoft.Extensions.Logging;
#if ANDROID
using InspectorManagementApplication.Platforms.Android;
#elif IOS
using InspectorManagementApplication.Platforms.iOS;
#endif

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
            // Logging registrations
            // ------------------------------------

            string logFilePath = Path.Combine(
                FileSystem.AppDataDirectory,
                "application.log");

            builder.Logging.AddProvider(
                new FileLoggerProvider(logFilePath));

            builder.Logging.SetMinimumLevel(LogLevel.Debug);

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // ------------------------------------
            // Database registrations
            // ------------------------------------

            builder.Services.AddSingleton<InspectionDatabase>();

            // ------------------------------------
            // Repository registrations
            // ------------------------------------

            builder.Services.AddSingleton<
                IInspectionRepository,
                SqliteInspectionRepository>();

            // ------------------------------------
            // Service registrations
            // ------------------------------------

            builder.Services.AddSingleton<AuthSessionService>();

#if ANDROID
            builder.Services.AddSingleton<
                ISubmitFeedbackService,
                AndroidSubmitFeedbackService>();
#elif IOS
            builder.Services.AddSingleton<
                ISubmitFeedbackService,
                IosSubmitFeedbackService>();
#else
            builder.Services.AddSingleton<
                ISubmitFeedbackService,
                NoOpSubmitFeedbackService>();
#endif

            builder.Services.AddSingleton<
                IConnectivityService,
                ConnectivityService>();

            builder.Services.AddSingleton<InspectionSyncService>();

            builder.Services.AddTransient<InspectionFileService>();

            // ------------------------------------
            // API service registrations
            // ------------------------------------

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
            builder.Services.AddTransient<AboutPage>();
            builder.Services.AddTransient<ErrorPage>();
            builder.Services.AddTransient<DiagnosticsPage>();

            // ------------------------------------
            // Shell registration
            // ------------------------------------

            builder.Services.AddSingleton<AppShell>();

#if DEBUG
            builder.Services.AddSingleton<PerformanceTestDataSeeder>();
#endif

            return builder.Build();
        }
    }
}
