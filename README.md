# ZStop

A simple stopwatch for Wear OS smartwatches, built with .NET MAUI.

## Features

- Large center button: tap to start, tap again to stop (the timer pauses and resumes from where it stopped).
- Reset button (↺) returns the timer to `00:00:00`.
- Elapsed time shows as `HH:MM:SS`.
- If Android closes the app while the timer is running, reopening it restores the timer and keeps counting from the original start time.
- Works with voice assistants that can open apps by name (for example, "Open ZStop" on Samsung Galaxy Watch with Bixby).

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
