# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

WPF desktop application (C#/.NET 10.0) — a save editor/trainer for X-COM: X-Piratez (OpenXcom Extended mod).
This project is designed to be written and maintained by using AI Agents (Claude).

### Current State: Infrastructure Complete (read-only save viewer)

### Planned Features

Campaign management
    - Set the fund levels of the campaign

Base management
    - Add/remove bases
    - Modify the layout/composition of base structures
    - Edit the inventory of bases

Soldier management
    - Modify existing statistics for soldiers
    - Add/remove accolades/accomplishments of soldiers

### Known Limitations

- `SaveFileService.Save()` exists but will lose unmapped YAML fields. Must be addressed before any editing features are added (preserve raw YAML or model all fields).

## Build and Run

```bash
# Build
dotnet build XcomXPiratezTrainer.slnx

# Run
dotnet run --project XcomXPiratezTrainer/XcomXPiratezTrainer.csproj
```

Build output: `XcomXPiratezTrainer/bin/Debug/net10.0-windows/`

## Game Data Paths

- Save files: `C:\temp\Dioxine_XPiratez\user\piratez\` (`.sav`, YAML format)
- Mod rulesets: `C:\temp\Dioxine_XPiratez\user\mods\Piratez\Ruleset\` (`.rul`, YAML format)

## Agent Behavior

- Strictly professional, code-only communication.
- No compliments, no flowery language, no filler.
- State what was done or what needs doing. Nothing more.

## Agent Workflow

All feature work follows a two-agent workflow defined in `.claude/agents/`:

1. **senior-engineer** — Receives user requests, designs sustainable patterns, produces an implementation plan. Does not write code.
2. **intermediate-engineer** — Receives the plan from senior-engineer and implements it. Does not deviate from the plan.
3. **senior-engineer (review)** — Reviews the implementation for readability, extendability, and SOLID compliance.
   - Approved: changes are accepted.
   - Rejected: senior-engineer presents specific violations to the user for a final decision.

## Architecture

Single solution (`XcomXPiratezTrainer.slnx`) containing one WPF project. MVVM pattern with CommunityToolkit.Mvvm (source generators). Manual DI wiring in `App.xaml.cs` — no DI container.

### NuGet Dependencies
- **YamlDotNet** — YAML parsing for .sav and .rul files
- **CommunityToolkit.Mvvm** — ObservableObject, [ObservableProperty], [RelayCommand]

### Project Structure

```
XcomXPiratezTrainer/
├── App.xaml / .cs          — Composition root (manual DI wiring in OnStartup)
├── MainWindow.xaml / .cs   — Shell: toolbar + TabControl navigation
├── Models/                 — Plain C# data classes matching .sav YAML schema
│   ├── SaveGame.cs         — Top-level container (Header + Data)
│   ├── SaveHeader.cs       — YAML front-matter (name, version, time, mods)
│   ├── SaveData.cs         — Main body (funds, bases, countries, missions, etc.)
│   ├── Base.cs             — Base with facilities, soldiers, crafts, items
│   ├── Soldier.cs          — Soldier with stats, rank, armor, diary
│   ├── StatBlock.cs        — 12 stat fields (tu, stamina, health, etc.)
│   ├── Facility.cs         — Base facility (type, x, y grid position)
│   ├── Craft.cs            — Aircraft (fuel, damage, weapons, cargo)
│   └── ... (18 model files total)
├── Services/
│   ├── ISaveFileService.cs / SaveFileService.cs   — YAML load/save pipeline
│   └── IFilePickerService.cs / FilePickerService.cs — File dialog + auto-detect
├── ViewModels/
│   ├── MainWindowViewModel.cs    — Load/browse commands, status message
│   └── SaveViewerViewModel.cs    — Read-only save display (campaign summary, base list)
└── Views/
    └── SaveViewerView.xaml / .cs — Campaign summary + base ListView
```

### Key Design Decisions
- Models are plain data containers (no ObservableObject) — ViewModels wrap them for display
- YamlDotNet with `CamelCaseNamingConvention` + explicit `[YamlMember]` aliases for short keys
- `IgnoreUnmatchedProperties()` on deserializer as safety net
- Save files split on `---` separator — header and body deserialized independently
- Tab-based navigation for feature areas

### Reference Files
- `.claude/skills/save_file_format.md` — Complete .sav YAML schema documentation
- `.claude/skills/piratez_ruleset.md` — Mod .rul file schemas (items, facilities, soldiers, armors, etc.)
