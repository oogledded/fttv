# Fortune TV Windows Desktop Player (.NET 8 + WPF + libmpv)

This app is a locked-down Windows desktop player that only plays:

`http://103.215.194.93:8282/hls/fortunetv/live/vmix_480.m3u8`

## Features

- Fullscreen by default.
- Low-latency tuning for live HLS.
- Fast reconnect tuning (`stream-lavf-o` reconnect options).
- Minimal controls only:
  - Play/Pause
  - Mute/Unmute
  - Volume slider
  - Reconnect button
- Stream URL is hardcoded and cannot be edited in the UI.

## Prerequisites

- Windows 10/11
- .NET 8 SDK
- `libmpv-2.dll` and mpv runtime DLL dependencies available next to the app executable.

### Getting mpv runtime files

1. Download a current Windows mpv build that includes `libmpv-2.dll`.
2. Copy `libmpv-2.dll` and required mpv dependency DLLs to your output folder after build:
   - `FortuneTvPlayer\bin\Debug\net8.0-windows\`
   - or `FortuneTvPlayer\bin\Release\net8.0-windows\`

> If DLLs are missing at runtime, Windows will show a DLL load error on startup.

## Build

```powershell
dotnet restore
dotnet build FortuneTvPlayer.sln -c Release
```

## Run

```powershell
dotnet run --project FortuneTvPlayer/FortuneTvPlayer.csproj -c Release
```

## Publish (optional)

```powershell
dotnet publish FortuneTvPlayer/FortuneTvPlayer.csproj -c Release -r win-x64 --self-contained false
```

Then copy mpv DLL files next to the published EXE in:

`FortuneTvPlayer\bin\Release\net8.0-windows\win-x64\publish\`

## Notes

- Closing the window exits the app.
- URL is intentionally hardcoded in `MainWindow.xaml.cs`.
