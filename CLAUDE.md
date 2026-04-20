# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Development

```bash
dotnet build -c Release /p:Platform=x86
```

Output DLL: `bin/x86/Release/netstandard2.0/ChaosIV.dll`

- **x86 platform required** — GTA IV ScriptHook runs as 32-bit
- ScriptHookDotNet is a local DLL reference (not a NuGet package), path configured in `.csproj`
- No test suite — all testing is manual in-game
- Hot-reload in game: type `reloadscripts` in the GTA IV ScriptHook console
- Post-build auto-copy to game directory is currently disabled (commented out in `.csproj`)

## Architecture

**Framework**: GTA IV .NET ScriptHook plugin targeting .NET Standard 2.0.

**Entry point** (`ChaosMain.cs`): Extends `GTA.Script`. Handles the effect system, timers, and in-game UI overlay via `Tick` and `PerFrameDrawing` events.

**Effect system**: The `Effect` struct has fields `Name`, `Start`, `Loop`, `Stop`, `Timer`, `Conflicts`. Effects are registered in the `ChaosMain` constructor and organized by category using `#region` blocks: Misc, Ped, Player, Time, Vehicle. Each effect can be instant (Start only), timed (Start + Timer + Stop), or continuous (Start + Loop + Stop).

**Twitch poll integration**: `PollProxy.cs` spawns an external `ChaosIVTwitchPollProxy.exe` process. Communication uses named pipes via `PipeServer.cs` (pipe name: `ChaosIVTwitchPollProxyPipe`). JSON messages are defined in `WS/Messages/` using Newtonsoft.Json serialization. The proxy connects to FrankerFaceZ's poll-shim for Twitch viewer voting.

**In-game UI**: Custom 2D overlay drawn every frame via the `PerFrameDrawing` event using `GTA.Graphics`. Includes a timer bar (top of screen) and recent effects list (up to 3 active timed effects). Colors vary by GTA episode: IV=yellow, TLAD=red, TBoGT=magenta.

**Configuration**: INI file based. `ChaosIV.example.ini` is the template — users copy it to `ChaosIV.ini`. Settings control disabled effects, timing intervals, and Twitch poll parameters (duration, cooldown, passphrase, port).

## Code Style

- Tab indentation (4-width), CRLF line endings
- Explicit types — no `var` keyword (all three `csharp_style_var_*` settings are `false`)
- PascalCase for types, properties, methods; `I` prefix for interfaces
- Always use braces (`csharp_prefer_braces = true`)
- Methods and constructors use block bodies (not expression-bodied)
