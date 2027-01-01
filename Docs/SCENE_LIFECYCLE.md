# Scene lifecycle

EditorBuildSettings orders Bootstrap before Gameplay. Session.Start rejects another initialized root, moves the root into DontDestroyOnLoad, binds a preference adapter, creates Language and a temporary child LoadingView. After a frame it verifies Gameplay is in the build and yields the single-mode asynchronous load. It marks Ready and destroys the overlay after activation. The bootstrap camera, volume and light leave with their scene. Only the root, language and stateless asset service survive. No level asset lease is retained.

The view owns the panel and its language subscription. OnDestroy removes both. The session ends on player shutdown or explicit test teardown. Enter Gameplay directly only to inspect its environment. Future transitions should use a dedicated scene loader with serialized requests, cancellation of obsolete presentation work and teardown before activation. Never reload Bootstrap to change levels.

A missing build scene keeps the localized restart message visible. Restore build order and check case-sensitive paths. Package/import faults and exceptional load failures still need full recovery testing.
