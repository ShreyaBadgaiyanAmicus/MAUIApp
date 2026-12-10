# Performance Notes

## Test setup and results

The inspection list was tested with 500+ records. Startup timings were measured manually with a stopwatch:

| Measurement | Before | After | Result |
|---|---:|---:|---|
| App startup | 12 seconds | 10 seconds | 2 seconds faster (about 16.7%) |
| List scrolling | 35 seconds | 30 seconds | 5 seconds faster (about 14.3%) |

These are manual stopwatch measurements, not Visual Studio Profiler traces. The device/emulator, OS version, build configuration, exact record count, number of timing runs, scroll route/duration, and cold-versus-warm startup conditions were not recorded. Both startup and list scrolling improved in these measurements. Treat the comparison as indicative rather than controlled. For a stronger comparison, repeat several runs with the same device, build configuration, dataset, and scroll route, and record the average and range.

## List implementation observations

- The list uses a `CollectionView` for scrolling and virtualization; it is not wrapped in a `ScrollView`.
- The item template uses a card with a grid for the title/status, site, priority/date, and sync state. The list rows do not display inspection photos, avoiding image decoding and large image memory use during scrolling.
- Filtering refreshes the displayed items from the in-memory local dataset. Database and API operations in the list use asynchronous methods and are awaited.
- A source scan of app C# and XAML files found no `.Result` or synchronous `.Wait()` calls.

## UI-thread and memory notes

Blocking on asynchronous work with `.Result` or `.Wait()` can block the UI thread, stall input/rendering, and in some contexts deadlock. The inspection list's repository and API work uses `await`; the source scan found no such blocking calls in app C# or XAML.

A MAUI memory-leak risk is an event publisher retaining a page through a subscribed handler after the page is dismissed. `NewInspectionPage.CloseModalAsync` unsubscribes its `InspectionSaved` and `CancelRequested` handlers before popping the modal. `InspectionListPage.OnDisappearing` also detaches the list ViewModel from sync status/state events.
