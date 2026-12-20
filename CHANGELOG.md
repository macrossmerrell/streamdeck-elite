# Changelog

All notable changes to this fork, newest first. For what the plugin's buttons currently do, see [README.md](README.md).

---
## New & Updated Features (v4.5.0)

### 🆕 New: Ship Vitals button
A new cycling status button covering five live ship readouts — Hull %, Cargo %, Fuel %, Heat, and Shields — each independently enabled so the button can show just one stat or rotate through several. See [README: Ship Vitals](README.md#ship-vitals).

### 🆕 New: Hull Critical tier
Hull now has two configurable thresholds instead of one — Warning (default 50%, now orange) and a new Critical tier (default 20%, red) — each with its own image and color, so a badly damaged hull looks visibly different from a merely damaged one.

### 🛠️ Fixed: Heat showed a meaningless reading in the ship
Elite Dangerous's own status data only reports a numeric temperature while on foot (suit temperature) — there's no ship heat percentage exposed anywhere in the journal/status files. Heat now shows a Normal / Overheating state driven by the game's own Overheating flag, which is the only ship-heat signal that actually exists, instead of a frozen/incorrect number.

### 🆕 New: Heat interrupts Ship Vitals auto-rotate while Overheating
If Heat is enabled, the button now jumps straight to it and pauses rotation the moment you start overheating, so you don't have to wait for the cycle to come back around. Once it clears, the button resets and resumes rotating like it was freshly loaded.

### 🛠️ Fixed: An item with no image configured looked "inactive"
Ship Vitals (and the same underlying pattern used elsewhere) fell back to the button's "Inactive Image" whenever the currently-shown item had no image of its own configured — making a perfectly normal reading look like the whole button had gone inactive. An unconfigured item now just draws on a plain background instead.

---
## New & Updated Features (v4.4.0)

### 🆕 New: Image + Top/Bottom Text support for FSS, Toggle, Alarm, and Repeating Static
These four buttons previously showed a single flat image per state (and Repeating Static had no image or text at all). They now use the same per-state Image + Top/Bottom Text (color, position, bold) pattern as the rest of the plugin — see [README: FSS](README.md#fss), [README: Toggle](README.md#toggle), [README: Alarm](README.md#alarm), [README: Static / Repeating Static](README.md#static--repeating-static).

### 🆕 New: Fire Group redesigned — cycles only the groups you actually use, with per-group image and text
Previously each Fire Group button targeted one fixed group and only cycled there. The button now has Enable A–H checkboxes, cycles forward through only the enabled groups (skipping ones you've disabled), and every group — plus a Disabled state — gets its own Image, Top/Bottom Text, and Bold toggle so the button's look changes with whichever group is actually selected in-game. See [README: Fire Group](README.md#fire-group).

### 🛠️ Fixed: Fire Group could stop cycling entirely after this update
A button configured before the Enable A–H checkboxes existed (or any other settings blob missing them) deserialized every group to disabled, so pressing it sent no keypresses at all. The button now treats "every group disabled" as "never configured" and re-enables all eight, matching a brand-new button.

### 🆕 New: Limpet quantity now uses standard auto-fit text sizing, plus new Top Text field
The large limpet-count number drew with a custom fixed-position, capped-at-60pt loop instead of the plugin's shared text-fitting logic. It now uses the same auto-fit sizing as every other text field, with a configurable vertical position (Enabled and Disabled states both default to the bottom edge). Both states also gained a free-text Top Text field (with its own color, position, and bold) independent of the quantity. See [README: Limpet](README.md#limpet).

### 🎨 Improved: Static and Repeating Static now use the same Property Inspector card layout as every other redesigned button
Their Image/Text fields were a flat list instead of being grouped in a titled card like the rest of the plugin's buttons.

---
## New & Updated Features (v4.2.2)

### 🛠️ Fixed: Odyssey Ship Status could get stuck on No-Fire Zone (or blank)
No-Fire Zone isn't a real `Status.json` flag — it's inferred from the `Undocked` journal event, and nothing clears it again if the ship never jumps to supercruise or docks afterward. If you just flew around in normal space after undocking, the button could stay stuck on No-Fire Zone (or blank, if that state wasn't configured) indefinitely. It now expires 60 seconds after undocking, falling back to Normal Space like it should.

### 🎨 Improved: Property Inspector now has a visible way to clear a chosen image
Every image field already supported clearing the file by clicking its "Image" label, but nothing indicated that — it just looked like plain text. A small, always-visible **Clear** link now appears next to every file picker across all buttons' Property Inspector pages.

---
## New & Updated Features (v4.2.1)

### 🆕 New: Unavailable state for Supercruise Status and Hyperspace Status
Both buttons now recognize when the pilot isn't in the main ship at all — SRV, fighter, on foot, an Apex taxi, or a non-ship vehicle like the Nomad lander. Previously they'd fall back to whatever their other states happened to resolve to (e.g. Hyperspace showing "No Fuel", Supercruise showing "Ready") even though neither binding does anything in that situation. A new **Unavailable** state, with its own image/text/color/position/bold, now takes priority over every other state whenever `StatusData.InMainShip` is false.

---
## New & Updated Features (v4.2.0)

### 🆕 New: Supercruise Status and Hyperspace Status buttons
Two new status + action buttons for the FSD, one per jump type — see [README: Supercruise Status](README.md#supercruise-status) and [README: Hyperspace Status](README.md#hyperspace-status). Each shows why that jump type can't be engaged right now (if anything), while still pressing its binding on every press regardless of state. Every state is independently optional, so a button with nothing configured for the current state stays inert.

### 🆕 New: Activation / Jumping states for Supercruise Status and Hyperspace Status
Both buttons now cover the moment the jump actually happens, not just whether one can start: Supercruise Status gets an **Activation** state for the 3, 2, 1... countdown as the FSD drops the ship into supercruise (the same telemetry Odyssey Ship Status already used for its own Supercruise Activation display), and Hyperspace Status gets a **Jumping** state for the jump itself. Both clear once the ship arrives, so the button doesn't keep showing "Charging" (or "Ready"/"No Fuel") through a jump that's already under way.

### 🗑️ Removed: the deprecated Ship Status Button
Fully removed from the plugin (source, settings panel, and manifest entry). It had been superseded by Odyssey Ship Status since v4.0.0 — see [README: Odyssey Ship Status](README.md#odyssey-ship-status).

### 🧹 Housekeeping: button list reordered in the Stream Deck UI
The actively maintained/newly built buttons now appear ahead of the original mhwlng buttons in the Stream Deck action list, and the "(New)" / "(Updated)" name prefixes used while those buttons were in progress have been dropped now that they're part of the regular lineup.

### 🛠️ Fixed: multi-line auto-fit text could overflow past the bottom edge of a key
The shared text-fitting logic used by every button's top/bottom text fields only checked that each line individually fit the key's width and a per-line height cap — it never checked that a wrapped multi-line block, stacked from its configured vertical position, stayed on the key. A block starting near the top could pick a font size that walked its lower lines off the bottom edge. It now rejects any font size that would push the block past the bottom edge, stepping down to a smaller size instead.

---
## New & Updated Features (v4.1.5)

### 🆕 New: SRV High Beam support for the Toggle Button's Lights function
The Toggle Button's **Lights** function now recognizes the SRV's third headlight state. An optional **SRV High Beam Image** can be set alongside the existing On/Off images — it's shown only while in the SRV with high beam active, and everything else (ships, fighters, every other Toggle function) behaves exactly as before.

### 🎨 Updated: Property Inspector visual redesign
Every button's settings panel has been reworked into a cleaner, card-based layout: related fields grouped into labeled, color-coded cards (with sub-cards for closely related fields), labels stacked above their fields, larger image previews, and rounded, more modern controls. This is a visual change only — no settings or behavior are affected.

### 🛠️ Fixed: Advanced Route's Jump Range could be understated on engineered FSDs
A JSON-parsing bug treated a whole-number engineering modifier value (e.g. an engineered FSD's `FSDOptimalMass` landing on an exact integer) as unset, so the plugin fell back to the FSD's unengineered base stats. Jump Range now correctly reflects engineering on the Frame Shift Drive. Verified against the game's own `MaxJumpRange` figure to 5 decimal places.

---
## New & Updated Features (v4.1.3)

### ✏️ Updated: Static Button — Image, Text, Color & Position
The Static Button now has the same display options as the plugin's other buttons:

- **Image** — an optional background image, shown behind any text.
- **Top Text / Bottom Text** — two independent text fields, each with its own **Text Color**, vertical **Position**, and **Bold** toggle, so text works with two-part images (e.g. a different color or weight for each half).
- Text still draws on a plain black background when no image is set, instead of disappearing — the same fix already applied to the other text-drawing buttons.

### 🛠️ Fixed: Planet Info Button not using its 4th text line
Atmosphere descriptions with two prefix words (e.g. `"hot thick silicate vapour"`) were cramming both prefix words onto a single line, even though the button has room for a fourth line. `"thick"` is now recognized as its own prefix alongside `"hot"`/`"thin"`, and each prefix word gets its own line, so this example now renders as:

```
HOT
THICK
SILICATE
VAPOUR
```

---
## Bug Fix Release (v4.1.2)

This is a bug fix release. There are no new buttons or settings, and it is a drop-in update for v4.1.1.

### 🛠️ Fixed: Trip Progress dropping to a few percent when a route is re-plotted
- **The problem:** With a route already set, reopening the Galaxy Map makes the game announce the route again. It announces the jump target *before* the plugin has loaded the route file. v4.1.1 judged that target against the plugin's idea of the current route, decided it was a brand new trip, and threw away the remembered trip total. Progress then restarted from the remaining route length (for example a few percent instead of about 37%).
- **The fix:** The plugin no longer guesses from the jump target. A new trip is now decided only when the route file loads, by comparing the final destination: a different destination starts a new trip, and the same destination keeps its total. This does not depend on how long the route took to calculate or how the game orders its messages.
- **Safety net:** If the saved total is ever smaller than the jumps remaining, it is raised so the meter can't go negative.
- This replaces the v4.1.1 behaviour of restarting the trip when a selected star was not on the tracked route. Selecting a new star still starts a new trip, because the new route has a different destination.

---
## Bug Fix Release (v4.1.1)

This is a bug fix release. There are no new buttons or settings, and it is a drop-in update for v4.1.0.

### 🛠️ Fixed: Advanced Route button not detecting a cleared and re-plotted route
- **The problem:** If you cleared your route and plotted a new one (to the same planet or a different one), the Advanced Route button could stay on "no route". The game only reports a new jump target when the target *changes*, so re-plotting toward the same next system produced no signal and the button never recovered.
- **The fix:** After a route is cleared, the next route that loads now supplies the next system and the remaining jump count itself. The button also switches back to its Destination view.
- **Stale route file:** The route file can briefly still hold the old route after a clear. The plugin now ignores that old content until the file changes.

### 🛠️ Fixed: Trip Progress showing the wrong percentage
- **Clearing a route now starts a new trip**, so re-plotting to the same final destination no longer counts the old hops as already done.
- **Selecting a new star no longer shows a bogus percentage.** Previously the new target was measured against the previous trip's total (for example, 55% complete on a trip you had just started). A target that isn't on the route being tracked now restarts the trip at 0%.
- **Behaviour change:** Because a clear now resets progress, the game's own clears around launch and opening the Galaxy Map also restart Trip Progress. This reverses the v4.1.0 behaviour of keeping progress across those clears.

---
## New & Updated Features (v4.1.0)

### ✏️ Updated: Advanced Route Button
- **Jump Range is now exact.** It is calculated from your ship's real FSD (base stats, engineering changes to optimal mass / max fuel per jump, and Guardian FSD Boosters) using live fuel, cargo and reservoir mass, and it drops correctly when you're low on fuel. (Previously an estimate that ignored the per-jump fuel cap and scaled the booster bonus.)
- **Trip Progress no longer resets** when the game clears and re-plots the same route (launching the game, opening the Galaxy Map). It only resets when you plot a different destination, plot a longer route, or arrive at your destination.
- **Fixed a wrong Next System / Destination distance during hyperspace jumps.** It showed a hop too far ahead until the jump completed.

### ✏️ Updated: Text no longer disappears without a background image
Buttons that draw text (Gravity, Planet Info, Lat/Long, Heading/Altitude, Nav Target, Alert, Exobiology, On Foot Exploration, Odyssey Ship Status, Advanced Route, Route, Limpet, Power) now draw on a plain black background when no image is set, instead of showing nothing.

### ✏️ Updated: Text sizing on Lat/Long, Heading/Altitude and Planet Info
Font size now scales with your background image and fits the space between your configured vertical positions, so text uses the room you've given it. Three-line atmosphere text (e.g. `THIN / ARGON / SULFIDE`) is larger than before.

### 🛠️ Fixes & Under the Hood
- Journals from older game releases are now read correctly (the newest journal is chosen by file date, not by file name).
- Background images are no longer locked by the plugin, so you can edit or replace them while Stream Deck is running (a button picks up the change when its settings reload or Stream Deck restarts).
- All bundled button images now ship inside the plugin's `Images` folder, so they appear in the file picker after installing.
- Less CPU and Stream Deck traffic: data-driven buttons skip redraws when nothing has changed.
- Fixed memory leaks in text drawing and made the shared route/planet caches thread-safe.
- Removed a duplicate journal reader.

---
## New & Updated Features (v4.0.0)

### ⚠️ Important — EliteJournalReader Library Upgrade
**If you've forked this project and added your own buttons or features, read this before updating.**

This release upgrades the plugin's underlying `EliteJournalReader` library (the piece that reads Elite Dangerous's journal and status files) to the current upstream version, targeting .NET 10. This brings access to newer game data — including flags for Supercruise Overcharge — but it also changes some core APIs that custom buttons commonly plug into. If your fork adds its own buttons, there's a good chance you'll need to update them. Thank you [MagicMau](https://github.com/MagicMau/EliteJournalReader) for all your hard work!

### 🆕 Replacement of outdated EliteJournalReader - Thank you MagicMau!
This project now incorporates the latest Odyssey Flags/Flags2 events!
- Buttons have been updated to work with 'Program.JournalWatcher.MessageReceived' events.
- Addresses changes in flag names and incorrect values in the originally packaged EliteJournalReader.
- Build environment bump, using a new Newtonsoft.Json package for .NET 10.

### 🧑‍🚀 🆕 (NEW) On Foot Exploration Button
Added the On Foot Exploration button — see [README: On Foot Exploration](README.md#on-foot-exploration) for its current feature set.

### 🗺️ 🆕 (NEW) Advanced Route Button
Added the Advanced Route button — see [README: Advanced Route](README.md#advanced-route) for its current feature set.

### 🆕 (NEW) Odyssey Ship Status Button
Added the Odyssey Ship Status button, replacing the (now deprecated) Ship Status Button — see [README: Odyssey Ship Status](README.md#odyssey-ship-status) for its current feature set.

**Bug fixes carried over from the original Ship Status Button:**
- Station Approach was previously unreachable (always shadowed by No-Fire Zone) — fixed so it displays correctly once docking is granted.
- Fixed a case where climbing away from a planet without a full landing/liftoff cycle (e.g. pulling up straight out of Planet Approach) would incorrectly show Supercruise (Active) instead of Leaving Planet.

### ✏️ Updated: Planet Info Button — Atmosphere Display
Atmosphere descriptions that include temperature or pressure prefixes (e.g. `"hot sulfur dioxide atmosphere"`, `"thin carbon dioxide atmosphere"`) now display the prefix as part of the button text rather than being stripped and discarded. The button also gained a three-line auto-sizing layout, "Rich" atmosphere labeling (Neon Rich, Argon Rich, etc.), and coverage for several previously-unhandled atmosphere types (Water Rich, Methane Rich, Ammonia Rich, Ammonia and Oxygen, Suitable for Water-Based Life).

### 🗑️ Removed: (Deprecated) Hyperspace Button
The old `(Deprecated) Hyperspace Button` has been removed from the plugin entirely. It's been superseded by the **Ship Status Button** (and now the new **Odyssey Ship Status Button**), which cover the same states more reliably.

If you still have this button placed on a Stream Deck profile, it will show up as unrecognized/blank after updating — just remove it and replace it with the Ship Status or Odyssey Ship Status button instead.

---
## New & Update Features (v3.2.0)

### 🆕 (NEW) Heading / Altitude Button
Added the Heading / Altitude button — see [README: Heading / Altitude](README.md#heading--altitude) for its current feature set.

### ✏️ (Updated) Static Button
Added missing features to the original Static Button, including a Combat group (Shield Cell, Deploy Heatsink, Chaff) and a Ship group (Silent Running). Silent Running also appears in the Toggles group with explicit ON and OFF variants if you prefer directional control over a toggle.

---
## New & Update Features (v3.1.0)

### 🔭 🆕 (NEW) Galaxy Search Button
Added the Galaxy Search button — see [README: Galaxy Search](README.md#galaxy-search) for its current feature set.

### 🆕 Updated: Exobiology Button
Added biological scan-progress tracking to the Exobiology button — see [README: Exobiology](README.md#exobiology) for its current feature set.

---
## New & Update Features (v3.0.0)

### ✏️ Updated: Planet Info Button now activates when a planet is targeted.

### ✏️ Updated: Gravity Button
- Targeted planet shows FSS scan gravity information (no longer just in orbit / on planet), and still updates in realtime during deorbit.
- Offers a High Gravity Warning State that is configurable based on your ship's capabilities, which defaults to 1.0G. Offers custom button image settings to make a visually distinct warning.
- Targeted Planet Gravity and High Gravity Warning states have independent text color settings to work with custom images / backgrounds.

---
## New & Update Features (v2.9.0)

### 🆕 Navigation Target Info Button
Added the Nav Target Info button — see [README: Nav Target Info](README.md#nav-target-info) for its current feature set.

### 🆕 Latitude & Longitude Button
Added the Lat/Long button — see [README: Lat / Long](README.md#lat--long) for its current feature set.

---
## New & Update Features (v2.8.0)

### 🆕 Ship Status Button
Added the original Ship Status Button (now deprecated in favor of Odyssey Ship Status — see v4.0.0 above), a single-image button that automatically updates with the ship's current flight state. Handled the full departure/approach sequence, including orbital cruise, Leaving Planet vs. Planet Approach bouncing, and a 2.5s Liftoff display.

### 🆕 Planetary Gravity Button
Added the Gravity button's real-time altitude-adjusted gravity calculation — see [README: Gravity](README.md#gravity) for its current feature set.

### 🆕 Planet Info Button
Added the Planet Info button — see [README: Planet Info](README.md#planet-info) for its current feature set.

### 🆕 Alert Button
Added the Alert button — see [README: Alert](README.md#alert) for its current feature set.

### ✏️ Updated: Route Button
- Larger auto-scaling font
- Bold text option
- Vertical position adjustment to better fit custom button graphics

### ✏️ Updated: Toggle Button
- Added **Genetic Sampler** option — shows button state change when the sampler is deployed or stowed, useful for explorers
