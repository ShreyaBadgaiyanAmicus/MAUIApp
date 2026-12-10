# Build and Release Guide

This document explains how to build the Inspector Management Application, generate a signed Android release package, configure iOS signing and provisioning, automate Android builds using GitHub Actions, and identify the remaining requirements before publishing the application to an app store.

## 1. Development Environment

The following tools were used for the project:

| Tool | Version |
|---|---|
| .NET SDK | 11.0.100 |
| Java JDK | 21.0.8 |
| Android workload | 37.2.29 |
| iOS workload | 27.2.11039 |
| Visual Studio | Visual Studio 2026 |

Installed workloads were verified using:

```powershell
dotnet workload list
```

The .NET SDK version was checked using:

```powershell
dotnet --version
```

The Java version was checked using:

```powershell
keytool -version
```

## 2. Android Release Build

### 2.1 Create an Android Signing Keystore

A keystore was created to sign the Android release package.

The keystore is stored outside the project repository:

```text
C:\Users\shreya_badgaiyan\AndroidSigning\inspector-release.keystore
```

The key alias is:

```text
inspector-key
```

The keystore was verified using:

```powershell
keytool -list -v -keystore "$HOME\AndroidSigning\inspector-release.keystore" -alias inspector-key
```

The keystore contains a private key entry with an RSA 2048-bit certificate.

### 2.2 Configure Signing Passwords

Passwords were entered securely through PowerShell prompts and stored in environment variables for the current session.

```powershell
$secureStorePassword = Read-Host "Enter keystore password" -AsSecureString
$secureKeyPassword = Read-Host "Enter key password" -AsSecureString

$env:ANDROID_KEYSTORE_PASSWORD = [System.Net.NetworkCredential]::new("", $secureStorePassword).Password
$env:ANDROID_KEY_PASSWORD = [System.Net.NetworkCredential]::new("", $secureKeyPassword).Password
```

The actual passwords are not stored in this repository or documentation.

### 2.3 Generate the Signed Android Release Bundle

The following command was used to publish the Android application in Release configuration:

```powershell
dotnet publish -f net11.0-android -c Release `
-p:AndroidKeyStore=true `
-p:AndroidSigningKeyStore="$HOME\AndroidSigning\inspector-release.keystore" `
-p:AndroidSigningKeyAlias=inspector-key `
-p:AndroidSigningKeyPass="$env:ANDROID_KEY_PASSWORD" `
-p:AndroidSigningStorePass="$env:ANDROID_KEYSTORE_PASSWORD" `
-p:AndroidPackageFormats=aab
```

**Build settings:**

| Setting | Value |
|---|---|
| Target framework | `net11.0-android` |
| Configuration | `Release` |
| Keystore | `inspector-release.keystore` |
| Key alias | `inspector-key` |
| Package format | Android App Bundle (`.aab`) |
| Signing | Enabled |

### 2.4 Build Output

The build completed successfully with 13 warnings.

The generated signed Android App Bundle is:

```text
InspectorManagementApplication/bin/Release/net11.0-android/publish/com.companyname.inspectormanagementapplication-Signed.aab
```

The output directory also contains an unsigned/intermediate bundle:

```text
com.companyname.inspectormanagementapplication.aab
```

The `-Signed.aab` file is the signed release artifact.

### 2.5 Verify the Android Bundle Signature

The signed bundle was verified using:

```powershell
jarsigner -verify -verbose -certs ".\InspectorManagementApplication\bin\Release\net11.0-android\publish\com.companyname.inspectormanagementapplication-Signed.aab"
```

The verification output confirmed:

```text
jar verified.
```

The output also displayed warnings about the certificate chain being invalid, the certificate being self-signed, and the absence of a timestamp.

These warnings are expected for the self-signed development keystore used for this assignment. The signature itself was verified successfully. A production release should use a properly managed signing key and the Google Play App Signing process.

## 3. iOS Signing and Provisioning

iOS applications require Apple signing certificates and provisioning profiles before they can be distributed through the Apple App Store.

### 3.1 Steps Required for iOS Signing

The following steps would be followed to prepare the application for iOS distribution:

1. Enrol in the Apple Developer Program.
2. Configure a unique Bundle Identifier for the application.
3. Register an App ID in the Apple Developer account.
4. Create an Apple Distribution certificate.
5. Generate the certificate signing request and private key using macOS Keychain Access.
6. Create an App Store provisioning profile linked to the App ID and distribution certificate.
7. Download and install the certificate and provisioning profile on the Mac.
8. Configure the signing identity and provisioning profile in Visual Studio.
9. Connect Visual Studio on Windows to a Mac with Xcode using Pair to Mac.
10. Archive and sign the iOS application.
11. Upload the signed application to App Store Connect for review and distribution.

### 3.2 What Could and Could Not Be Completed

**Completed or possible on the Windows development machine:**

- Installed the .NET iOS workload.
- Configured the MAUI project for iOS targeting.
- Documented the iOS signing and provisioning procedure.
- Prepared the application source code for future iOS builds.

**Not completed on the Windows machine:**

- Running Xcode and creating an iOS archive.
- Installing and managing the final Apple distribution certificate and provisioning profile on a Mac.
- Generating and validating a signed iOS IPA.
- Uploading an iOS build to App Store Connect.

A Mac with Xcode is required for the final iOS build and signing process. Visual Studio can use a connected Mac through its Pair to Mac feature.

## 4. GitHub Actions Android Build

GitHub Actions is used to automatically build the Android application whenever code is pushed to the GitHub repository.

The workflow file is located at:

```text
.github/workflows/android-build.yml
```

### 4.1 Workflow Trigger

```yaml
on:
  push:
```

This trigger automatically starts the workflow whenever code is pushed to any branch of the repository.

### 4.2 Checkout Repository

```yaml
- name: Checkout repository
  uses: actions/checkout@v4
```

Downloads the repository source code into the GitHub Actions runner so that the application can be built.

### 4.3 Setup .NET

```yaml
- name: Setup .NET
  uses: actions/setup-dotnet@v4
  with:
    dotnet-version: 11.0.x
```

Installs the .NET 11 SDK required to build the .NET MAUI application.

### 4.4 Install MAUI Android Workload

```yaml
- name: Install MAUI Android workload
  run: dotnet workload install maui-android
```

Installs the MAUI Android workload and the required Android development tools on the runner.

### 4.5 Restore Dependencies

```yaml
- name: Restore dependencies
  run: dotnet restore
  working-directory: InspectorManagementApplication
```

Restores the NuGet packages required by the project before compilation.

The working directory points to the folder containing the MAUI project.

### 4.6 Build Android Release

```yaml
- name: Build Android Release
  run: dotnet publish -f net11.0-android -c Release -p:AndroidPackageFormats=aab
  working-directory: InspectorManagementApplication
```

Builds and publishes the Android application using Release configuration and generates an Android App Bundle (`.aab`).

### 4.7 Upload Android Build Artifact

```yaml
- name: Upload Android build artifact
  uses: actions/upload-artifact@v4
  with:
    name: android-release
    path: InspectorManagementApplication/bin/Release/net11.0-android/**/*.aab
```

Uploads the generated Android App Bundle as a GitHub Actions artifact.

The artifact can be downloaded from the Artifacts section of the completed workflow run.

### 4.8 Workflow Verification

The workflow was tested by pushing commits to the GitHub repository.

The workflow executed successfully, and the `android-release` artifact was generated and made available for download.

The CI workflow produces an unsigned build because the release keystore and signing credentials are not configured in GitHub Actions.

The local signed Android release bundle is documented separately in Section 2.

The keystore and passwords must never be committed to the repository.

## 5. Remaining Requirements Before Store Release

The application is not yet ready for production distribution. The following items must be addressed before publishing.

### 5.1 Backend and Authentication

- Replace the development JSON Server backend with a production API.
- Configure production API URLs.
- Implement production-ready authentication.
- Review secure token storage and session management.
- Remove demonstration accounts and test credentials.

### 5.2 Security and Privacy

- Review local database security.
- Ensure sensitive information is not exposed in application logs.
- Prepare a privacy policy.
- Complete the relevant Google Play Data Safety and Apple privacy disclosures.
- Review permissions and data collection practices.

### 5.3 Testing and Quality

- Test on physical Android devices.
- Test on physical iOS devices.
- Verify offline functionality and synchronization.
- Test synchronization conflict handling.
- Test network failure and recovery scenarios.
- Perform performance and memory testing.
- Resolve important build warnings and runtime issues.
- Test application startup, navigation, and error handling.

### 5.4 Store Preparation

- Finalize application name, description, and screenshots.
- Prepare production application icons and launch screens.
- Configure Android version code and version name.
- Configure the iOS version and build number.
- Complete content rating and target audience declarations.
- Set up Google Play Console and App Store Connect.
- Complete production signing and release validation.

## 6. Final Build Status

| Item | Status |
|---|---|
| Android Release build | Completed |
| Android signing keystore | Created |
| Signed Android AAB | Generated |
| AAB signature verification | Successful (`jar verified`) |
| iOS workload installation | Completed |
| iOS signing and provisioning | Documented, not completed |
| GitHub Actions Android build | Successfully executed |
| GitHub Actions artifact upload | Successful |
| Production store release | Pending |

The Android release bundle was successfully generated and its signature was verified. The GitHub Actions workflow was also executed successfully and produced an Android build artifact.

iOS signing remains pending because a Mac with Xcode and the required Apple signing configuration are needed. Additional production, security, testing, and store-preparation work is required before either platform is ready for public release.