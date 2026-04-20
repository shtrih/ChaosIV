# ChaosIV

*ChaosIV* is a Chaos mod for Grand Theft Auto IV inspired by similar mods for GTA V and GTA:SA.
The mod has been tested to work with 1.0.4.0 and 1.0.7.0, though it may likely also work with 1.0.8.0 and the Complete Edition.

A list of implemented effects can be found here: https://docs.google.com/spreadsheets/d/16mKSpQb9KH387viPWK97ejFQ6xchB1lvvpeXNYW66rI/edit?usp=sharing

# Installation

1. Install [`ASI loader`][4] (dinput8.dll) and [`.NET ScriptHook`][5] (for Steam game version [v1.7.1.7b][6] worked for me).
2. For `Complete Edition`, install the Compatibility Patch: https://www.lcpdfr.com/downloads/gta4mods/g17media/26726-compatibility-patch-for-gta-iv-complete-edition/
3. Unzip the [ChaosIV-v.x.x.zip][2] file into your GTA IV installation folder.
4. Copy `ChaosIV.example.ini` to `ChaosIV.ini` and adjust settings.

# Twitch Chat Voting

Viewers vote for effects by typing a number (`1`, `2`, etc.) or the exact effect name in your Twitch chat. No Partner/Affiliate status or OAuth token is required — the mod connects as an anonymous IRC reader.

1. Set `twitchPolls=true` in `ChaosIV.ini`.
2. Set `twitchChannel` to your Twitch channel name (without `#`).
3. Start the game.
4. Open ingame console (`~`) to verify the script loaded and IRC connected.
5. Viewers vote by typing numbers or effect names in chat during each poll round.

**How it works:**
- Each poll round picks 2-5 random effects as options.
- Viewers vote by typing `1`, `2`, etc. or the exact effect name (case-insensitive).
- One vote per user — last vote wins.
- After poll time expires, the winning effect is deployed. If no votes, a random effect is chosen.

# OBS Widget

A built-in browser widget shows the current poll with real-time vote counts. Add it as a Browser Source in OBS.

1. Set `obsWidgetPort=8080` in `ChaosIV.ini` (set to `0` to disable).
2. In OBS, add a Browser Source with URL: `http://localhost:8080/`
3. Set width to `400px`, height as needed.
4. The widget has a transparent background and shows poll options with progress bars.

## How to Contribute
Make sure you have your `ASI loader` and `.NET ScriptHook` installed, and then clone the repo into the `for Developers` folder within the `scripts` folder.

When you build the mod (or it crashes), you don't need to restart the game. Open the console (`~` button) and type `reloadscripts`. It reloads and start scripts from the disk.
Type `abortscripts` to stop scripts.


[2]: https://github.com/shtrih/ChaosIV/releases
[4]: https://github.com/ThirteenAG/Ultimate-ASI-Loader/releases/tag/v4.52
[5]: https://gtaforums.com/topic/946154-release-gtaiv-net-scripthook-v1718-support-for-gta-iv-1080-and-eflc-1130-by-arinc9-zolika1351/
[6]: http://hazardx.com/files/gta4_net_scripthook-83
