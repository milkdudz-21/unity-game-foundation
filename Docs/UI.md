# Game interface

The only live UI is a UI Toolkit loading veil with a gold marker and localized status. LoadingView owns its temporary panel, safe insets and input classification. Core.Navigation independently models ownership and previous focus. Theme.uss is a provisional library. No approved art, production buttons, icon atlas or menu implementation exists. Art review is required before shipping.

| Screen | Primary action and return |
|---|---|
| Title, load and save | Continue or start if empty. Select a slot, confirm overwrite, cancel to prior slot |
| HUD, pause | Contextual interact, pause opens resume. Online pause leaves simulation running |
| Settings, accessibility | Apply language, scale, motion and caption preferences. Cancel restores prior values |
| Inventory, equipment, skills | Inspect before equipping or learning. Back to focused item |
| Shop, dialogue, quests | Confirm purchase, advance one line or track one objective. Return to prior context |
| Notification, loading | Announce without stealing focus. Completion dismisses. Offer recovery on failure |
| Failure, victory, confirmation | Retry or continue. Destructive confirmation defaults to cancel. Back never commits |

Give each screen a presenter, a view and a single primary action. Push modal ownership before actions. Remember the focused control, restore it on pop or choose the first enabled control if removed. Use Input System UI submit, cancel and directional actions with explicit neighbors. Switch glyph on meaningful input. Suppress held submits and double activation until released. Keep audio feedback immediate. Use 180 ms transitions or zero with reduced motion.

Use .panel, .card, .mark, .icon, .glyph, .progress and .action styles. Pair icons with labels. The ink and accent palette needs contrast review. Focus has a visible border. Idle, hover, pressed and selected get separate treatments. Busy, disabled, error and cooldown block submission in the model. Add explanatory text and remaining time. Future reusable controls must bind the state and disabled semantics together. Use 56 px minimum targets, wrap labels, avoid fixed text widths, support user scaling and scroll overflow. Check 4:3 to ultrawide, safe insets and 200% text. Only loading font sizing by screen height is wired today.
