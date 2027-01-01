# Persistence

Only settings.locale is implemented. Session.Preferences stores a validated locale string in PlayerPrefs and flushes it when selected. This is local, untrusted and independent of progress.

Reserve Foundation.Save for versioned DTOs and migrations. Use invariant item IDs, UTC timestamps, server revision and schema version. A future server validates ownership and expected revision before committing progress. Clients cannot submit balances. For offline snapshots write a sibling temporary file, flush, verify, then atomically replace and keep one previous generation. Reject malformed and future schemas without overwriting. Test interrupted writes, permission errors, stale revisions, migrations and recovery before enabling save UI. Show success only after commit and use safe-progress copy only when the last generation is intact.
