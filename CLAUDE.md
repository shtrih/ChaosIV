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

### Entry point

`ChaosMain.cs` — extends `GTA.Script`. Handles the effect system, timers, Twitch IRC, OBS widget, and in-game UI overlay via `Tick` and `PerFrameDrawing` events.

### Effect system

The `Effect` struct (`Common/EffectStruct.cs`) has fields `Name`, `Start`, `Loop`, `Stop`, `Timer`, `Conflicts`. Effects are registered in the `ChaosMain` constructor by calling static `Register()` methods from category classes. Each effect can be instant (Start only), timed (Start + Timer + Stop), or continuous (Start + Loop + Stop).

**Effect category files** (`Effects/`):
- `MiscEffects.cs`, `PedEffects.cs`, `PlayerEffects.cs`, `TimeEffects.cs`, `VehicleEffects.cs`, `WeatherEffects.cs`

Each file contains a static class with a `Register(List<Effect>)` method and static effect methods.

### Shared state

- `Common/ChaosState.cs` — static mutable state: `Player` (GTA.Player reference from Script), `Wait` (Action<int> delegate for Script.Wait), `IsBlind`, `IsHUDless`, `LagTicks`, `BarColor`, `EffectTimer`, fonts, animations
- `Common/EffectData.cs` — static data: `R` (Random), `Vehicles`, `Boats`, `Speeds`, `Safehouses`, `InFrontOfPlayerPosition()`

**Important:** Effect methods are static and run outside the Script instance context. Use `ChaosState.Player` instead of `Player`, `ChaosState.Wait(200)` instead of `Wait(200)`, `EffectData.R` instead of creating new Random instances.

### Twitch chat voting

`Twitch/TwitchChatClient.cs` — IRC client on a background thread. Connects to `irc.chat.twitch.tv:6667` with anonymous auth (no token needed). Reads chat messages into a `ConcurrentQueue`, drained by `ProcessPendingMessages()` called from `ChaosLoop` (game thread). Auto-reconnects on disconnect.

`Twitch/VoteManager.cs` — vote counting per poll. Parses votes by number ("1"-"5") or exact effect name (case-insensitive). One vote per user (last vote wins). Tie-breaking by random selection.

### OBS widget

`ObsWidget/ObsWidgetServer.cs` — HTTP server (`HttpListener`) on a background thread. Serves an inline HTML page at `/` and an SSE endpoint at `/events`. `PushUpdate()` sends poll state (options, votes, winner) as JSON to all connected SSE clients. Widget has transparent background for OBS browser source overlay.

### In-game UI

Custom 2D overlay drawn every frame via `PerFrameDrawing` using `GTA.Graphics`. Timer bar (top of screen) and recent effects list (up to 3 active timed effects). Colors vary by GTA episode: IV=yellow, TLAD=red, TBoGT=magenta.

### Configuration

INI file based. `ChaosIV.example.ini` is the template — users copy it to `ChaosIV.ini`. Settings control disabled effects, timing intervals, Twitch parameters (`twitchPolls`, `twitchChannel`, `pollTime`, `pollCooldown`, `applyRandomEffectOnCooldown`), and OBS widget (`obsWidgetPort`).

## Code Style

- Tab indentation (4-width), CRLF line endings
- Explicit types — no `var` keyword (all three `csharp_style_var_*` settings are `false`)
- PascalCase for types, properties, methods; `I` prefix for interfaces
- Always use braces (`csharp_prefer_braces = true`)
- Methods and constructors use block bodies (not expression-bodied)
