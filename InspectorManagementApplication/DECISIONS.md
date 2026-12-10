
# Architecture Decisions

This document explains the architectural decisions made during the development of the Inspector Management Application, particularly regarding Dependency Injection (DI) and service lifetimes.

## 1. Dependency Injection

The application uses the built-in .NET MAUI Dependency Injection container to manage the creation and lifetime of pages, ViewModels, and services.

Dependency Injection helps achieve:
- Loose coupling between application components.
- Easier unit testing through interface-based dependencies.
- Centralized service registration.
- Better maintainability and separation of responsibilities.

The following interfaces are used:

| Interface | Responsibility |
|---|---|
| `IInspectionRepository` | Defines local inspection data operations. |
| `IApiService` | Defines operations for communicating with the backend API. |
| `IStorageService` | Defines local storage and JSON import/export operations. |

## 2. Service Lifetime Decisions

.NET MAUI supports three main service lifetimes: Singleton, Transient, and Scoped.

### 2.1 Singleton

A Singleton service is created once and reused throughout the application's dependency injection container lifetime.

The following registrations use Singleton:

| Service | Reason |
|---|---|
| `InspectionDatabase` | Maintains one shared SQLite database connection and initialization lifecycle. |
| `IInspectionRepository` / `SqliteInspectionRepository` | Reuses the same repository and shared database dependency throughout the application. |
| `AppShell` | Maintains a single application navigation shell. |

**Reason for choosing Singleton:**

The SQLite database should have one shared connection owner and initialization process. Reusing the database instance avoids creating unnecessary database connections and reduces the possibility of connection contention.

### 2.2 Transient

A Transient service is created every time it is requested from the dependency injection container.

The following registrations use Transient:

| Component | Reason |
|---|---|
| `LoginPage` | A fresh page instance is created whenever the login page is resolved. |
| `DashboardPage` | Avoids unnecessarily retaining page-specific UI state. |
| `InspectionListPage` | Provides a fresh page instance when resolved. |
| `InspectionDetailPage` | Each resolved detail page can represent a separate inspection. |
| `NewInspectionPage` | A new page instance provides a fresh inspection-entry workflow. |
| `InspectorProfilePage` | Creates a fresh page instance when required. |
| `LoginViewModel` | Keeps login form state independent. |
| `DashboardViewModel` | Provides a fresh ViewModel instance when resolved. |
| `InspectionListViewModel` | Avoids sharing search and selection state between separate resolutions. |
| `InspectionDetailViewModel` | Keeps the selected inspection state independent. |
| `NewInspectionViewModel` | Ensures a new inspection form starts with fresh form state. |

**Reason for choosing Transient:**

Pages and ViewModels contain UI-related state. Creating fresh instances helps prevent accidental sharing of form values, selections, and other page-specific state.

### 2.3 Scoped

A Scoped service is created once per dependency injection scope and reused within that scope.

.NET MAUI does not automatically create a new scope for every page navigation or user interaction, unlike ASP.NET Core, where a scope is normally created for each HTTP request.

**Decision:**

The current application does not require a Scoped service because none of its existing services has a genuine per-workflow or per-operation lifetime requirement.

Registering an arbitrary service as Scoped only to demonstrate the lifetime would add unnecessary complexity.

If a future feature requires a group of services to share state during one specific workflow, an explicit DI scope can be created and disposed of when that workflow ends.

## 3. SQLite Database Lifetime

`InspectionDatabase` is registered as Singleton because it owns the shared `SQLiteAsyncConnection` and database initialization process.

`SqliteInspectionRepository` is also registered as Singleton and receives the shared database instance through constructor injection.

This ensures that database operations use the same initialized database connection owner.

## 4. API and Storage Service Registration

The application defines the following service contracts:

- `IApiService` for backend API operations.
- `IStorageService` for local storage and JSON import/export operations.

Their concrete implementations will be registered with the dependency injection container when their respective features are implemented.

This avoids registering interfaces without concrete implementations.

## 5. Summary

| Component | Lifetime | Decision |
|---|---|---|
| `InspectionDatabase` | Singleton | Shared database connection and initialization |
| `IInspectionRepository` | Singleton | Shared repository using the database |
| `AppShell` | Singleton | Single application navigation shell |
| Pages | Transient | Fresh UI page instances |
| ViewModels | Transient | Independent page-specific state |
| Future API service | To be decided | Based on HttpClient and service dependencies |
| Future storage service | To be decided | Based on storage implementation and dependencies |
| Scoped services | Not currently used | No genuine scope requirement |

These lifetime decisions aim to provide predictable object management, efficient resource usage, and maintainable application architecture.


## Decision: Preferences and SecureStorage

### 1. Preferences for Application Settings

**Decision:** Use `Preferences` to store the last selected Shell tab and inspection status filter.

**Reason:**
- These values are non-sensitive application settings.
- Preferences provides simple key-value storage.
- Values persist across application restarts.
- It avoids requiring users to reselect their previous options every time they open the application.

**Stored values:**
- `LastSelectedTab`: Remembers Dashboard, Inspections, or Profile.
- `LastStatusFilter`: Remembers All, Pending, In Progress, or Completed.

### 2. SecureStorage for Authentication

**Decision:** Use MAUI `SecureStorage` to store the authentication session token.

**Reason:**
- Authentication tokens are sensitive information.
- SecureStorage uses platform-specific secure storage mechanisms.
- The application can retrieve the saved token during startup and restore the user's session.

### 3. Why Passwords Are Never Stored in Preferences

**Decision:** Never store passwords in Preferences.

**Reason:**
- Preferences is intended for ordinary application settings, not secrets.
- Passwords stored as ordinary preferences are not protected to the same standard as secrets stored through SecureStorage.
- Persisting passwords unnecessarily increases security risks.

The application stores the session token in SecureStorage instead of saving the user's password.

### 4. Automatic Login and Session Expiration

**Decision:** Store the demo token and its UTC expiry together in SecureStorage. The current demo session lasts eight hours.

**Behaviour:**
1. Display a temporary loading screen while reading the saved session.
2. Restore the main Shell only when the stored session is well-formed and unexpired; otherwise clear it and show Login.
3. Revalidate on app resume, block Shell navigation without a valid in-memory session, and redirect to Login when an active session expires.
4. Logout clears the stored session and replaces the Shell with Login.

### 5. Demo Authentication Limitation

The application still uses hardcoded demonstration credentials and generates a local session token after successful login. The expiry is enforced locally; the token is not issued or validated by a server, and so it does not provide production authentication or server-side revocation.

A production version must authenticate against an identity service, store its issued access/refresh credentials securely, validate or refresh them according to the provider's protocol, and handle revocation and server-side authorization. Expiry of this demo token should not be mistaken for backend token validation.


## Decision: Logging and Exception Handling

### 1. Logging Framework

**Decision:** Use the built-in .NET `Microsoft.Extensions.Logging` framework with `ILogger<T>`.

**Reason:**
- Provides structured logging.
- Supports different logging levels.
- Integrates with dependency injection.
- Makes application errors easier to investigate.

### 2. File-Based Logging

**Decision:** Implement a custom `FileLoggerProvider` that writes logs to `application.log` inside `FileSystem.AppDataDirectory`.

**Reason:**
- Logs persist across application restarts.
- The application does not require an external logging server.
- The Diagnostics page can display the stored logs.

### 3. Logging Levels

| Level | Purpose |
|---|---|
| Debug | Detailed information for development and troubleshooting. |
| Information | Normal application events and successful operations. |
| Warning | Unexpected situations that do not necessarily stop the application. |
| Error | Failed operations and exceptions. |
| Critical | Severe errors that may cause application termination. |

### 4. Global Exception Handling

**Decision:** Register global exception handlers during application initialization.

- `AppDomain.CurrentDomain.UnhandledException` records unhandled application exceptions.
- `TaskScheduler.UnobservedTaskException` records unobserved task exceptions and marks them as observed.
- Recoverable global failures dispatch a replacement page containing a friendly message through the MAUI main thread.
- Technical exception details are written to the private application log, not rendered in the normal UI.

**Reason:**
- Helps identify unexpected application failures.
- Records exception details for debugging.
- Reduces the possibility of unobserved task exceptions going unnoticed.
- Gives users a recoverable screen instead of exposing exception text or a stack trace.

Global handlers cannot guarantee recovery from fatal exceptions or prevent the operating system from terminating the application. Platform-level ANRs and process termination may still occur outside managed exception handling.

### 5. Friendly Error Handling

**Decision:** Display a friendly Error page for recoverable application errors instead of exposing technical exception details to users.

**Reason:**
- Improves user experience.
- Prevents stack traces from appearing in the user interface.
- Keeps technical diagnostic information in private application logs.

### 6. Hidden Diagnostics Page

**Decision:** Register a Diagnostics page as a Shell route without displaying it as a normal application tab.

**Purpose:**
- Read the application log file.
- Display recent log entries.
- Allow developers to inspect application errors and warnings.

### 7. Production Crash Monitoring

For a released application, I would integrate a dedicated crash-reporting service such as Sentry or Firebase Crashlytics, after verifying platform compatibility and obtaining the required user consent/privacy notice.

The integration would:
- Register native Android and iOS crash handlers in addition to the managed .NET handlers.
- Attach the app version, build, platform, and a generated incident identifier.
- Redact credentials, personal data, file paths, and inspection content.
- Upload crashes only after confirming whether the user has opted in.
- Use breadcrumb events for screen navigation and failed network operations.

This would provide:
- Automatic crash and exception reporting.
- Stack traces and diagnostic details.
- Device and application version information.
- Crash trends and release monitoring.
- Alerts for critical production failures.

Sensitive information must be excluded from crash reports, and appropriate privacy controls and retention policies must be implemented.