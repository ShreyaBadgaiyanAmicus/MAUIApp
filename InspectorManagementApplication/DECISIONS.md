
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

### 4. Automatic Login

**Decision:** Check SecureStorage during application startup.

**Behaviour:**
1. Display a temporary loading screen.
2. Retrieve the saved authentication token.
3. If a token exists, navigate directly to the main application.
4. If no token exists or retrieval fails, display the Login page.

### 5. Demo Authentication Limitation

The current application uses hardcoded demonstration credentials and generates a local session token after successful login.

This token demonstrates secure local storage and automatic session restoration. It is not a real server-issued or validated authentication token.

In a production application, the token should be issued and validated by an authentication server. Token expiration, refresh, and logout handling should also be implemented.