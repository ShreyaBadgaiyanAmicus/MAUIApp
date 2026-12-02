# SYNC.md

# Offline Synchronization Strategy

## 1. Overview

The application follows an **offline-first synchronization strategy**. SQLite acts as the primary local data source, allowing users to view, create, and edit inspections even when an internet connection is unavailable.

When connectivity is restored, the application automatically synchronizes pending local changes with the remote JSON Server API.

## 2. Synchronization Design

### Local Database

- Inspection records are stored in SQLite.
- The local `Id` uniquely identifies an inspection in the SQLite database.
- `RemoteId` stores the corresponding inspection ID returned by the API.
- `PendingSync` indicates whether a local inspection has changes that still need to be synchronized.

### Loading Inspections

1. The application loads inspection records from SQLite when the Inspections page opens.
2. The locally stored records are displayed immediately.
3. An API request runs in the background to retrieve the latest server records.
4. Server records are matched with local records using `RemoteId`.
5. New remote records are inserted into SQLite.
6. Existing records are refreshed only when they do not have pending local changes.

This ensures that unsynchronized local changes are not overwritten by a background refresh.

## 3. Creating and Editing Inspections Offline

When a user creates an inspection without internet access:

- The inspection is saved in SQLite.
- `PendingSync` is set to `true`.
- `RemoteId` is initially `null`.

When a user edits an existing inspection or its notes:

- The updated inspection is saved in SQLite.
- `PendingSync` is set to `true`.
- The existing `RemoteId` is retained.

The user can continue working with the locally stored inspections while offline.

## 4. Automatic Synchronization

`InspectionSyncService` manages synchronization between SQLite and the remote API.

Synchronization is triggered:

- When the application starts.
- When the application resumes.
- When internet connectivity is restored.
- After an inspection is created or edited.

### Synchronization Process

1. Check whether an internet connection is available.
2. Retrieve inspections where `PendingSync` is `true`.
3. Process each pending inspection.
4. If `RemoteId` is empty, send a POST request to create a new remote inspection.
5. If `RemoteId` exists, send a PUT request to update the existing remote inspection.
6. Store the returned remote ID for newly created records.
7. Set `PendingSync` to `false` after a successful API operation.
8. Keep failed records pending so they can be retried later.

A `SemaphoreSlim` synchronization lock prevents overlapping synchronization operations.

## 5. Conflict Handling Strategy

### Scenario

Consider an inspection that already exists in SQLite and on the remote server.

1. The user loses internet connectivity.
2. The user edits the inspection locally.
3. The local inspection is saved with `PendingSync = true`.
4. Meanwhile, another user or process updates the same inspection on the server.
5. The original user reconnects to the internet.

### Current Conflict Resolution

The application currently follows a **local-changes-win (last local synchronization wins) strategy**.

- Background API refresh skips records with `PendingSync = true`.
- The pending local version is sent to the server using PUT.
- The server record is updated with the local version.
- After successful synchronization, `PendingSync` is set to `false`.

This prevents the background refresh from overwriting the user's unsynchronized local changes.

**Limitation:** The application does not currently implement automatic conflict detection, field-level merging, or version-based conflict resolution. If the server record was modified while the user was offline, the local version can overwrite those newer server changes during synchronization.

A future improvement would be to add a `LastModified` timestamp or version number and compare versions before updating the server. Conflicts could then be reported to the user for manual resolution.

## 6. Synchronization Failure Handling

- If connectivity is lost during synchronization, remaining changes stay saved locally.
- If an API request fails, the affected inspection remains pending.
- Failed records can be retried during a later synchronization.
- The application displays synchronization status messages to the user.

POST and PUT operations are not automatically retried by `ApiService`, avoiding potentially unsafe duplicate write attempts.

**Note:** A network failure after the server has accepted a POST but before the local database saves the returned `RemoteId` can potentially result in a duplicate record on a later attempt. Server-side idempotency would be a future improvement.

## 7. Offline Synchronization Testing

### Test Environment

- Application: InspectorManagementApplication
- Platform: Android Emulator
- Local database: SQLite
- Mock API: JSON Server
- API endpoint: `http://10.0.2.2:3000/inspections`

### Test Scenario

**Step 1: Start the mock API**

Run the JSON Server from the MockApi directory:

```bash
npm start
```

Confirm that the API is accessible from the emulator.

**Step 2: Switch the emulator offline**

- Open the Android Emulator's Quick Settings.
- Enable Airplane Mode or disable network connectivity.
- Confirm that the application displays the Offline banner.

**Step 3: Create two inspections**

- Open the Inspections page.
- Create the first inspection.
- Create the second inspection.
- Confirm that both inspections appear in the list.
- Confirm that both records are marked as pending synchronization.

**Step 4: Restore connectivity**

- Disable Airplane Mode.
- Wait for the connectivity change to be detected.
- Allow the automatic synchronization process to complete.

**Step 5: Verify synchronization**

- Confirm that the synchronization status indicates successful synchronization.
- Confirm that the pending indicators disappear from the two inspections.
- Check the JSON Server data using:

```text
http://localhost:3000/inspections
```

- Verify that both newly created inspections are present on the server.
- Reopen the application or refresh the Inspections page and confirm that the records remain available.

