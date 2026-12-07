# MAUI GPS Sample

First MAUI for android.

A small .NET 10 MAUI app for Android with:

- **Shell tab navigation**: Home, Location and About tabs
- **Pushed page with parameters**: `DetailsPage`, opened from Home and Location
- **GPS**: one-off location fix, live tracking, and opening the position in Maps

## Get the APK without installing anything

Every push to `main` runs the **Build Android APK** GitHub Actions workflow. Open the
**Actions** tab, then the latest run, and download the `MauiGpsSample-apk` artifact. Unzip it,
copy the `.apk` to your phone and open it. Android asks you to allow installs from that source.

The APK is signed with the default debug key, which is fine for personal testing but not for the Play Store.

## Build and run locally

Requirements: the .NET 10 SDK, the MAUI Android workload (`dotnet workload install maui-android`),
and the Android SDK. Visual Studio or VS Code with the .NET MAUI extension installs these for you.

1. On your phone, turn on **Developer options**, then **USB debugging**, and connect it by USB.
2. Run:

   ```bash
   dotnet build src/MauiGpsSample/MauiGpsSample.csproj -t:Run -f net10.0-android
   ```

## Project layout

```
src/MauiGpsSample/
  AppShell.xaml            tabs + route registration
  Views/MainPage           home, navigates to Details and to the Location tab
  Views/LocationPage       GPS: get location, live tracking, open in Maps
  Views/DetailsPage        pushed page that receives navigation parameters
  Views/AboutPage          app and device info
  Platforms/Android/AndroidManifest.xml   location permissions
```
