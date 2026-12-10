# Architecture

## Overview

Inspector Management Application is a .NET MAUI single-project app. Shared pages, ViewModels, domain models, persistence, synchronization, and application services are used across platforms. Platform-specific behavior is kept under `Platforms` and selected through dependency injection or MAUI APIs.

## Layers

| Layer | Folders / files | Responsibility |
|---|---|---|
| Presentation | `Views/`, `Views/Controls/`, `AppShell.xaml`, `AppShell.xaml.cs` | MAUI pages and reusable controls; presents login, dashboard, inspection list/detail/form, profile, About, Diagnostics, and friendly error screens. Shell owns authenticated routes and tab navigation. |
| ViewModel / application interaction | `ViewModels/`, `Commands/` | Holds screen state, validation, filtering, and async commands. Coordinates repositories and services without embedding database or HTTP implementation details in the views. |
| Domain / contracts | `Models/`, `DTOs/`, `Mappers/`, `Repositories/IInspectionRepository.cs`, `Services/IApiService.cs` | Defines inspections and notes, API transfer shapes, mapping, and persistence/API contracts. `Inspection.PhotoPath` is a device-local value and is excluded from the API contract. |
| Infrastructure | `Repositories/`, `Services/`, `Configuration/`, `MockApi/` | SQLite storage and migrations, HTTP API access, offline synchronization, connectivity, session storage, import/export, file logging, and API configuration/mock data. |
| Platform integration | `Platforms/Android/`, `Platforms/iOS/`, `Platforms/MacCatalyst/`, `Platforms/Windows/` | Native app entry/configuration and platform-specific implementations. Android and iOS provide their own successful-submit haptic feedback; other targets use a no-op implementation. |
| Shared assets | `Resources/` | Images, fonts, icons, splash screen, and shared styles used by the MAUI UI. |

## Important project files

- `MauiProgram.cs` creates the MAUI app and configures logging, HTTP, and dependency-injection registrations.
- `App.xaml` and `App.xaml.cs` define application resources, initialize the window, restore or require authentication, and register global managed exception handlers.
- `AppShell.xaml` and `AppShell.xaml.cs` define tabs, authenticated navigation, and hidden routes such as Diagnostics.
- `InspectorManagementApplication.csproj` declares target frameworks, platform settings, resources, and package dependencies.

## Dependency injection and lifetimes

`MauiProgram.cs` registers the SQLite database, repository, session and synchronization services as shared services. Pages and screen ViewModels are generally transient so their UI state is not unintentionally shared. `IApiService` is registered as a typed `HttpClient`. `ISubmitFeedbackService` resolves to the Android, iOS, or no-op implementation at build time. File logging writes `application.log` under the app's private `FileSystem.AppDataDirectory`.

## Inspection save and synchronization flow

1. `InspectionListPage` binds its `CollectionView`, search field, status filter, and refresh command to `InspectionListViewModel`.
2. The ViewModel loads local inspections through `IInspectionRepository`. Search and status filtering are applied to the loaded list for display. It can then refresh from the API in the background without blocking the initial local display.
3. Selecting a row navigates to `InspectionDetailPage`; the detail ViewModel loads the selected inspection and its local notes. The edit action opens the shared `NewInspectionPage` with the inspection pre-populated.
4. The create/edit form validates fields and writes the inspection to SQLite through `IInspectionRepository`, setting `PendingSync = true`. A new camera/gallery selection is copied into app-private storage and its local path is stored in `PhotoPath`.
5. The form closes after the local save. `InspectionSyncService` asynchronously checks connectivity and processes pending rows: it POSTs inspections without a `RemoteId`, PUTs inspections with one, and marks a row synchronized only after a successful API operation. Failed/offline rows remain pending for a later retry.
6. The list reloads from SQLite after synchronization status changes. Photo paths stay local and are intentionally not sent as device-specific paths to the API; server-side photo transfer would require an upload endpoint and a separate contract.

## Authentication and navigation flow

At launch, `App` reads the serialized token and expiry from `SecureStorage` through `AuthSessionService`. A valid session opens `AppShell`; otherwise the app presents `LoginPage`. `AppShell` checks session validity before Shell navigation, monitors expiry, and redirects to login if the session becomes invalid. Logout clears the stored session. Authentication currently uses demo credentials and a locally generated token, not a server-issued identity token.

## Logging and error flow

`MauiProgram` configures `ILogger` and a custom file provider. `App` hooks `AppDomain.CurrentDomain.UnhandledException` and `TaskScheduler.UnobservedTaskException`, records technical details to logs, and directs recoverable failures to a friendly `ErrorPage`. `DiagnosticsPage` is registered as a route without a visible tab and displays recent entries from the app-private log. Fatal process termination and native crashes cannot be guaranteed to recover through managed handlers; production monitoring would need a crash-reporting service and platform-specific integrations.
