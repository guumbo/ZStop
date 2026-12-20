<div style="display: flex; flex-direction: column; justify-content: center; align-items: center; min-height: 100vh; margin: 0; text-align: center;">
  <img src="Resources/AppIcon/appicon_round.2.svg" alt="ZStop icon" />
  <h1 style="margin-top: 12px;">Z Stop</h1>
</div>

A simple stopwatch for Wear OS smartwatches, built with .NET MAUI.

## Features

- Large center button: tap to start, tap again to stop (the timer pauses and resumes from where it stopped).
- Reset button (↺) returns the timer to `00:00:00`.
- Elapsed time shows as `HH:MM:SS`.
- If Android closes the app while the timer is running, reopening it restores the timer and keeps counting from the original start time.
- Works with voice assistants that can open apps by name (for example, "Open ZStop" on Samsung Galaxy Watch with Bixby).

## Install on your watch

Signed APKs are published on the [Releases](https://github.com/guumbo/ZStop/releases) page.

1. On the watch, open **Settings > About watch > Software information** and tap the build number seven times to enable Developer options.
2. Go to **Settings > Developer options** and turn on **ADB debugging** and **Wireless debugging**.
3. On your computer, install [Android platform-tools](https://developer.android.com/tools/releases/platform-tools) (`adb`).
4. Pair and connect to the watch using the IP address and port shown under Wireless debugging (pairing code required the first time):
   ```
   adb pair <watch-ip>:<pairing-port>
   adb connect <watch-ip>:<debug-port>
   ```
5. Download `ZStop.apk` from the latest release and install it:
   ```
   adb install -r ZStop.apk
   ```

The watch needs to be on the same Wi-Fi network as your computer.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2026 with the **.NET Multi-platform App UI development** workload and the Android SDK
- A Wear OS device or emulator (the project targets Android 11 / API 30 and later)

## Building and running

1. Clone the repository:
   ```
   git clone https://github.com/guumbo/ZStop.git
   ```
2. Open `ZStop.slnx` in Visual Studio.
3. Select an Android or Wear OS device or emulator in the toolbar.
4. Press **F5** to build and deploy.

To build from the command line:

```
dotnet build ZStop.csproj -f net10.0-android -t:Rebuild
```

## Project layout

| Path | Purpose |
|------|---------|
| `MainPage.xaml` / `MainPage.xaml.cs` | Main screen, timer logic, and saved state |
| `Resources/Images/` | Button and background SVG images |
| `Resources/AppIcon/` | Launcher icons (standard and round) |
| `Resources/Splash/` | Splash screen image |
| `Platforms/Android/` | Android-specific code and manifest |

## How the timer state is saved

Start, stop, and reset save the timer state (running flag, start time, and elapsed time) using MAUI `Preferences`. The state is restored when the page loads.

## License

No license has been chosen yet.
