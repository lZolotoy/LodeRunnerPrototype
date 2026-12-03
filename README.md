# Lode Runner Prototype

A C#/.NET 8 prototype of the classic **Lode Runner** gameplay loop. The player explores a level, collects all gold, avoids an enemy, uses ladders and teleports, and can save the current game state to continue later.

The project was created as a coursework project for the Object-Oriented Programming course and focuses on clean separation between shared game logic and different presentation layers.

## Gameplay Demo

- GUI demo: [Gameplay video](https://drive.google.com/file/d/1JCrPLeN3Ta2GbjbiZzZFqlm8DkJZv1-k/view?usp=drive_link)
- Console demo: [Gameplay video](https://drive.google.com/file/d/18xVSgIOqucXbvtIuTR1orYP1E72nCk_v/view?usp=drive_link)

## Project Goal

The goal of the project was to build a playable Lode Runner-style game in C# while practicing object-oriented design, reusable game logic, file-based level loading, and multiple presentation layers.

## Features

- Three playable levels loaded from text files.
- Two application modes:
  - Console version.
  - GUI version based on SFML.Net.
- Shared core logic for both versions.
- Player movement, ladders, falling, digging, gold collection, and teleports.
- Enemy movement with pathfinding and fallback movement logic.
- Win and lose states.
- Pause menu with save support.
- Continue saved game from the main menu.
- Configurable keyboard controls with reset option.

## Tech Stack

- C#
- .NET 8.0
- SFML.Net 2.5.1
- Visual Studio 2022

## Project Structure

```text
LodeRunnerPrototype/
├── CLI/              # Console application entry point
├── GUI/              # GUI application entry point
├── CoreLogic/        # Shared game logic, rendering strategies, levels, assets
│   ├── fonts/
│   ├── images/
│   └── levels/
├── LodeRunnerSetup/  # Installer project output/configuration
└── LodeRunner.sln
```

## Architecture

The solution is split into three main parts:

- `CoreLogic` contains the game loop, level loading, player and enemy logic, save/load functionality, drawing abstractions, and shared models.
- `CLI` starts the game with the console rendering strategy.
- `GUI` starts the game with the SFML rendering strategy.

Both application modes use the same `Game` class and shared domain logic. Rendering is separated through draw strategy classes, which makes the core gameplay independent from the output format.

## Key Implementation Details

- Levels are stored as text files and converted into game field objects at runtime.
- Player and enemy positions are loaded separately from level files.
- The enemy uses BFS pathfinding to move toward the player and switches to fallback movement when a path cannot be found.
- Save/load functionality writes the current field and game state to local text files.
- The rendering layer is abstracted through strategy classes for console and SFML output.
- Keyboard settings can be changed in-game for both versions.

## Getting Started

### Requirements

- .NET 8 SDK or Runtime
- Windows is recommended for the GUI build

### Build

```bash
dotnet build LodeRunner.sln
```

### Run Console Version

```bash
dotnet run --project CLI
```

### Run GUI Version

```bash
dotnet run --project GUI
```

## Controls

Default gameplay controls:

| Action | Key |
| --- | --- |
| Move left | `A` |
| Move right | `D` |
| Use ladder up | `W` |
| Use ladder down | `S` |
| Dig | `E` |
| Pause / Back | `Escape` |

Menu controls:

| Action | Key |
| --- | --- |
| Move selection up | `Up Arrow` |
| Move selection down | `Down Arrow` |
| Confirm | `Enter` |
| Back / Exit | `Escape` |

Controls can be changed from the in-game `Settings` menu.

## Gameplay

The goal is to collect all gold on the selected level while avoiding the enemy. The enemy appears after the game starts and tries to reach the player. When all gold is collected, the player wins. If the enemy touches the player, the game ends and the level can be restarted.

The game supports saving from the pause menu. Saved data is written to:

- `SavedField.txt`
- `SavedInfo.txt`

These files are generated at runtime and are not required in the repository.

## Highlights

- Implemented a shared codebase for console and GUI versions.
- Used object-oriented design to separate game entities, level loading, rendering, and input handling.
- Implemented enemy pathfinding with BFS.
- Added file-based level format and save/load mechanics.
- Built configurable input settings for both application modes.

## Possible Improvements

- Add more levels and enemies.
- Improve movement balance and game timing.
- Add new gameplay elements such as boosters, debuffs, inventory items, or different gold types.
- Add automated tests for level loading and core gameplay rules.

## Project Status

The prototype is complete and playable. It was developed as a coursework project and is now presented as a portfolio project.
