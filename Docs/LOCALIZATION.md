# Language and player copy

English (en-US) is the sole proposed launch locale. Assets/Game/UI/Resources/English.txt is UTF-8 with one key|message|translator note per line. No embedded pipes or newlines. Use lowercase dotted semantic IDs. Never reuse an ID with changed meaning. Bootstrap owns the English fallback. Unknown locale selects English, unknown key resolves to common.unavailable. No raw ID is displayed. Language.Select persists through the injected preference and raises Changed. en-XA doubles and accents text, ar-XB tests RTL direction with isolated English. Neither is a translation.

~~~powershell
python Tools/check.py --extract
python Tools/check.py
./Tools/verify.ps1
~~~

Send Results/English.csv to translators. Return reviewed translations by ID, retaining notes and placeholder types. The checker compares literal loading keys and the explicit scenario inventory in Tools/scenarios.txt to English. Register additional consumers there or extend extraction. Review inventory removals to catch stale keys. The validator catches structural errors, common debug leakage and slot placeholder drift. Review tone manually.

Language.Text formats typed arguments with CultureInfo. Count uses English one/other branches, Variant chooses a known option or other. This is a limited category system. Before a second real language add a per-locale table provider and CLDR-aware ICU or Unity Smart Strings implementation, validate argument parity and plural categories, then fall back by key to English. Do not apply English grammar to other languages. Format numeric quantities with N, dates with d and local times with t after UTC conversion. Use C only when the currency matches the culture, otherwise bind an explicit currency code. Convert units by preference and translate the full quantity phrase. Persist invariant IDs, integer amounts and UTC times. Never accept translated strings as game rules or evaluate remote templates.

Require native review of bidi punctuation and numbers, mirrored navigation, CJK wrapping, combining marks, IME composition and candidate windows before enabling a locale. Use licensed fallback font atlases per script with glyph budgets. The current glyph smoke check uses LegacyRuntime, not final shaped output. Windows fonts and culture data can differ across builds. Lease fonts, voice and artwork per language, switch after loading, refresh views then release old assets. Tie captions to stable cue IDs with speaker, timing and non-speech sound labels. Fall back to English captions independently of voice.

Review boot failure, offline, timeout, reconnect, recovery, empty slots, invalid saves, permission failure and success in the table. Use the stated safe-save wording only when the described precondition holds. Show action and impact first. Keep exceptions, paths and protocol details in private diagnostics only. Only boot loading and failure are wired.
