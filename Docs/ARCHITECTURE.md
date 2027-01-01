# Decisions and boundaries

The workspace had no earlier game, design record, approved art or core loop. Only entering a minimal scene is in scope. The following decisions are provisional until the first playable slice.

| Decision | Reason and consequence |
|---|---|
| 001 • URP on Windows | The local blank template supplies matching renderer assets and an Input System action map. Keep the desktop quality profile. Recheck materials before switching pipelines. |
| 002 • Composition at Session | A persistent root wires per-session objects. Scene views subscribe to narrow contracts and unsubscribe when destroyed. No mutable static registry or event bus. |
| 003 • Server authority | A trusted server will own movement, hits, rewards and save commits. Clients send sequenced input and display reconciled snapshots. No transport or server process has been selected. |
| 004 • UI Toolkit | Windows targeted retained layout, shared styles and testable plain navigation. See UI.md for limits. |

## Compile graph

Each folder under Assets/Game owns a Foundation.<area> definition. Core has no project dependencies. Gameplay, AI, Save and Networking depend only on Core and exclude engine references. Combat, Inventory, Quests, NPCs, Economy, Weather and Dialogue depend on Gameplay and Core. These feature folders reserve boundaries only. Add shared contracts to Core only when multiple consumers need them.

Systems consumes Core and Addressables. Movement, Rendering and Audio may adapt engine objects to Core. UI consumes Core and Input System. Bootstrap references Core, Systems, UI, Save and Networking. Editor tooling depends on Addressables editor APIs. Tests sit downstream. Never import a composition root into a feature. Auto references are off. Move code out of Assembly-CSharp.

Language emits Changed and persists through IPreference. Navigation owns screen and focus data. HitWindow deduplicates a single validated action. These are independent contracts, not a simulation. Record new decisions here with motivation, alternatives, consequences and verification evidence.
