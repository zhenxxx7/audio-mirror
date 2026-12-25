# AudioMirror

A zero-dependency Windows 10/11 WASAPI audio mirroring tool styled as a native **Windows 11 Quick Settings / EarTrumpet-style System Tray Flyout**. Stream your main speaker's audio to Bluetooth speakers/headphones, monitors, secondary outputs, or all outputs at once — with **ultra-low latency**, **per-output & main speaker delay sync**, and **relative linked volume**.

<p align="center">
  <img src="docs/preview.png" alt="AudioMirror Tray Flyout" width="360" />
  &nbsp;&nbsp;
  <img src="docs/preview-settings.png" alt="AudioMirror Sync Delay & Settings" width="360" />
</p>

## Features

- **Native Quality Preserved (Passive WASAPI Loopback)**  
  Taps your main speaker passively (e.g. `192 kHz / 32-bit / 2ch`) without lowering quality, resampling, or bypassing your Realtek/APO/EQ effects.
- **Ultra-Low Latency Multi-Output Mirroring**  
  Streams to one, multiple, or all active outputs simultaneously using **WASAPI Exclusive Mode** (~3 ms render buffer) with an optimized low-latency **Shared RAW Mode** fallback.
- **Native Windows 11 System Tray Flyout**  
  - Borderless flyout docked bottom-right above the taskbar, hidden from Taskbar & Alt+Tab (`Esc` or click outside to dismiss, optional Pin toggle).
  - Automatically follows **Windows Dark/Light theme**, **Transparency effects (Acrylic backdrop)**, and **system Accent Color** live without restart.
  - Optional **Run at Windows Startup** (`--tray` silent mode) in the right-click tray menu.
- **Relative Linked Volume**  
  Preserves each active output's additive volume offset relative to the main speaker (e.g. Main `40%`, Stream `60%` → moving Main to `50%` sets Stream to `70%`; `30%` sets Stream to `50%`). Offsets survive `0%`/`100%` clamping, and adjustments work both inside AudioMirror **and** externally from **Windows Quick Settings**, **Sound Settings**, or **keyboard media keys** (in both Direct Mode and Main Delay Mode).
- **Audio Delay Sync (`0–2500 ms`) & `Sync Test`**  
  - Independent per-output delay sliders for active outputs.
  - **Main Speaker Delay** via lossless virtual loopback when [VB-Audio Virtual Cable](https://vb-audio.com/Cable/) (`CABLE Input`) is installed — keeps full native sample rate & audio enhancements and auto-restores your default playback device at `0 ms`, stop, or exit.
  - Built-in **`Sync Test`** plays 10 crisp 1 kHz clicks (every 500 ms) so you can align speakers by ear in seconds.
- **Single-File, Zero External Dependencies**  
  Compiled into a tiny standalone ~105 KB native x64 `.exe` using built-in Windows .NET 4.x / WinForms / CoreAudio COM APIs.

## Quick Start

1. Download **`AudioMirror.exe`** (standalone) or **`AudioMirror-v1.0.0-win-x64.zip`** (portable bundle with helper scripts) from the [Latest Release](https://github.com/zhenxxx7/audio-mirror/releases/latest).
2. Run `AudioMirror.exe` (or `start-mirror.bat` to enable logging to `mirror.log`).
3. Toggle the outputs you want to mirror and click **Start Streaming**.
4. Click the **Gear (`⚙`)** icon at the bottom right to access **Main Delay**, per-output **Delay**, **Sync Test**, **Reset**, **Open Log**, and **Low-Latency Exclusive Mode**.
5. Left-click the tray icon anytime to show/hide the flyout; right-click for quick actions (`Link Volumes`, `Stream to All Outputs`, `Run Sync Test`, `Run at Windows Startup`, `Exit`).

## Requirements

- Windows 10 or Windows 11 (x64)
- .NET Framework 4.x (preinstalled on Windows 10/11)
- *Optional:* [VB-Audio Virtual Cable](https://vb-audio.com/Cable/) — only required if you want to add **Main Delay > 0 ms** to sync your main speaker with higher-latency Bluetooth audio.

## Build from Source

No Visual Studio or NuGet packages required — PowerShell 5.1 compiles `AudioMirror.cs` directly:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

This generates `AudioMirror.exe` in the same folder.

## CLI Options

| Flag | Description |
| --- | --- |
| `--tray` | Start hidden directly in the System Tray (used by Windows Startup). |
| `--log <path>` | Write diagnostic logs to the specified file (default: `mirror.log`). |

## Helper Scripts

- `start-mirror.bat` — launches `AudioMirror.exe` with logging enabled (`mirror.log`).
- `stop-mirror.bat` — force-stops any running `AudioMirror.exe` instance.

## License

[MIT](LICENSE) © 2026 zhenxxx7
