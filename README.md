# PokeNotebook

A cross-platform **.NET MAUI** Pokémon companion application featuring a retro Gen 3-inspired Pokédex interface, customizable PC Box storage, and an interactive Egg Hatching Planner.

## Features

* **Gen 3 Pokédex & Lore Viewer (`LoreNotebookPage`)**
  * Retro LCD interface with a custom ASCII pixel font and dynamic selection readouts.
  * Dedicated tabs for **Anime Lore** (powered by a bundled, curated database of 182 iconic Pokémon species in `Resources/Raw/anime_lore.json`), **Fun Facts**, and **Background Lore** dynamically fetched via **PokéAPI**.
  * Visual base stats hexagon charts and species sprite displays.
* **Customizable PC Box**
  * Organize and inspect stored Pokémon with selectable box wallpapers and interactive field-note popups.
* **Multi-Stage Egg Planner (`EggPlannerPage`)**
  * Track Pokémon egg incubation stages with silhouetted ready-to-hatch states and custom display helpers.
* **Local Persistence**
  * Built-in SQLite storage (`ServicesDatabaseService.cs`) to save user notes, box entries, and egg progress offline.

## Tech Stack

* **Framework:** .NET 10 MAUI (`net10.0-android`, `net10.0-windows10.0.19041.0`)
* **Language & UI:** C#, XAML (MVVM architecture)
* **Database:** SQLite (`sqlite-net-pcl`)
* **Data Sources:** Local JSON assets (`anime_lore.json`) & PokéAPI REST integration

## Project Structure

```text
PokeNotebook/
├── Controls/                                # Custom reusable UI controls
├── Models/                                  # Data models and API DTOs
├── Platforms/                               # Android & Windows platform-specific configurations
├── Resources/                               # Custom pixel fonts, sprites, styles, and Raw JSON assets
├── App.xaml / AppShell.xaml                 # Application resources and shell navigation
├── MainPage.xaml                            # Home navigation hub
├── LoreNotebookPage.xaml                    # Pokédex & Anime/Game Lore viewer
├── EggPlannerPage.xaml                      # Egg hatching tracker and planner
├── ServicesDatabaseService.cs               # Local SQLite database management
├── ServicesPokeApiService.cs                # PokéAPI HTTP client and data parser
├── ServicesBulbagardenService.cs            # Supplementary lore data service
└── ViewModels*                              # MVVM ViewModels for Lore Notebook & Egg Planner
```

## Getting Started

### Prerequisites
* [.NET 10 SDK](https://dotnet.microsoft.com/download) with the `.NET Multi-platform App UI development` workload installed.
* Visual Studio 2022/2026 or VS Code with Android SDK / Emulator configured.

### Running the Application

**Android Emulator:**
```bash
dotnet build -t:Run -f net10.0-android
```

**Windows Desktop:**
```bash
dotnet build -t:Run -f net10.0-windows10.0.19041.0 -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true
```
