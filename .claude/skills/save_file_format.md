---
name: X-Piratez Save File Format
description: Structure of OpenXcom Extended / X-Piratez .sav files — YAML format, all top-level sections and editable fields relevant to the trainer app
type: reference
---

# X-Piratez Save File Format (.sav)

Save files are located at `C:\temp\Dioxine_XPiratez\user\piratez\`.
Format: YAML with a YAML front-matter block (name, version, engine, build, time, mods) separated by `---` from the main body.

## File Structure (top-level keys)

### Header (above `---`)
- `name` — save name (string)
- `version` — engine version (e.g. "Extended 8.3.0")
- `engine` — "Extended"
- `build` — build string
- `time` — game clock: `{second, minute, hour, weekday, day, month, year}`
- `mods` — list of active mods

### Campaign-Level Fields
| Key | Type | Notes |
|-----|------|-------|
| `difficulty` | int | 0-4 scale |
| `monthsPassed` | int | |
| `daysPassed` | int | |
| `funds` | int[] | Single-element array, current money |
| `maintenance` | int[] | Single-element array, monthly upkeep |
| `incomes` | int[] | Monthly income from countries |
| `expenditures` | int[] | Monthly spending |
| `researchScores` | int[] | Score per month |
| `rng` | uint64 | Random seed |
| `warned` | bool | End-of-month warning flag |
| `globeLon/globeLat/globeZoom` | float/int | Geoscape camera |

### Countries (`countries[]`)
Array of objects:
- `type` — country ID string (e.g. `STR_USA`, `STR_TECHNOCRACY`)
- `funding` — int[] (single-element, monthly funding amount)
- `activityXcom` — int[] (per-month activity score)
- `activityAlien` — int[] (per-month activity score)

23 countries in X-Piratez (mix of real + fictional: NCR, Technocracy, Latin Empire, Turan, etc.)

### Regions (`regions[]`)
Array of objects:
- `type` — region ID string (e.g. `STR_NORTH_AMERICA`)
- `activityXcom` / `activityAlien` — int[]

15 regions.

### Bases (`bases[]`)
Array of base objects. Each base contains:

#### Base-level fields
- `lon` / `lat` — float, geoscape coordinates (radians)
- `name` — string
- `scientists` — int
- `engineers` — int

#### Facilities (`facilities[]`)
Array of placed structures:
- `type` — facility ID (e.g. `STR_ACCESS_LIFT`, `STR_HANGAR`, `STR_LABORATORY`, `STR_RUBBLE`)
- `x` / `y` — int, grid position (6x6 grid, coords 0-5)

Observed facility types: ACCESS_LIFT, HANGAR, LIVING_QUARTERS, BURROW, CORRIDOR, WELL, STILL, GENERAL_STORES, JAIL, GENERAL_STORES_ARMORED, LABORATORY, SMALL_RADAR_SYSTEM, RUBBLE

#### Soldiers (`soldiers[]`)
Array of soldier objects:
- `type` — always `STR_SOLDIER`
- `id` — int, unique
- `name` — string (generated name like "Old Dove")
- `nationality` — int
- `initialStats` — stat block (snapshot at recruitment)
- `currentStats` — stat block (current values, may diverge from initial after missions)
- `rank` — int (0 = lowest)
- `gender` — int (0/1)
- `look` / `lookVariant` — int, appearance
- `missions` / `kills` / `stuns` — int, career counters
- `armor` — string, equipped armor ID
- `improvement` — int, stat improvement counter
- `psiStrImprovement` — int
- `craft` — optional object linking soldier to a craft (lon, lat, type, id)
- `diary.commendations[]` — array of `{commendationName, noun, decorationLevel}`

**Stat block keys**: `tu`, `stamina`, `health`, `bravery`, `reactions`, `firing`, `throwing`, `strength`, `psiStrength`, `psiSkill`, `melee`, `mana`

#### Crafts (`crafts[]`)
- `lon` / `lat` — float
- `id` — int
- `type` — craft ID (e.g. `STR_AIRBUS`)
- `fuel` / `damage` / `shield` — int
- `speed` / `speedLon` / `speedLat` / `speedRadian` — movement state
- `weapons[]` — array of `{type: int}`
- `items` — map of item ID to quantity (craft loadout)
- `status` — string (e.g. `STR_READY`)

#### Base Items (`items`)
Map of item ID string to int quantity. These are items stored in the base (not on a craft).

#### Transfers (`transfers[]`)
Optional. Array of incoming transfers:
- `hours` — int, hours until arrival
- `engineers` / `scientists` — int (or could be items/soldiers)

### Alien Missions (`alienMissions[]`)
- `type`, `region`, `race` — string IDs
- `nextWave`, `nextUfoCounter`, `spawnCountdown`, `liveUfos` — int
- `uniqueID` — int
- `missionSiteZone` — int (-1 = none)

### Geoscape Events (`geoscapeEvents[]`)
- `name` — event ID string
- `spawnCountdown` — int (minutes until trigger)

### Alien Strategy (`alienStrategy`)
- `regions` — map of region to weight
- `possibleMissions[]` — array of `{region, missions}` where missions is either `~` (null) or a map of mission type to weight

### Other top-level keys
- `geoscapeDebugLog` — array of debug log strings
- `generatedEvents` — map of event ID to count
- `ids` — map of ID counters (e.g. `ALIEN_MISSIONS: 13`, `STR_SOLDIER: 7`)
- `ufopediaRuleStatus`, `manufactureRuleStatus`, `researchRuleStatus` — typically `{}`
- `monthlyPurchaseLimitLog`, `hiddenPurchaseItems`, `customRuleCraftDeployments` — typically `{}`

## Key Observations for Trainer App

1. **Funds editing** — `funds[0]` is the current balance. Simple int edit.
2. **Soldier stat editing** — modify `currentStats` block. `initialStats` is the recruitment snapshot. Both are editable.
3. **Base inventory** — `bases[].items` is a flat string-to-int map. Easy to add/remove.
4. **Facility layout** — `bases[].facilities[]` uses a 6x6 grid (x: 0-5, y: 0-5). Adding/removing means inserting/deleting array entries.
5. **Multiple bases** — `bases[]` is an array; adding a base means appending a new object with all required fields.
6. **Commendations** — under `soldiers[].diary.commendations[]`, each is `{commendationName, noun, decorationLevel}`.
7. **File is standard YAML** — can be parsed with any YAML library (YamlDotNet for C#).
8. **Arrays-of-one pattern** — many numeric fields like `funds`, `maintenance`, `funding` are single-element arrays (one per month tracked). The current/active value is always `[0]` when `monthsPassed: 0`.
