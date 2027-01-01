# Contributor contract

Read README and the affected Docs files before editing. Use Assets/Game/<area> and Foundation.<area>, with feature namespaces matching their own assembly name. Follow ARCHITECTURE.md for dependency direction and record new decisions there. No circular references or mutable global services.

Use plain C# for policy and data transforms, ScriptableObject for authored immutable configuration and MonoBehaviour for engine callbacks, object binding and lifetime. Inject interfaces at the scene boundary. Use instance events, subscribe and unsubscribe symmetrically. Route transitions through the bootstrap lifecycle, asset requests through scoped leases and all visible copy through stable keys. Never surface diagnostics to players.

Add deterministic Edit Mode contracts, Play Mode integration and failure/teardown tests. For UI include device, focus, locale, glyph and visual checks. Run python Tools/check.py --extract and ./Tools/verify.ps1 -Build from root. Read VERIFICATION.md for manual captures. Update affected documentation, version history and captions. Mark blocked checks accurately. Exclude credentials, generated caches, private paths and personal screenshots.
