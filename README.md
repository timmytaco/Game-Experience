# ⚔️ Legends of Avantris: 3D Action RPG & Tactical D&D Grid Experience

A dynamic 3D Action RPG and tactical turn-based combat game built in **Unity 6 (Universal Render Pipeline)**, featuring *Zelda: Breath of the Wild* climbing physics, *God of War* throwable and recallable Leviathan Axe mechanics, and an interactive **3D Voxel D&D 5e Turn-Based Grid Combat System** with active QTE skill checks and Monster Hunter-style physiological vitality cues.

---

## 🚀 Quick Start Guide (Clone & Play)

Anyone can clone and run this project from a fresh computer in minutes.

### 1. Prerequisites
* **Unity Hub & Editor:** Unity **6 (6000.4.9f1)** or any compatible Unity 6 version.
* **Git & Git LFS:** Install [Git](https://git-scm.com/) and [Git LFS](https://git-lfs.github.com/).

### 2. Clone the Repository
Open your terminal or command prompt and clone the repository:
```bash
git clone https://github.com/timmytaco/Game-Experience.git
cd Game-Experience
git lfs pull
```

### 3. Open in Unity Hub
1. Open **Unity Hub**.
2. Click **Add** $\rightarrow$ **Add project from disk**.
3. Select the cloned `Game-Experience` folder.
4. Set the Unity Editor version to **Unity 6** (e.g. `6000.4.x`).
5. Click the project to open it (Unity will automatically restore packages from `Packages/manifest.json`).

### 4. Play the Game
1. In the **Project** window, navigate to and open:
   ```
   Assets / Scenes / SampleScene.unity
   ```
2. Click the **Play (▶️)** button at the top of the Unity Editor.
3. **Left-Click** once in the **Game View** window to lock mouse control.
4. Explore freely, climb walls, test axe throws, and walk up to the Monster Boss at $(10, 10)$ to begin turn-based 3D tactical combat!

---

## 🌐 Web Companion: Legends of Avantris Information Hub

This repository includes a standalone companion website serving as a complete **Information Hub** for the game, interactive world map, cast directory, and YouTube campaign storylines.

### 🚀 Quick Launch (Web Companion)
* **PowerShell (Windows)**:
  ```powershell
  .\Assets\AvantrisWorldData\launch.ps1
  ```
* **Batch Launcher (Double-Click)**:
  Run `Assets\AvantrisWorldData\launch.bat`
* **Direct Browser (Zero Dependencies)**:
  Open `Assets/AvantrisWorldData/index.html` in any web browser!
* **Full Access & Hosting Guide**:
  See [WEBSITE_ACCESS_GUIDE.md](file:///c:/Users/heath/Game%20Experience/WEBSITE_ACCESS_GUIDE.md) for full instructions, cross-platform commands (Python, Node/npx, direct browser), and GitHub Pages hosting.

---

## 🎮 Complete Game Controls

### 🚶 Free-Roam Exploration & Traversal
| Input | Action | Description |
| :--- | :--- | :--- |
| **`W / A / S / D`** | **Move** | Smooth 3D third-person character movement aligned to camera view. |
| **`Left Shift` (Hold)** | **Sprint** | Increases movement speed from walk ($3\,\text{m/s}$) to run ($6\,\text{m/s}$). |
| **`Space`** | **Jump** | Vertical hop ($1.5\,\text{m}$). |
| **`Mouse Movement`** | **Camera Orbit** | Rotates third-person orbital camera (pitch and yaw). |
| **`Escape`** | **Unlock Cursor** | Toggles mouse cursor unlock to inspect editor windows. |
| **`Left-Click` (in view)**| **Lock Cursor** | Captures mouse cursor back into direct character control. |
| **`M`** | **World Map** | Opens fast-travel zone map overlay. |

### 🧗 Zelda: Breath of the Wild Climbing
| Input | Action | Description |
| :--- | :--- | :--- |
| **`Space` (Hold against wall)** | **Climb Wall** | Locks onto any vertical surface and suspends gravity. |
| **`W / A / S / D`** | **Climb Traversal** | Move across the wall face. Drains stamina meter ($12\,\text{pts/sec}$). |
| *Stamina Depletion* | **Fall Off** | Releases grip when stamina hits $0$. |

### 🪓 God of War Leviathan Axe
| Input | Action | Description |
| :--- | :--- | :--- |
| **`Left Mouse Button` (LMB)** | **Throw Axe** | Hurls spinning axe forward with physics impulse. Sticks into targets. |
| **`Right Mouse Button` (RMB)** | **Recall Axe** | Pulls axe back to player hand along a curved quadratic Bézier arc. |

---

## ⚔️ 3D Tactical Turn-Based Grid Combat

When walking within **4 meters** of an enemy boss, the game seamlessly transitions into **3D Turn-Based Tactical D&D Grid Mode**:

```
+---------------------------------------------------------------------------------------------+
|                                🎮 3D Voxel Combat Arena                                     |
|                                                                                             |
|        [Player Gold Tile]                      [Chuckles Crimson Boss Tile]                 |
|                                                                                             |
|                      +--------------------------------------------+                         |
|                      |  Overhead Active QTE (Over Target's Head)  |                         |
|                      +--------------------------------------------+                         |
|                                                                                             |
|  +---------------------------------------------------------------------------------------+  |
|  | 🛡️ Legends of Avantris: D&D Grid Combat                     [Grid Mode: All (G)]      |  |
|  |---------------------------------------------------------------------------------------|  |
|  | Hero: Gideon Coal                                 Target: Chuckles the Clown (Boss)     |  |
|  | ❤️ HP: 25 / 25                                    🩺 State: Healthy & Vigilant          |  |
|  | 🏃 Movement: 6 tiles (30 ft)                      🛡️ Armor Class: 13                   |  |
|  | ⚡ Action: Available | Reaction: Avail             📣 Active Turn: Gideon Coal [DODGING] |  |
|  |---------------------------------------------------------------------------------------|  |
|  | [Strike] [Cast Spell] [Cast Buff] [Taunt] [Dash] [Dodge] [Disengage] [End Turn]          |  |
|  +---------------------------------------------------------------------------------------+  |
+---------------------------------------------------------------------------------------------+
```

### 🎲 Combat Controls & Features:
* **Grid Movement (`W / A / S / D` or Arrow Keys):** Move freely or step tile-by-tile horizontally across voxel cells ($1$ tile costs $1$ movement point from your $30\,\text{ft} = 6$ tile turn budget).
* **3D Elevation (`Q` / `E`):** Ascend into the air ($+1$ layer) if you have flight, or descend underground ($-1$ layer) if you have burrowing.
* **Camera Zoom (`Scroll Wheel`):** Smoothly adjust third-person camera distance between $4\,\text{m}$ and $16\,\text{m}$ (default $8.5\,\text{m}$ for high visibility).
* **Whole-World Grid Toggle (`G`):** Toggle the Minecraft F3+G-style world grid ON/OFF at any time in free roam or combat. Hidden by default. Spans $192\text{m} \times 192\text{m}$ across 144 chunks and 80m vertical elevation with yellow chunk borders, blue corner pillars, and cyan 1m voxel lines.
* **D&D 5e Action Economy:** Execute `Strike`, `Cast Spell`, `Cast Buff`, `Taunt`, `Dash`, `Dodge`, `Disengage`, and `End Turn`.
* **Monster Hunter-Style Enemy Health:** Numeric enemy HP is hidden; condition is expressed through descriptive behavioral states and visual animations (`Healthy & Vigilant`, `Battered & Panting`, `Limping & Near Death`).
* **Active QTEs & Skill Checks:** Precision sweet spot timing bars, Tekken-style fighting combo inputs, rhythmic pulse rings, rune recognition puzzles, and active parry defense counters. Grid and distracting HUDs auto-hide during skill checks to guarantee complete focus.

---

## 📁 Repository Structure

```text
Game-Experience/
├── Assets/
│   ├── AvantrisWorldData/
│   │   ├── AvantrisInput.cs          # Universal Input System adapter (New & Legacy Input)
│   │   ├── AvantrisUnityBridge.cs    # Master game controller, combat flow & UI HUD
│   │   ├── GridCombatSystem.cs       # 3D D&D 5e mechanics, initiative & AoE calculations
│   │   ├── MonsterEncounter.cs       # Proximity trigger & boss AI encounter beacon
│   │   ├── BotwClimbingController.cs # Breath of the Wild surface climbing & stamina
│   │   ├── LeviathanAxeController.cs # God of War axe throw & Bézier recall
│   │   ├── ZoneManager.cs            # Fast-travel zone transitions & persistence
│   │   └── unity_mechanics_reference.md # Complete mechanics documentation
│   ├── Editor/
│   │   └── UnityCliHelper.cs         # Automated scene builder & environment setup
│   ├── Scenes/
│   │   └── SampleScene.unity         # Default active game scene
│   └── Settings/                     # URP graphic & render pipeline profiles
├── Packages/
│   ├── manifest.json                 # Automatic package dependency resolution
│   └── packages-lock.json
└── ProjectSettings/
    ├── ProjectVersion.txt            # Unity version declaration
    └── ProjectSettings.asset         # Input handling & engine settings
```

---

## 📄 License
This project is open-source under standard repository terms.
