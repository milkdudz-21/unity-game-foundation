# Verification record

The first Unity 6000.6.8f1 batch creation attempt returned code 198 before import. Activate the editor in Hub with an entitled account first. No editor import, package restore, build, rendered screenshot or Play Mode result is claimed.

Local checks run during authoring:

- python Tools/check.py --extract passed assembly graph, scene GUID and copy checks.
- Roslyn compiled Core, Networking and Contracts.cs against Unity's bundled NUnit. A temporary Mono runner directly invoked all three test methods successfully. This bypassed Unity Test Runner.
- A temporary Roslyn compile used installed engine assemblies and substitute declarations for package APIs. This cannot validate package signatures or assembly resolution.

## Reproduction and CI

Run ./Tools/verify.ps1 -Build in PowerShell 7. Check Results/Prepare.log for package or settings creation errors. Inspect Results/EditMode.xml and Results/PlayMode.xml for individual tests. The build step is gated on passing suites. Commit the resolved package lock and review generated Addressables settings after successful import.

GitHub Actions runs the Python checks on pushes and pull requests. Dispatch the editor job only on reviewed main using a clean, isolated, licensed Windows runner labeled unity-foundation with UNITY_RUNNER repository variable enabled. Keep activation information outside source control. Never run untrusted PR code on a privileged runner.

## Capture checklist

Run LocalesAndGlyphs interactively with the Game view visible. Review Results/en-US.png (loading), en-XA.png (expanded copy) and ar-XB.png (direction stress). Capture Gameplay separately after entry and boot failure in a disposable test configuration with Gameplay excluded. Crop to the player surface, inspect for private details and add captioned captures to README. Repeat after theme or locale changes. Batch mode skips captures. A visual review is still required before release.

Flow checks safe inset arithmetic and device classification with virtual devices. It does not exercise real hardware switching or navigate rendered menus. Contact fixtures test queries, not a full movement controller. See MOTION.md and UI.md for outstanding acceptance work.

The [initial GitHub preflight](https://github.com/milkdudz-21/unity-game-foundation/actions/runs/53121405008) passed. The final local ./Tools/verify.ps1 -Build invocation passed Python checks and stopped at Prepare with the same license error 198. The editor suites and build did not run.
