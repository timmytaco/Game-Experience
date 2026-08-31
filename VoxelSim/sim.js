// 3D Voxel Combat Arena Simulator Logic

// State variables
let activeAction = 'Strike';
let currentSpellShapeIndex = 0; // 0 = Sphere, 1 = Cone, 2 = Line, 3 = ZigZag
let gridMode = 'All'; // All, InteractionOnly, None

const playerPos = { x: 2, y: 0, z: 2 };
const monsterPos = { x: 2, y: 0, z: 4 };

// Obstacle nodes
const obstacles = [
    { pos: { x: 2, y: 0, z: 2 }, name: "Player (Self Damage Warning)" },
    { pos: { x: 2, y: 0, z: 2 }, name: "Explosive Barrels" },
    { pos: { x: 4, y: 0, z: 3 }, name: "Barricade" }
];

let highlightedCells = [];
let collateralWarnings = [];

// Three.js scene setup
let scene, camera, renderer;
const gridWidth = 10;
const gridHeight = 10;
const cellSize = 1.5;

let gridHelpers = [];
let voxelMeshes = [];
let playerMesh, monsterMesh;

// QTE State
let activeQteType = 'None';
let qteTimer = 0;
let qteDuration = 0;
let qteTargetPattern = '';
let qtePatternProgress = 0;
let qtePatternErrors = 0;
let qtePatternMaxKeys = 8;
let qteRuneRequired = [];
let qteRuneSelected = [];
const qteRuneOptions = ["ᚠ", "ᛁ", "ᚦ", "ᛒ", "ᚢ"];

// Osu QTE
let qteOsuCurrentNode = 0;
let qteOsuSuccessHits = 0;
let qteOsuNodes = [];
let qteOsuApproachScale = [];

// Initialize Three.js and elements
window.onload = function() {
    initThreeJS();
    initUI();
    recalculateAiming();
    animate();
};

function initThreeJS() {
    const container = document.getElementById('canvas3d');
    const width = container.clientWidth;
    const height = container.clientHeight;

    // Create scene
    scene = new THREE.Scene();
    scene.background = new THREE.Color(0x0b0d19);

    // Create orthographic isometric camera
    const aspect = width / height;
    const viewSize = 12;
    camera = new THREE.OrthographicCamera(
        -viewSize * aspect, viewSize * aspect,
        viewSize, -viewSize,
        0.1, 1000
    );

    // Position isometric view camera
    camera.position.set(15, 12, 15);
    camera.lookAt(cellSize * 5, 0, cellSize * 5);

    // Renderer
    renderer = new THREE.WebGLRenderer({ antialias: true });
    renderer.setSize(width, height);
    renderer.shadowMap.enabled = true;
    container.appendChild(renderer.domElement);

    // Lights
    const ambientLight = new THREE.AmbientLight(0xffffff, 0.4);
    scene.add(ambientLight);

    const dirLight = new THREE.DirectionalLight(0xffffff, 0.8);
    dirLight.position.set(10, 20, 10);
    scene.add(dirLight);

    const pointLight = new THREE.PointLight(0x00ffea, 1.2, 50);
    pointLight.position.set(cellSize * 5, 5, cellSize * 5);
    scene.add(pointLight);

    // Floor ground plane (so player doesn't fall straight down!)
    const floorGeo = new THREE.PlaneGeometry(30, 30);
    const floorMat = new THREE.MeshStandardMaterial({
        color: 0x14182f,
        roughness: 0.8,
        metalness: 0.2
    });
    const floor = new THREE.Mesh(floorGeo, floorMat);
    floor.rotation.x = -Math.PI / 2;
    floor.position.set(cellSize * 5, -0.05, cellSize * 5);
    scene.add(floor);

    // Draw the 10x10 voxel grid boxes
    buildGridSystem();

    // Spawn player capsule/sprite
    const playerGeo = new THREE.CylinderGeometry(0.4, 0.4, 1.2, 16);
    const playerMat = new THREE.MeshStandardMaterial({
        color: 0xffff00,
        emissive: 0xffff00,
        emissiveIntensity: 0.4
    });
    playerMesh = new THREE.Mesh(playerGeo, playerMat);
    setMeshGridPosition(playerMesh, playerPos.x, playerPos.y, playerPos.z);
    scene.add(playerMesh);

    // Spawn monster capsule/cube
    const monsterGeo = new THREE.BoxGeometry(1.2, 1.2, 1.2);
    const monsterMat = new THREE.MeshStandardMaterial({
        color: 0xff0055,
        emissive: 0xff0055,
        emissiveIntensity: 0.4
    });
    monsterMesh = new THREE.Mesh(monsterGeo, monsterMat);
    setMeshGridPosition(monsterMesh, monsterPos.x, monsterPos.y, monsterPos.z);
    scene.add(monsterMesh);

    // Add obstacles models
    spawnObstacleModel(2, 0, 2, 0xffaa00); // barrels
    spawnObstacleModel(4, 0, 3, 0x888888); // barricade

    // Window resize handler
    window.addEventListener('resize', onWindowResize, false);
}

function spawnObstacleModel(x, y, z, color) {
    const geo = new THREE.BoxGeometry(0.8, 0.8, 0.8);
    const mat = new THREE.MeshStandardMaterial({ color: color });
    const mesh = new THREE.Mesh(geo, mat);
    setMeshGridPosition(mesh, x, y, z);
    scene.add(mesh);
}

function setMeshGridPosition(mesh, x, y, z) {
    mesh.position.set(
        x * cellSize + cellSize / 2,
        y * cellSize + 0.6,
        z * cellSize + cellSize / 2
    );
}

function buildGridSystem() {
    // Clear old ones
    gridHelpers.forEach(h => scene.remove(h));
    gridHelpers = [];

    // Render cells based on GridMode
    for (let x = 0; x < gridWidth; x++) {
        for (let y = 0; y < 2; y++) { // 2 layers: Y=0 (ground), Y=1 (elevated)
            for (let z = 0; z < gridHeight; z++) {
                
                const isInteracting = 
                    (x === playerPos.x && z === playerPos.z) || 
                    (x === monsterPos.x && z === monsterPos.z) ||
                    highlightedCells.some(c => c.x === x && c.y === y && c.z === z);

                if (gridMode === 'None') continue;
                if (gridMode === 'InteractionOnly' && !isInteracting) continue;

                // Draw wireframe cube outline
                const geo = new THREE.BoxGeometry(cellSize - 0.05, cellSize - 0.05, cellSize - 0.05);
                const edges = new THREE.EdgesGeometry(geo);
                
                let lineColor = 0x242a4a; // default dark grid
                if (isInteracting) lineColor = 0x00ffea;

                const line = new THREE.LineSegments(edges, new THREE.LineBasicMaterial({ color: lineColor, transparent: true, opacity: 0.4 }));
                line.position.set(
                    x * cellSize + cellSize / 2,
                    y * cellSize + cellSize / 2,
                    z * cellSize + cellSize / 2
                );
                scene.add(line);
                gridHelpers.push(line);
            }
        }
    }
}

function initUI() {
    // Fill QTE launchers
    const launchers = document.getElementById('qteLaunchers');
    launchers.innerHTML = `
        <button class="qte-launch-btn" onclick="startQteChallenge('Taunt2Key')">🗣️ 2-Key QE Taunt Challenge (random QE sequence)</button>
        <button class="qte-launch-btn" onclick="startQteChallenge('Spell3Key')">🪄 3-Key QER Spell Challenge (random QER sequence)</button>
        <button class="qte-launch-btn" onclick="startQteChallenge('RuneSelect')">🧩 Rune Symbol Recognition (click required runes)</button>
        <button class="qte-launch-btn" onclick="startQteChallenge('OsuTargets')">🎯 Osu-Style Weak Spot Targets (click shrinking rings)</button>
    `;

    // Keyboard listener for visibility toggle
    window.addEventListener('keydown', function(e) {
        if (e.key.toLowerCase() === 'g') {
            cycleGridMode();
        }
    });
}

function cycleGridMode() {
    if (gridMode === 'All') setGridMode('InteractionOnly');
    else if (gridMode === 'InteractionOnly') setGridMode('None');
    else setGridMode('All');
}

function setGridMode(mode) {
    gridMode = mode;
    document.getElementById('modeIndicator').innerText = `Grid Mode: ${mode}`;
    
    // Toggle toolbar button active states
    document.getElementById('gridAllBtn').classList.remove('active');
    document.getElementById('gridInteractBtn').classList.remove('active');
    document.getElementById('gridNoneBtn').classList.remove('active');

    if (mode === 'All') document.getElementById('gridAllBtn').classList.add('active');
    else if (mode === 'InteractionOnly') document.getElementById('gridInteractBtn').classList.add('active');
    else document.getElementById('gridNoneBtn').classList.add('active');

    buildGridSystem();
}

function selectAction(action) {
    activeAction = action;
    const btns = document.querySelectorAll('.action-btn');
    btns.forEach(btn => btn.classList.remove('active'));
    event.target.classList.add('active');

    // Show spell toolbar only if Spell selected
    const spellGroup = document.getElementById('spellShapeGroup');
    if (action === 'Spell') {
        spellGroup.style.display = 'block';
    } else {
        spellGroup.style.display = 'none';
    }

    recalculateAiming();
}

function selectSpellShape(index) {
    currentSpellShapeIndex = index;
    const btns = document.querySelectorAll('#spellToolbar .tool-btn');
    btns.forEach((btn, i) => {
        if (i === index) btn.classList.add('active');
        else btn.classList.remove('active');
    });

    recalculateAiming();
}

function recalculateAiming() {
    highlightedCells = [];
    let desc = '';

    if (activeAction === 'Strike') {
        highlightedCells.push({ x: monsterPos.x, y: 0, z: monsterPos.z });
        desc = "<strong>Melee Strike:</strong> Range 1 adjacent cube. Shape: Single target. Physical slash targeting a single adjacent cell.";
    } 
    else if (activeAction === 'Buff') {
        // Radius 1 sphere blast centered on player
        for (let dx = -1; dx <= 1; dx++) {
            for (let dy = -1; dy <= 1; dy++) {
                for (let dz = -1; dz <= 1; dz++) {
                    if (dx*dx + dy*dy + dz*dz <= 1) {
                        highlightedCells.push({ x: playerPos.x + dx, y: playerPos.y + dy, z: playerPos.z + dz });
                    }
                }
            }
        }
        desc = "<strong>Healing Buff:</strong> Range self (0 cubes). Shape: 1-cube radius sphere. Emits healing energies to all surrounding adjacent cubes.";
    }
    else if (activeAction === 'Taunt') {
        // 3-cube long cone
        highlightedCells.push({ x: playerPos.x, y: 0, z: playerPos.z + 1 });
        highlightedCells.push({ x: playerPos.x - 1, y: 0, z: playerPos.z + 2 });
        highlightedCells.push({ x: playerPos.x, y: 0, z: playerPos.z + 2 });
        highlightedCells.push({ x: playerPos.x + 1, y: 0, z: playerPos.z + 2 });
        highlightedCells.push({ x: playerPos.x, y: 0, z: playerPos.z + 3 });
        desc = "<strong>Fighter Taunt:</strong> Range 3 cubes. Shape: 3-cube long cone. An intimidating shout covering a 45-degree cone.";
    }
    else if (activeAction === 'Spell') {
        if (currentSpellShapeIndex === 0) {
            // Sphere Blast: Radius 2 centered on monster
            let r = 2;
            for (let dx = -r; dx <= r; dx++) {
                for (let dy = -r; dy <= r; dy++) {
                    for (let dz = -r; dz <= r; dz++) {
                        if (dx*dx + dy*dy + dz*dz <= r*r) {
                            highlightedCells.push({ x: monsterPos.x + dx, y: monsterPos.y + dy, z: monsterPos.z + dz });
                        }
                    }
                }
            }
            desc = "<strong>Fireball (Sphere shape):</strong> Range 3. Shape: 2-cube radius sphere blast. Explodes in a 2-cube radius sphere on impact.";
        }
        else if (currentSpellShapeIndex === 1) {
            // Cone shape from player
            highlightedCells.push({ x: playerPos.x, y: 0, z: playerPos.z + 1 });
            highlightedCells.push({ x: playerPos.x - 1, y: 0, z: playerPos.z + 2 });
            highlightedCells.push({ x: playerPos.x, y: 0, z: playerPos.z + 2 });
            highlightedCells.push({ x: playerPos.x + 1, y: 0, z: playerPos.z + 2 });
            highlightedCells.push({ x: playerPos.x, y: 1, z: playerPos.z + 2 }); // elevated cone tip
            desc = "<strong>Breath Spray (Cone shape):</strong> Range 3. Shape: 3-cube long cone spread from player (tapering upwards).";
        }
        else if (currentSpellShapeIndex === 2) {
            // Line Shape from player
            for (let i = 1; i <= 5; i++) {
                highlightedCells.push({ x: playerPos.x, y: 0, z: playerPos.z + i });
            }
            desc = "<strong>Laser Beam (Line shape):</strong> Range 5. Shape: 5-cube long linear piercing beam.";
        }
        else {
            // Zig-Zag lightning from player
            let current = { x: playerPos.x, y: 0, z: playerPos.z };
            for (let i = 1; i <= 4; i++) {
                if (i % 2 !== 0) {
                    current.z += 1;
                } else {
                    current.x += 1;
                }
                highlightedCells.push({ x: current.x, y: 0, z: current.z });
            }
            desc = "<strong>Lightning (Zig-Zag shape):</strong> Range 4. Shape: Alternating zig-zag serpentine path.";
        }
    }

    document.getElementById('actionDesc').innerHTML = desc;

    // Scan collateral warnings
    collateralWarnings = [];
    highlightedCells.forEach(cell => {
        if (cell.x === playerPos.x && cell.y === playerPos.y && cell.z === playerPos.z && activeAction !== 'Buff') {
            collateralWarnings.push(`⚠️ PLAYER at [${cell.x}, ${cell.y}, ${cell.z}] (SELF DAMAGE!)`);
        }
        if (cell.x === 2 && cell.y === 0 && cell.z === 2) {
            collateralWarnings.push(`💥 BARRELS at [2, 0, 2] (Explosive Hazard!)`);
        }
        if (cell.x === 4 && cell.y === 0 && cell.z === 3) {
            collateralWarnings.push(`💥 BARRICADE at [4, 0, 3] (Destructible Obstacle)`);
        }
    });

    // Redraw 3D overlays and voxel highlights
    updateVoxelVisuals();
    renderASCIITables();
    buildGridSystem();
}

function updateVoxelVisuals() {
    // Clear old highlighted cells meshes
    voxelMeshes.forEach(mesh => scene.remove(mesh));
    voxelMeshes = [];

    // Draw highlighted cyan/orange boxes
    highlightedCells.forEach(cell => {
        const isCollateral = collateralWarnings.some(w => w.includes(`[${cell.x}, ${cell.y}, ${cell.z}]`));
        const geo = new THREE.BoxGeometry(cellSize - 0.1, cellSize - 0.1, cellSize - 0.1);
        const mat = new THREE.MeshStandardMaterial({
            color: isCollateral ? 0xff6600 : 0x00ffea,
            transparent: true,
            opacity: 0.35,
            emissive: isCollateral ? 0xff3300 : 0x00ffff,
            emissiveIntensity: 0.2
        });
        const mesh = new THREE.Mesh(geo, mat);
        mesh.position.set(
            cell.x * cellSize + cellSize / 2,
            cell.y * cellSize + cellSize / 2,
            cell.z * cellSize + cellSize / 2
        );
        scene.add(mesh);
        voxelMeshes.push(mesh);
    });
}

function renderASCIITables() {
    let ground = "";
    let elevated = "";

    // GROUND (Y=0)
    for (let z = 2; z >= -2; z--) {
        let row = "  ";
        for (let x = -2; x <= 2; x++) {
            const cell = { x: playerPos.x + x, y: 0, z: playerPos.z + z };
            if (cell.x === playerPos.x && cell.z === playerPos.z) row += " [P]";
            else if (cell.x === monsterPos.x && cell.z === monsterPos.z) row += " [M]";
            else if (highlightedCells.some(c => c.x === cell.x && c.y === 0 && c.z === cell.z)) row += " [■]";
            else row += " [.]";
        }
        ground += row + "\n";
    }

    // ELEVATED (Y=1)
    for (let z = 2; z >= -2; z--) {
        let row = "  ";
        for (let x = -2; x <= 2; x++) {
            const cell = { x: playerPos.x + x, y: 1, z: playerPos.z + z };
            if (cell.x === playerPos.x && cell.z === (playerPos.z + 1)) row += " [P]"; // offset to prevent overlapping label Y
            else if (highlightedCells.some(c => c.x === cell.x && c.y === 1 && c.z === cell.z)) row += " [■]";
            else row += " [.]";
        }
        elevated += row + "\n";
    }

    document.getElementById('groundGrid').innerText = ground;
    document.getElementById('elevatedGrid').innerText = elevated;
}

// QTE Minigames engine
function startQteChallenge(type) {
    activeQteType = type;
    qtePatternErrors = 0;
    qtePatternProgress = 0;

    const hud = document.getElementById('overheadHud');
    const osu = document.getElementById('osuOverlay');

    hud.style.display = 'none';
    osu.innerHTML = '';

    if (type === 'Taunt2Key') {
        qteDuration = 3.5;
        qteTimer = qteDuration;
        qtePatternMaxKeys = 8;
        qteTargetPattern = generatePattern("QE", qtePatternMaxKeys);
        
        hud.style.display = 'block';
        updatePatternHudText();
    }
    else if (type === 'Spell3Key') {
        qteDuration = 4.0;
        qteTimer = qteDuration;
        qtePatternMaxKeys = 10;
        qteTargetPattern = generatePattern("QER", qtePatternMaxKeys);

        hud.style.display = 'block';
        updatePatternHudText();
    }
    else if (type === 'RuneSelect') {
        qteDuration = 4.0;
        qteTimer = qteDuration;
        qteRuneRequired = ["ᛒ", "ᚦ"];
        qteRuneSelected = [];

        hud.style.display = 'block';
        updateRuneSelectionHud();
    }
    else if (type === 'OsuTargets') {
        qteOsuCurrentNode = 0;
        qteOsuSuccessHits = 0;
        qteOsuNodes = [
            { x: 45, y: 35 },
            { x: 55, y: 55 },
            { x: 35, y: 70 }
        ];
        qteOsuApproachScale = [2.0, 2.0, 2.0];
        spawnOsuNodes();
    }
}

function generatePattern(pool, len) {
    let res = "";
    for (let i = 0; i < len; i++) {
        res += pool[Math.floor(Math.random() * pool.length)];
    }
    return res;
}

function updatePatternHudText() {
    const title = document.getElementById('hudTitle');
    const content = document.getElementById('hudContent');
    const sub = document.getElementById('hudSub');

    title.innerHTML = activeQteType === 'Taunt2Key' ? "🗣️ Taunt: 2-Key Sequence" : "🪄 Spell: 3-Key Sequence";
    
    // Highlight active key in yellow, typed green
    let text = "";
    for (let i = 0; i < qteTargetPattern.length; i++) {
        let ch = qteTargetPattern[i];
        if (i < qtePatternProgress) {
            text += `<span style="color:#00ff66">${ch}</span> `;
        } else if (i === qtePatternProgress) {
            text += `<span style="color:#ffe600; text-decoration: underline; font-weight:800;">${ch}</span> `;
        } else {
            let color = ch === 'Q' ? '#ff3333' : (ch === 'E' ? '#33ccff' : '#ffff33');
            text += `<span style="color:${color}; opacity: 0.6;">${ch}</span> `;
        }
    }

    content.innerHTML = text;
    sub.innerHTML = `Errors: ${qtePatternErrors} | Time remaining: ${qteTimer.toFixed(1)}s`;
}

function updateRuneSelectionHud() {
    const title = document.getElementById('hudTitle');
    const content = document.getElementById('hudContent');
    const sub = document.getElementById('hudSub');

    title.innerHTML = "🧩 Rune Recognition: Life + Shield";
    
    let html = "<div style='display:flex; gap:6px; justify-content:center; margin-top:8px;'>";
    qteRuneOptions.forEach(rune => {
        const isSelected = qteRuneSelected.includes(rune);
        const style = isSelected ? "background:#00ff66; color:#0b0d19;" : "background:rgba(255,255,255,0.05); color:#ffffff;";
        html += `<button style="padding:6px 10px; border:1px solid rgba(255,255,255,0.1); border-radius:4px; font-weight:bold; cursor:pointer; ${style}" onclick="clickRuneNode('${rune}')">${rune}</button>`;
    });
    html += "</div>";

    content.innerHTML = `Select Required: ᛒ (Life) & ᚦ (Shield)<br>Selected: ${qteRuneSelected.join(', ')}` + html;
    sub.innerHTML = `Errors: ${qtePatternErrors} | Time remaining: ${qteTimer.toFixed(1)}s`;
}

function clickRuneNode(rune) {
    if (qteRuneSelected.includes(rune)) return;

    const isCorrect = qteRuneRequired.includes(rune);
    if (isCorrect) {
        qteRuneSelected.push(rune);
        if (qteRuneSelected.length >= qteRuneRequired.length) {
            resolveQteResult('Perfect');
        } else {
            updateRuneSelectionHud();
        }
    } else {
        qtePatternErrors++;
        updateRuneSelectionHud();
    }
}

// Window coordinates Osu
function spawnOsuNodes() {
    const container = document.getElementById('osuOverlay');
    container.innerHTML = '';

    if (qteOsuCurrentNode >= qteOsuNodes.length) {
        let res = qteOsuSuccessHits === 3 ? 'Perfect' : (qteOsuSuccessHits > 0 ? 'NormalSuccess' : 'Fail');
        resolveQteResult(res);
        return;
    }

    const node = qteOsuNodes[qteOsuCurrentNode];
    const scale = qteOsuApproachScale[qteOsuCurrentNode];

    // Create central core target
    const core = document.createElement('div');
    core.className = 'osu-circle-node';
    core.style.left = `${node.x}%`;
    core.style.top = `${node.y}%`;
    core.innerHTML = '🎯';
    core.onclick = function() {
        // Evaluate timing difference to scale 1.0
        let timingDiff = Math.abs(qteOsuApproachScale[qteOsuCurrentNode] - 1.0);
        if (timingDiff <= 0.2) {
            qteOsuSuccessHits++;
        }
        qteOsuCurrentNode++;
        spawnOsuNodes();
    };

    // Create approach ring
    const ring = document.createElement('div');
    ring.className = 'osu-approach-ring';
    ring.style.left = `${node.x}%`;
    ring.style.top = `${node.y}%`;
    
    // Scale ring size
    let ringSize = 32 * scale;
    ring.style.width = `${ringSize}px`;
    ring.style.height = `${ringSize}px`;
    ring.style.transform = `translate(-${(ringSize - 32) / 2}px, -${(ringSize - 32) / 2}px)`;

    // Ring colors based on scale proximity to 1.0 (perfect)
    let timingDiff = Math.abs(scale - 1.0);
    ring.style.borderColor = timingDiff <= 0.15 ? '#00ffea' : (timingDiff <= 0.35 ? '#00ff66' : '#ffe600');

    container.appendChild(core);
    container.appendChild(ring);
}

function resolveQteResult(result) {
    activeQteType = 'None';
    document.getElementById('overheadHud').style.display = 'none';
    document.getElementById('osuOverlay').innerHTML = '';
    alert(`QTE Finished! Result: ${result}. Power Multiplier scaled!`);
}

// Window keys checks
window.addEventListener('keypress', function(e) {
    if (activeQteType === 'Taunt2Key' || activeQteType === 'Spell3Key') {
        let ch = e.key.toUpperCase();
        let expected = qteTargetPattern[qtePatternProgress];
        if (ch === expected) {
            qtePatternProgress++;
            if (qtePatternProgress >= qteTargetPattern.length) {
                let res = qtePatternErrors === 0 ? 'Perfect' : (qtePatternErrors <= 2 ? 'NormalSuccess' : 'Fail');
                resolveQteResult(res);
            } else {
                updatePatternHudText();
            }
        } else {
            qtePatternErrors++;
            updatePatternHudText();
        }
    }
});

// Animation loop
function animate() {
    requestAnimationFrame(animate);

    // Dynamic rotation indicators or animations
    if (playerMesh) playerMesh.rotation.y += 0.01;
    if (monsterMesh) monsterMesh.rotation.y -= 0.005;

    // Handle timer rules
    if (activeQteType !== 'None') {
        if (activeQteType === 'OsuTargets') {
            qteOsuApproachScale[qteOsuCurrentNode] -= 0.02;
            if (qteOsuApproachScale[qteOsuCurrentNode] <= 0.5) {
                qteOsuCurrentNode++;
                spawnOsuNodes();
            } else {
                // Update ring sizes
                spawnOsuNodes();
            }
        } else {
            qteTimer -= 0.016; // Approx 60fps step
            if (qteTimer <= 0) {
                if (activeQteType === 'RuneSelect' && qteRuneSelected.length > 0) {
                    resolveQteResult('NormalSuccess');
                } else {
                    resolveQteResult('Fail');
                }
            } else {
                if (activeQteType === 'RuneSelect') updateRuneSelectionHud();
                else updatePatternHudText();
            }
        }
    }

    renderer.render(scene, camera);
}

function onWindowResize() {
    const container = document.getElementById('canvas3d');
    const width = container.clientWidth;
    const height = container.clientHeight;

    const aspect = width / height;
    const viewSize = 12;
    camera.left = -viewSize * aspect;
    camera.right = viewSize * aspect;
    camera.top = viewSize;
    camera.bottom = -viewSize;
    camera.updateProjectionMatrix();

    renderer.setSize(width, height);
}
