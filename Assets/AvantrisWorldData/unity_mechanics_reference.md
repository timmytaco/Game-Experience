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

*(Activates automatically when stepping within $4\,\text{meters}$ of an enemy boss)*

| Input | Action | Description |
| :--- | :--- | :--- |
| **`W / A / S / D`** or **Arrow Keys** | **Grid Movement** | Steps tile-by-tile horizontally across the 5-foot voxel combat grid ($1$ tile costs $1$ movement point). |
| **`Q`** | **Ascend (+Y)** | Ascends $+1$ grid layer into the air *(requires Flying trait)*. |
| **`E`** | **Descend (-Y)** | Descends $-1$ grid layer underground *(requires Burrowing trait)*. |
| **`G`** | **Cycle Grid Overlay** | Cycles grid rendering: **All Voxels** $\rightarrow$ **Interaction-Only** $\rightarrow$ **Hidden Grid**. |
| **On-Screen Action Buttons** | **D&D Turn Actions** | Click action buttons to execute attacks, spells, defensive postures, or end your turn. |

---

## 🖥️ 3. Battle Mode UI & Screen Breakdown

When combat initiates, the tactical HUD appears at the bottom center, and overhead mini-overlays display over characters during active skill checks:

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
|  | <strong>Hero:</strong> Gideon Coal                     <strong>Target:</strong> Chuckles (Boss)        |  |
|  | ❤️ <strong>HP:</strong> 25 / 25                        🩺 <strong>State:</strong> Healthy & Vigilant    |  |
|  | 🏃 <strong>Movement:</strong> 6 tiles (30 ft)          🛡️ <strong>Armor Class:</strong> 13             |  |
|  | ⚡ <strong>Action:</strong> Available | <strong>Reaction:</strong> Avail  📣 <strong>Active Turn:</strong> Gideon Coal [DODGING]  |  |
|  |---------------------------------------------------------------------------------------|  |
|  | [Strike] [Cast Spell] [Cast Buff] [Taunt] [Dash] [Dodge] [Disengage] [End Turn]      |  |
|  +---------------------------------------------------------------------------------------+  |
+---------------------------------------------------------------------------------------------+
```

### 📊 1. Hero & Target Stats Panel
* **Hero Name & HP (`❤️ HP: 25 / 25`)**: Current hit points vs maximum hit points for the player.
  * If HP drops to $0$, switches to **`<color=red>[DYING]</color>`** and tracks **D&D Death Saves** (3 Successes stabilizes, 3 Failures is character death).
* **Movement Allowance (`🏃 Movement: 6 tiles`)**: Displays remaining 5-foot grid steps this turn (based on standard D&D 30 ft movement speed).
* **Action Economy Indicators (`⚡ Action / Reaction`)**: Shows whether your main Action, Bonus Action, or Reaction counter-attack is available or spent.
* **Monster Hunter-Style Enemy Condition (`🩺 State: Healthy & Vigilant`)**:
  * **Raw numerical enemy HP is completely hidden.**
  * Enemy vitality is expressed exclusively through descriptive physiological states, behavioral stages, and 3D visual cues:
    * **$100\% - 85\%$**: `<color=#55FF66>Healthy & Vigilant</color>` (Vibrant, steady posture)
    * **$84\% - 60\%$**: `<color=#FFEE44>Lightly Wounded & Agitated</color>` (Aggressive tremors)
    * **$59\% - 35\%$**: `<color=#FF9933>Battered & Panting</color>` (Heavy breathing, dimmed glow)
    * **$34\% - 15\%$**: `<color=#FF4444>Bleeding & Heavily Injured</color>` (Dark crimson flicker)
    * **$< 15\%$**: `<color=#FF0055><b>💀 Limping & Near Death</b></color>` (Limping animation, flashing skull state)
* **Target Armor Class (`🛡️ Armor Class: 13`)**: Opponent's defensive Difficulty Class (DC) that incoming D20 attack rolls must meet or exceed to hit.
* **Active Turn Notification (`📣 Active Turn`)**: Green text indicates it is your turn; Red indicates the Monster AI is executing its actions. Also displays active stances like `[DODGING]` or `[DISENGAGED]`.

---

### 🔘 2. Turn Action Buttons (D&D 5e Combat Rules)
| Button | D&D Cost | What It Does & Mechanics |
| :--- | :--- | :--- |
| **`Strike`** | **1 Action** | Rushes forward to perform a melee weapon slash. Launches the **Precision Timing Bar** QTE (Gold/Green sweet spots determine hits, crits, and bonus damage). |
| **`Cast Spell`** | **1 Action** | Enters AoE targeting mode (Sphere, Line, Cone, Blast). Launches the **Tekken/Street Fighter Key Combo** sequence followed by **Rhythm Pulses**. |
| **`Cast Buff`** | **1 Action** | Opens the **Rune Symbol Recognition** puzzle (selecting Life `ᛒ` and Shield `ᚦ` runes). Grants $+1\text{d}4$ to all rolls for 3 turns and heals HP. |
| **`Taunt`** | **1 Bonus Action** | Launches a **Timed Rhythm Tap** (`E` and `Q` prompts). Lowers monster's AC by $-2$ and forces disadvantage on its attacks. |
| **`Dash`** | **1 Action** | Doubles your remaining movement allowance for the turn ($+6$ tiles / $+30$ ft). |
| **`Dodge`** | **1 Action** | Enters the **Dodge Stance**. All incoming enemy attacks suffer **Disadvantage** until your next turn. |
| **`Disengage`** | **1 Action** | Enters **Disengage Stance**. Moving away from enemies will **not provoke Opportunity Attacks**. |
| **`End Turn`** | **Free** | Concludes your active turn, replenishes reaction counters, and passes initiative to the Monster AI. |

---

### ⚡ 3. Diegetic Active Skill Overlays (QTE Minigames)

During action execution, an interactive mini-HUD projects above the target:

1. **Precision Timing Bar (`Strike` / `Defense`)**:
   * A needle sweeps left and right. Press **`Space`** when the red needle lands in the **Green Sweet Spot** ($+2$ to hit) or **Cyan Perfect Zone** (guaranteed Critical Hit).
   * **Active Defense Block/Parry**: When the monster attacks, tap **`Left Shift`** to Block ($-50\%$ damage) or **`F`** to Parry ($0$ damage + immediate Counter-Strike reaction!).
2. **Fighting Key Combo (`Cast Spell`)**:
   * Displays a sequence of key runes (e.g. `[Q] [W] [E] [R]`). Type the exact keys in order within the time limit.
3. **Rhythm Pulse Ring**:
   * Expanding and collapsing rings pulse on beat. Press **`Space`** as the ring aligns with the inner circle.
4. **Rune Recognition (`Cast Buff`)**:
   * Interactive rune glyph buttons (`ᚠ`, `ᛁ`, `ᚦ`, `ᛒ`, `ᚢ`). Click the required runes to activate the spell.
5. **Timed Taunt Timeline**:
   * A cursor sweeps across rhythmic nodes. Tap **`E`** and **`Q`** exactly as the cursor passes each node.

---

## 🛠️ 4. Where to Tweak & Customize Values in Code

| Feature / Setting | File Path & Variable | Description |
| :--- | :--- | :--- |
| **Monster Stats & Position** | [`MonsterEncounter.cs`](file:///c:/Users/heath/Game%20Experience/Assets/AvantrisWorldData/MonsterEncounter.cs) (`currentHP`, `armorClass`, `triggerDistance`) | Adjust monster HP ($30$), AC ($13$), and proximity trigger radius ($4.0\,\text{m}$). |
| **Player Hero Stats** | [`AvantrisUnityBridge.cs`](file:///c:/Users/heath/Game%20Experience/Assets/AvantrisWorldData/AvantrisUnityBridge.cs#L715-L735) (`pHP`, `pAC`, `pStats`) | Modify Gideon Coal's default starting HP ($25$), AC ($16$), and Ability Scores. |
| **Grid Dimensions & Cell Size** | [`GridCombatSystem.cs`](file:///c:/Users/heath/Game%20Experience/Assets/AvantrisWorldData/GridCombatSystem.cs#L60-L64) (`cellSize`, `gridWidth`, `gridHeight`) | Change tile size ($1.5\,\text{m} = 5\,\text{ft}$) or grid arena dimensions ($10 \times 10$). |
| **Movement Speed & Jump Height**| [`AvantrisUnityBridge.cs`](file:///c:/Users/heath/Game%20Experience/Assets/AvantrisWorldData/AvantrisUnityBridge.cs#L103-L109) (`walkSpeed`, `runSpeed`, `jumpHeight`) | Adjust free-roam movement parameters ($3\,\text{m/s}$ walk, $6\,\text{m/s}$ run, $1.5\,\text{m}$ jump). |
| **Climbing Speed & Stamina Drain**| [`AvantrisUnityBridge.cs`](file:///c:/Users/heath/Game%20Experience/Assets/AvantrisWorldData/AvantrisUnityBridge.cs#L110-L117) (`staminaMax`, `staminaClimbDrain`) | Adjust climbing stamina capacity ($100$) and drain rate ($12\,\text{pts/s}$). |
| **Camera Distances & Angles** | [`AvantrisUnityBridge.cs`](file:///c:/Users/heath/Game%20Experience/Assets/AvantrisWorldData/AvantrisUnityBridge.cs#L390-L415) (`LateUpdate`) | Adjust 3rd-person camera follow distance ($-5\,\text{m}$) and tactical combat battle camera height ($+7.5\,\text{m}$). |
