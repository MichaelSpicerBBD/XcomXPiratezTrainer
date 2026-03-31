---
name: X-Piratez Mod Ruleset Structure
description: Complete schema reference for Piratez mod .rul files — items, facilities, soldiers, armors, crafts, research, manufacture, transformations, bonuses, globals
type: reference
---

# X-Piratez Mod Ruleset Reference

All rule files live at `C:\temp\Dioxine_XPiratez\user\mods\Piratez\Ruleset\`.

## File Inventory

| File | Size | Purpose |
|------|------|---------|
| Piratez.rul | 5.8MB (238K lines) | Main ruleset: facilities, items, crafts, craftWeapons, armors, soldiers, units, research, manufacture, startingBase, ufopaedia |
| Piratez_Armors.rul | 3.7MB (55K lines) | Armor definitions (visual layers, stats, resistances) |
| Piratez_Factions.rul | 3.0MB | Alien race/faction definitions, deployments |
| Piratez_Planet.rul | 1.1MB | Globe regions, mission zones, territories |
| Piratez_Resources.rul | 624K | Sprite/sound resource mappings |
| Piratez_Events.rul | 426K | Geoscape event definitions |
| Piratez_Wardrobe.rul | 343K | Visual appearance/clothing layer definitions |
| Piratez_Globals.rul | 327K (9K lines) | Global settings, inventory slots, commendations, item categories, difficulty, starting conditions |
| Piratez_Bonuses.rul | 102K (5.6K lines) | soldierBonuses — trait/medal/condition stat modifiers |
| Piratez_Transformations.rul | 76K | Soldier upgrade/transformation system |
| Piratez_Mapscripts.rul | 123K | Battlescape map generation |
| Piratez_BaseNames.rul | 7.3K | Procedural base naming (425 first words x 189 last words) |

---

## Piratez.rul — Section Map

| Section | Lines | Entries (approx) | Trainer Relevance |
|---------|-------|-------------------|-------------------|
| facilities | 1–2916 | ~100+ | HIGH — base layout editing |
| items | 2917–74094 | ~3000+ | HIGH — inventory editing |
| crafts | 74095–78760 | ~50+ | HIGH — craft management |
| craftWeapons | 78761–80982 | ~80+ | MEDIUM — craft loadouts |
| armors | 81757–124157 | ~500+ | MEDIUM — soldier equipment |
| soldiers | 124162–126405 | ~18 types | CRITICAL — stat editing |
| units | 126406–127060 | — | LOW |
| research | 127061–169213 | ~2000+ | LOW (not in trainer scope) |
| manufacture | 169214–201991 | ~1500+ | LOW (not in trainer scope) |
| startingBase | 201992–202102 | 1 | MEDIUM — reference layout |
| ufopaedia | 202103–238247 | — | LOW |

---

## Soldier Types (18 types in `soldiers:` section)

| Type | Description | Cost | Monthly Limit |
|------|-------------|------|---------------|
| STR_SOLDIER | Standard pirate (base type) | 0 | — |
| STR_SOLDIER_S | Superior gals | varies | varies |
| STR_SOLDIER_M | Enhanced males | varies | varies |
| STR_SOLDIER_V | Veteran elite | varies | varies |
| STR_SOLDIER_X | Bounty prize (powerful) | varies | varies |
| STR_SOLDIER_R | Rare/special | varies | varies |
| STR_SOLDIER_W | Witch/psion variant | varies | varies |
| STR_SOLDIER_SLAVE | Enslaved | varies | varies |
| STR_SOLDIER_PUREBLOOD | Supernatural | varies | varies |
| STR_SOLDIER_HERO | Legendary | varies | varies |
| STR_SOLDIER_PEASANT | Common | varies | varies |
| STR_SOLDIER_DAMSEL | Female elite | varies | varies |
| STR_SOLDIER_HYBRID | Mixed species | varies | varies |
| STR_SOLDIER_LOKNAR | Alien species | varies | varies |
| STR_SOLDIER_GNOME | Small race | varies | varies |
| STR_SOLDIER_OGRE | Large race | varies | varies |
| STR_SOLDIER_SYNTH | Synthetic | varies | varies |
| STR_SOLDIER_NEKOMIMI | Cat-like species | varies | varies |

### Soldier Definition Schema

```yaml
- type: STR_SOLDIER
  requires: [STR_TECH_UNLOCK]      # Research prerequisite
  monthlyBuyLimit: 3
  costBuy: 0                        # Recruitment cost
  costSalary: 0                     # Base monthly pay
  costSalarySergeant: 20000         # Rank-based salary tiers
  costSalaryCaptain: 50000
  costSalaryColonel: 100000
  costSalaryCommander: 250000
  transferTime: 120

  minStats: { ... }                 # Recruitment floor (random range low)
  maxStats: { ... }                 # Recruitment ceiling (random range high)
  statCaps: { ... }                 # Absolute hard cap (cannot exceed via any means)
  trainingStatCaps: { ... }         # Training facility caps (subset of statCaps)

  armor: STR_PIR_CASTAWAY_ARMOR_UC  # Default armor
  armorForAvatar: STR_PIR_NUDE_UC   # UI portrait armor
  femaleFrequency: 50
  standHeight: 22
  kneelHeight: 14
  dogfightExperience: { bravery, reactions, firing }
  specialWeapon: STR_KUNG_FU        # Optional built-in weapon
  allowTwoMainWeapons: true/false
  bleedImmune: true/false
```

### Three-Tier Stat System

Stats flow through three boundaries:
1. **minStats / maxStats** — Random range at recruitment
2. **statCaps** — Absolute hard cap (missions + training + bonuses cannot exceed)
3. **trainingStatCaps** — Cap for training-room-only gains (usually lower than statCaps)

### 12 Stat Fields

`tu`, `stamina`, `health`, `bravery`, `reactions`, `firing`, `throwing`, `strength`, `psiStrength`, `psiSkill`, `melee`, `mana`

### Example Stat Ranges (STR_SOLDIER — Standard Pirate)

| Stat | Min | Max | StatCap | TrainingCap |
|------|-----|-----|---------|-------------|
| tu | 65 | 85 | 100 | 85 |
| stamina | 35 | 80 | 150 | 100 |
| health | 50 | 60 | 90 | 66 |
| bravery | 30 | 80 | 100 | 0 |
| reactions | 50 | 75 | 100 | 0 |
| firing | 45 | 70 | 120 | 85 |
| throwing | 40 | 65 | 90 | 66 |
| strength | 10 | 55 | 80 | 66 |
| psiStrength | 40 | 63 | 63 | 0 |
| psiSkill | 0 | 25 | 40 | 40 |
| melee | 45 | 100 | 130 | 100 |
| mana | 40 | 50 | 70 | 0 |

---

## Facilities Schema

```yaml
- type: STR_FACILITY_NAME
  size: 1                           # Grid footprint (1=1x1, 2=2x2, 3=3x3)
  buildCost: 250000
  buildTime: 16                     # Days
  monthlyCost: 10000                # Can be negative (revenue)
  refundValue: 150000
  removalTime: 8

  # Capacity
  personnel: 35                     # Soldier quarters
  aliens: 10                        # Prison cells
  prisonType: 2
  storage: 100                      # Item storage units
  labs: 5                           # Research capacity
  workshops: 10                     # Manufacturing capacity
  trainingRooms: 8                  # Training slots

  # Defense
  defense: 200
  hitRatio: 60
  missileAttraction: 50
  destroyedFacility: STR_RUBBLE

  # Radar/Detection
  radarRange: 1000
  radarChance: 80
  sightRange: 400
  hyper: true

  # Special
  provideBaseFunc: [SHOP, DOJO]     # Abstract base functions
  requiresBaseFunc: [CULT]          # Required to build
  requires: [STR_CONTACT_BUILDERS]  # Research prerequisite
  manaRecoveryPerDay: 1
  maxAllowedPerBase: 1
  canBeBuiltOver: true
  rightClickActionType: 6           # UI interaction (1=inventory, 4=training, 6=personnel)
  storageTiles: [[8, 2, 1]]         # 3D tile positions

  # Visual
  spriteShape: 3
  spriteFacility: 356
  mapName: XBR_00
  placeSound: 37
```

Base functions observed: SHOP, DOJO, CULT, BDSWAP, CLON, LIB, WELL, DUNG, DEN, WORKS, CPU

---

## Items Schema

```yaml
- type: STR_ITEM_NAME
  categories: [STR_BAT_CAT_RIFLE]
  size: 0.15                        # Storage size
  costBuy: 75000
  costSell: 50000
  weight: 8
  requiresBuy: [STR_CONTACT_...]    # Purchase prerequisites
  requires: [STR_RESEARCH_...]      # Research prerequisites

  # Visual
  bigSprite: 590
  floorSprite: 139
  handSprite: 736
  invWidth: 2
  invHeight: 3

  # Combat (weapons only)
  battleType: 1                     # 1=ranged, 2=ammo, 3=melee
  power: 55
  damageType: 4                     # 0=impact, 3=blunt, 4=laser, 5=fire, 6=explosion, 7=AP, 8=acid, etc.
  clipSize: 30                      # -1 = no ammo needed
  compatibleAmmo: [STR_RAYGUN_CLIP]

  # Fire modes (ranged)
  accuracyAimed: 120
  accuracySnap: 100
  tuAimed: 50
  costAimed: { time: 65, energy: 25 }
  costSnap: { time: 35, energy: 15 }
  maxRange: 20
  aimRange: 15

  # Melee
  accuracyMelee: 85
  costMelee: { time: 9, energy: 3 }
  damageBonus: { strength: 0.2, bravery: 0.35 }
  meleeMultiplier: { flatHundred: 0.5, melee: 0.5 }
```

### Item Categories (50+)
Key categories: STR_BAT_CAT_RIFLE, STR_BAT_CAT_ONE_HANDED, STR_BAT_CAT_TWO_HANDED, STR_BAT_CAT_AMMO, STR_BAT_CAT_CRAFT_INV, STR_BAT_CAT_COMPONENT, STR_BAT_CAT_THROWN, STR_BAT_CAT_STUNWEAPON, STR_BAT_CAT_ARMORS, STR_BAT_CAT_HEALING, STR_BAT_CAT_MAGIC, STR_BAT_CAT_WARP, STR_BAT_CAT_MIND

---

## Crafts Schema

```yaml
- type: STR_AIRBUS
  requires: [STR_TECH]
  fuelMax: 800
  damageMax: 450
  speedMax: 1500
  accel: 2
  weapons: 4                        # Hardpoints
  pilots: 3
  soldiers: 18
  vehicles: 99
  maxLargeUnits: 2
  costSell: 2500000
  costRent: 200000
  refuelItem: STR_ELERIUM_115
  refuelRate: 24
  radarRange: 400
  radarChance: 80
  repairRate: 3
  shieldCapacity: 150
  armor: 2
  transferTime: 12
```

---

## Piratez_Globals.rul — Key Trainer-Relevant Sections

### Game Balance Parameters
```yaml
costHireEngineer: 10000
costHireScientist: 200000
costEngineer: 5000                  # Monthly salary
costScientist: 100000               # Monthly salary
timePersonnel: 72                   # Transfer hours
initialFunding: 325                 # x1000
startingDifficulty: 1
difficultyCoefficient: [-2, 0, 1, 3, 7]
aimAndArmorMultipliers: [0.75, 1.0, 1.0, 1.0, 1.0]
sellPriceCoefficient: [115, 100, 90, 75, 60]
statGrowthMultipliers:
  tu: 7, stamina: 0, health: 3, bravery: 0, reactions: 7,
  firing: 4, throwing: 3, strength: 4, psiStrength: 5, psiSkill: 4, melee: 8
```

### Inventory Slots (invs section)
STR_GROUND, STR_QD_SLOT, STR_RIGHT_HAND, STR_LEFT_HAND, STR_WEAR_JEWELRY, STR_BELT, STR_RIGHT_LEG, STR_LEFT_LEG, STR_RIGHT_SHOULDER, STR_LEFT_SHOULDER, STR_BACK_PACK, STR_WEAR, STR_WEAR_HAT

### Commendations System
Medals awarded for service time, stat gains, kills, missions. Each level grants a soldierBonusType from Piratez_Bonuses.rul.

### Rank Thresholds
```yaml
soldiersPerSergeant: 5
soldiersPerCaptain: 16
soldiersPerColonel: 33
soldiersPerCommander: 69
```

---

## Piratez_Bonuses.rul — Soldier Bonus System

All entries in a single `soldierBonuses:` array. Applied via traits, medals, transformations, and conditions.

```yaml
- name: STR_BONUS_NAME
  stats: { tu, stamina, health, bravery, reactions, firing, throwing, strength, psiStrength, psiSkill, melee, mana }
  frontArmor: N
  sideArmor: N
  rearArmor: N
  underArmor: N
  visibilityAtDark: N
  psiVision: N
  heatVision: N
  recovery:
    time: { flatOne: N }
    energy: { flatOne: N }
    morale: { flatOne: N, healthNormalized: N, rank: N }
    health: { flatOne: N, fatalWounds: N, stunNormalized: N }
    mana: { flatOne: N }
    stun: { flatOne: N }
```

Bonus categories: Trait bonuses (STR_*_TRAIT), Medal bonuses (STR_MEDAL_*), Status/condition bonuses, Special bonuses.

---

## Piratez_Transformations.rul — Soldier Upgrade System

```yaml
soldierTransformation:
  - name: STR_TRANSFORMATION_NAME
    requires: [STR_TECH]
    requiresBaseFunc: [CULT, DOJO]
    allowedSoldierTypes: [STR_SOLDIER, STR_SOLDIER_S]
    forbiddenPreviousTransformations: [STR_OTHER]
    requiredPreviousTransformations: [STR_PREREQ]
    cost: 100000
    recoveryTime: 30                # Days
    minRank: 3
    requiredMinStats: { bravery: 50, psiStrength: 40 }
    requiredItems: { STR_GLAMOUR: 5, STR_ELERIUM_115: 10 }
    requiredCommendations: [...]

    # Output
    producedSoldierType: STR_SOLDIER_W
    producedSoldierArmor: STR_NEW_ARMOR
    soldierBonusType: STR_BONUS_NAME

    # Stat modifications
    flatOverallStatChange: { tu: 5, health: -3, mana: 10 }
    percentGainedStatChange: { ... }
    percentOverallStatChange: { ... }
    flatMin: { ... }
    flatMax: { ... }

    # Flags
    keepSoldierArmor: true
    createsClone: false
    allowsDeadSoldiers: false
    allowsLiveSoldiers: true
    allowsWoundedSoldiers: false
    lowerBoundAtMinStats: true
    upperBoundAtMaxStats: true
    upperBoundAtStatCaps: true
    reset: false
```

---

## Armor Schema (Piratez_Armors.rul + armors section in Piratez.rul)

```yaml
- type: STR_ARMOR_NAME
  spriteSheet: SPRITE.PCK
  spriteInv: INV_SPRITE

  # Defense
  frontArmor: 75
  sideArmor: 65
  rearArmor: 60
  underArmor: 45
  weight: -40                       # Can be negative (light armor)

  # Vision
  heatVision: 60                    # 0-80 range
  visibilityAtDay: 0
  visibilityAtDark: 0
  camouflageAtDay: -15
  camouflageAtDark: -5
  antiCamouflageAtDay: 7
  personalLight: 15

  # Movement
  movementType: 0                   # 0=ground, 1=flight
  allowsRunning: true

  # Combat
  meleeDodge: { reactions: 0.4, melee: 0.15 }
  meleeDodgeBackPenalty: 0.5
  specialWeapon: STR_KUNG_FU_ALT
  allowTwoMainWeapons: true

  # Resistances — array of 19 damage type multipliers
  damageModifier: [1.0, 1.0, 0.8, ...]

  # Recovery
  recovery:
    time: { ... }
    energy: { ... }
    morale: { ... }
    health: { ... }
    mana: { ... }
    stun: { ... }

  # Visual layers
  layersDefaultPrefix: UBERGAL
  layersDefinition: { ... }         # Per-variant sprite composition
```

### Default Armor Assignments
| Soldier Type | Default Armor |
|-------------|---------------|
| STR_SOLDIER | STR_PIR_CASTAWAY_ARMOR_UC |
| STR_SOLDIER_S | STR_GANGER_OUTFIT_UC |
| STR_SOLDIER_M | STR_BASIC_ARMOR_UC |
| STR_SOLDIER_V | STR_LOOTED_RAIDER_BOSS_ARMOR_UC |
| STR_SOLDIER_X | STR_RAGS_UC |
| STR_SOLDIER_W | STR_PIR_TOPLESS_UC |
| STR_SOLDIER_SLAVE | STR_SLAVE_PUNK_UC |

---

## YAML Patterns & Parsing Notes

1. **YAML anchors/aliases**: Files use `&anchorName` and `*anchorName` extensively for DRY reuse (e.g., shared inventory loadouts, damage configs)
2. **Delete directives**: `- delete: STR_VANILLA_THING` at section start removes base-game entries before adding mod entries
3. **String IDs**: All cross-references use `STR_*` string identifiers
4. **Single-element arrays**: Many numeric fields are `[value]` arrays (one per tracked month)
5. **Nested stat blocks**: Stats always appear as `{ tu, stamina, health, bravery, reactions, firing, throwing, strength, psiStrength, psiSkill, melee, mana }`
6. **File is standard YAML** — parseable with YamlDotNet for C#, but YAML anchors/aliases must be supported by the parser
