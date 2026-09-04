# Legends of Avantris: 3D Action RPG & Tactical D&D Grid Mechanics Guide

Comprehensive reference guide for all exploration controls, combat mechanics, 3D tactical grid systems, and battle HUD elements.

---

## 🎮 1. Complete Character Controls Reference

### 🚶 Free-Roam Exploration & Camera
| Input | Action | Behavior |
| :--- | :--- | :--- |
| **`W / A / S / D`** | **Move Character** | Moves the hero relative to the current camera viewpoint with smooth turning. |
| **`Left Shift` (Hold)** | **Sprint** | Increases movement speed from walk ($3\,\text{m/s}$) to run ($6\,\text{m/s}$). |
| **`Space`** | **Jump** | Vertical jump while grounded ($1.5\,\text{m}$ height). |
| **`Mouse Movement`** | **Orbit Camera** | Controls third-person orbital pitch (up/down) and yaw (left/right). |
| **`Escape`** | **Unlock Cursor** | Toggles mouse cursor lock to interact with Editor / UI windows. |
| **`Left Click` (in view)**| **Lock Cursor** | Locks and hides cursor to resume third-person control. |
| **`M`** | **World Map Menu** | Toggles the fast-travel zone map overlay. |

### 🧗 Zelda: Breath of the Wild Climbing
| Input | Action | Behavior |
| :--- | :--- | :--- |
| **`Space` (Hold on wall)** | **Climb Wall** | Locks onto any vertical surface / climbing slab and cancels standard gravity. |
| **`W / A / S / D`** | **Climb Traversal** | Moves along the wall's normal face. Drains the stamina meter ($12\,\text{pts/s}$). |
| *Stamina Depletion* | **Fall Off** | If stamina reaches $0$, grip is released and normal physics resumes. |

### 🪓 God of War Leviathan Axe
| Input | Action | Behavior |
| :--- | :--- | :--- |
| **`Left Mouse Button` (LMB)** | **Throw Axe** | Launches the spinning axe forward with physics impulse. Embeds on impact. |
| **`Right Mouse Button` (RMB)** | **Recall Axe** | Pulls the axe back along a curved quadratic Bézier trajectory into the player's hand. |

---

## ⚔️ 2. 3D Tactical Turn-Based Battle Mode Controls

### 🚶 Engaging an Encounter
* **Approaching an Enemy**: When within $5\,\text{meters}$ of a boss, an on-screen prompt appears: `[E] Engage Battle: Chuckles (Boss)`.
* **Player-Initiated**: Combat does **not** suddenly interrupt you—press **`[E]`** (or walk directly within $1.8\,\text{m}$) when you are ready.
* **Combat Intro Briefing**: Once triggered, a tactical combat briefing pauses the scene:
  * Details movement rules, action economy, and controls.
  * Your mouse cursor is unlocked and visible.
  * Press **`[Space]`**, **`[Enter]`**, or click **`[I'M READY - BEGIN COMBAT]`** to start Round 1.

> [!TIP]
> **No Sudden Timers or Rushing (Preparation Briefings)**:
> In accordance with accessible game design, **no skill check or defense check ever starts its timer immediately**. Whenever an attack, spell, buff, taunt, or incoming enemy strike occurs, the game opens a **Preparation & Briefing Card**:
> 1. Clearly states the required device: e.g. **`⌨️ KEYBOARD [SPACE]`** or **`🖱️ SWITCH TO MOUSE`**.
> 2. Explains the exact rules, keys, and visual cues.
> 3. Lets you reposition your hands and get comfortable.
> 4. Waits for you to press **`[Space]`**, **`[Enter]`**, or click **`[I'M READY - START]`** before any timer or needle moves!
> 5. Offensive actions can be canceled at any time during prep by pressing **`[Esc]`** to refund your action.

### 🎮 Battle Input Schemes (Dual Controls: Mouse & Keyboard)
| Input | Action | Description |
| :--- | :--- | :--- |
| **`W / A / S / D`** | **Grid Movement** | Steps tile-by-tile horizontally across the 5-foot voxel combat grid ($1$ tile costs $1$ movement point). |
| **`Q` / `E`** | **Ascend / Descend** | Ascends $+1$ voxel into air *(requires Flying)* or descends $-1$ underground *(requires Burrowing)*. |
| **`[1]` to `[7]`** | **Direct Action Hotkeys** | Instant keypress triggers for the bottom HUD buttons (`1`=Strike, `2`=Spell, `3`=Buff, `4`=Taunt, `5`=Dash, `6`=Dodge, `7`=Disengage). |
| **`Tab` / `[` / `]`** | **Cycle Actions** | Navigates the HUD action buttons with a bright yellow highlight selection. |
| **`Return` / `Enter`** | **Confirm Action** | Executes the currently selected/highlighted action button. |
| **`Space`** | **Confirm / End Turn** | Starts briefed actions, executes timing sweet-spots, or ends turn in idle mode. |
| **`Escape` / `Backspace`** | **Cancel Action** | Cancels attack aiming or preparation mode and restores your action point. |
| **`G`** | **Cycle Grid Overlay** | Cycles voxel rendering: **All Voxels** $\rightarrow$ **Interaction-Only** $\rightarrow$ **Hidden Grid**. |
| **Left Click** | **Mouse Interaction** | Click directly on any button or target on screen with the visible mouse cursor. |

### 🏃 D&D 5e Movement & Dash Rules
* **Base Movement Pool**: Standard 6 tiles (30 feet) per turn.
* **Moving Beyond Base Speed (Dashing)**:
  * If you exhaust your base 6 tiles of movement and keep moving with **`WASD`**, the system checks if you have your **Action** available.
  * If your Action is available, it automatically spends that slot to **Dash**, granting an extra $+6$ tiles ($+30$ ft) to your movement pool for that turn.
  * You can also manually click/press **`[5] Dash`** at any point during your turn to dedicate your Action to dashing.
  * If your Action was already spent (e.g. attacking or casting a spell), you cannot dash and cannot move beyond your base movement speed.

---

## 🖥️ 3. Battle Mode UI & Screen Breakdown

When combat initiates, the tactical HUD appears at the bottom center with dynamic guidance and color-coded action availability:

```
+---------------------------------------------------------------------------------------------------+
|                                     🎮 3D Tactical Combat Arena                                   |
|                                                                                                   |
|  +---------------------------------------------------------------------------------------------+  |
|  | 🛡️ LEGENDS OF AVANTRIS | D&D 5e Tactical Combat                         [Grid: Full (G)]    |  |
|  |---------------------------------------------------------------------------------------------|  |
|  | ⚔️ READY TO STRIKE: Target in Melee Reach (1.8m)! Press [1] Strike or [2] Spell.             |  |
|  |    [4] Taunt is ready as Bonus Action!                                                      |  |
|  |---------------------------------------------------------------------------------------------|  |
|  | ❤️ Hero: Gideon Coal | HP: 25/25 | AC: 16         🎯 Target: Chuckles | Dist: 1.8m          |  |
|  | 🏃 [==========------] 6.2/9.0m (20ft)             🩺 State: Healthy & Vigilant              |  |
|  | [⚡ Action: READY] [✨ Bonus: READY] [🛡️ React: READY]  🛡️ AC: 13 | ● In Melee Reach (2.5m) |  |
|  |---------------------------------------------------------------------------------------------|  |
|  | [1] STRIKE    [2] SPELL     [3] BUFF    [4] TAUNT     [5] DASH   [6] DODGE  [7] DISENG  [Space] |  |
|  | READY ⚔️     READY 🔮      READY 🛡️   READY ✨      READY 🏃   READY 💨   READY 👟    END TURN|  |
|  | In Reach      Range 6       Self Aura   Bonus Act     +Move Spd  Disadv     No Free Hit Press Space|
|  +---------------------------------------------------------------------------------------------+  |
+---------------------------------------------------------------------------------------------------+
```

### 📣 1. Dynamic "What to Do Next" Guidance Banner
Prominently located directly beneath the title bar, this context-aware guidance strip updates continuously as you move and act:
* **Enemy Turn**: `<color=#f87171>⚔️ ENEMY TURN:</color> {name} is preparing an attack! Stay alert to defend with [Space] when timing begins!`
* **In Melee Reach**: `<color=#4ade80>⚔️ READY TO STRIKE:</color> Target in Melee Reach ({dist}m)! Press [1] Strike or [2] Spell. [4] Taunt is ready as Bonus Action!`
* **Moving Towards Enemy**: `<color=#38bdf8>🏃 MOVE CLOSER:</color> Target is {dist}m away (Reach: 2.5m). Walk closer with WASD ({rem}m left) to Strike, or cast [2] Spell from distance!`
* **Out of Movement**: `<color=#c084fc>🔮 OUT OF MOVEMENT:</color> Cast [2] Spell from range (Range 6), press [5] Dash to spend Action for +9.0m move, or [Space] End Turn.`
* **Action Used, Bonus Action Ready**: `<color=#e879f9>✨ BONUS ACTION READY:</color> Main Action used! Press [4] Taunt, maneuver with WASD ({rem}m remaining), or press [Space] End Turn.`
* **Actions Spent, Movement Left**: `<color=#93c5fd>👟 REPOSITION:</color> Actions used. You have {rem}m movement left to position safely with WASD. Press [Space] End Turn when finished.`
* **Turn Complete**: `<color=#34d399>✅ TURN COMPLETE:</color> All actions and movement used. Press [Space] or click [Space] End Turn to proceed!`
* **Instant Toast Alerts**: Clicking or pressing a key for a spent or invalid action immediately flashes an explanatory banner (e.g. *"❌ Main Action already spent! Use [4] Taunt (Bonus Action), reposition with WASD, or press [Space] to End Turn."*).

### 📊 2. Action Economy Badges & Resource Bars
* **Hero HP & AC**: Current HP vs Max HP, plus Armor Class. Switches to Death Saves if HP reaches 0.
* **Movement Progress Bar**: Filled Cyan/Gold gauge displaying remaining distance in meters and feet (`🏃 6.2m / 9.0m (20 ft)`), with a `[DASHED]` tag if Dash was activated.
* **Action Economy Badges (Pills)**:
  * `[ ⚡ Action: READY ]` (Emerald Green) vs `[ ⚡ Action: USED ]` (Dark Muted Red).
  * `[ ✨ Bonus Act: READY ]` (Vivid Purple) vs `[ ✨ Bonus Act: USED ]` (Dark Muted Red).
  * `[ 🛡️ Reaction: READY ]` (Sky Blue) vs `[ 🛡️ Reaction: USED ]` (Dark Muted Red).
* **Target Stats & Reach Indicator**: Displays target behavioral condition, Armor Class, distance in meters, and an explicit reach indicator (`● In Melee Reach (2.5m)` or `○ Walk 1.8m closer for Melee`).

### 🔘 3. High-Contrast Action Cards (What Can & Cannot Be Used)
Instead of identical grey buttons, every action is rendered as an unmistakable **Action Card** with colored borders, rich text titles, and live sub-badges:
| Action Card | D&D Slot | Usable Visual State | Spent / Unavailable Visual State |
| :--- | :--- | :--- | :--- |
| **`[1] STRIKE`** | Action | **Bright Emerald / Amber Border**: `<color=#4ade80>READY ⚔️ In Reach</color>` (if $\le 2.5\,\text{m}$) or `<color=#fbbf24>READY 🚶 {dist}m Away</color>` | **Dark Slate / Red Border**: `<color=#ef4444>SPENT ❌ Action Used</color>` |
| **`[2] SPELL`** | Action | **Bright Cyan Border**: `<color=#38bdf8>READY 🔮 Range 6</color>` | **Dark Slate / Red Border**: `<color=#ef4444>SPENT ❌ Action Used</color>` |
| **`[3] BUFF`** | Action | **Emerald Green Border**: `<color=#4ade80>READY 🛡️ Self Aura</color>` | **Dark Slate / Red Border**: `<color=#ef4444>SPENT ❌ Action Used</color>` |
| **`[4] TAUNT`** | Bonus Action | **Vibrant Purple Border**: `<color=#c084fc>READY ✨ Bonus Action</color>` (remains glowing even after Action is spent!) | **Dark Slate / Red Border**: `<color=#ef4444>SPENT ❌ Bonus Used</color>` |
| **`[5] DASH`** | Action | **Bright Gold Border**: `<color=#fde047>READY 🏃 +Move Speed</color>` | **Dark Slate / Red Border**: `<color=#ef4444>DASHED ❌ 1/Turn</color>` or `SPENT ❌` |
| **`[6] DODGE`** | Action | **Teal Border**: `<color=#2dd4bf>READY 💨 Disadvantage</color>` or `ACTIVE 💨` | **Dark Slate / Red Border**: `<color=#ef4444>SPENT ❌ Action Used</color>` |
| **`[7] DISENGAGE`**| Action | **Sky Blue Border**: `<color=#38bdf8>READY 👟 No Free Hits</color>` or `ACTIVE 👟` | **Dark Slate / Red Border**: `<color=#ef4444>SPENT ❌ Action Used</color>` |
| **`[Space] END TURN`**| Free | **Pulsing Emerald Green Border (when actions spent)**: `<color=#34d399>👉 READY! Press Space</color>` | Subtle Slate Border when actions remain available |
| Button / Key | D&D Cost | What It Does & Mechanics |
| :--- | :--- | :--- |
| **`[1] Strike`** | **1 Action** | Rushes forward to perform a melee weapon slash. Launches the **Precision Timing Bar** QTE (sweet spots determine hits, crits, and bonus damage). |
| **`[2] Spell`** | **1 Action** | Enters AoE targeting mode (Sphere, Line, Cone, Blast). Launches the **Key Combo sequence + Rhythm Pulses**. |
| **`[3] Buff`** | **1 Action** | Opens the **Rune Symbol Recognition** puzzle (selecting Life `ᛒ` and Shield `ᚦ` runes). Grants $+1\text{d}4$ to all rolls for 3 turns and heals HP. |
| **`[4] Taunt`** | **1 Bonus Action** | Launches a **Timed Rhythm Tap** (`E` and `Q` prompts). Lowers monster's AC by $-2$ and forces disadvantage on its attacks. |
| **`[5] Dash`** | **1 Action** | Spends your Action to double your movement allowance ($+6$ tiles / $+30$ ft). Can also be triggered automatically by moving past your base speed. |
| **`[6] Dodge`** | **1 Action** | Enters the **Dodge Stance**. All incoming enemy attacks suffer **Disadvantage** until your next turn. |
| **`[7] Disengage`** | **1 Action** | Enters **Disengage Stance**. Moving away from enemies will **not provoke Opportunity Attacks**. |
| **`[Space] End`** | **Free** | Concludes your active turn, replenishes reaction counters, and passes initiative to the Monster AI. |

---

### ⚡ 3. Diegetic Active Skill Overlays (QTE Minigames)

During action execution, a prominent **620px wide, high-contrast arcade QTE display** anchors steadily in the upper-center of the screen:

1. **Precision Timing Bar (`Strike` / `Active Defense`)**:
   * A prominent **40px tall bar** (doubled from original 18px) with an **8px wide glowing red/yellow dual-color needle** sweeping across highlighted zones.
   * **Offensive Strike Timing**:
     * **Cyan Core (`[0.90 - 1.00]`)**: **CRITICAL HIT** ($+4$ damage boost, $1.5\times$ multiplier).
     * **Green Zone (`[0.70 - 0.90]`)**: **NORMAL HIT** ($+2$ to hit, full damage).
     * **Gray Zone (`[0.00 - 0.70]`)**: **MISS** (Slash goes wide).
   * **Active Defense (Single-Key Space Reaction)**:
     * **Cyan Core (`[0.75 - 0.95]`)**: **PERFECT PARRY** ($100\%$ damage negated + counter-strike opportunity!).
     * **Green Zone (`[0.50 - 0.75]`)**: **SOLID BLOCK** ($50\%$ damage reduction).
     * **Outside zones / Hesitation**: **FAILED DEFENSE** (Full monster damage taken).
2. **Norse Rune Selection (`Buff - Healing Blessing`)**:
   * 5 large clickable ancient rune stones ($86 \times 50\,\text{px}$) featuring **28pt bold Norse glyphs** (`ᚠ`, `ᛁ`, `ᚦ`, `ᛒ`, `ᚢ`).
   * Click required runes **`[ᛒ] (Life)`** and **`[ᚦ] (Shield)`** with mouse or keyboard to seal the blessing. Selected runes illuminate with bright emerald glow.
3. **Fighting Key Combo (`Spell Cast`)**:
   * Prominent **28pt bold sequence guide** displaying active, completed, and upcoming keystrokes (e.g. `[S] [D] [F]`) to invoke the spell combo before proceeding to rhythm pulses.
4. **Pattern Matching (`Rune Sequence`)**:
   * Large $48 \times 46\,\text{px}$ stone boxes with **22pt bold text** displaying colored keys (`Q`=Red, `E`=Cyan, `R`=Yellow). Type sequence from left to right.
5. **Rhythm Pulse Ring & Timed Taunt Timeline**:
   * High-contrast 40px track with $56 \times 34\,\text{px}$ rhythmic nodes displaying **18pt bold prompt keys** (`E` and `Q`). Tap as the sweeping 8px needle hits each node.
6. **Weak Spot Assassination (`Osu Target`)**:
   * Large **46px diameter target circles** with generous **48px click detection radius** and shrinking approach rings.

---

## 🧊 4. Whole-World Battle Grid & Universal Metric System

The entire battlefield is measured and rendered as a seamless 3D volumetric spatial grid:
* **Character-Scale 1.0m Grid Cubes (`cellSize = 1.0f`)**:
  * Scaled to **$1.0\,\text{m} \times 1.0\,\text{m} \times 1.0\,\text{m}$** so a character ($1.0\,\text{m}$ diameter physical capsule) **barely fits across one cell**, establishing the cubes as the universal metric of the world.
  * In-game movement, reach ($2.5\,\text{m}$ melee reach), spell range ($6.0\,\text{m}$ range), and aerial heights align to standard $1.0\,\text{m}$ metric intervals.
* **Whole-World Procedural Line Mesh (1 Draw Call)**:
  * Instead of thousands of individual `GameObject` line renderers, the entire world arena is drawn with a **single procedural line mesh (`MeshTopology.Lines`)**:
    * Spans **$50\,\text{m} \times 50\,\text{m}$** ($X \in [-15..35], Z \in [-15..35]$) across **5 vertical layers** ($Y \in [0..4]$, up to $4.0\,\text{m}$ into the sky).
    * Renders with **virtually zero CPU/GPU overhead in exactly 1 draw call**.
    * Automatically turns on when entering combat (`currentGridMode = GridVisibilityMode.All`), and can be toggled via keyboard `(G)` (`All -> InteractionOnly -> None`).
* **Partial-Cell Hit Detection & Overlap Rule**:
  * Powered by `combatSystem.GetOccupiedCells()` and `combatSystem.IsTargetIntersectingCells()`.
  * **Rule**: If a character's physical volume even partially clips inside a grid cell, attacks targeting that cell **register as a direct hit**! Center-only hit registration is eliminated.
* **Dynamic Highlight Voxel Pool (Glow & Transparent Fill)**:
  * Interacted and occupied cubes are dynamically highlighted via an object pool:
    * **Hero Occupied Cells**: Transparent gold fill (`Color(1.0, 0.9, 0.1, 0.38)`) with bright gold wireframe outline.
    * **Monster Occupied Cells**: Transparent crimson fill (`Color(1.0, 0.12, 0.25, 0.42)`) with bright crimson wireframe outline.
    * **Spell AoE / Strike Cells**: Electric cyan fill (`Color(0.0, 0.85, 1.0, 0.42)`) with thick cyan wireframe outline ($0.024\,\text{m}$).
    * **Collateral Danger Warning Cells**: Flashing neon orange/red fill warning of environmental hazards.

---

## 🛠️ 5. Where to Tweak & Customize Values in Code

| Feature / Setting | File Path & Variable | Description |
| :--- | :--- | :--- |
| **Monster Stats & Encounter Trigger** | [`MonsterEncounter.cs`](file:///c:/Users/heath/Game%20Experience/Assets/AvantrisWorldData/MonsterEncounter.cs) (`currentHP`, `armorClass`, `triggerDistance`) | Adjust monster HP ($30$), AC ($13$), interactive `[E]` prompt radius ($5.0\,\text{m}$), and close proximity trigger ($1.8\,\text{m}$). |
| **Player Hero Stats** | [`AvantrisUnityBridge.cs`](file:///c:/Users/heath/Game%20Experience/Assets/AvantrisWorldData/AvantrisUnityBridge.cs#L715-L735) (`pHP`, `pAC`, `pStats`) | Modify Gideon Coal's default starting HP ($25$), AC ($16$), and Ability Scores. |
| **Grid Dimensions & Cell Size** | [`GridCombatSystem.cs`](file:///c:/Users/heath/Game%20Experience/Assets/AvantrisWorldData/GridCombatSystem.cs#L60-L64) (`cellSize`, `gridWidth`, `gridHeight`) | Universal cube size ($1.0\,\text{m}$ character-scale cubes) and arena dimensions. |
| **Movement Speed & Jump Height**| [`AvantrisUnityBridge.cs`](file:///c:/Users/heath/Game%20Experience/Assets/AvantrisWorldData/AvantrisUnityBridge.cs#L103-L109) (`walkSpeed`, `runSpeed`, `jumpHeight`) | Adjust free-roam movement parameters ($3\,\text{m/s}$ walk, $6\,\text{m/s}$ run, $1.5\,\text{m}$ jump). |
| **Climbing Speed & Stamina Drain**| [`AvantrisUnityBridge.cs`](file:///c:/Users/heath/Game%20Experience/Assets/AvantrisWorldData/AvantrisUnityBridge.cs#L110-L117) (`staminaMax`, `staminaClimbDrain`) | Adjust climbing stamina capacity ($100$) and drain rate ($12\,\text{pts/s}$). |
| **Camera Distance & Scroll Zoom** | [`AvantrisUnityBridge.cs`](file:///c:/Users/heath/Game%20Experience/Assets/AvantrisWorldData/AvantrisUnityBridge.cs#L134-L138) (`cameraDistance`, `cameraHeightOffset`) | Adjust 3rd-person follow distance (default $8.5\,\text{m}$, range $4.0\,\text{m} - 16.0\,\text{m}$ via **Mouse Scroll Wheel**) and height offset ($1.8\,\text{m}$). |
| **QTE & Skill Display Scale** | [`AvantrisUnityBridge.cs`](file:///c:/Users/heath/Game%20Experience/Assets/AvantrisWorldData/AvantrisUnityBridge.cs) (`DrawActiveQteInterface`) | Prominent $620 \times 152\,\text{px}$ high-contrast QTE display with 40px bar height and 8px needle. |
| **Bottom Combat HUD Panel** | [`AvantrisUnityBridge.cs`](file:///c:/Users/heath/Game%20Experience/Assets/AvantrisWorldData/AvantrisUnityBridge.cs) (`OnGUI`) | Enlarged $880 \times 270\,\text{px}$ HUD with $101 \times 92\,\text{px}$ action cards and 44px dynamic guidance banner. |
