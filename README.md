# streamdeck-elite

![Stream Deck Example](https://github.com/macrossmerrell/streamdeck-elite/blob/master/Elite/Images/Examples/Stream%20Deck%20Example.png)

A Stream Deck plugin for Elite Dangerous. This is a custom fork of [mhwlng's original project](https://github.com/mhwlng/streamdeck-elite) and [DrFr33ze's .NET 10 conversion](https://github.com/DrFr33ze/streamdeck-elite), with Automatic Profile Switching instructions from CMDR Galyock. 

I'm an explorer at heart, and I've added new buttons and features that reflect how I play Elite Dangerous.  I hope you enjoy the additions I've made, and I'm always open to new ideas and suggestions.

**Ensure .NET 10 Desktop Runtime is installed** for proper operation: https://dotnet.microsoft.com/en-us/download/dotnet/10.0

Latest Release: https://github.com/macrossmerrell/streamdeck-elite/releases · Version history: [CHANGELOG.md](CHANGELOG.md)

## Table of Contents

- [Buttons](#buttons)
  - [Navigation & Exploration](#navigation--exploration): [Advanced Route](#advanced-route) · [On Foot Exploration](#on-foot-exploration) · [Exobiology](#exobiology) · [Nav Target Info](#nav-target-info) · [Lat / Long](#lat--long) · [Heading / Altitude](#heading--altitude) · [Planet Info](#planet-info) · [Gravity](#gravity) · [Galaxy Search](#galaxy-search) · [FSS](#fss)
  - [Ship State](#ship-state): [Odyssey Ship Status](#odyssey-ship-status) · [Supercruise Status](#supercruise-status) · [Hyperspace Status](#hyperspace-status) · [Alert](#alert) · [Alarm](#alarm) · [Ship Vitals](#ship-vitals)
  - [Controls](#controls): [Toggle](#toggle) · [Static / Repeating Static](#static--repeating-static) · [Route](#route) · [Power Pips](#power-pips) · [Fire Group](#fire-group) · [Limpet](#limpet) · [Dial / Firegroup Dial](#dial--firegroup-dial)
- [Optional Button Images](#optional-button-images)
- [Automatic Profile Switching](#automatic-profile-switching)
- [Installation](#installation)
- [How It Works](#how-it-works)
- [Credits & Thanks](#credits--thanks)

---
## Buttons

![Explorer Button Additions](https://github.com/macrossmerrell/streamdeck-elite/blob/d25031eb1ae25039aa0389b0475f9ae3cb868295/Elite/Images/Examples/explorerbuttons.png)

---
## 🧭 Navigation & Exploration

### Advanced Route
A cycling route information button designed for long-distance exploration. Displays one stat at a time and advances through your enabled options on button press or automatically on a timer.

![Advanced Routing Button Example](https://github.com/macrossmerrell/streamdeck-elite/blob/b8ddf42be943f6240e54219dfcef30688d53d651/Elite/Images/Examples/AdvancedRouteButton.png)

**Displays (6 configurable options):**
- **Jumps Remaining** — whole number of jumps left in the active route
- **Destination** — total light year distance from your current position through every remaining waypoint to your final destination
- **Next System** — straight-line distance in light years to the next system in your route
- **Trip Progress** — percentage of the route completed, based on jumps done vs. total jumps when the route was plotted
- **Fuel Status** — current main tank fuel level in tons
- **Jump Range** — current jump range in light years, calculated from your ship's FSD (including engineering and Guardian boosters) and current fuel/cargo mass

**Cycling behaviour:**
- Pressing the button advances to the next enabled option (wraps back to the start)
- **Auto Rotate** mode advances through enabled options automatically on a configurable timer (1–120 seconds)
- Button starts on Jumps Remaining by default

**Persistence:**
- Trip Progress is saved to disk and survives plugin and game restarts — progress is correctly restored even after relaunching and reopening the Galaxy Map mid-trip
- Route waypoints and Jump Range baseline are backfilled from your journal files on startup, so all options display correct values immediately without needing to replot your route or visit Outfitting

**Each option is independently configurable - Can be used to create multiple buttons for static readouts:**
- Enabled / Disabled toggle
- Custom label text (shown at top of button, e.g. rename "Destination" to whatever makes sense to you)
- Label text position and color
- Value position and color
- Background image
- Bold text toggle

**Additional settings:**
- No Route Image — shown when no route is active
- Click sound and disabled sound

> **Note:** Jump Range is calculated from your ship's actual FSD and updates in near real-time as you burn fuel or change cargo. If your FSD isn't recognised it falls back to an estimate scaled from the game's own base jump range.

### On Foot Exploration
A cycling on-foot status button for surface exploration. Only active while on foot on a planet surface — automatically shows an "Inactive" image the rest of the time (in your ship, in a station, etc.).

![On Foot Button Example](https://github.com/macrossmerrell/streamdeck-elite/blob/b8ddf42be943f6240e54219dfcef30688d53d651/Elite/Images/Examples/Onfootbutton.png)

**Displays (6 configurable options):**
- **Oxygen** — current suit oxygen level as a percentage
- **Health** — current suit health as a percentage
- **Temperature** — live ambient temperature reading in Kelvin
- **Gravity** — live gravity reading in g at your current location
- **Atmosphere** — shows whether the local atmosphere is breathable
- **Thermal Status** — shows your current thermal state: Safe, Cold, Very Cold, Hot, or Very Hot

**Cycling behaviour:**
- Pressing the button advances to the next enabled option (wraps back to the start)
- **Auto Rotate** mode advances through enabled options automatically on a configurable timer (1–120 seconds)
- Button starts on Oxygen by default

**Every option is independently configurable - Can be used to create multiple buttons for static readouts:**
- Enabled / Disabled toggle
- Custom label text, label position, and label color
- Value position and color (Oxygen, Health, Atmosphere, and Thermal default to the Edge position to avoid overlapping the label)
- Background image
- Bold text toggle

**Oxygen & Health warnings:**
- Each has its own warning color *and* its own warning image, triggered automatically by the game's own LowOxygen/LowHealth flags — the button can visually transform (not just change color) the moment either drops critical
- Falls back to the normal image if no warning image is set

**Atmosphere — grouped by state:**
- Two fully independent states: **Breathable** and **No Oxygen**
- Each state has its own text, its own image, and its own color, grouped together in settings so it's clear which belongs to which
- The correct state is detected automatically and updates live as you move between locations

**Thermal Status — grouped by state:**
- Five fully independent states: **Safe, Cold, Very Cold, Hot, Very Hot**
- Each state has its own label text, its own image, its own label color, *and* its own temperature color — so both the state name and the live temperature reading can be color-matched (or contrasted) to whichever image is showing
- The state name is shown as the label (position configurable, defaults to Very Top); the live temperature reading (`123°K` format) is shown as the value below it (position configurable, defaults to Edge)
- Falls back to the Safe-state image for any state that doesn't have its own image set

**Additional settings:**
- Inactive Image — shown whenever you're not on foot on a planet surface
- Click sound

### Exobiology
Assists with biological scanning in Elite Dangerous Odyssey by tracking your progress through the three-scan sequence required to fully record each organism.

![Exobiology Example](https://github.com/macrossmerrell/streamdeck-elite/blob/d25031eb1ae25039aa0389b0475f9ae3cb868295/Elite/Images/Examples/Bioscan.png)

**Scan Progress:**
Once you take your first biological sample, the button displays the genus (and species once identified) and begins tracking your distance from the scan point. Three pip indicators show your progress through the three-scan sequence at a glance.

**Distance Tracking:**
The meter displays how far you are from the nearest scan point, starting at 0m and counting up as you move away. If you change direction the meter counts back down. Once you've taken your second sample, both scan locations are tracked simultaneously — if you drift back toward either previous scan point the meter will count down toward it, warning you that you may be entering an overlapping colony range.

**Zone Indicators:**
The button background changes across four configurable zones based on how much of the colony range you've covered from the nearest scan point:
- **Zone A (0–20%)** — Too close, keep moving
- **Zone B (21–70%)** — Moving away
- **Zone C (71–99%)** — Almost far enough
- **Zone D (≥100%)** — Ready to scan, meter clears

**Persistence:**
The button stays active across all game states — on foot, in your ship, in an SRV — so you can monitor your position while flying back to land or repositioning between samples. Scan state and coordinates are restored automatically when the Stream Deck software restarts, even across game sessions, so you won't lose your place mid-sequence. State clears automatically when organic data is sold.

**Customization:**
Each zone has fully configurable background images, text colors, text positions, and pip appearance, giving you complete freedom to design the button around your own artwork and layout preferences.

### Nav Target Info
After completing a System Scan, the button displays information on a currently selected planet — including additional notifications on landable planets that have scannable biological or geological features, along with notifying if terraformable.

- Supports Active (targeted) and Inactive (no target) background images
- Supports any text color for both Planet Type and Biology / Geology / Terraformable text
- Supports button text placement with 11 selectable positions
- Provides option for bold text

### Lat / Long
Displays current planetary Latitude and Longitude in Ship, SRV, Fighter, and on foot — updates when Elite outputs new coordinates.

![Latitude & Longitude](https://github.com/macrossmerrell/streamdeck-elite/blob/d25031eb1ae25039aa0389b0475f9ae3cb868295/Elite/Images/Examples/latlong.png)

- Supports Near Planet and Not Active background images
- Supports any text color for both Latitude and Longitude informational text
- Support button text placement with 11 selectable positions
- Provides option for bold text

### Heading / Altitude
Displays your current heading (top) and altitude (bottom) while flying near a planetary body. Heading is shown in degrees (e.g. 270°), matching the compass reading in the ED HUD. Altitude auto-scales based on height: below 3,000m it displays in meters (e.g. 1250m), at or above 3,000m it displays in kilometers (e.g. 12.4km). The button only activates when the game reports a valid planetary position, so it stays blank in deep space or while docked.

![Heading and Altitude Example](https://github.com/macrossmerrell/streamdeck-elite/blob/59a524d1a1d7b0db09d36c955ec8f0ab7fa6cacd/Elite/Images/Examples/altandhead.png)

**Settings:**
- Near Planet Image — background image shown when planetary data is active
- Not Active Image — background image shown when no planetary data is available
- Heading Color / Position — text color and vertical position of the heading display
- Altitude Color / Position — text color and vertical position of the altitude display
- Bold — toggle bold text on or off

### Planet Info
Displays atmosphere type and surface temperature for the current planet. Activates as soon as a planet is targeted, not only once in orbit or on the surface.

![Full Atmosphere Text Example](https://github.com/macrossmerrell/streamdeck-elite/blob/b8ddf42be943f6240e54219dfcef30688d53d651/Elite/Images/Examples/planetinfo.png)

- **Atmosphere** — full capitalized name, auto-sized across up to four lines for multi-word types and temperature/pressure prefixes. `"hot thick silicate vapour"` renders as its own line per word: `HOT / THICK / SILICATE / VAPOUR`. "Rich" atmosphere qualifiers (Neon Rich, Argon Rich, Water Rich, Methane Rich, Ammonia Rich, Carbon Dioxide Rich) are labeled as such rather than showing only the base gas name.
- **Temperature** — surface temperature in Kelvin from scan data; switches to live real-time temperature when on foot
- Separate color, position, and bold settings for atmosphere and temperature text — allows for any custom background image
- Auto-scaling text fills the button width for maximum readability — limited size to avoid over-sizing

**Supported atmosphere types:** Silicate Vapour, Oxygen, Ammonia, Nitrogen, Methane, Argon, Water, Sulphur Dioxide, Neon, Carbon Dioxide, Helium, Metallic Vapour, Water Rich, Methane Rich, Ammonia Rich, Ammonia and Oxygen, Suitable for Water-Based Life, and more

### Gravity
Displays real-time planetary gravity based on your current altitude using the inverse square law:

`g(alt) = surfaceG × (planetRadius / (planetRadius + altitude))²`

![Gravity Example](https://github.com/macrossmerrell/streamdeck-elite/blob/d25031eb1ae25039aa0389b0475f9ae3cb868295/Elite/Images/Examples/GravitySample.png)

- Shows live altitude-adjusted gravity when near a planet (`HasLatLong`)
- Shows cached surface gravity (from an FSS scan) when targeting a scanned planet from supercruise, and still updates in realtime during deorbit
- Falls back to `?g` for unscanned planets
- Planet scan data is backfilled from the last 10 recent journal files on startup — works even after a fresh game session
- Offers a High Gravity Warning state, configurable to your ship's capabilities (defaults to 1.0G), with its own custom button image for a visually distinct warning
- Targeted Planet Gravity and High Gravity Warning states have independent text color settings to work with custom images / backgrounds

### Galaxy Search
Opens a web browser to an external database page for your current location. Automatically detects context — docked at a station, approaching a body, or just flying through a system — and opens the most relevant page.

**Priority logic:**
- Docked at a station → opens the station page
- Approaching a body → opens the system page (body context)
- Default (always available) → opens the star system page

**Supported services (selectable per button):**
- INARA.cz
- EDSM.net
- Spansh.co.uk

**Settings:**
- Service selector
- Optional background image
- Separate color and position controls for the service name and location label
- Bold text toggle

> **Tip:** Place multiple Galaxy Search buttons side by side, each set to a different service, for one-press access to all three databases.

### FSS
Enters or exits the Full Spectrum Scanner from supercruise with a single press, automatically handling the Analysis Mode switch the FSS requires. Shows which of three states you're currently in: **Engaged** (in the FSS), **Enabled** (in supercruise, FSS available), **Disabled** (not in supercruise).

- Each state has its own Image, Top/Bottom Text (color, position), and Bold toggle
- "Don't switch to combat mode" option — skip the Combat Mode toggle when leaving the FSS
- Click sound and error sound (played if the FSS can't be entered)

---
## 🚀 Ship State

### Odyssey Ship Status
A fully customizable ship/flight state display: every state gets its own optional image plus independent top and bottom text, each with its own color and vertical position. Leave the text fields blank on any state to use it as a pure image button.

![Ship Status](https://github.com/macrossmerrell/streamdeck-elite/blob/d25031eb1ae25039aa0389b0475f9ae3cb868295/Elite/Images/Examples/shipstatusstates.png)

**States covered (21 total):** Supercruise Charging, Supercruise Activation, Supercruise (Active), Supercruise Overcharge, Supercruise Assist, Normal Space, Hyperspace Charging, Hyperspace Jump, Fuel Scooping, Planet Approach, Orbital Cruise, Glide/Deorbit, Planetary Flight, Landed, Liftoff, Leaving Planet, No-Fire Zone, Station Approach, Docked at Station, On Foot In Station, and Station Interior.

**Settings per state:**
- Image (optional)
- Top Text, Top Text Color, Top Text Position
- Bottom Text, Bottom Text Color, Bottom Text Position
- Bold (applies to both text fields for that state)

**Additional settings:**
- Not Active Image — a global fallback image shown whenever the current state doesn't have its own image configured, so the button never falls back to a blank/generic Stream Deck key

### Supercruise Status
A status + action button for the Supercruise key binding: shows why Supercruise can't be engaged right now (if anything), and presses the Supercruise binding regardless of that state — the display is informational, pressing is left up to the pilot. Every state is independently optional (image + top/bottom text + color/position/bold); a state with nothing configured leaves the button inert (same behavior as the other buttons' "unconfigured state" handling).

**States covered:** Unavailable (not in the main ship — SRV, fighter, on foot, taxi, a non-ship vehicle like the Nomad lander, etc.), Ready, Charging, Activation (the 3, 2, 1... countdown as the FSD drops the ship into supercruise), Active (currently in supercruise), Mass Locked, Cooldown, Docked, Landed.

### Hyperspace Status
The Hyperspace counterpart to Supercruise Status — presses the Hyperspace binding instead, and shares the same hard stops (Unavailable, Mass Locked, Cooldown, Docked, Landed), but also covers things specific to a hyperspace jump that Supercruise doesn't care about: whether a destination is selected, whether there's enough fuel left to complete the jump, and the jump itself.

**States covered:** Unavailable (not in the main ship — SRV, fighter, on foot, taxi, a non-ship vehicle like the Nomad lander, etc.), Ready, Charging, Jumping (the jump itself), Mass Locked, Cooldown, Docked, Landed, No Target (no system selected to jump to), No Fuel (main tank empty).

Most people will want to place this twice on their Stream Deck — one as a Supercruise Status button, one as a Hyperspace Status button — so each key both shows and presses the jump type it's labeled for.

### Alert
A single button that monitors multiple danger conditions simultaneously and cycles through active alerts every 2 seconds. Press the button to manually dismiss all active alerts.

**Monitored alerts (in priority order):**
1. **Self Destruct** — 30s timer
2. **Cockpit Breached** — 20s timer
3. **Systems Shutdown** — 10s timer
4. **Jet Cone Damage** — 5s timer
5. **Heat Warning** — clears when overheating flag clears
6. **Heat Damage** — 5s timer, clears when overheating ends
7. **Hull Damage** — 5s timer
8. **Shields Down** — clears when shields restore
9. **Under Attack** — 4s timer
10. **Being Interdicted** — clears when interdiction ends
11. **Is In Danger** — clears when danger flag clears
12. **Low Fuel** — clears when fuel restored
13. **Docking Denied** — 5s timer

Each alert has its own configurable image, text, text color, text position, bold setting, and timeout duration. Image must be set for alerts to work. When no alerts are active, the button shows a configurable default state (image + text).

### Alarm
Shows a Normal vs. Alarm state for four combat-support functions, so the button itself warns you the moment it's needed, rather than making you remember to check.

- **Highest Threat** / **Chaff** — switches to Alarm while Under Attack
- **Heat Sink** — switches to Alarm while Overheating
- **Shield Cell Bank** — switches to Alarm while Shields are down
- Each state (Normal / Alarm) has its own Image, Top/Bottom Text (color, position), and Bold toggle
- Optional click sound

### Ship Vitals
Cycles through five live ship readouts, each independently enabled so the button can show just one stat or rotate through several (optional auto-rotate timer, skips disabled items entirely).

- **Hull** — hull integrity %, with independent Warning (default 50%) and Critical (default 20%) thresholds, each with its own image and color
- **Cargo** — cargo hold fill %, with a configurable "nearly full" warning threshold (default 90%)
- **Fuel** — main tank fill %, warning state driven by the game's own Low Fuel flag
- **Heat** — Normal / Overheating state (the game doesn't expose a numeric ship heat value outside of a suit, so this reflects the Overheating flag directly). While Overheating, the button interrupts whatever's showing and pins the display to Heat, pausing auto-rotate; once it clears, the button resets and resumes like freshly loaded
- **Shields** — Up / Down state

![Hull and Heat](https://github.com/macrossmerrell/streamdeck-elite/blob/master/Elite/Images/Examples/Heat%20and%20hull.png)
![Cargo](https://github.com/macrossmerrell/streamdeck-elite/blob/master/Elite/Images/Examples/cargo.png)

---
## 🎛️ Controls

### Toggle
Reflects the on/off (or, for Lights, three-state) status of a game toggle function, driven by the game's own key binding. See [docs/legacy.md](docs/legacy.md) for the full list of supported toggle functions.

- **Lights** now recognizes the SRV's third headlight state (On / High Beam / Off). An optional **SRV High Beam Image** is shown only while in the SRV with high beam active; ships, fighters, and every other Toggle function are unaffected.
- **Genetic Sampler** shows button state change when the sampler is deployed or stowed.
- Every state (On / Off / SRV High Beam) has its own Image, Top/Bottom Text (color, position), and Bold toggle

### Static / Repeating Static
General-purpose hotkey buttons that fire a game key binding, with no state feedback. See [docs/legacy.md](docs/legacy.md) for the difference between Static (fire-and-forget), Repeating Static (held-key), and how multi-action buttons use them.

- **Image** — an optional background image, shown behind any text
- **Top Text / Bottom Text** — two independent text fields, each with its own Text Color, vertical Position, and Bold toggle
- Text draws on a plain black background when no image is set, instead of disappearing
- Optional click sound

### Route
Shows Remaining Jumps In Route for a simple, single-stat FSD route readout (for the multi-stat cycling version, see [Advanced Route](#advanced-route)).

- Larger auto-scaling font
- Bold text option
- Vertical position adjustment to better fit custom button graphics

### Power Pips
Controls the power distributor: Reset, System, Engines, Weapons. A long press on a button sets the power distributor to 4 pips.

- Each power channel has its own **MAX Pips** background (full power), **Default** background (below max, also used as the fallback for any section left blank), and pip/half-pip/no-pip colors
- The System channel also has a dedicated **Alarm** background, shown whenever System power isn't maxed *and* you're under attack

### Fire Group
Cycles forward only through the fire groups you actually use in-game, skipping any group you've disabled — rather than always cycling through every one of the 8 possible groups regardless of what's actually set up on your ship.

- Enable/disable checkboxes for Fire Groups A–H — the button only cycles into enabled groups, and always displays whichever group is actually selected in-game, even if that group isn't one of the enabled ones
- Each of the 8 groups, plus a Disabled state (shown on foot, in an SRV, docked, landed, gear down, or mid-jump), has its own Image, Top/Bottom Text (color, position), and Bold toggle
- Click sound and error sound (played when no enabled group can be reached)

> **Note:** Elite Dangerous's journal and Status.json never expose which weapons are assigned to which fire group, or how many groups are actually configured on your ship — only the currently selected index. The plugin can't detect this on its own, which is why the Enable A–H checkboxes exist: they tell it which groups you actually use.

### Limpet
Fires limpets and shows your current limpet count directly on the key.

- **Enabled** — you have limpets and nothing is blocking firing them; **Disabled** — out of limpets, or on foot, in an SRV, docked, landed, gear down, or mid-jump
- The limpet count uses the same auto-fit text sizing as the rest of the plugin's text buttons, with a configurable position (defaults to the bottom edge)
- Each state also has its own free-text Top Text field (with its own color and position) and a Bold toggle, independent of the limpet count
- Optional per-state Image and click/error sound

### Dial / Firegroup Dial
For the 4 dials on the Stream Deck+ model. See [docs/legacy.md](docs/legacy.md) for the full rotate/press/touch binding behaviour and the Firegroup Dial's firegroup-selection variant.

---
## Optional Button Images

A set of custom button images is included in the plugin's `Images` directory, created using [Andechs75's Elite Dangerous icon PowerPoint template](https://github.com/Andechs75/Elite-Dangerous-Streamdeck-Icons/tree/master). These cover the Ship Status states and other common functions. Feel free to use, modify, or create your own using the same template.

> **Tip:** Use the PowerPoint template to design a button, take a snip, then crop in your favourite paint program to fit your Stream Deck button size.

---
## Automatic Profile Switching

The plugin supports automatic Stream Deck profile switching based on game state. To set this up:

### Follow the detailed instructions from CMDR Galyock: [Automatic Profile Switching Setup](https://github.com/macrossmerrell/streamdeck-elite/blob/master/Automatic%20Profile%20Switching%20Instructions.md).

> **Note:** Profile files are device-specific and tied to your hardware UUID. They cannot be shared universally, which is why this folder ships empty. This is an advanced setup for users who want it.

More information on the [original wiki](https://github.com/mhwlng/streamdeck-elite/wiki/Automatic-Profile-Switching).

---
## Installation

Download the latest `com.mhwlng.elite.streamDeckPlugin` from the [Releases page](https://github.com/macrossmerrell/streamdeck-elite/releases) and double-click to install.

> If the plugin is already installed, uninstall it first (right-click any button → Uninstall), then reinstall.

The plugin installs to:
```
%appdata%\Elgato\StreamDeck\Plugins\com.mhwlng.elite.sdPlugin
```

**Before uninstalling**, save any custom images or profiles you have stored in the plugin directory.

### Updating

1. Stop the Stream Deck application
2. Delete (or back up) the `com.mhwlng.elite.sdPlugin` directory
3. Restart Stream Deck
4. Double-click the new `.streamDeckPlugin` file to install

### Troubleshooting

If buttons aren't responding, check the `pluginlog.log` file in the plugin directory. A common issue is missing keyboard bindings:

```
file not found C:\Users\xxx\AppData\Local\Frontier Developments\Elite Dangerous\Options\Bindings\Custom.4.2.binds
```

If you see this, try running `StreamDeck.exe` as administrator.

**All bindings must be 'custom'** — this happens automatically once you make at least one on-foot keyboard binding. Default binding names will cause the plugin to not work correctly.

---
## How It Works

After installing, the plugin adds several new button types to the Stream Deck software: toggle buttons that mirror a game state, Static/Repeating Static hotkey buttons, Dial buttons for the Stream Deck+, and the data-driven buttons documented above. Every button is driven by a keyboard binding in Elite Dangerous — joystick/controller/mouse-only bindings need a keyboard binding added alongside them.

For the full original mechanics write-up — exact dial/static/repeating behaviour, the complete toggle-button and FSD-button lists, supported devices, and gif-image rules — see **[docs/legacy.md](docs/legacy.md)**.

---
## Credits & Thanks

- [mhwlng/streamdeck-elite](https://github.com/mhwlng/streamdeck-elite) — original plugin
- [DrFr33ze/streamdeck-elite](https://github.com/DrFr33ze/streamdeck-elite) — .NET 10 conversion and Neo support
- [BarRaider/streamdeck-tools](https://github.com/BarRaider/streamdeck-tools)
- [MagicMau/EliteJournalReader](https://github.com/MagicMau/EliteJournalReader)
- [ishaaniMittal/inputsimulator](https://github.com/ishaaniMittal/inputsimulator)
- [Andechs75 — Elite Dangerous Stream Deck Icons](https://github.com/Andechs75/Elite-Dangerous-Streamdeck-Icons/tree/master) — fantastic button icon set and PowerPoint template
- [nerdordie.com](https://nerdordie.com/product/stream-deck-key-icons/)

Also see companion application for Logitech Flight Instrument Panel and VR:
https://github.com/mhwlng/fip-elite
