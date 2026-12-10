# Assignment 1

## 1. Create a new .NET MAUI application (single project). In the README, explain the project structure in your own words: which files are shared by all platforms, what the Platforms folder contains, and which file starts the app. Run the app on the Android Emulator, and on the iOS Simulator as well where a Mac is available.


## Project Overview

Inspector Management Application is a cross-platform application developed using .NET MAUI. It provides a common codebase for building an application that runs on multiple platforms, including Android, iOS, macOS and Windows.

## Project Structure

The project follows the .NET MAUI single-project structure, where shared code, resources and platform-specific configurations are maintained within one project.

### 1. Shared Files

The following files are shared across supported platforms:

- **App.xaml:** Defines application-level resources, including colors, styles and other shared UI configurations.
- **App.xaml.cs:** Contains the application class and initializes the main application window.
- **AppShell.xaml:** Defines the application's navigation structure using Shell.
- **AppShell.xaml.cs:** Contains the code-behind for the Shell navigation.
- **MauiProgram.cs:** Configures and builds the MAUI application. It is used to register fonts, services, dependencies and other application configurations.
- **InspectorManagementApplication.csproj:** Contains project configuration, target frameworks, dependencies and resource declarations.

### 2. Platforms Folder

The `Platforms` folder contains platform-specific code and configuration required by each operating system.

- **Android:** Contains Android-specific files such as `MainActivity.cs`, `MainApplication.cs` and `AndroidManifest.xml`.
- **iOS:** Contains iOS-specific files such as `AppDelegate.cs` and `Info.plist`.
- **MacCatalyst:** Contains configuration and entry-point files for macOS applications.
- **Windows:** Contains Windows-specific application configuration and entry-point files.

This structure allows the application to reuse shared code while supporting platform-specific functionality when required.

### 3. Resources Folder

The `Resources` folder contains shared assets used throughout the application.

- **AppIcon:** Contains application launcher icons.
- **Fonts:** Contains custom fonts used in the application.
- **Images:** Contains images displayed in the user interface.
- **Raw:** Contains raw assets included with the application.
- **Splash:** Contains splash screen assets displayed while the application starts.
- **Styles:** Contains shared ResourceDictionaries for colors, font sizes, spacing and UI styles.

### 4. Application Startup Flow

The application startup process begins in `MauiProgram.cs`, where the MAUI application is configured and built.

The `App` class in `App.xaml.cs` initializes the application and creates its main window. The window displays the page configured by the application, which in this project is managed through `AppShell`.

The splash screen is displayed during application startup before the main application interface appears.

## Supported Platforms

- Android
- iOS
- MacCatalyst
- Windows


![Inspector Management App running on Android Emulator](Screenshots/Assignment1/task1.png)


## 2. Log a message in each application lifecycle event of your app (for example Created, Activated, Deactivated, Stopped). Run the app, press the Home button, return to it, and close it. Document in a comment block the order in which the events fired and what you would use each one for in a real app.


``` cs

using System.Diagnostics;

namespace InspectorManagementApplication
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            Window window = new Window(new AppShell());

            // Application lifecycle events
            window.Created += (sender, args) =>
                Debug.WriteLine("Lifecycle Event: Created");

            window.Activated += (sender, args) =>
                Debug.WriteLine("Lifecycle Event: Activated");

            window.Deactivated += (sender, args) =>
                Debug.WriteLine("Lifecycle Event: Deactivated");

            window.Stopped += (sender, args) =>
                Debug.WriteLine("Lifecycle Event: Stopped");

            window.Resumed += (sender, args) =>
                Debug.WriteLine("Lifecycle Event: Resumed");

            window.Destroying += (sender, args) =>
                Debug.WriteLine("Lifecycle Event: Destroying");

            return window;
        }
    }
}
```

![Inspector Management App running on Android Emulator](Screenshots/Assignment1/task2.png)

APPLICATION LIFECYCLE OBSERVATIONS

Tested on: Android Emulator

1. Created:
   Raised when the application window is created.
   Real-world use: Initialize application resources.

2. Activated:
   Raised when the application window becomes active.
   Real-world use: Refresh data and enable user interaction.

3. Deactivated:
   Raised when the application loses focus.
   Real-world use: Pause animations and ongoing UI activities.

4. Stopped:
   Raised when the application window is no longer visible.
   Real-world use: Stop unnecessary background operations
   and release resources.

5. Resumed:
   Raised when the application resumes after being stopped.
   Real-world use: Refresh visible content and resume activities.

6. Destroying:
   Raised when the native window is being destroyed.
   Real-world use: Clean up event subscriptions and resources.

Observed event sequence:
[Write the actual sequence obtained during testing.]

Note: Lifecycle event order and termination behavior
can vary depending on the platform and operating system.


## 3. Create InspectorProfilePage in XAML showing a photo (Image), name, employee ID, role, email and phone, and an Edit button. No wireframe is given, so you design the layout using VerticalStackLayout and HorizontalStackLayout.

<img src="Screenshots/Assignment1/task3.png"
     alt="CollectionView running on Android Emulator"
     width="300" />


## 4. Make sure no content is hidden behind the notch, status bar or home indicator. Document what you did to handle the safe area and why it was needed.

### Safe Area Handling

**Implementation:**
- Set `SafeAreaEdges="All"` on the root `ContentPage` of the application pages.
- This allows .NET MAUI to automatically apply the required insets.

**Why was it needed?**

Modern Android devices have system UI elements such as the status bar, navigation bar, gesture area and display cutouts. Without safe-area handling, application content may overlap these areas and become difficult to see or interact with.

**Result:**

The application content stays within the visible screen area, avoiding overlap with system UI elements and the keyboard.

## 5. Create DashboardPage using a Grid: four summary cards (Total, Pending, In Progress, Completed) with hardcoded counts for now, and a 'Today's inspections' area. Show priority tags (High, Medium, Low) in a FlexLayout so that they wrap onto the next line when there is no room. In a comment, explain where you used Auto, * (star) and absolute sizes in your row and column definitions and why.

<img src="Screenshots/Assignment1/task5.png"
     alt="CollectionView running on Android Emulator"
     width="300" />

### Grid Sizing Explanation

The Dashboard uses `Auto`, `*` (star), and absolute sizing in its Grid row and column definitions.

- **Auto sizing:** Used in `RowDefinitions="Auto,*,1"` for the dashboard header. The header takes only the height required by its content, avoiding unnecessary empty space.

- **Star (*) sizing:** Used in `RowDefinitions="Auto,*,1"` for the ScrollView. It occupies the remaining available screen height. Also used in `ColumnDefinitions="*,*"` to divide the summary cards into two equal-width columns.

- **Absolute sizing:** Used in the third row of `RowDefinitions="Auto,*,1"` to reserve a fixed 1-unit height for the bottom divider. This keeps the divider's size consistent.

- **Auto column sizing:** Used in `ColumnDefinitions="*,Auto"` for inspection cards. The inspection title takes the available width, while the priority badge takes only the space it needs.

These sizing options make the dashboard responsive and help its content adjust to different screen sizes.

## 6. Test the layout in portrait and landscape and on a small and a large emulator. Nothing may be clipped or overlapping. Save before and after screenshots in a /docs folder and note what you had to change.

### Testing Devices

The dashboard was tested on two Android emulator profiles:

- **Small Device:** Pixel 4a
- **Large Device:** Pixel 9

Both devices were tested in portrait and landscape orientations.

### Test Results

| Device | Orientation | Result |
|---|---|---|
| Pixel 4a | Portrait | Passed |
| Pixel 4a | Landscape | Passed |
| Pixel 9 | Portrait | Passed |
| Pixel 9 | Landscape | Passed |

### Observations

- Dashboard content remains readable across different screen sizes.
- Summary cards maintain a two-column layout.
- Inspection details are displayed correctly.
- The `ScrollView` allows users to scroll vertically when content exceeds the available screen height.
- No horizontal clipping or major layout issues were observed.
- The layout works in both portrait and landscape orientations.

### Conclusion

Responsive testing was completed successfully on small and large Android emulator profiles.

<img src="Screenshots/Assignment1/task6_small1.png"
     alt="CollectionView running on Android Emulator"
     width="300" />

<img src="Screenshots/Assignment1/task6_small2.png"
     alt="ListView running on Android Emulator"
     width="300" />

<img src="Screenshots/Assignment1/task6_large1.png"
     alt="CollectionView running on Android Emulator"
     width="300" />

<img src="Screenshots/Assignment1/task6_large2.png"
     alt="ListView running on Android Emulator"
     width="300" />

## 7. Create InspectionListPage using a CollectionView with at least 10 hardcoded inspections (title, site, status, scheduled date) and an ItemTemplate. Highlight the selected item. Then build the same list once using a ListView and write a short comparison: which one would you choose for a list of 1,000 items, and why?

<img src="Screenshots/Assignment1/task7_1.png"
     alt="CollectionView running on Android Emulator"
     width="300" />

<img src="Screenshots/Assignment1/task7_2.png"
     alt="ListView running on Android Emulator"
     width="300" />

### Implementation

Created two inspection list pages using the same `Inspection` model and 10 hardcoded inspection records.

**1. CollectionView**
- Displays inspections using an `ItemTemplate`.
- Supports single-item selection.
- Highlights the selected item using Visual States.
- Provides better performance for larger data collections.

**2. ListView**
- Displays the same 10 inspection records.
- Uses `ViewCell` and an `ItemTemplate`.
- Included for comparison with CollectionView.

### CollectionView vs ListView

| Feature | CollectionView | ListView |
|---|---|---|
| Performance | Better for large lists | Less efficient for large lists |
| Layout | Supports flexible layouts | Primarily list-based |
| Selection | Supports item selection | Supports item selection |
| Status | Recommended for modern MAUI apps | Deprecated |

### Which would I choose for 1,000 items?

I would choose **CollectionView** because it provides better performance, supports flexible layouts, and is the recommended control for displaying collections in modern .NET MAUI applications.

ListView is deprecated, so CollectionView is the better choice for new applications.


## 8. Use at least five different common controls across your pages (for example Label, Button, Entry, Image, Picker, Switch, DatePicker). Include an image and a custom font added through the project's Resources.

<img src="Screenshots/Assignment1/task8.png"
     alt="ListView running on Android Emulator"
     width="300" />

## 9. Move every colour, font size and spacing value into a ResourceDictionary. No page may contain a hardcoded colour. Use StaticResource and define at least one implicit style and two explicit styles.


Centralized colours, font sizes, and spacing values using shared ResourceDictionaries.

### Implementation

- Used `Colors.xaml` for colour definitions.
- Used `FontSizes.xaml` for font sizes and Poppins font families.
- Used `Spacing.xaml` for padding and spacing values.
- Applied resources throughout the pages using `StaticResource`.
- Removed hardcoded colour, font-size, and spacing values from page XAML.
- Created implicit styles for controls such as Label, Button, Entry, and Picker.
- Created explicit styles including `PageTitleStyle` and `PrimaryButtonStyle`.

### Result

Achieved consistent styling and typography across the Dashboard, Profile, and Inspection List pages. Changes to shared resources can now be applied throughout the application.


## 10. Create a reusable custom control StatusBadge (a ContentView with a bindable Status property) that shows Pending, In Progress or Completed in a different colour. Use it on the list and on the dashboard. Create a ControlTemplate for a card and use it on both the dashboard and the profile page.

<img src="Screenshots/Assignment1/task10.png"
     alt="ListView running on Android Emulator"
     width="300" />

## 11. Write REFACTOR.md: list at least 3 places where you removed duplicated XAML or simplified a layout, with a short before and after for each.

``` REFRACTOR.md ```


# Assignment 2

## 1. Create Models, ViewModels and Views folders and an Inspection model (Id, Title, SiteName, Status, Priority, ScheduledOn, InspectorName, Notes). Write a BaseViewModel that implements INotifyPropertyChanged yourself. Do not use a toolkit or source generator in this assignment.

### Project Structure
Created separate folders to organize the application:
- **Models:** Contains the Inspection model.
- **Views:** Contains the UI pages.
- **ViewModels:** Contains presentation logic and data-binding properties.

### Inspection Model
Created an `Inspection` model with the following properties:
- Id
- Title
- SiteName
- Status
- Priority
- ScheduledOn
- InspectorName
- Notes

### BaseViewModel
Implemented a custom `BaseViewModel` class that implements `INotifyPropertyChanged` without using MVVM Toolkit or source generators.

It includes:
- `PropertyChanged` event to notify the UI about property changes.
- `OnPropertyChanged()` method to raise notifications.
- `SetProperty()` helper method to update backing fields and notify the UI only when values change.

This provides a reusable foundation for the application's ViewModels.


## 2. Create InspectionListViewModel with an ObservableCollection of inspections and bind InspectionListPage to it. The code-behind may contain only InitializeComponent and the BindingContext assignment. Experiment: replace the ObservableCollection with a plain List and add an item at runtime. Document what happens and why.

### ViewModel Implementation
Created `InspectionListViewModel`, inheriting from `BaseViewModel`.

- Used `ObservableCollection<Inspection>` to store inspection records.
- Moved all 10 sample inspection records from `InspectionListPage` into the ViewModel.
- Added inspection properties such as `Id`, `Title`, `SiteName`, `Status`, `Priority`, and `ScheduledOn`.

### Binding InspectionListPage
- Set the page's `BindingContext` to an instance of `InspectionListViewModel`.
- Bound both `CollectionView` and `ListView` to the `Inspections` collection using `ItemsSource="{Binding Inspections}"`.
- Updated XAML bindings to match the renamed model properties `SiteName` and `ScheduledOn`.
- Removed hardcoded inspection data and `ItemsSource` assignments from the page constructor.

### ObservableCollection vs List Experiment

| ObservableCollection | List |
|---|---|
| Notifies the UI when items are added or removed. | Does not notify the UI when items are added or removed. |
| Automatically updates a bound collection control when the collection changes. | The UI does not automatically reflect collection changes. |

**Observation:** Both collections display the initial inspection records correctly because the data is available when the page is bound.

However, when a new inspection is added at runtime, `ObservableCollection` automatically notifies the UI and displays the new item. A plain `List` does not provide collection-change notifications, so the UI does not automatically update.

**Conclusion:** `ObservableCollection` is preferred for data-bound collections when items may be added or removed dynamically.

## 3. Add an IsBusy property. Load the list with a simulated 2-second delay and show an ActivityIndicator while loading. In the README, describe which responsibilities sit in the Model, the View and the ViewModel in your app.

### IsBusy and Asynchronous Loading
- Added an `IsBusy` property to `InspectionListViewModel` to track the loading state.
- Implemented `LoadInspectionsAsync()` to simulate data loading using `Task.Delay(2000)`.
- Set `IsBusy` to `true` before loading and reset it to `false` in a `finally` block.
- Populated the `ObservableCollection<Inspection>` after the simulated delay.
- Added an `ActivityIndicator` to `InspectionListPage.xaml`.
- Bound the indicator's `IsRunning` and `IsVisible` properties to `IsBusy`, so it appears while loading and disappears afterward.

### MVVM Responsibilities

| Component | Responsibility in the application |
|---|---|
| **Model** | The `Inspection` class represents inspection data, including Id, Title, SiteName, Status, Priority, ScheduledOn, InspectorName and Notes. |
| **View** | `InspectionListPage.xaml` defines the user interface, including the inspection list, view switcher, labels, buttons and ActivityIndicator. |
| **ViewModel** | `InspectionListViewModel` manages the inspection collection, loading logic and `IsBusy` state. It exposes properties that the View accesses through data binding. |

### Conclusion
MVVM separates the application into three responsibilities:
- **Model:** Represents the data.
- **View:** Displays the user interface.
- **ViewModel:** Handles presentation logic and connects the Model with the View through data binding.

This separation makes the application easier to maintain, test and extend.


## 4. Add a search Entry bound TwoWay to a SearchText property. The list must filter as the user types, with no search button. In the README, list at least six bindings in your app in a table (control, property, mode, direction) and explain why you chose OneWay or TwoWay for each.

### Search Implementation
- Added a Search Entry to `InspectionListPage.xaml`.
- Bound its `Text` property to the ViewModel's `SearchText` property using `Mode=TwoWay`.
- Implemented filtering inside `InspectionListViewModel`.
- Used a separate `_allInspections` list to preserve the complete dataset.
- Used `ObservableCollection<Inspection>` for displaying filtered results.
- Filtering happens automatically whenever the user types, without requiring a search button.
- Search is case-insensitive and checks Title, SiteName, Status, Priority and InspectorName.

### Data Binding Table

| Control | Property | Mode | Direction |
|---|---|---|---|
| Search Entry | Text | TwoWay | View ↔ ViewModel |
| CollectionView | ItemsSource | OneWay | ViewModel → View |
| CollectionView | SelectedItem | TwoWay | View ↔ ViewModel |
| CollectionView | IsVisible | OneWay | ViewModel → View |
| ListView | ItemsSource | OneWay | ViewModel → View |
| ListView | IsVisible | OneWay | ViewModel → View |
| ActivityIndicator | IsRunning | OneWay | ViewModel → View |
| ActivityIndicator | IsVisible | OneWay | ViewModel → View |
| Collection View Button | Command | OneWay | ViewModel → View |
| List View Button | Command | OneWay | ViewModel → View |

### OneWay vs TwoWay Binding

**OneWay:** Data flows from the ViewModel to the View. It is suitable for displaying information or state that the user does not directly edit.

Examples: `ItemsSource`, `IsVisible`, and `IsRunning`.

**TwoWay:** Data flows in both directions. When the user changes a control, the ViewModel property updates, and changes to the ViewModel can also update the control.

Examples: Search Entry `Text` and CollectionView `SelectedItem`.

### Conclusion
Two-way binding allows the search input to update `SearchText` immediately. The ViewModel filters the inspection collection whenever the text changes, providing live search without a separate search button.


## 5. Write three value converters: StatusToColorConverter, a date-to-relative-text converter (such as '3 days ago', no libraries), and an inverse-boolean converter used to show an empty-state message when the search finds nothing.

Implemented three custom value converters in the `Converters` folder and registered them in `App.xaml` as application-level resources.

1. **StatusToColorConverter:** Converts inspection status into a corresponding color: Pending (Orange), In Progress (Blue), and Completed (Green).
2. **DateToRelativeTextConverter:** Converts `DateTime` values into relative text such as Today, Tomorrow, Yesterday, and 3 days ago using built-in .NET functionality.
3. **InverseBooleanConverter:** Reverses boolean values. Used with `HasInspections` to display the empty-state message when the filtered collection has no records.

Converters separate presentation logic from the ViewModel and allow reusable value transformations in XAML.



## 6. Create LoginPage with Email and Password entries. Validate the email format and a password of at least 8 characters. Show the error message under each field, and keep the Login button disabled until both are valid. Check the credentials against a hardcoded user for now.


Created a `LoginPage` using MVVM with email and password validation.

### Features
- Email validation using Regex to check the email format.
- Password validation requiring at least 8 characters.
- Error messages displayed below their respective fields.
- Login button remains disabled until both fields are valid.
- Hardcoded credential verification for testing.

### Test Credentials
- **Email:** admin@example.com
- **Password:** Admin@123

### Login Results
- Successful login displays a green success message.
- Incorrect credentials display a red error message.
- Editing either field clears the previous login result.

### MVVM Implementation
- `LoginViewModel` handles validation and credential checking.
- `LoginPage.xaml` contains the UI and data bindings.
- `LoginPage.xaml.cs` initializes the ViewModel and handles the Login button click.
- `App.xaml.cs` opens LoginPage as the temporary startup page.


## 7. Write your own RelayCommand with CanExecute and an AsyncRelayCommand. Use them for Login and for loading the list, so that a second tap while one is running does nothing. Document what happens if the user taps Login twice very quickly, with and without your protection.

- Created a custom `RelayCommand` supporting `CanExecute` for synchronous actions.
- Created an `AsyncRelayCommand` to execute asynchronous operations.
- Used `RelayCommand` for Login and `AsyncRelayCommand` for loading inspections.
- `AsyncRelayCommand` prevents multiple executions while an operation is running by disabling the button until it completes.

**Experiment – Rapid repeated taps:**
- Without execution protection, repeated taps can trigger the same operation multiple times.
- With `AsyncRelayCommand`, the first tap starts loading and disables the button. Further taps are ignored until loading finishes.
- The button becomes enabled again after the operation completes.


## 8. Add pull-to-refresh to the list using a RefreshView bound to a command. Add one event-based handler (for example SelectionChanged) and note in a comment why that case needed an event instead of a command.

- Added `RefreshView` to both CollectionView and ListView.
- Bound `Command` to `LoadInspectionsCommand` and `IsRefreshing` to `IsBusy`.
- Added a `SelectionChanged` event handler to CollectionView.
- Used an event because `SelectionChangedEventArgs` provides the newly selected item through `CurrentSelection`.

**Result:** Pulling down refreshes the inspection list, and selecting an item triggers the event handler.

## 9. Set up AppShell with a TabBar (Dashboard, Inspections, Profile) and keep the login flow outside the tabs. Register a route for InspectionDetailPage and pass the inspection Id as a parameter. The detail page loads and shows the full inspection.


- Created a Shell `TabBar` with Dashboard, Inspections, and Profile tabs.
- Kept LoginPage outside the Shell tabs.
- Registered `InspectionDetailPage` as a Shell route.
- Created a shared `InspectionService` to retrieve inspections.
- Passed the selected inspection's Id through Shell navigation.
- Created `InspectionDetailViewModel` to retrieve the full inspection using that Id.

**Result:** Selecting an inspection from either view opens its detail page.


## 10. Open a 'New Inspection' page as a modal with Save and Cancel. If the user has typed something and presses Cancel, ask for confirmation before discarding the changes.


- Created `NewInspectionPage` to add a new inspection.
- Opened the page as a modal using `Navigation.PushModalAsync()`.
- Added fields for title, site, status, priority, scheduled date, inspector name, and notes.
- Used `NewInspectionViewModel` to handle form data and Save/Cancel commands.
- On Save, created an `Inspection` object and added it to `InspectionService`.
- On Cancel, checked whether any fields had been entered. If changes existed, displayed a confirmation alert before discarding them.
- Closed the modal using `Navigation.PopModalAsync()`.

**Result:** Users can add a new inspection through a modal form or cancel it with a confirmation prompt if they have entered data.


## 11. In the README, add a table of routes (route, page, parameters). Explain why you used Shell routes instead of calling PushAsync directly, and when direct navigation would have been the better choice.

### Route Table

| Route | Page | Parameters |
|---|---|---|
| `DashboardPage` | DashboardPage | None |
| `InspectionListPage` | InspectionListPage | None |
| `ProfilePage` | ProfilePage | None |
| `InspectorProfilePage` | InspectorProfilePage | None |
| `InspectionDetailPage` | InspectionDetailPage | `inspectionId` – ID of the selected inspection |

### Why Shell Routes?

I used Shell navigation with `Routing.RegisterRoute()` and `Shell.Current.GoToAsync()` for navigating between pages.

- Shell provides a centralized way to manage application navigation.
- It supports URI-based navigation and passing parameters between pages.
- It integrates with the TabBar, making navigation between Dashboard, Inspections, and Profile straightforward.
- It keeps navigation logic separate from page creation.

For example, when a user selects an inspection, the app navigates to its details page using:

```csharp
await Shell.Current.GoToAsync(
    $"{nameof(InspectionDetailPage)}?inspectionId={inspection.Id}");
```

The `InspectionId` property receives the parameter through `QueryProperty`.

### When Would Direct Navigation Be Better?

Direct navigation using `Navigation.PushAsync()` would be a better choice for simple, local navigation flows that do not need Shell route management, such as opening a temporary page in a `NavigationPage` stack.

For example, I used `Navigation.PushModalAsync()` for `NewInspectionPage` because it is a temporary form that should appear modally and close independently using `Navigation.PopModalAsync()`.

**Conclusion:** Shell routes are suitable for the app's main navigation and detail pages, while direct navigation is useful for simple page stacks and modal workflows.


# Assignment 3

## 1. In MauiProgram, register your pages, ViewModels and services. Create IInspectionRepository, IApiService and IStorageService as interfaces. Use Singleton, Transient and Scoped where each fits, and justify every lifetime in DECISIONS.md. In a comment, explain what would go wrong if your SQLite service were registered as Transient.


### Objective

Configure Dependency Injection in `MauiProgram.cs` to register application pages, ViewModels, and services. Define interfaces for repository, API, and storage operations and select appropriate service lifetimes.

### Interfaces Created

The following interfaces were created:

| Interface | Responsibility |
|---|---|
| `IInspectionRepository` | Defines CRUD operations for inspection records. |
| `IApiService` | Defines asynchronous backend API operations such as retrieving, creating, and updating inspections. |
| `IStorageService` | Defines local storage operations and JSON import/export functionality. |

Using interfaces separates service contracts from their implementations and makes it easier to replace implementations and write unit tests.

### Dependency Injection Configuration

Registrations are configured centrally in `MauiProgram.cs`.

The current registrations include:

**Singleton registrations**
- `InspectionDatabase`
- `IInspectionRepository` with `SqliteInspectionRepository`
- `AppShell`

**Transient registrations**
- Login, Dashboard, Inspection List, Inspection Detail, New Inspection, and Inspector Profile pages.
- Corresponding application ViewModels.

`IApiService` and `IStorageService` interfaces have been created. Their concrete implementations and DI registrations will be added as the API integration and JSON storage features are implemented.

### Why Is the SQLite Database Registered as Singleton?

The `InspectionDatabase` class owns a shared `SQLiteAsyncConnection` and manages database initialization.

Registering it as Singleton ensures that the application reuses one database instance rather than repeatedly creating separate connections.

### What Would Happen If the SQLite Service Were Registered as Transient?

If the SQLite database service were registered as Transient, every dependency injection request could create a new service instance and a separate SQLite connection to the same database file.

This could result in:

- Unnecessary database connections and resource consumption.
- Multiple database initialization operations.
- Increased chances of database locking contention.
- More complicated connection and resource management.

Therefore, the SQLite database service is registered as Singleton.

### Scoped Lifetime Decision

Scoped lifetime is supported by .NET MAUI's dependency injection container, but MAUI does not automatically create a scope for every page navigation.

The current application does not require a Scoped service, so one has not been introduced artificially. If a future workflow requires scoped dependencies, an explicit scope can be created and disposed of when that workflow finishes.

### Result

- Created the three required service interfaces.
- Registered existing pages and ViewModels using Transient lifetime.
- Registered the SQLite database and repository using Singleton lifetime.
- Registered the application Shell as Singleton.
- Documented service lifetime decisions in `DECISIONS.md`.


## 2. Write two implementations of IInspectionRepository: an in-memory fake and an SQLite one. Switching between them must need a change in one place only. Write at least three unit tests for InspectionListViewModel using the fake repository, to show that your design is testable.

### Implementation
- Created `IInspectionRepository` with CRUD operations.
- Implemented `FakeInspectionRepository` using an in-memory collection.
- Implemented `SqliteInspectionRepository` for persistent SQLite storage.
- Used constructor injection so ViewModels depend on the interface, not a concrete implementation.
- Configured dependency injection in `MauiProgram.cs` so switching repositories requires changing only one registration.

### Unit Testing
Created and successfully ran at least three unit tests for `InspectionListViewModel` using `FakeInspectionRepository`:

1. Verified that inspections load correctly.
2. Verified that search filters inspections correctly.
3. Verified that an empty inspection collection is handled correctly.

### Outcome
Successfully implemented the Repository Pattern, enabled easy switching between data sources, and verified ViewModel testability using unit tests.


## 3. Create the Notes feature: an inspector can add, edit and delete notes against an inspection. Store them in SQLite using sqlite-net-pcl. The notes must still be there after the app is closed and opened again.


### Implementation
- Added the Notes feature to the Inspection Details page.
- Implemented adding, viewing, editing and deleting notes for individual inspections.
- Added Edit, Delete, Save and Cancel actions with conditional UI visibility.
- Used `IInspectionRepository` to update inspection notes in SQLite.
- Stored notes as part of the `Inspection` model using `sqlite-net-pcl`.

### Data Persistence
Notes are stored in the local SQLite database (`inspections.db3`) through `SqliteInspectionRepository`. Since notes are saved with their corresponding inspection record, they remain associated with that inspection.

### Outcome
Implemented a notes management workflow integrated with the existing repository pattern and SQLite storage.

### Testing
- Verify adding, editing and deleting notes.
- Close and reopen the application to confirm notes persist.
- Verify that notes remain associated with the correct inspection.


## 4. Use Preferences to remember the last selected tab and the last status filter. After login, keep the user's token or credentials in SecureStorage and sign the user in automatically on the next launch. Never store a password in Preferences. Explain why in DECISIONS.md.


### Implementation

- Used `Preferences` to remember the last selected Shell tab (Dashboard, Inspections, or Profile).
- Used `Preferences` to save and restore the last selected inspection status filter.
- Used `SecureStorage` to securely store the authentication session token.
- Updated application startup to check for a saved token and automatically navigate to the main application when a token exists.
- If no token is available or session retrieval fails, the Login page is displayed.

### Security Considerations

- Passwords are never stored in `Preferences`.
- Authentication tokens are stored using `SecureStorage`.
- `Preferences` is used only for non-sensitive application settings.

### Testing

- Verified that the last selected tab is restored after restarting the application.
- Verified that the last selected status filter is restored after restarting the application.
- Verified successful login and token storage.
- Verified automatic login when a saved token exists.

### Outcome

Successfully implemented persistent application preferences and secure session storage.


## 5. Add an 'Export' action that writes all inspections to a JSON file in the app's data directory using the FileSystem APIs and an 'Import' action that reads it back. Document where this file lives on each platform and who can access it.


### Implementation

- Created `InspectionFileService` to handle JSON export and import operations.
- Used `System.Text.Json` to serialize and deserialize inspection records.
- Used `FileSystem.AppDataDirectory` to determine the application's data directory.
- Exported all inspection records to `inspections_export.json`.
- Implemented an Import action to read the JSON file and restore inspection records.
- Existing inspection IDs are updated, while new inspection IDs are added.
- Registered `InspectionFileService` using dependency injection.
- Added Export JSON and Import JSON actions to the Inspection List page.
- Displayed success and error messages to the user.

### File Location and Platform Access

The export file is stored at:

`FileSystem.AppDataDirectory/inspections_export.json`

The exact physical path is determined by .NET MAUI at runtime.

| Platform | Storage location | Access |
|---|---|---|
| Android | Application-specific private data directory | Accessible to the application; developers can inspect it using debugging tools. |
| Windows | Application-specific local data directory | Accessible to the application and the user through appropriate application-data access. |
| iOS | Application sandbox's application data directory | Accessible to the application within its sandbox. |
| Mac Catalyst | Application sandbox's application data directory | Accessible to the application within its sandbox. |

### Testing

- Verified that the Export JSON action creates the JSON file.
- Verified that the Import JSON action reads and processes the exported records.
- Verified that existing records are updated instead of duplicated.
- Verified that new records are added when their IDs do not already exist.
- Confirmed successful import of 13 inspection records.

### Outcome

Successfully implemented JSON export and import using .NET MAUI file system APIs. The exported data is stored in the application's private data directory.


## 6. Set up a mock REST API (for example json-server) with inspections data. You will find that localhost does not work from the Android Emulator. Document the problem, the address you used instead and why it works.

### Implementation

- Created a separate `MockApi` folder inside the project directory.
- Created a `db.json` file containing 10 sample inspection records.
- Initialized a Node.js project using `npm init -y`.
- Installed `json-server` as a local development dependency.
- Configured the `start` script in `package.json` to run the mock API on port `3000`.
- Started the mock API using `npm start`.

### API Configuration

The following command is used to start the mock API:

```bash
json-server db.json --host 0.0.0.0 --port 3000
```

The API provides the following endpoints:

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/inspections` | Retrieve all inspections |
| GET | `/inspections/1` | Retrieve an inspection by ID |
| POST | `/inspections` | Add a new inspection |
| PUT | `/inspections/1` | Update an existing inspection |

### Android Emulator Localhost Issue

Initially, the API was accessible through `localhost` on the development computer.

However, using `localhost` from the Android Emulator does not work because:

- `localhost` on the development computer refers to the development computer itself.
- `localhost` inside the Android Emulator refers to the emulator itself.
- Therefore, the emulator cannot directly access the API running on the development computer using `localhost`.

### Solution: Using 10.0.2.2

Used the special Android Emulator address:

```text
http://10.0.2.2:3000
```

`10.0.2.2` is a special alias provided by the Android Emulator that routes requests to the development computer's loopback interface.

The API addresses used are:

| Environment | API URL |
|---|---|
| Windows browser | `http://localhost:3000/inspections` |
| Android Emulator | `http://10.0.2.2:3000/inspections` |

The `--host 0.0.0.0` option allows the API server to accept connections through network interfaces beyond its own loopback interface.

### Testing

- Verified that the API starts successfully using `npm start`.
- Verified that all 10 inspection records are returned in the Windows browser.
- Verified that the same inspection data is accessible from the Android Emulator browser using `10.0.2.2`.
- Confirmed that the emulator can communicate with the mock API running on the development computer.

### Outcome

Successfully configured a mock REST API using `json-server` and verified connectivity from both the development computer and Android Emulator.


## 7. Create ApiService using HttpClient with GET (list and by Id), POST and PUT. Use System.Text.Json and a DTO mapping layer (InspectionDto to Inspection and back). The API URL must not be hardcoded inside the service.

### Implementation
- Created `IApiService` and `ApiService` using `HttpClient`.
- Implemented GET all inspections, GET inspection by ID, POST new inspection, and PUT existing inspection.
- Used `System.Text.Json` for JSON serialization and deserialization.
- Created `InspectionDto` and `InspectionMapper` to separate API data transfer objects from application models.
- Configured the API base URL in `ApiSettings.cs`, keeping it outside the ApiService.
- Registered ApiService using `AddHttpClient` in `MauiProgram.cs`.
- Configured a 30-second HTTP timeout.

### Testing
- Successfully fetched all inspections from json-server.
- Successfully fetched an individual inspection by ID.
- Successfully created a new inspection using POST.
- Successfully updated an existing inspection using PUT.
- Verified the changes through the json-server API endpoint.

### Outcome
Successfully implemented and tested all four HTTP operations using HttpClient, System.Text.Json, DTO mapping, and dependency injection.


## 8. Handle failures: timeouts, 4xx and 5xx responses, and no network. The user must see friendly messages, never the exception text. Retry GET requests only, and document why POST is not retried automatically.

### Implementation

Implemented error handling in `ApiService` to handle API failures gracefully.

The following scenarios are handled:

- **Network errors:** Displays a friendly message when the API server is unavailable or the device cannot connect.
- **Timeouts:** Displays a timeout message when the server does not respond within the allowed time.
- **HTTP 4xx errors:** Handles client-side errors such as Bad Request (400), Unauthorized (401), Forbidden (403), and Not Found (404).
- **HTTP 5xx errors:** Displays a server-unavailable message when the API encounters a server-side failure.
- **Invalid JSON:** Handles invalid or unexpected API response data with a user-friendly message.

### GET Retry Strategy

GET requests use automatic retry logic:

- Maximum retries: 2
- Total attempts: 3 (1 initial attempt + 2 retries)
- Timeout per attempt: 5 seconds
- Retry delays: 1 second and 2 seconds

Retries are performed for network failures, timeouts, and HTTP 5xx responses.

### Why POST and PUT Are Not Automatically Retried

POST and PUT requests are write operations. If the server processes a request but the client does not receive the response, retrying could create duplicate records or cause uncertain update outcomes.

Therefore, POST and PUT requests are not automatically retried. The user receives an appropriate error message and can decide whether to try again.

### Testing

Verified the following scenarios with json-server running and stopped:

1. GET requests successfully retrieve inspection data when the server is available.
2. GET requests display a friendly connection error after exhausting retries when the server is unavailable.
3. POST displays a friendly connection error when the server is unavailable.
4. PUT displays a friendly connection error when the server is unavailable.
5. The application remains responsive and does not expose technical exception details to the user.

### Outcome

Successfully implemented API error handling, timeout handling, friendly user messages, and GET-only retry logic.


## 9. Use the Connectivity APIs to detect network changes and show an 'Offline' banner on the pages that need it.

### Objective
Detect network connectivity changes using .NET MAUI Connectivity APIs and notify users when the application is offline.

### Implementation
- Created `IConnectivityService` to abstract connectivity monitoring.
- Implemented `ConnectivityService` using `Connectivity.Current.NetworkAccess`.
- Subscribed to the `ConnectivityChanged` event to detect when network access is gained or lost.
- Integrated connectivity monitoring into `BaseViewModel` so pages can observe the current network state.
- Added an offline banner to the Inspections page.
- Updated the UI on the main thread when connectivity changes.

### Behaviour
- When internet access is unavailable, the offline banner is displayed.
- When internet access is restored, the banner disappears.
- The application continues to use locally stored inspection data while offline.

### Files Involved
- `Services/IConnectivityService.cs`
- `Services/ConnectivityService.cs`
- `ViewModels/BaseViewModel.cs`
- `Views/InspectionListPage.xaml`

---


## 10. Make the app offline-first: show data from SQLite immediately, then refresh from the API in the background. Inspections created or edited offline are saved with a PendingSync flag and sent automatically when the network returns.

### Objective
Implement an offline-first approach where SQLite is the primary local data source. The application should display locally stored inspections immediately and synchronize changes with the API when connectivity is available.

### Implementation

**1. Load data from SQLite first**
- When the Inspections page opens, inspection records are loaded from the local SQLite database immediately.
- The user can view and work with locally stored data without waiting for an API response.

**2. Refresh data from the API in the background**
- After the local data is displayed, the application fetches the latest inspections from the API in the background.
- API records are matched with local records using `RemoteId`.
- Existing local records are updated with server data where appropriate.
- New records received from the API are inserted into SQLite.
- Records with pending local changes are not overwritten by the background refresh.

**3. Save offline changes locally**
- New inspections are saved to SQLite with `PendingSync = true`.
- Edited inspections and notes are also marked as pending synchronization.
- A new offline inspection initially has no `RemoteId`.
- Local changes remain available even when the API cannot be reached.

**4. Automatic synchronization**
- Created `InspectionSyncService` to manage synchronization.
- The service listens for connectivity changes.
- When internet connectivity is restored, pending inspections are retrieved from SQLite.
- New records without a `RemoteId` are sent using the API POST operation.
- Existing records with a `RemoteId` are sent using the API PUT operation.
- After successful synchronization, the returned remote ID is stored locally and `PendingSync` is set to `false`.
- Failed synchronization attempts leave the record pending so it can be retried later.
- A synchronization lock prevents multiple synchronization operations from running simultaneously.

**5. Synchronization triggers**
Synchronization is initiated:
- When the application starts.
- When the application resumes.
- When internet connectivity is restored.
- After creating or editing an inspection.

### Behaviour
- SQLite remains the primary source for displaying inspection data.
- The application remains usable without an internet connection.
- Offline changes are preserved locally.
- Pending changes are automatically sent to the API when connectivity returns.
- Successfully synchronized records are marked as synchronized.

### Files Involved
- `Models/Inspection.cs`
- `DTOs/InspectionDto.cs`
- `Mappers/InspectionMapper.cs`
- `Repositories/IInspectionRepository.cs`
- `Repositories/SqliteInspectionRepository.cs`
- `Services/IApiService.cs`
- `Services/ApiService.cs`
- `Services/InspectionSyncService.cs`
- `ViewModels/InspectionListViewModel.cs`
- `ViewModels/NewInspectionViewModel.cs`
- `ViewModels/InspectionDetailViewModel.cs`
- `App.xaml.cs`

### Important Design Decisions
- SQLite is used as the primary local data source to support offline access.
- `RemoteId` is kept separate from the local SQLite `Id` because the API and SQLite manage their own identifiers.
- `PendingSync` tracks whether a local record still needs to be synchronized.
- POST is used for new records, while PUT is used for existing remote records.
- Failed synchronization does not discard local changes.
- Background API refresh skips records with pending local changes to avoid overwriting unsynchronized work.



# Assignment 4

## 1. Complete the authentication flow: Login, token held in SecureStorage, automatic sign-in on launch, Logout, and a redirect to Login whenever the token is missing or expired. No page behind the login may be reachable without a valid session. 

### Authentication Implementation

- **Login:** `LoginViewModel` validates the existing demo credentials, generates a GUID session token, and sets its expiry to eight hours from the current UTC time.
- **Secure storage:** `AuthSessionService.SaveTokenAsync` serializes the token and its `ExpiresAtUtc` timestamp as one session object and saves it using `SecureStorage`.
- **Automatic sign-in:** During startup, `App.InitializeWindowAsync` calls `GetValidTokenAsync`. It sets the window to `AppShell` only when the stored session is well-formed and unexpired; otherwise, it opens `LoginPage`. Expired or malformed session data is removed.
- **Route protection:** `AppShell` checks `AuthSessionService.HasValidSession` in its `Navigating` handler. If the session is invalid, it cancels navigation and replaces the Shell with `LoginPage`.
- **Expiry while running:** The Shell schedules an asynchronous delay until the stored expiry time. When the session expires, it clears the token and redirects to Login. The app also rechecks the session when the window resumes.
- **Logout:** The existing Dashboard logout action clears the SecureStorage token and replaces the Shell with `LoginPage`, preventing back-navigation into authenticated pages.

**Files involved:** `Services/AuthSessionService.cs`, `ViewModels/LoginViewModel.cs`, `App.xaml.cs`, `AppShell.xaml.cs`, and `Views/DashboardPage.xaml.cs`.

**Limitation:** Authentication still uses hard-coded demo credentials and a locally generated token. The expiry is enforced by the app, but there is no server-issued token validation or server-side revocation; production authentication requires an identity service.


## 2. Complete the inspection features: list with search and a status filter, detail page, and a create and edit form using Entry, Picker, Switch and DatePicker with validation. Submit goes to the API, and falls back to the offline queue from Assignment 3 when there is no network.

### Inspection Workflow Implementation

- The inspection list provides case-insensitive search and a status Picker filter; selecting an inspection opens its detail page.
- The detail page provides an Edit action that opens the shared create/edit form pre-populated from the local repository.
- The form uses Entry fields, status and priority Pickers, a DatePicker, and a follow-up Switch. It validates required title, site, inspector, allowed status/priority values, date rules, and field lengths before enabling save.
- `RequiresFollowUp` is stored in the `Inspection` model and SQLite, migrated into existing databases with a default of `false`, and included in API DTO mapping.
- Save writes to SQLite first with `PendingSync = true`, then invokes `InspectionSyncService`. When connected, new records are POSTed and existing remote records PUT; when offline or the API is unavailable, the pending record remains in SQLite and is retried by the existing connectivity-triggered sync queue.
- The form reports whether the save synchronized or remains queued. Failed local persistence is surfaced without closing the form.

## 3. Add image capture: let the inspector take a photo or pick one from the gallery with MediaPicker, store the file path with the inspection and show the photo on the detail page. Handle the case where the user denies the camera or storage permission, and explain in a comment what the app does then. 

### Inspection Photo Implementation

- The shared create/edit form uses `MediaPicker` for camera capture and gallery selection. Picked media is copied into `FileSystem.AppDataDirectory` under a unique filename so the stored path does not depend on a temporary picker cache.
- `Inspection.PhotoPath` stores the app-managed path in SQLite. A migration adds the nullable column for existing databases; edit preserves or replaces the photo, and cancel removes newly staged files.
- The inspection detail page displays the local image when the file is available. Replaced app-managed files are deleted after saving if no other inspection references them.
- If permission is denied, the form keeps its current values, adds no photo, and tells the inspector they may continue without a photo or enable access in device settings. This behavior is documented next to the permission exception handler in `NewInspectionViewModel`.
- Android declares camera permission; gallery selection uses the platform photo picker. iOS declares camera and photo-library usage descriptions in `Platforms/iOS/Info.plist`.
- The local file path is intentionally excluded from `InspectionDto`: it is meaningful only on this device. Uploading image bytes to a server would require an API endpoint and a separate image-upload contract.


## 4. Add one feature that needs platform-specific code, such as a vibration or haptic feedback on successful submit, using the Platforms folder or a partial class. Add an 'About' page showing information from the Device Information APIs. Document what differs between Android and iOS and how your code handles it.

### Platform Feedback and About Page Implementation

- A successful local inspection save triggers a short success haptic before the form closes. `ISubmitFeedbackService` keeps the save UI independent of platform APIs.
- Android implements feedback with the platform `Vibrator`/`VibrationEffect` API and declares the normal `VIBRATE` permission in `Platforms/Android/AndroidManifest.xml`. Android 12+ uses `VibratorManager`; earlier supported versions use the vibrator service and the vibration API available on that OS. If the device has no vibrator, the implementation safely skips the feedback.
- iOS uses `UIImpactFeedbackGenerator`; iOS manages the haptic hardware and intensity through UIKit, so no Android-style manifest permission or runtime permission prompt is needed. Devices without haptic hardware may provide no physical effect.
- Other targets use a no-op implementation. Feedback is an optional confirmation and does not affect save success or persistence.
- The Profile page links to an authenticated About page. It displays app name/version/build and `DeviceInfo` values for device name, manufacturer, model, platform, OS version, idiom, and device type.
- `DeviceInfo` exposes a consistent API, but the values remain platform-specific: Android commonly reports manufacturer/model and Android release, while iOS reports Apple device identifiers/model labels and the iOS version. The page labels values generically and shows the platform explicitly rather than assuming Android-specific formats.


## 5. Test the list with 500 or more records. Optimise the CollectionView ItemTemplate (simpler layouts, no unnecessary nesting, images sized correctly) and check that nothing blocks the UI thread, with no .Result or .Wait() on async calls. Use a profiling tool to measure the list scroll and the app startup before and after your changes, and write the numbers and what you learned in PERFORMANCE.md. Explain one memory leak risk in MAUI apps (for example event handlers or large images) and show where you avoided it.

``` PERFORMANCE.md```

## 6. Add a global handler for unhandled exceptions (AppDomain and TaskScheduler unobserved exceptions) and use ILogger with levels (Debug, Information, Warning, Error) throughout. Write the logs to a file and add a hidden 'Diagnostics' page that shows them. The user sees a friendly error page, never a crash dialog or a stack trace. Explain in DECISIONS.md what you would add to monitor crashes in a released app.

## Implementation
- Added a custom `FileLoggerProvider` to save logs in `application.log` inside the application's private data directory.
- Integrated `ILogger<T>` throughout application services.
- Used Debug, Information, Warning, Error, and Critical logging levels.
- Registered global handlers for `AppDomain.UnhandledException` and `TaskScheduler.UnobservedTaskException`.
- Created a friendly Error page for recoverable application errors.
- Added a hidden Diagnostics page to display recent application logs.


## 7. Create a signed Android release build and record the exact command and settings in BUILD.md. For iOS, document the signing and provisioning steps you would follow, and which of them you could or could not do on your machine. List what is still missing before this app is ready for a store. 

``` BUILD.md```

## 8. Write a GitHub Actions workflow that builds the Android app on every push, and explain each step of it in BUILD.md. 

``` BUILD.md```

## 9. Write README.md, ARCHITECTURE.md (layers, folder structure, data flow) and DECISIONS.md (every major choice with the alternative you rejected). Write SELF-AUDIT.md: what you would improve if you had one more week. Clean your Git history to at least 15 meaningful commits. 


# Inspector Management Application

## Overview

Inspector Management Application is a .NET MAUI mobile application designed to manage inspection records. It provides an interface for viewing, creating, updating, and synchronizing inspection data.

The application follows an offline-first approach, allowing inspection data to remain accessible even when network connectivity is unavailable.

## Technologies Used

- **.NET MAUI** – Cross-platform mobile application framework.
- **C#** – Application programming language.
- **XAML** – User interface development.
- **SQLite** – Local database storage.
- **REST API** – Backend communication.
- **json-server** – Mock backend API.
- **Preferences** – Application settings persistence.
- **SecureStorage** – Secure storage of the demo authentication token.
- **Dependency Injection** – Service and dependency management.
- **GitHub Actions** – Automated Android build workflow.

## Features

- Login and demo session management.
- Dashboard displaying inspection statistics.
- Inspection listing, filtering, and detail views.
- Create and update inspection records.
- Local SQLite database storage.
- Offline-first inspection management.
- Background synchronization with the REST API.
- Automatic synchronization when connectivity returns.
- JSON data import and export.
- Persistent application preferences.
- Application logging and global exception handling.
- Hidden Diagnostics page for viewing recent logs.
- Friendly error page for recoverable application errors.
- Android Release build configuration.
- GitHub Actions workflow for automated Android builds.

## Project Structure

```text
InspectorManagementApplication/
│
├── Models/
├── DTOs/
├── Views/
├── ViewModels/
├── Services/
├── Repositories/
├── Mappers/
├── Converters/
├── Resources/
├── Platforms/
│
├── .github/
│   └── workflows/
│       └── android-build.yml
│
├── App.xaml
├── App.xaml.cs
├── AppShell.xaml
├── AppShell.xaml.cs
├── MauiProgram.cs
│
├── README.md
├── ARCHITECTURE.md
├── DECISIONS.md
├── BUILD.md
└── SELF-AUDIT.md
```

## Prerequisites

- Visual Studio 2026 with .NET MAUI support.
- .NET 11 SDK.
- Android SDK and emulator or Android device.
- Node.js and npm for running json-server.

## Running the Application

### 1. Clone the repository

```bash
git clone <repository-url>
cd InspectorManagementApplication
```

### 2. Install and start the mock API

Install json-server if it is not already available:

```bash
npm install
```

Start the API:

```bash
npm run api
```

The API is expected to run on port `3000`.

### 3. Build the application

```bash
dotnet restore
dotnet build -f net11.0-android
```

### 4. Run the application

Run the application using Visual Studio with an Android emulator or connected Android device.

The Android emulator uses the API base address:

```text
http://10.0.2.2:3000/
```

## Documentation

| Document | Description |
|---|---|
| `ARCHITECTURE.md` | Application layers, folder structure, and data flow. |
| `DECISIONS.md` | Major architectural decisions and rejected alternatives. |
| `BUILD.md` | Android release signing, iOS signing process, and GitHub Actions workflow. |
| `SELF-AUDIT.md` | Improvements and future development opportunities. |

## Important Notes

- Authentication currently uses demonstration credentials and a locally generated session token.
- json-server is used as a mock backend and is not intended for production.
- The Android signing keystore and passwords must remain outside source control.
- Production deployment requires additional security, backend, testing, and store-release preparation.

## Project Status

The application includes inspection management, local persistence, offline synchronization, authentication demonstrations, logging, and Android build automation.

Further improvements are required before production or public app store release.




