# Self-Audit: What I Would Improve with One More Week

The app now brings authentication, inspection workflows, offline synchronization, photos, platform feedback, device information, diagnostics, and performance work into one MAUI application. If I had one more week, I would prioritize the following work before treating it as production-ready.

## 1. Replace demo authentication

Login currently uses hard-coded demonstration credentials and a locally generated session token. I would integrate a real identity provider, use server-issued access/refresh tokens, handle revocation and authorization failures, and add tests for expiry, logout, and protected navigation. I would also review secure-storage failure and recovery behavior on each supported platform.

## 2. Complete image synchronization

Inspection photos are stored in the app's local data directory and shown in local details, but are not uploaded to the API. I would add a documented image-upload endpoint and contract, define image size/type limits, add upload retry and cleanup rules, and verify that the offline queue can safely synchronize record metadata and photo content together.

## 3. Strengthen error reporting and diagnostics

The custom file logger currently appends to one file without rotation or a size limit. I would add bounded log retention, safe export, and appropriate redaction for personal or inspection data. I would evaluate a privacy-reviewed crash-reporting service for native and managed crashes. A managed exception handler cannot reliably replace the UI after a fatal terminating exception, so I would document that limitation rather than promise recovery from every crash.

## 4. Add automated tests

I would add automated unit tests for form validation, session expiry, route protection, API/SQLite mapping, photo replacement and cancellation, and synchronization retries. I would add integration tests for database migrations and offline-to-online recovery, plus UI tests for critical login and inspection flows. These would reduce regression risk compared with relying on manual walkthroughs.

## 5. Repeat controlled performance measurements

The current manual stopwatch observations with 500+ records were startup **12 seconds before and 10 seconds after**, and list scrolling **35 seconds before and 30 seconds after**. They are indicative only: device/emulator, OS, build configuration, exact dataset size, run count, and cold/warm conditions were not recorded. I would repeat multiple controlled runs on the same target, capture Visual Studio Profiler traces for startup and scrolling, report averages and ranges, and use the traces to investigate UI-thread work, allocations, and dropped frames.

## 6. Improve scalability and data access

The current list loads inspections locally and filters the loaded records in memory. For larger datasets, I would add repository-level paging and database-backed search/filtering, define stable sort order, and avoid loading all records at once. I would test realistic growth and synchronization with multiple inspectors, including conflict handling and duplicate prevention.

## 7. Review offline sync and API contracts

I would make retry policy, backoff, idempotency, server conflict resolution, and authentication refresh explicit. I would add structured API error categories and tests for partial failures and loss of connectivity during synchronization. The API DTO and mapping should remain the single explicit boundary between local-only fields and remote data.

## 8. Accessibility and usability pass

I would review screen-reader labels, focus order, touch target sizes, text scaling, color contrast, loading and empty states, and permission-denial guidance on both Android and iOS. I would validate the camera/gallery behavior on physical devices as well as simulators, since emulator hardware and permission behavior can differ.

## 9. Release readiness

Before a store release, I would verify signing/provisioning, app identifiers, privacy disclosures, permissions, backup behavior, crash reporting consent, log retention, and store assets. I would run clean Release builds and smoke tests on supported Android and iOS devices, and document the exact repeatable build and signing process.
