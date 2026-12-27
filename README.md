# GroveGames.Platform

Application state, display settings, build environment and a clock that resists device time changes, in C# for Unity and .NET.

[![Build Status](https://github.com/grovegs/Platform/actions/workflows/release.yml/badge.svg)](https://github.com/grovegs/Platform/actions/workflows/release.yml)
[![Checks](https://github.com/grovegs/Platform/actions/workflows/checks.yml/badge.svg)](https://github.com/grovegs/Platform/actions/workflows/checks.yml)
[![NuGet](https://img.shields.io/nuget/v/GroveGames.Platform)](https://www.nuget.org/packages/GroveGames.Platform)
[![Latest Release](https://img.shields.io/github/v/release/grovegs/Platform)](https://github.com/grovegs/Platform/releases/latest)

## Features

- `IApplication`: `Active`, `Inactive` and `Background`, with a `StateChanged` event, worked out from pause and focus
- `IDisplay`: the target frame rate, and a screen sleep timeout that can be the system setting, never, or a number of idle seconds
- `IClock`: UTC time that starts from the device time once and then follows the device's boot clock, so changing the device time does not move it
- `IPlatformSettings`: the target frame rate and sleep timeout a display starts with, with `PlatformSettings` as the plain implementation
- `Environment`: editor, development or production, with the app version and a version name
- Each of these talks to the platform through one small interface: `IApplicationDevice`, `IDisplayDevice`, `IClockDevice`, `IClockStorage`
- Unity: the devices for the Editor, Android and iOS, clock storage in PlayerPrefs or GroveGames.Database, and `UnityPlatformSettings`, the same settings as an asset
- Test doubles for your own tests: `FakeApplication`, `FakeClock` and `FakeDisplay` in the editor-only `GroveGames.Platform.Unity.Testing` assembly

## .NET

### Installation

```bash
dotnet add package GroveGames.Platform
```

### Usage

```csharp
using GroveGames.Platform;

var application = new Application(applicationDevice);
application.StateChanged += change => Console.WriteLine($"{change.Previous} -> {change.Current}");

var clock = new Clock(new SystemClockDevice(), clockStorage, application);
var now = clock.UtcNow;
var fireTime = clock.GetDeviceTime(now.AddHours(8));

var display = new Display(displayDevice, new PlatformSettings(targetFrameRate: 60, SleepTimeout.FromSeconds(120f)));
display.Update(deltaTime);
```

- The application is `Background` while paused, `Active` while focused and `Inactive` otherwise.
- After a reboot the clock takes the device time again, but never goes back before the time it saved. It saves when the application leaves `Active` and when it is disposed.
- A reboot is detected by the device's boot id. On Android it is the boot count with a random install id kept in the app's no-backup folder, so a backup restored to another device never matches. When a device cannot provide one, a warning is logged and every launch takes the device time, so moving the clock while the game is closed then moves the game clock too.
- Saved clock state that is out of range is ignored. With PlayerPrefs, a failure to save it is logged.
- Read the clock on the main thread.
- A time handed to the operating system, such as a notification's fire time, goes through `GetDeviceTime` first.
- With a timed sleep timeout, call `Display.Update` every frame. It keeps the screen on while there is input and releases it after the idle seconds.
- `SystemClockDevice` counts from process start with a monotonic timer, so changing the system clock does not move it. It is the device for platforms that have no boot clock, such as the Editor, desktop and WebGL. On macOS and Linux that timer stops while the computer sleeps, so the time falls behind by the sleep until the next launch.

## Unity

### Installation

1. Install the core package via [NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity):
    - Open Window > NuGet > Manage NuGet Packages
    - Search for `GroveGames.Platform` and install

2. Add the Unity package via Git URL:
    - Open Package Manager (Window > Package Manager)
    - Click "+" > "Add package from git URL"
    - Enter: `https://github.com/grovegs/Platform.git?path=src/GroveGames.Platform.Unity/Packages/com.grovegames.platform`

3. Create a `csc.rsp` file in your `Assets/` directory with the following content to enable C# 10 features:

    ```text
    -langversion:10
    -nullable:enable
    ```

### Usage

With [GroveGames.DependencyInjection](https://github.com/grovegs/DependencyInjection) installed:

```csharp
using GroveGames.Platform.Unity;

builder.AddApplication();
builder.AddClock();
builder.AddDisplay();
```

- With [GroveGames.DeveloperTools](https://github.com/grovegs/DeveloperTools) installed and `GROVEGAMES_DEVELOPERTOOLS` defined, `AddApplication()` also registers the Platform options, a time scale slider.
- With [GroveGames.DeveloperTools](https://github.com/grovegs/DeveloperTools) installed and `GROVEGAMES_DEVELOPERTOOLS` defined, `AddClock()` also registers "Advance 1 Hour" and "Advance 1 Day" options, through `Clock.Advance`. The clock never goes back, so an advance stays on that device until its data is cleared.
- `AddClock()` needs `AddApplication()`. With [GroveGames.Database](https://github.com/grovegs/Database) installed it stores its state there and needs the database registered; otherwise it uses PlayerPrefs. State saved in PlayerPrefs is not moved to the database, so the first launch after adding GroveGames.Database takes the device time.
- The default target frame rate and sleep timeout are in Project Settings > GroveGames > Platform, stored in a `UnityPlatformSettings` asset, which implements `IPlatformSettings`.
- `UnityEnvironment.IsEditor`, `IsDevelopment` and `IsProduction` are constants, so the compiler removes the branch that does not apply. A build is a development build when the `DEVELOPMENT` symbol is defined. `UnityEnvironment.Current` is the same information as a core `Environment`.

## Development

### Project Structure

- `src/GroveGames.Platform/` - Core .NET library (`net10.0`, `netstandard2.1`)
- `src/GroveGames.Platform.Unity/` - Unity package
- `tests/` - xUnit tests
- `sandbox/` - Sample applications for testing

### Commands

```bash
dotnet build                        # Build all projects
dotnet format                       # Format code
dotnet test                         # Run tests
dotnet pack -c Release              # Create NuGet packages
```

### Requirements

- .NET 10.0 SDK

## Contributing

Contributions are welcome. Please read the [contribution guide](https://github.com/grovegs/.github/blob/main/CONTRIBUTING.md) first.

## License

Copyright © Grove Games. GroveGames.Platform is open source under the [MIT license](LICENSE).

[![Grove Games](https://raw.githubusercontent.com/grovegs/.github/main/images/grove-games.svg)](https://grove.gs)
