# Unity Game Foundation

Windows x64 architecture prototype, version 0.1.0. Bootstrap shows a localized loading overlay, retains one session and opens an empty URP camera, light and volume scene asynchronously. No character, playable loop, network transport, menus or hotkeys yet.

## Start

1. Install the pinned Unity 6000.6.8f1 editor with Windows support and activate it in Hub. This was the newest local editor. Use the project root containing Assets, Packages and ProjectSettings. Allow package resolution.
2. Run **Foundation → Prepare content** once to create the default local Addressables catalog and register the sample. Open Assets/Scenes/Bootstrap.unity and press Play. The sky after loading is intentional.
3. Run both suites in Test Runner. For PowerShell 7 and Python 3.10+ from the repository root use the commands below. Close the editor first for batch execution.

~~~powershell
python Tools/check.py --extract
./Tools/verify.ps1
./Tools/verify.ps1 -Build
~~~

Build output is Build/Foundation.exe. Results contains private logs, test XML and the optional translator export. Set -Unity to override the executable path. See [verification and capture instructions](Docs/VERIFICATION.md). No editor screenshots are available yet because the local license check stopped before import.

## Guide

[Architecture](Docs/ARCHITECTURE.md) · [Scenes](Docs/SCENE_LIFECYCLE.md) · [Assets](Docs/ADDRESSABLES.md) · [Saves](Docs/SAVE_SYSTEM.md) · [Motion and collision](Docs/MOTION.md) · [Interface](Docs/UI.md) · [Localization](Docs/LOCALIZATION.md) · [Extension](Docs/ADDING_A_SYSTEM.md) · [Contributor rules](Docs/AI_INSTRUCTIONS.md) · [Changes](CHANGELOG.md)

The settings, action map and minimal scene derive from the installed Unity blank URP template. Unity and its packages retain their respective terms.
