# 🌐 Legends of Avantris: Information Hub & Web Explorer Guide

This repository contains a full-featured web companion and **Information Hub** for both the 3D Unity Action RPG and the broader **Legends of Avantris** universe.

---

## 🗺️ What's Inside the Information Hub

The web app is a 100% self-contained application (Vanilla HTML5 / CSS3 / JavaScript) with zero build tools or complex dependencies required:

1. **🗺️ Interactive Multiverse World Map**:
   - Spans **The Feywild (Prismeer)**, **Avantris Prime Continent**, **Drakkar Glaciers (*Icebound*)**, **Druskenvald**, **Barovia (Mists)**, **Saltmarsh Oceans & Sunken Skyports**, **Aether Skies**, and the **Dimwood**.
   - Features clickable location pins with animated radar rings, danger ratings, regional lore, connected YouTube campaigns, resident characters, and 3D Game connection badges.
   - One-click realm filters (*All Realms*, *🎪 The Feywild*, *🏰 Continents*, *❄️ Drakkar*, *🕯️ Druskenvald*, *🦇 Barovia*, *⚓ Oceans & Islands*, *☁️ Skies*, *🌲 Dimwood*).

2. **📜 YouTube Campaign Storylines Hub**:
   - **The Grand Planar Chain**: An interactive timeline visualizer explaining how 10+ campaigns connect chronologically from *1000 BP (Icebound)* $\rightarrow$ *400 BP (Strahdanya)* $\rightarrow$ *200 BP (Beneath Dark Wings)* $\rightarrow$ *190 BP (Saltmarsh)* $\rightarrow$ *100 BP (Edge of Midnight)* $\rightarrow$ *15 BP (Witchlight)* $\rightarrow$ *Year 0 (Prime)* $\rightarrow$ *Cosmic & Cyber Futures*.
   - **Campaign Deep-Dive Explorer**: Narrative arcs with episode logs, master synopses, DM attributions, and iconic YouTube moments.

3. **🎭 Players & Cast Directory**:
   - Comprehensive profiles for **Richie Gilder**, **Mikey Gilder**, **Derek Hudson**, **Mace Caffrey**, **Nikkie Pacheco**, **Kelsey Gilder**, and **Andy Flynn**.
   - Highlights their comedic playstyles, signature catchphrases, DM credits, and clickable character portfolios that jump directly into the Lore Codex.

4. **⚔️ 3D Game Information Hub**:
   - Comprehensive reference for the 3D Unity Game: free-roam controls, *Breath of the Wild* wall climbing and stamina mechanics, *God of War* Leviathan Axe throw/recall, 3D turn-based D&D grid combat, the real-time **Spacebar contact timing sweet-spot** vs Armor Class, Minecraft-style full-world voxel grid toggle (`[G]`), and the **Chuckles the Clown Boss Dossier**.

5. **📖 Lore Codex, Timeline, & Text RPG**:
   - Filterable Character & Location database.
   - Interactive D&D text-based Adventure Mode with D20 dice checks.
   - World Builder for creating and exporting custom campaigns.

---

## 🚀 How to Access & Launch the Website

You can access the website through several quick methods depending on your environment.

### 📍 Where the Files Are Located in the Repo
- **Primary Directory**: [`Assets/AvantrisWorldData/`](file:///c:/Users/heath/Game%20Experience/Assets/AvantrisWorldData/)
  - Main HTML: `Assets/AvantrisWorldData/index.html`
  - Stylesheet: `Assets/AvantrisWorldData/style.css`
  - Application Logic: `Assets/AvantrisWorldData/app.js`
  - PowerShell Launcher: `Assets/AvantrisWorldData/launch.ps1`
  - Batch Launcher: `Assets/AvantrisWorldData/launch.bat`
- **Mirrored Directory**: [`Game World Information/`](file:///c:/Users/heath/Game%20Experience/Game%20World%20Information/)

---

### Method 1: PowerShell Launcher (Recommended on Windows)

Open a PowerShell terminal and run:

```powershell
# From the repository root:
.\Assets\AvantrisWorldData\launch.ps1
```

Or navigate to the directory directly:
```powershell
cd Assets\AvantrisWorldData
.\launch.ps1
```

> [!NOTE]
> `launch.ps1` automatically detects **Python**, **Node.js (`npx serve`)**, or spins up a native **PowerShell .NET `HttpListener`** with **zero external tools required**, serving on `http://localhost:8000` and automatically opening your default web browser.
> 
> *If your system restricts PowerShell scripts, run with execution bypass:*
> ```powershell
> powershell -NoProfile -ExecutionPolicy Bypass -File "Assets\AvantrisWorldData\launch.ps1"
> ```

---

### Method 2: Batch Launcher (Double-Click on Windows)

Double-click or run from Command Prompt:
```cmd
Assets\AvantrisWorldData\launch.bat
```
This automatically invokes PowerShell with bypass execution policy to run the launcher.

---

### Method 3: Python Built-In Server (Cross-Platform / Mac / Linux / Windows)

If you have Python installed:
```bash
cd Assets/AvantrisWorldData
python -m http.server 8000
```
Then open in your browser:
```
http://localhost:8000/index.html
```

---

### Method 4: Node.js / npx (Cross-Platform)

If you have Node.js installed:
```bash
cd Assets/AvantrisWorldData
npx serve -p 8000
```
Then open in your browser:
```
http://localhost:8000/index.html
```

---

### Method 5: Direct File Opening (Offline / Zero Installation)

Double-click `Assets/AvantrisWorldData/index.html` or open it directly in any modern browser (Chrome, Edge, Firefox, Safari).
```
file:///path/to/Game-Experience/Assets/AvantrisWorldData/index.html
```

---

## 🌐 Hosting via GitHub Pages (Optional)

If you want the website publicly accessible via a web link:
1. Go to your repository on GitHub: `https://github.com/timmytaco/Game-Experience`
2. Click **Settings** $\rightarrow$ **Pages**.
3. Under **Build and deployment** $\rightarrow$ **Branch**:
   - Select `main` (or `information-hub` branch).
   - Select `/ (root)` or `/docs` (if copied to docs folder).
4. Save and your website will be live at `https://timmytaco.github.io/Game-Experience/`!
