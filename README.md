# dots-and-mits

Lightweight Dalamud plugin that shows an on-screen reminder when your current target is missing your job DoT, or when that DoT is about to expire.

Visual reminder only — no automation.

## Prerequisites

* XIVLauncher, FINAL FANTASY XIV, and Dalamud installed; game launched with Dalamud at least once
* XIVLauncher at default paths (or set `DALAMUD_HOME` for a custom Dalamud dev directory)
* .NET SDK available (IDE usually handles this)

Helpful docs: [Dalamud Developer Docs](https://dalamud.dev)

## Building

1. Open `dots-and-mits.sln` in Visual Studio or Rider.
2. Build the solution (Debug is fine for testing).
3. Output DLL: `dots-and-mits/bin/x64/Debug/dots-and-mits.dll` (or `Release`).

## Activating in-game

1. Launch the game and open Dalamud settings with `/xlsettings`.
2. Go to **Experimental** and add the full path to the folder containing `dots-and-mits.dll` (or the DLL itself) under Dev Plugin Locations.
3. Open `/xlplugins` → **Dev Tools → Installed Dev Plugins**, find **dots-and-mits**, and enable it.

You only need to add the path once. After rebuilding, reload the plugin from the installer.

There is no slash command — the overlay appears automatically when a tracked job’s DoT is missing or expiring on your hard target.

## Project notes

* C# namespace is `DotsAndMits` (hyphens are not valid in C# identifiers).
* Assembly / internal name is `dots-and-mits`.
* Manifest metadata lives in `dots-and-mits/dots-and-mits.json`.