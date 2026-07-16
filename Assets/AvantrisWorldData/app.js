/**
 * Legends of Avantris: World Explorer & RPG
 * Core Application Logic & Database Engine
 */

// ==========================================
// 1. DEFAULT CANON DATABASE (LORE)
// ==========================================
const DEFAULT_DATABASE = {
    campaigns: [
        {
            id: "icebound",
            title: "Icebound",
            description: "An Antarctic-like survival campaign set roughly 1000 years before the present day (1000 BP) in the freezing, treacherous peaks of northern Avantris."
        },
        {
            id: "curse-of-strahdanya",
            title: "Curse of Strahdanya",
            description: "A dark gothic horror campaign set in the mist-shrouded valley of Barovia (~400 BP), featuring a gender-swapped Countess Strahdanya von Zarovich as the main antagonist."
        },
        {
            id: "beneath-dark-wings",
            title: "Beneath Dark Wings",
            description: "A high-stakes dark fantasy campaign taking place approximately 200 years before the present day (200 BP), exploring the skies, airships, and hidden threats of Avantris."
        },
        {
            id: "shroud-over-saltmarsh",
            title: "Shroud Over Saltmarsh",
            description: "A maritime campaign set in the doomed port town of Saltmarsh (~190 BP), featuring shipwrecks, smuggling rings, and dark oceanic horrors."
        },
        {
            id: "edge-of-midnight",
            title: "Edge of Midnight",
            description: "A gritty fantasy campaign set in a realm of eternal night and steam, occurring about 100 years before the present day (~100 BP)."
        },
        {
            id: "once-upon-a-witchlight",
            title: "Once Upon a Witchlight",
            description: "A whimsical, chaotic, and comedic D&D 5e campaign set in the magical planes of the Feywild (~15 BP). Follows the Carnivàle Lecroux as they escape mobs and search for lost memories."
        },
        {
            id: "prime",
            title: "Prime",
            description: "The central campaign set in the present day (Year 0), anchoring the timeline of the world of Avantris with major global events and legendary characters."
        },
        {
            id: "uprooted",
            title: "Uprooted: Dimwits of the Dimwood",
            description: "A woodland adventure inspired by the 'Root' board game. Details the chaotic journeys of small animal vagabonds navigating forest politics, ruins, and predator factions."
        },
        {
            id: "stardust-rhapsody",
            title: "Stardust Rhapsody",
            description: "A comedic, space-opera campaign featuring the crew of the Rhapsody as they navigate cosmic empires, alien worlds, and galactic chaos."
        },
        {
            id: "neon-odyssey",
            title: "Neon Odyssey",
            description: "A sci-fi/fantasy campaign set in a high-tech space setting featuring massive megacorporations, cybernetic upgrades, and the Bloodfleet."
        }
    ],
    characters: [
        {
            id: "barnabos-dreadwake",
            campaignId: "icebound",
            name: "Barnabos the Dreadwake",
            race: "Triton",
            class: "Barbarian (Path of the Beast)",
            stats: { STR: 17, DEX: 14, CON: 16, INT: 8, WIS: 12, CHA: 10 },
            bio: "A powerful triton barbarian stranded in the frozen glaciers of northern Avantris (~1000 BP). Gifted with the primal fury of the ocean depths, Barnabos shifts into beast-like states to survive the biting subzero cold.",
            quotes: [
                "The ice does not care for your warmth. Only steel and bone endure.",
                "Let the beast out! It is warmer under the pelt!",
                "For the deep tides!"
            ]
        },
        {
            id: "professor-azran",
            campaignId: "curse-of-strahdanya",
            name: "Professor Clayton Azran",
            race: "Human",
            class: "Wizard (School of Divination)",
            stats: { STR: 8, DEX: 12, CON: 14, INT: 18, WIS: 16, CHA: 10 },
            bio: "An eccentric academic scholar who led the expedition into the foggy valleys of Barovia (~400 BP). Prof. Azran uses divination spells to pierce the mists and study planar rifts, struggling constantly to maintain his composure against Countess Strahdanya.",
            quotes: [
                "Fascinating... the planar weave here is warped beyond recognition.",
                "Strahdanya is not just a monster; she is a thermodynamic impossibility!",
                "My calculations are never wrong! They are merely... temporarily misaligned."
            ]
        },
        {
            id: "toa-kamanui",
            campaignId: "beneath-dark-wings",
            name: "Toa Kamanui",
            race: "Goliath",
            class: "Barbarian (Ancestral Guardian)",
            stats: { STR: 19, DEX: 13, CON: 17, INT: 8, WIS: 12, CHA: 9 },
            bio: "A towering goliath barbarian sailing the sky lanes (~200 BP). Bound to the spirits of his ancestors, Toa fights to defend his airship crew from planar sky-predators and imperial forces.",
            quotes: [
                "My ancestors watch us from the clouds! Do not make them laugh at you.",
                "Throw me at the enemy airship! Trust me!",
                "Clear the decks!"
            ]
        },
        {
            id: "poros-malthea",
            campaignId: "shroud-over-saltmarsh",
            name: "Poros of Malthea",
            race: "Aasimar",
            class: "Paladin (Oath of Glory)",
            stats: { STR: 16, DEX: 10, CON: 14, INT: 10, WIS: 12, CHA: 18 },
            bio: "A glorious aasimar paladin serving aboard the Azure Maiden (~190 BP). Poros seeks legendary deeds in the coastal port of Saltmarsh, fighting oceanic cults and uncovering smuggling conspiracies.",
            quotes: [
                "Let my halo illuminate the dark ocean trenches!",
                "Smugglers and sea devils, prepare to face the light!",
                "A hero's path is carved in Saltmarsh water."
            ]
        },
        {
            id: "jericho-sticks",
            campaignId: "edge-of-midnight",
            name: "Jericho Sticks",
            race: "Scarecrow",
            class: "Bard (College of Whispers)",
            stats: { STR: 10, DEX: 16, CON: 12, INT: 14, WIS: 10, CHA: 18 },
            bio: "An animated scarecrow bard bound to the dark patron Raum (~100 BP). Operating in the foggy steam-filled streets of Druskenvald, Jericho uses creepy songs, shadow magic, and whispers to manipulate foes.",
            quotes: [
                "I am made of straw, but my words are heavy as lead.",
                "Stryga's wolves are howling. Shall we join the choir?",
                "I have a song for you... it ends in silence."
            ]
        },
        {
            id: "kremy-lecroux",
            campaignId: "once-upon-a-witchlight",
            name: "Kremy Lecroux",
            race: "Alligator Crocodilefolk",
            class: "Warlock (Death Loa Patron)",
            stats: { STR: 14, DEX: 12, CON: 16, INT: 10, WIS: 8, CHA: 18 },
            bio: "The charismatic, smooth-talking ringleader of the Carnivàle Lecroux. Kremy is an alligator-like creature who wears fancy coats, carries a silver cane, and has a pact with a mysterious Death Loa patron. He leads his crew with confidence, though his schemes often end in chaos and narrow escapes.",
            quotes: [
                "Ah, my lovely friends, welcome to Carnivàle Lecroux! Step inside, don't mind the teeth.",
                "I have a contract. And my patron does not like uncompleted business.",
                "You see, a swamp is a lot like a family. It's warm, it's wet, and someone is always trying to eat you."
            ]
        },
        {
            id: "gideon-coal",
            campaignId: "once-upon-a-witchlight",
            name: "Gideon Coal",
            race: "Fire Genasi",
            class: "Fighter (Chain Brawler)",
            stats: { STR: 18, DEX: 12, CON: 16, INT: 8, WIS: 10, CHA: 12 },
            bio: "The powerhouse muscle of the Carnivàle Lecroux. Gideon is a fire genasi with a blazing temper and chains wrapped around his arms. While loyal and protective of Kremy and the group, Gideon has a comedic and highly unfortunate habit of accidentally punching clowns to death.",
            quotes: [
                "If it breathes, I can punch it. If it doesn't breathe, I can punch it harder.",
                "Wait, did I kill another clown? I swear it was an accident this time!",
                "Kremy, I'm not saying we should burn the forest down, but it would solve the bug problem."
            ]
        },
        {
            id: "gricko-grimgrin",
            campaignId: "once-upon-a-witchlight",
            name: "Gricko Grimgrin",
            race: "Goblin",
            class: "Druid (Circle of the Moon)",
            stats: { STR: 10, DEX: 16, CON: 14, INT: 6, WIS: 18, CHA: 8 },
            bio: "An illiterate, wild goblin druid who formerly worked at the Witchlight Carnival. Gricko has a chaotic love for nature, speaks in a high-pitched raspy voice, and travels everywhere with his companion Hootsie. He has a habit of eating rocks and interpreting writing as 'angry bugs.'",
            quotes: [
                "Hootsie, look! A shiny rock! Can we eat it? Let's eat it.",
                "I cannot read! Letters are just angry bugs on paper.",
                "Nature is beautiful! And also full of sharp teeth and poison slime!"
            ]
        },
        {
            id: "morning-frost",
            campaignId: "once-upon-a-witchlight",
            name: "Morning Frost",
            race: "Tiger Tabaxi",
            class: "Sorcerer (Wild Magic)",
            stats: { STR: 10, DEX: 18, CON: 12, INT: 12, WIS: 8, CHA: 18 },
            bio: "A highly flamboyant, self-absorbed tiger tabaxi sorcerer. Morning Frost takes great pride in his beautiful fur, his dramatic capes, and his arcane talents. His wild magic sorcery is extremely powerful but highly unpredictable, often resulting in bizarre magical surges.",
            quotes: [
                "Darling, my fur is worth more than this entire village.",
                "Wild magic is like a good cup of tea: warm, soothing, and occasionally causes you to explode.",
                "Oops... I think I turned the tavern keeper blue."
            ]
        },
        {
            id: "chuckles-spirit",
            campaignId: "once-upon-a-witchlight",
            name: "Chuckles the Clown",
            race: "Haunting Specter",
            class: "Clown / Jester",
            stats: { STR: 8, DEX: 14, CON: 12, INT: 14, WIS: 10, CHA: 18 },
            bio: "A malignant, dark fey spirit of a clown who was punched to death by Gideon Coal. Chuckles now haunts Gideon, manifesting at the worst possible times to offer creepy commentary, bad balloon animals, and dark jokes. He has become a mascot of chaotic dread.",
            quotes: [
                "Would you like a balloon? They're filled with my last breaths!",
                "Did you know that skin is remarkably stretchy? Let me show you!",
                "I'm a clown! Gideon, why did you punch me? It really hurt!"
            ]
        },
        {
            id: "rodek-stonehearth",
            campaignId: "prime",
            name: "Rodek Stonehearth",
            race: "Hill Dwarf",
            class: "Cleric (Forge Domain)",
            stats: { STR: 15, DEX: 10, CON: 18, INT: 10, WIS: 16, CHA: 12 },
            bio: "The stout dwarven forge cleric of the Prime era (Present Day / Year 0). Rodek is a traditionalist dwarf who loves heavy hammers, fine ironworks, and stout ale, defending his party from threats of the modern age.",
            quotes: [
                "A dwarf is only as good as the steel in his hand and the ale in his cup.",
                "Forge fire burns away all darkness!",
                "Hold the line, lads! We've got work to do."
            ]
        },
        {
            id: "bitsy-mouse",
            campaignId: "uprooted",
            name: "Bitsy",
            race: "Field Mouse",
            class: "Rogue (Thief)",
            stats: { STR: 6, DEX: 20, CON: 12, INT: 14, WIS: 12, CHA: 14 },
            bio: "An incredibly small but exceptionally angry field mouse who works as a rogue. Bitsy carries a needle-like rapier and has a fierce temper, constantly threatening to bite the ankles of any predator that underestimates her size.",
            quotes: [
                "I am small, but my rage is immeasurable!",
                "Don't step on me, I will bite your ankles until you bleed.",
                "Stealth is easy when you're the size of a pinecone."
            ]
        },
        {
            id: "grumley-badger",
            campaignId: "uprooted",
            name: "Grumley",
            race: "Badger",
            class: "Barbarian (Path of the Giant)",
            stats: { STR: 18, DEX: 10, CON: 18, INT: 8, WIS: 12, CHA: 8 },
            bio: "A big, lazy badger barbarian who travels the Dimwood. Grumley prefers cooking meals and taking long naps by the campfire, but if provoked or if his friends are in danger, he goes into a giant rage and smashes foes with a massive iron frying pan.",
            quotes: [
                "A good nap is worth three gold coins.",
                "Wait, we're fighting? But I just set up my campfire!",
                "Now you've gone and ruined my stew. Prepare to get pancaked!"
            ]
        },
        {
            id: "chuckles-space",
            campaignId: "stardust-rhapsody",
            name: "Chuckles (Space Jester)",
            race: "Alien Clonal",
            class: "Jester / Rogue",
            stats: { STR: 8, DEX: 16, CON: 12, INT: 14, WIS: 10, CHA: 18 },
            bio: "A space-opera iteration of the infamous clown. Living aboard the starship Rhapsody, this Chuckles is a mischievous galactic rogue who jokes with plasma cannons, space entities, and dangerous cosmic emperors.",
            quotes: [
                "Would you like a space balloon? It's filled with antimatter!",
                "Did you know that gravity is just a suggestion? Boing!",
                "Squeak! Gideon, you can't punch me in a vacuum!"
            ]
        },
        {
            id: "vigilante-neon",
            campaignId: "neon-odyssey",
            name: "Vigilante Neon",
            race: "Cyborg",
            class: "Rogue (Cyber-Infiltrator)",
            stats: { STR: 12, DEX: 19, CON: 14, INT: 15, WIS: 10, CHA: 10 },
            bio: "A cybernetically enhanced infiltrator fighting the megacorporate Bloodfleet in the neon-drenched future of Avantris. Outfitted with light-blades, hacking implants, and stealth skin modulators.",
            quotes: [
                "Corporate firewalls are made to be shattered.",
                "Stealth-cam cloak activated. You won't see the blade.",
                "Bloodfleet, offline."
            ]
        }
    ],
    locations: [
        {
            id: "carnivale-lecroux",
            campaignId: "once-upon-a-witchlight",
            name: "Carnivàle Lecroux",
            description: "A colorful, slightly shady traveling circus caravan run by Kremy Lecroux. It features illusion acts, acrobatics, and exotic beast shows. The carnival serves as a cover for the party's various scams and magic tricks.",
            danger: "Moderate (Mostly angry customers or loose monsters)"
        },
        {
            id: "prismeer-swamps",
            campaignId: "once-upon-a-witchlight",
            name: "The Hither Swamps of Prismeer",
            description: "A soggy feywild swamp ruled by the swamp-hag Bavlorna Blightstraw. The air is misty, the trees are alive, and travelers must watch out for bog boggards, giant dragonflies, and quicksand.",
            danger: "High (Fey curses and dangerous wildlife)"
        },
        {
            id: "dimwood-forest",
            campaignId: "uprooted",
            name: "The Deep Dimwood",
            description: "An ancient, dark canopy forest dominated by factions of warring squirrels, crows, and wild cats. Ruins of old ancient castles are scattered under the roots, containing mysterious magic runes.",
            danger: "High (Predators, bandits, and rival factions)"
        }
    ]
};

// ==========================================
// 2. STATE VARIABLES
// ==========================================
let db = null;
let currentCampaign = "all";
let currentCategory = "characters";
let selectedEntityId = null;

// Adventure Mode State
let activeQuestId = null;
let activeHeroId = null;
let activeQuestState = null;
let pendingDiceCheck = null; // { title, stat, dc, successNode, failNode }

// ==========================================
// 3. INITIALIZATION & LIFECYCLE
// ==========================================
document.addEventListener("DOMContentLoaded", () => {
    loadDatabase();
    renderCampaignTabs();
    renderCodex();
    populateFormSelects();
    renderDatabaseElementsList();
    renderQuestSetup();
    renderTimeline();
});

// Load database from localStorage or use defaults
function loadDatabase() {
    const saved = localStorage.getItem("avantris_world_db");
    if (saved) {
        try {
            db = JSON.parse(saved);
        } catch (e) {
            console.error("Failed to parse saved database, resetting.", e);
            db = JSON.parse(JSON.stringify(DEFAULT_DATABASE));
        }
    } else {
        db = JSON.parse(JSON.stringify(DEFAULT_DATABASE));
    }
}

// Save database to localStorage
function saveDbToLocalStorage() {
    localStorage.setItem("avantris_world_db", JSON.stringify(db));
    populateFormSelects();
    renderDatabaseElementsList();
}

// Reset database
function resetDatabaseToDefault() {
    if (confirm("Are you sure you want to restore the database to the default canon lore? All your custom entries will be deleted!")) {
        db = JSON.parse(JSON.stringify(DEFAULT_DATABASE));
        saveDbToLocalStorage();
        renderCampaignTabs();
        renderCodex();
        renderQuestSetup();
        alert("Lore database reset successfully!");
    }
}

// ==========================================
// 4. NAVIGATION / TABS
// ==========================================
function switchTab(tabName) {
    // Hide all sections
    document.querySelectorAll(".tab-panel").forEach(panel => panel.classList.remove("active"));
    document.querySelectorAll(".nav-tab").forEach(tab => tab.classList.remove("active"));
    
    // Show active section
    document.getElementById(`section-${tabName}`).classList.add("active");
    document.getElementById(`tab-${tabName}`).classList.add("active");

    if (tabName === "adventure") {
        renderQuestSetup();
    } else if (tabName === "timeline") {
        renderTimeline();
    }
}

// ==========================================
// 5. CODEX INTERFACE
// ==========================================
function renderCampaignTabs() {
    const container = document.getElementById("campaign-select-list");
    container.innerHTML = "";
    
    // Add "All" option
    const allBtn = document.createElement("button");
    allBtn.className = `sidebar-btn ${currentCampaign === "all" ? "active" : ""}`;
    allBtn.innerText = "All Worlds";
    allBtn.onclick = () => selectCampaign("all");
    container.appendChild(allBtn);
    
    // Add specific campaigns
    db.campaigns.forEach(c => {
        const btn = document.createElement("button");
        btn.className = `sidebar-btn ${currentCampaign === c.id ? "active" : ""}`;
        btn.innerText = c.title;
        btn.onclick = () => selectCampaign(c.id);
        container.appendChild(btn);
    });
}

function selectCampaign(campaignId) {
    currentCampaign = campaignId;
    renderCampaignTabs();
    renderCodex();
}

function switchCodexCategory(category) {
    currentCategory = category;
    document.getElementById("cat-btn-chars").classList.toggle("active", category === "characters");
    document.getElementById("cat-btn-locs").classList.toggle("active", category === "locations");
    renderCodex();
}

function renderCodex() {
    const grid = document.getElementById("entity-grid-container");
    grid.innerHTML = "";
    
    const searchVal = document.getElementById("codex-search").value.toLowerCase();
    
    let items = [];
    if (currentCategory === "characters") {
        items = db.characters;
    } else {
        items = db.locations;
    }
    
    // Filter by campaign
    if (currentCampaign !== "all") {
        items = items.filter(i => i.campaignId === currentCampaign);
    }
    
    // Filter by search
    if (searchVal) {
        items = items.filter(i => {
            return i.name.toLowerCase().includes(searchVal) || 
                   (i.race && i.race.toLowerCase().includes(searchVal)) ||
                   (i.class && i.class.toLowerCase().includes(searchVal)) ||
                   (i.bio && i.bio.toLowerCase().includes(searchVal)) ||
                   (i.description && i.description.toLowerCase().includes(searchVal));
        });
    }
    
    if (items.length === 0) {
        grid.innerHTML = `<div class="no-results">No records found matching these criteria.</div>`;
        return;
    }
    
    items.forEach(item => {
        const card = document.createElement("div");
        card.className = `entity-card ${selectedEntityId === item.id ? "active" : ""}`;
        card.onclick = () => selectEntity(item.id);
        
        let metaText = "";
        let descPreview = "";
        
        if (currentCategory === "characters") {
            metaText = `${item.race} • ${item.class}`;
            descPreview = item.bio;
        } else {
            metaText = `Location • Danger: ${item.danger || 'Unknown'}`;
            descPreview = item.description;
        }
        
        // Custom badge
        const isCustom = item.isCustom ? `<span class="custom-badge">Custom</span>` : "";
        
        card.innerHTML = `
            ${isCustom}
            <h4>${item.name}</h4>
            <div class="entity-meta">${metaText}</div>
            <p class="entity-preview">${descPreview}</p>
        `;
        grid.appendChild(card);
    });
}

function filterCodex() {
    renderCodex();
}

function selectEntity(id) {
    selectedEntityId = id;
    
    // Update active visual class on grid cards
    document.querySelectorAll(".entity-card").forEach(card => {
        card.classList.remove("active");
    });
    
    // Re-render codex to apply the selection state easily
    renderCodex();
    
    // Render Inspector
    const placeholder = document.getElementById("inspector-placeholder");
    const content = document.getElementById("inspector-content");
    
    let entity = null;
    let type = "";
    
    if (currentCategory === "characters") {
        entity = db.characters.find(c => c.id === id);
        type = "character";
    } else {
        entity = db.locations.find(l => l.id === id);
        type = "location";
    }
    
    if (!entity) {
        placeholder.classList.remove("hidden");
        content.classList.add("hidden");
        return;
    }
    
    placeholder.classList.add("hidden");
    content.classList.remove("hidden");
    
    const campaignTitle = db.campaigns.find(c => c.id === entity.campaignId)?.title || "Unknown Campaign";
    
    let inspectorHtml = "";
    
    if (type === "character") {
        // Calculate modifiers
        const getMod = (val) => {
            const mod = Math.floor((val - 10) / 2);
            return mod >= 0 ? `+${mod}` : `${mod}`;
        };
        
        inspectorHtml = `
            <h2>${entity.name}</h2>
            <div class="inspector-type">${entity.race} • ${entity.class}</div>
            <p class="entity-meta" style="margin-bottom: 1rem;">World: ${campaignTitle}</p>
            
            <div class="inspector-stats-grid">
                <div class="stat-block">
                    <span class="stat-name">STR</span>
                    <span class="stat-value">${entity.stats.STR}</span>
                    <span class="stat-mod">${getMod(entity.stats.STR)}</span>
                </div>
                <div class="stat-block">
                    <span class="stat-name">DEX</span>
                    <span class="stat-value">${entity.stats.DEX}</span>
                    <span class="stat-mod">${getMod(entity.stats.DEX)}</span>
                </div>
                <div class="stat-block">
                    <span class="stat-name">CON</span>
                    <span class="stat-value">${entity.stats.CON}</span>
                    <span class="stat-mod">${getMod(entity.stats.CON)}</span>
                </div>
                <div class="stat-block">
                    <span class="stat-name">INT</span>
                    <span class="stat-value">${entity.stats.INT}</span>
                    <span class="stat-mod">${getMod(entity.stats.INT)}</span>
                </div>
                <div class="stat-block">
                    <span class="stat-name">WIS</span>
                    <span class="stat-value">${entity.stats.WIS}</span>
                    <span class="stat-mod">${getMod(entity.stats.WIS)}</span>
                </div>
                <div class="stat-block">
                    <span class="stat-name">CHA</span>
                    <span class="stat-value">${entity.stats.CHA}</span>
                    <span class="stat-mod">${getMod(entity.stats.CHA)}</span>
                </div>
            </div>
            
            <h3 class="inspector-desc-title">Biography & Lore</h3>
            <p class="inspector-desc-text">${entity.bio}</p>
        `;
        
        // Add quotes soundboard
        if (entity.quotes && entity.quotes.length > 0) {
            inspectorHtml += `
                <h3 class="inspector-desc-title">Famous Dialogue / Meme Quotes</h3>
                <div class="inspector-quotes-list">
            `;
            entity.quotes.forEach((q, idx) => {
                // Escape quotes
                const escapedQ = q.replace(/"/g, '&quot;').replace(/'/g, "\\'");
                const escapedN = entity.name.replace(/'/g, "\\'");
                inspectorHtml += `
                    <div class="quote-item">
                        <span>"${q}"</span>
                        <button onclick="triggerQuoteBubble('${escapedQ}', '${escapedN}')" title="Play Quote">💬</button>
                    </div>
                `;
            });
            inspectorHtml += `</div>`;
        }
    } else {
        // Location
        inspectorHtml = `
            <h2>${entity.name}</h2>
            <div class="inspector-type">Location</div>
            <p class="entity-meta" style="margin-bottom: 1rem;">World: ${campaignTitle}</p>
            <p class="entity-meta" style="color: var(--color-purple); margin-bottom: 1.25rem;">Danger level: ${entity.danger || 'Unknown'}</p>
            
            <h3 class="inspector-desc-title">Description</h3>
            <p class="inspector-desc-text">${entity.description}</p>
        `;
    }
    
    content.innerHTML = inspectorHtml;
}

// Speech bubble quote popup
function triggerQuoteBubble(text, author) {
    const bubble = document.getElementById("quote-bubble-container");
    const txt = document.getElementById("quote-bubble-text");
    const aut = document.getElementById("quote-bubble-author");
    
    txt.innerText = `"${text}"`;
    aut.innerText = `- ${author}`;
    
    bubble.classList.remove("hidden");
    
    // Auto close after 8 seconds
    if (window.quoteTimeout) clearTimeout(window.quoteTimeout);
    window.quoteTimeout = setTimeout(closeQuoteBubble, 8000);
}

function closeQuoteBubble() {
    const bubble = document.getElementById("quote-bubble-container");
    bubble.classList.add("hidden");
}

// ==========================================
// 6. ADVENTURE MODE (RPG MINI-GAME)
// ==========================================
const QUESTS_DATA = {
    "witchlight-carnival-escape": {
        title: "Escape Carnivàle Lecroux",
        campaign: "once-upon-a-witchlight",
        description: "An angry mob of townsfolk is besieging Kremy's carnival carriage because he sold them 'magic potion mixtures' that turned them bright orange. Use your skills to escape into the fey border mists!",
        compatibleHeroes: ["kremy-lecroux", "gideon-coal", "gricko-grimgrin", "morning-frost"],
        startNode: "intro"
    },
    "dimwood-ambush": {
        title: "The Dimwood Ambush",
        campaign: "uprooted",
        description: "A band of greedy bandit crows have ambushed you from the ancient branches, demanding all your golden acorns. Fight them off or outsmart them to make it to safety!",
        compatibleHeroes: ["bitsy-mouse", "grumley-badger"],
        startNode: "intro"
    }
};

const QUEST_NODES = {
    "witchlight-carnival-escape": {
        "intro": {
            text: "Torches flicker in the damp evening air. A mob of angry farmers and merchants surround Kremy Lecroux's gorgeous purple-painted carnival carriage. The Baron's head guardsman steps forward, shaking a fist. 'Scammers! Outlaws! You sold us water from the swamp and called it a Potion of Youth! We are orange and sticky!'",
            choices: [
                {
                    text: "Kremy attempts to charm the crowd and explain it is a 'temporary cleansing phase.' (Charisma Persuasion check)",
                    check: { stat: "CHA", dc: 13, success: "charm-success", fail: "charm-fail" }
                },
                {
                    text: "Gideon Coal leaps down from the carriage roof with chains rattling, seeking to intimidate the guards. (Strength Intimidation check)",
                    check: { stat: "STR", dc: 12, success: "fight-success", fail: "fight-fail" }
                },
                {
                    text: "Gricko Grimgrin casts a minor illusion of a terrifying bear from the swamp. (Wisdom Nature check)",
                    check: { stat: "WIS", dc: 11, success: "druid-success", fail: "druid-fail" }
                }
            ]
        },
        "charm-success": {
            text: "With matching velvet gloves and a gold-toothed smile, you spin a web of verbal magic. The crowd is mesmerized. The guardsman begins rubbing his sticky orange chin. 'Ah... so the stickiness is pulling the youth back to the surface?' Taking advantage of the confusion, the Carnivàle drivers whip the horses, crashing through the back lines into the misty forest swamp! You escape cleanly.",
            next: "swamp-path"
        },
        "charm-fail": {
            text: "You attempt to flash a charming grin, but the guardsman hurls a rotten tomato right at your chest. 'Liar! Get them!' The crowd rushes the carriage. In the mad scramble, a stone hits you on the shoulder. The carriage wheels lurch forward and break loose, escaping but leaving you bruised. (Lose 6 HP)",
            damage: 6,
            next: "swamp-path"
        },
        "fight-success": {
            text: "Gideon leaps into the crowd, slamming his heavy metal chains into the ground with a gout of genasi sparks. The earth shakes. The guards freeze in terror, completely cowed by the raw power. 'Wait, wait! Don't punch us!' they scream, scattering. The carriage rolls forward smoothly into the foggy marsh.",
            next: "swamp-path"
        },
        "fight-fail": {
            text: "Gideon attempts to roar and snap his chains, but he trips on a stray piece of carnival rope and falls flat on his face. The guards laugh and beat him with clubs before Gideon scrambles back up. The carriage flees into the marsh, but Gideon is covered in mud and bruises. (Lose 8 HP)",
            damage: 8,
            next: "swamp-path"
        },
        "druid-success": {
            text: "Gricko chirps, hops on one foot, and makes a bizarre squawking noise. Suddenly, a giant spectral swamp owl-bear appears in the trees, roaring. The mob screams in terror and runs for their lives. Hootsie flies overhead, hooting mockingly as the carriage careens into the mist.",
            next: "swamp-path"
        },
        "druid-fail": {
            text: "Gricko tries to conjure a scary beast, but he sneezes, creating a tiny spectral toad instead. The toad squeaks. The guards look unimpressed. 'Is that... a frog?' they ask before rushing. You make a messy escape through the side tents, getting scraped by branches. (Lose 5 HP)",
            damage: 5,
            next: "swamp-path"
        },
        "swamp-path": {
            text: "Deep in the misty Feywild swamp of Hither, the carriage gets stuck in thick blue clay mud. Suddenly, a cold wind blows, and a familiar, cackling specter drifts down from the canopy. It's Chuckles the Clown! His ghostly face glows with green fire. 'Did you miss me, Gideon? Let's play a game! I brought balloons! They are filled with toxic swamp vapors!'",
            choices: [
                {
                    text: "Try to talk Chuckles down by tricking him into a riddle. (Intelligence Check)",
                    check: { stat: "INT", dc: 12, success: "chuckles-riddle-win", fail: "chuckles-riddle-lose" }
                },
                {
                    text: "Gideon tries to punch the ghost out of sheer annoyance. (Strength Check)",
                    check: { stat: "STR", dc: 15, success: "chuckles-punch-win", fail: "chuckles-punch-lose" }
                },
                {
                    text: "Run for it! Try to push the carriage free of the mud before he floats closer. (Dexterity Sleight of Hand / Athletics Check)",
                    check: { stat: "DEX", dc: 13, success: "chuckles-run-win", fail: "chuckles-run-lose" }
                }
            ]
        },
        "chuckles-riddle-win": {
            text: "You ask Chuckles: 'What has teeth but cannot bite, and floats but has no weight?' Chuckles floats in place, scratching his ghostly bald head. 'Uh... a ghost clown? No... a balloon? Wait!' While he is distracted arguing with himself, you push the carriage free and hit the road, leaving him behind in the swamp.",
            next: "victory"
        },
        "chuckles-riddle-lose": {
            text: "Your riddle is awful. Chuckles cackles loudly. 'That riddle makes no sense! Just like your skin after I pop this!' He snaps a noxious green balloon in your face, filling your lungs with toxic fey poison. You cough violently. (Lose 10 HP)",
            damage: 10,
            next: "final-stretch"
        },
        "chuckles-punch-win": {
            text: "Gideon yells, jumps off the carriage wheel, and swings his fist with pure rage. Incredibly, the D&D dice favor you—Gideon's fist connects with ghostly ectoplasm! You punch Chuckles right in his squeaky nose. The specter squeals and flies backward into a tree trunk. 'Why does it always happen to me?!' he cries, vanishing in a puff of green sparkles. The swamp path is clear!",
            next: "victory"
        },
        "chuckles-punch-lose": {
            text: "Gideon swings wildly, but his fist passes right through the ghost. Chuckles giggles hysterically, sticking a cold ghostly finger in Gideon's ear. Gideon shivers, taking psychic frost damage. 'Missed me! Squeak!' Chuckles laughs. (Lose 8 HP)",
            damage: 8,
            next: "final-stretch"
        },
        "chuckles-run-win": {
            text: "You coordinate your efforts, using the silver cane as a lever. With a swift push, the carriage wheels slide out of the blue clay and roll onto solid grass. You dive into the carriage as it speeds away, narrowly dodging Chuckles' swooping grasp.",
            next: "victory"
        },
        "chuckles-run-lose": {
            text: "You slip in the clay mud, faceplanting into the slime. Chuckles floats over, tickling your ribs with freezing cold fingers. The horror is absolute. You finally scramble up and pull the carriage free, but you are freezing and terrified. (Lose 7 HP)",
            damage: 7,
            next: "final-stretch"
        },
        "final-stretch": {
            text: "Shaking and coughing, you steer the carriage out of Chuckles' hunting grounds. Ahead, the mystical lights of the Witchlight Carnival glow through the trees. You have escaped, but you are barely clinging to life.",
            choices: [
                {
                    text: "Speed through the carnival gates to safety!",
                    next: "victory"
                }
            ]
        },
        "victory": {
            text: "CONGRATULATIONS! You successfully navigated the swamps of Hither and escaped the mob. Your party arrives safely at the magical Witchlight Carnival gates, ready for the next adventure. The crowd back home is left holding sticky orange mud. A grand victory for the Carnivàle Lecroux!",
            isEnd: true
        },
        "gameover": {
            text: "YOUR PARTY FAINTED. Overcome by injuries, exhaustion, and clown curses, you fall unconscious in the swamp. The Baron's guards catch up, bind you in chains, and force you to perform tricks in the Baron's private zoo for the rest of your days. Better luck next time!",
            isEnd: true
        }
    },
    
    "dimwood-ambush": {
        "intro": {
            text: "The oak canopy of the Dimwood is dark and dense. Suddenly, a shower of sharp pinecones falls from the branches. Three giant bandit crows drop down, wielding daggers made of flint. 'Hand over all your shiny gold coins and acorns, or we pluck your whiskers!'",
            choices: [
                {
                    text: "Bitsy hides in the underbrush, preparing to sneak attack their leader. (Dexterity Stealth check)",
                    check: { stat: "DEX", dc: 12, success: "sneak-success", fail: "sneak-fail" }
                },
                {
                    text: "Grumley bangs his giant iron frying pan to scare them off. (Constitution Intimidation check)",
                    check: { stat: "CON", dc: 13, success: "pan-success", fail: "pan-fail" }
                }
            ]
        },
        "sneak-success": {
            text: "Bitsy slips into the ferns, invisible. Just as the crow boss steps forward to grab your packs, Bitsy leaps out and stabs him in the tail feathers with her needle-sword! The boss squawks in agony, and the other crows flutter away in fear. You loot 5 golden acorns!",
            next: "woodland-path"
        },
        "sneak-fail": {
            text: "Bitsy tries to crawl silently, but she steps on a dry twig that snaps loudly. The crow boss spots her immediately. 'Look, a snack!' he caws, diving and pecking at her ears. You are forced to fight in the open. (Lose 5 HP)",
            damage: 5,
            next: "woodland-path"
        },
        "pan-success": {
            text: "Grumley takes a deep breath, expands his chest, and beats his massive iron frying pan like a gong. *CLANG!* The sonic wave shakes the leaves. The crows clutch their ears and fall out of the trees, dazed. They scramble away on their wings, terrified. The road is clear!",
            next: "woodland-path"
        },
        "pan-fail": {
            text: "Grumley bangs the pan, but the handle slips, and he accidentally hits himself in the forehead. *CLANG!* Grumley staggers around, dizzy. The crows caw with laughter and dive-bomb you, scratching with their talons. (Lose 7 HP)",
            damage: 7,
            next: "woodland-path"
        },
        "woodland-path": {
            text: "You make it deeper into the forest, but the path is blocked by a crumbling stone archway covered in glowing green runes. A wild, territorial badger-hound stands guard, growling fiercely.",
            choices: [
                {
                    text: "Try to slip past the beast quietly. (Dexterity Stealth Check)",
                    check: { stat: "DEX", dc: 14, success: "beast-slip-win", fail: "beast-slip-lose" }
                },
                {
                    text: "Grumley tries to pacify the hound by offering it a piece of stew meat. (Wisdom Animal Handling Check)",
                    check: { stat: "WIS", dc: 11, success: "beast-feed-win", fail: "beast-feed-lose" }
                }
            ]
        },
        "beast-slip-win": {
            text: "You move like shadows, matching the rustle of the canopy. The badger-hound sniffs the air, growling, but fails to see you slip under the stone archway into the safe outer boundary.",
            next: "victory"
        },
        "beast-slip-lose": {
            text: "A strap on your pack rattles. The hound barks and charges, snapping its jaws! You manage to scramble past the archway, but not before it bites you on the thigh. (Lose 8 HP)",
            damage: 8,
            next: "final-check"
        },
        "beast-feed-win": {
            text: "You toss a succulent chunk of dried beaver meat. The hound's ears perk up. It snatches the meat out of the air, chewing happily, wagging its thick tail. It sits down and lets you pass, even letting Bitsy pat its head.",
            next: "victory"
        },
        "beast-feed-lose": {
            text: "Grumley throws the meat, but it hits the badger-hound right in the eye. The beast is furious. It ignores the food and leaps, biting you. You kick it off and run through the archway, bruised and bleeding. (Lose 9 HP)",
            damage: 9,
            next: "final-check"
        },
        "final-check": {
            text: "Exhausted and bleeding, you drag yourselves past the runes. The archway collapses behind you, blocking the badger-hound, but you are in bad shape.",
            choices: [
                {
                    text: "Drag yourselves to the woodland outpost.",
                    next: "victory"
                }
            ]
        },
        "victory": {
            text: "CONGRATULATIONS! You survived the dangers of the Dimwood, outsmarted the bandit crows, and made it to the Woodland Outpost. You toast with root beer by the tavern fire, safe for now!",
            isEnd: true
        },
        "gameover": {
            text: "GAME OVER. The predators of the Dimwood were too strong. You fall unconscious under the roots, and the bandit crows loot all your gear, leaving you to wander the forest forever. Better luck next time!",
            isEnd: true
        }
    }
};

// Render Setup Screen
function renderQuestSetup() {
    const questContainer = document.getElementById("quest-options-container");
    questContainer.innerHTML = "";
    
    // Quests
    Object.keys(QUESTS_DATA).forEach(qid => {
        const quest = QUESTS_DATA[qid];
        const card = document.createElement("div");
        card.className = `quest-option-card ${activeQuestId === qid ? "active" : ""}`;
        card.onclick = () => selectQuestForAdventure(qid);
        
        card.innerHTML = `
            <h4>${quest.title}</h4>
            <p>${quest.description}</p>
        `;
        questContainer.appendChild(card);
    });
    
    // Heroes
    renderHeroOptions();
}

function renderHeroOptions() {
    const container = document.getElementById("hero-options-container");
    container.innerHTML = "";
    
    if (!activeQuestId) {
        container.innerHTML = `<p class="select-hint">Please select a quest first to see compatible heroes.</p>`;
        document.getElementById("btn-start-adventure").disabled = true;
        return;
    }
    
    const quest = QUESTS_DATA[activeQuestId];
    
    // Filter characters matching this campaign or explicitly listed
    const compatibleHeroes = db.characters.filter(c => 
        quest.compatibleHeroes.includes(c.id) || c.campaignId === quest.campaign
    );
    
    if (compatibleHeroes.length === 0) {
        container.innerHTML = `<p class="select-hint">No heroes available for this campaign. Go to the World Builder to add one!</p>`;
        document.getElementById("btn-start-adventure").disabled = true;
        return;
    }
    
    compatibleHeroes.forEach(hero => {
        const card = document.createElement("div");
        card.className = `hero-option-card ${activeHeroId === hero.id ? "active" : ""}`;
        card.onclick = () => selectHeroForAdventure(hero.id);
        
        card.innerHTML = `
            <h4>${hero.name}</h4>
            <span>${hero.race} • ${hero.class}</span>
        `;
        container.appendChild(card);
    });
    
    // Enable start button if both are chosen
    document.getElementById("btn-start-adventure").disabled = !(activeQuestId && activeHeroId);
}

function selectQuestForAdventure(qid) {
    activeQuestId = qid;
    activeHeroId = null; // reset hero selection
    renderQuestSetup();
}

function selectHeroForAdventure(hid) {
    activeHeroId = hid;
    renderQuestSetup();
}

// Start the adventure
function startAdventure() {
    if (!activeQuestId || !activeHeroId) return;
    
    // Toggle screens
    document.getElementById("adventure-setup-screen").classList.add("hidden");
    document.getElementById("adventure-gameplay-screen").classList.remove("hidden");
    
    // Initialize hero status
    const hero = db.characters.find(c => c.id === activeHeroId);
    
    document.getElementById("status-char-name").innerText = hero.name;
    document.getElementById("status-char-race-class").innerText = `${hero.race} • ${hero.class}`;
    
    // HP calculations based on CON (D&D calculation: 10 + CON modifier)
    const conVal = hero.stats.CON;
    const conMod = Math.floor((conVal - 10) / 2);
    const maxHP = 15 + (conMod * 3);
    
    activeQuestState = {
        hp: maxHP,
        maxHp: maxHP,
        inventory: ["Iron dagger", "Rations (3)", "Silver Emblem"],
        currentNode: "intro"
    };
    
    updateGameplayStatusPanel();
    
    // Load first node
    const storyContainer = document.getElementById("story-log-container");
    storyContainer.innerHTML = "";
    
    loadQuestNode("intro");
}

function updateGameplayStatusPanel() {
    const hero = db.characters.find(c => c.id === activeHeroId);
    
    document.getElementById("status-hp-current").innerText = activeQuestState.hp;
    document.getElementById("status-hp-max").innerText = activeQuestState.maxHp;
    
    const hpPct = Math.max(0, (activeQuestState.hp / activeQuestState.maxHp) * 100);
    document.getElementById("status-hp-bar").style.width = `${hpPct}%`;
    
    // Modifiers
    const getMod = (val) => {
        const mod = Math.floor((val - 10) / 2);
        return mod >= 0 ? `+${mod}` : `${mod}`;
    };
    
    document.getElementById("s-str").innerText = getMod(hero.stats.STR);
    document.getElementById("s-dex").innerText = getMod(hero.stats.DEX);
    document.getElementById("s-con").innerText = getMod(hero.stats.CON);
    document.getElementById("s-int").innerText = getMod(hero.stats.INT);
    document.getElementById("s-wis").innerText = getMod(hero.stats.WIS);
    document.getElementById("s-cha").innerText = getMod(hero.stats.CHA);
    
    // Inventory
    const invList = document.getElementById("status-inventory-list");
    invList.innerHTML = "";
    activeQuestState.inventory.forEach(item => {
        const li = document.createElement("li");
        li.innerText = item;
        invList.appendChild(li);
    });
}

function loadQuestNode(nodeId) {
    activeQuestState.currentNode = nodeId;
    const node = QUEST_NODES[activeQuestId][nodeId];
    
    // Render text block
    const storyContainer = document.getElementById("story-log-container");
    
    const textBlock = document.createElement("div");
    textBlock.className = "story-block-text";
    textBlock.innerHTML = `<strong>Narrator:</strong> ${node.text}`;
    storyContainer.appendChild(textBlock);
    
    // Apply damage if node contains it
    if (node.damage) {
        activeQuestState.hp = Math.max(0, activeQuestState.hp - node.damage);
        const damageBlock = document.createElement("div");
        damageBlock.className = "story-block-event";
        damageBlock.innerText = `⚠️ You took ${node.damage} damage!`;
        storyContainer.appendChild(damageBlock);
        updateGameplayStatusPanel();
        
        if (activeQuestState.hp <= 0) {
            // Player dies
            setTimeout(() => {
                loadQuestNode("gameover");
            }, 1000);
            return;
        }
    }
    
    // Scroll to bottom
    storyContainer.scrollTop = storyContainer.scrollHeight;
    
    // Render action choices
    const actionsContainer = document.getElementById("story-actions-container");
    actionsContainer.innerHTML = "";
    
    if (node.isEnd) {
        const restartBtn = document.createElement("button");
        restartBtn.className = "btn btn-primary";
        restartBtn.innerText = "Finish Quest";
        restartBtn.onclick = () => quitAdventure();
        actionsContainer.appendChild(restartBtn);
        return;
    }
    
    if (node.choices) {
        node.choices.forEach((choice, idx) => {
            const btn = document.createElement("button");
            btn.className = "action-option-btn";
            btn.onclick = () => selectChoice(choice);
            
            let badge = "";
            if (choice.check) {
                badge = `<span class="btn-badge-stat">Roll: ${choice.check.stat} (DC ${choice.check.dc})</span>`;
            }
            
            btn.innerHTML = `
                <span>${choice.text}</span>
                ${badge}
            `;
            actionsContainer.appendChild(btn);
        });
    } else if (node.next) {
        const nextBtn = document.createElement("button");
        nextBtn.className = "btn btn-primary";
        nextBtn.innerText = "Continue...";
        nextBtn.onclick = () => loadQuestNode(node.next);
        actionsContainer.appendChild(nextBtn);
    }
}

function selectChoice(choice) {
    if (choice.check) {
        // Requires a dice check!
        triggerD20Check(choice.check);
    } else if (choice.next) {
        loadQuestNode(choice.next);
    }
}

// Quit/Abandon adventure
function quitAdventure() {
    activeQuestId = null;
    activeHeroId = null;
    activeQuestState = null;
    
    document.getElementById("adventure-setup-screen").classList.remove("hidden");
    document.getElementById("adventure-gameplay-screen").classList.add("hidden");
    
    renderQuestSetup();
}

// ==========================================
// 7. D20 ROLLER MODAL LOGIC
// ==========================================
function triggerD20Check(check) {
    pendingDiceCheck = check;
    
    const hero = db.characters.find(c => c.id === activeHeroId);
    
    const statNameMap = {
        STR: "Strength Check",
        DEX: "Dexterity Check",
        CON: "Constitution Check",
        INT: "Intelligence Check",
        WIS: "Wisdom Check",
        CHA: "Charisma Check"
    };
    
    document.getElementById("d20-check-title").innerText = statNameMap[check.stat] || "Ability Check";
    document.getElementById("d20-check-desc").innerText = `Target Difficulty Class (DC): ${check.dc}`;
    
    // Mod maths
    const val = hero.stats[check.stat];
    const mod = Math.floor((val - 10) / 2);
    
    document.getElementById("d20-math-mod").innerText = `Mod: ${mod >= 0 ? '+' + mod : mod}`;
    document.getElementById("d20-math-base").innerText = "Roll: --";
    document.getElementById("d20-math-total").innerText = "Total: --";
    
    // Die reset
    const die = document.getElementById("d20-die");
    die.className = "d20-die";
    document.getElementById("d20-result-display").innerText = "20";
    
    // Show buttons
    document.getElementById("btn-trigger-roll").classList.remove("hidden");
    document.getElementById("btn-continue-story").classList.add("hidden");
    document.getElementById("d20-roll-outcome").classList.add("hidden");
    
    // Show modal
    document.getElementById("d20-modal").classList.remove("hidden");
}

function performD20Roll() {
    const rollButton = document.getElementById("btn-trigger-roll");
    rollButton.disabled = true;
    
    const die = document.getElementById("d20-die");
    die.classList.add("rolling");
    
    // Spin animation
    setTimeout(() => {
        die.classList.remove("rolling");
        
        const roll = Math.floor(Math.random() * 20) + 1;
        document.getElementById("d20-result-display").innerText = roll;
        
        const hero = db.characters.find(c => c.id === activeHeroId);
        const val = hero.stats[pendingDiceCheck.stat];
        const mod = Math.floor((val - 10) / 2);
        const total = roll + mod;
        
        document.getElementById("d20-math-base").innerText = `Roll: ${roll}`;
        document.getElementById("d20-math-total").innerText = `Total: ${total}`;
        
        const outcomeMsg = document.getElementById("d20-roll-outcome");
        outcomeMsg.classList.remove("hidden");
        
        let isSuccess = total >= pendingDiceCheck.dc;
        
        // Critical results
        if (roll === 20) {
            die.classList.add("nat20");
            outcomeMsg.innerText = "CRITICAL SUCCESS! (Nat 20)";
            outcomeMsg.className = "roll-outcome-message success";
            isSuccess = true;
        } else if (roll === 1) {
            die.classList.add("nat1");
            outcomeMsg.innerText = "CRITICAL FAILURE! (Nat 1)";
            outcomeMsg.className = "roll-outcome-message fail";
            isSuccess = false;
        } else if (isSuccess) {
            outcomeMsg.innerText = `SUCCESS! (Beat DC ${pendingDiceCheck.dc})`;
            outcomeMsg.className = "roll-outcome-message success";
        } else {
            outcomeMsg.innerText = `FAILURE! (Missed DC ${pendingDiceCheck.dc})`;
            outcomeMsg.className = "roll-outcome-message fail";
        }
        
        pendingDiceCheck.resolvedNode = isSuccess ? pendingDiceCheck.success : pendingDiceCheck.fail;
        pendingDiceCheck.rollDetails = { roll, mod, total, isSuccess };
        
        // Switch buttons
        rollButton.disabled = false;
        rollButton.classList.add("hidden");
        document.getElementById("btn-continue-story").classList.remove("hidden");
    }, 1200);
}

function resolveD20Check() {
    // Hide modal
    document.getElementById("d20-modal").classList.add("hidden");
    
    const details = pendingDiceCheck.rollDetails;
    const nextNode = pendingDiceCheck.resolvedNode;
    
    // Log the roll event
    const storyContainer = document.getElementById("story-log-container");
    const eventBlock = document.createElement("div");
    eventBlock.className = `story-block-outcome ${details.isSuccess ? 'success' : 'fail'}`;
    eventBlock.innerHTML = `
        🎲 <strong>Dice Roll Event:</strong> Rolled <strong>${details.roll}</strong> with modifier ${details.mod >= 0 ? '+' + details.mod : details.mod}. 
        Total: <strong>${details.total}</strong> vs Difficulty DC ${pendingDiceCheck.dc}. 
        Result: <strong>${details.isSuccess ? 'PASSED' : 'FAILED'}</strong>!
    `;
    storyContainer.appendChild(eventBlock);
    
    loadQuestNode(nextNode);
    pendingDiceCheck = null;
}

// ==========================================
// 8. WORLD BUILDER & DATABASE MANAGEMENT
// ==========================================
let activeFormTab = "character";

function switchEditorForm(formType) {
    activeFormTab = formType;
    
    document.getElementById("tab-edit-char").classList.toggle("active", formType === "character");
    document.getElementById("tab-edit-loc").classList.toggle("active", formType === "location");
    document.getElementById("tab-edit-camp").classList.toggle("active", formType === "campaign");
    
    document.getElementById("form-add-character").classList.toggle("hidden", formType !== "character");
    document.getElementById("form-add-location").classList.toggle("hidden", formType !== "location");
    document.getElementById("form-add-campaign").classList.toggle("hidden", formType !== "campaign");
}

function populateFormSelects() {
    const charSelect = document.getElementById("char-campaign");
    const locSelect = document.getElementById("loc-campaign");
    
    charSelect.innerHTML = "";
    locSelect.innerHTML = "";
    
    db.campaigns.forEach(c => {
        const opt1 = document.createElement("option");
        opt1.value = c.id;
        opt1.innerText = c.title;
        charSelect.appendChild(opt1);
        
        const opt2 = document.createElement("option");
        opt2.value = c.id;
        opt2.innerText = c.title;
        locSelect.appendChild(opt2);
    });
}

// Create Character Submit
function saveCharacter(e) {
    e.preventDefault();
    
    const campaignId = document.getElementById("char-campaign").value;
    const name = document.getElementById("char-name").value.trim();
    const race = document.getElementById("char-race").value.trim();
    const charClass = document.getElementById("char-class").value.trim();
    const bio = document.getElementById("char-bio").value.trim();
    
    // Stats
    const stats = {
        STR: parseInt(document.getElementById("stat-str").value),
        DEX: parseInt(document.getElementById("stat-dex").value),
        CON: parseInt(document.getElementById("stat-con").value),
        INT: parseInt(document.getElementById("stat-int").value),
        WIS: parseInt(document.getElementById("stat-wis").value),
        CHA: parseInt(document.getElementById("stat-cha").value)
    };
    
    // Quotes parsing (newline separated)
    const rawQuotes = document.getElementById("char-quotes").value;
    const quotes = rawQuotes.split("\n").map(q => q.trim()).filter(q => q.length > 0);
    
    // Generate simple slug ID
    const id = "custom-char-" + name.toLowerCase().replace(/[^a-z0-9]/g, "-") + "-" + Date.now();
    
    const newChar = {
        id,
        campaignId,
        name,
        race,
        class: charClass,
        stats,
        bio,
        quotes,
        isCustom: true
    };
    
    db.characters.push(newChar);
    saveDbToLocalStorage();
    
    // Reset form
    document.getElementById("form-add-character").reset();
    alert(`Character "${name}" successfully registered!`);
    
    // Re-render codex
    renderCodex();
}

// Create Location Submit
function saveLocation(e) {
    e.preventDefault();
    
    const campaignId = document.getElementById("loc-campaign").value;
    const name = document.getElementById("loc-name").value.trim();
    const description = document.getElementById("loc-description").value.trim();
    const danger = document.getElementById("loc-danger").value.trim() || "Mild";
    
    const id = "custom-loc-" + name.toLowerCase().replace(/[^a-z0-9]/g, "-") + "-" + Date.now();
    
    const newLoc = {
        id,
        campaignId,
        name,
        description,
        danger,
        isCustom: true
    };
    
    db.locations.push(newLoc);
    saveDbToLocalStorage();
    
    document.getElementById("form-add-location").reset();
    alert(`Location "${name}" successfully registered!`);
    
    renderCodex();
}

// Create Campaign Submit
function saveCampaign(e) {
    e.preventDefault();
    
    const id = document.getElementById("camp-id").value.trim().toLowerCase().replace(/[^a-z0-9]/g, "-");
    const title = document.getElementById("camp-title").value.trim();
    const description = document.getElementById("camp-desc").value.trim();
    
    // Check duplication
    if (db.campaigns.find(c => c.id === id)) {
        alert("A campaign with this ID or URL already exists!");
        return;
    }
    
    const newCamp = {
        id,
        title,
        description,
        isCustom: true
    };
    
    db.campaigns.push(newCamp);
    saveDbToLocalStorage();
    
    document.getElementById("form-add-campaign").reset();
    alert(`Campaign "${title}" successfully registered!`);
    
    renderCampaignTabs();
}

// Render Database list of custom items
function renderDatabaseElementsList() {
    const list = document.getElementById("db-elements-list");
    list.innerHTML = "";
    
    let hasItems = false;
    
    // Render characters
    db.characters.forEach(item => {
        const div = document.createElement("div");
        div.className = `db-list-item ${item.isCustom ? 'custom' : ''}`;
        
        const deleteButton = item.isCustom 
            ? `<button class="btn-delete-item" onclick="deleteDbItem('character', '${item.id}')" title="Delete custom character">&times;</button>`
            : `<span style="font-size: 0.75rem; color: var(--color-gold);">Canon</span>`;
            
        div.innerHTML = `
            <div class="db-item-info">
                <h4>${item.name}</h4>
                <span>Character • ${item.race}</span>
            </div>
            ${deleteButton}
        `;
        list.appendChild(div);
        hasItems = true;
    });
    
    // Render locations
    db.locations.forEach(item => {
        const div = document.createElement("div");
        div.className = `db-list-item ${item.isCustom ? 'custom' : ''}`;
        
        const deleteButton = item.isCustom 
            ? `<button class="btn-delete-item" onclick="deleteDbItem('location', '${item.id}')" title="Delete custom location">&times;</button>`
            : `<span style="font-size: 0.75rem; color: var(--color-gold);">Canon</span>`;
            
        div.innerHTML = `
            <div class="db-item-info">
                <h4>${item.name}</h4>
                <span>Location</span>
            </div>
            ${deleteButton}
        `;
        list.appendChild(div);
        hasItems = true;
    });

    // Render campaigns
    db.campaigns.forEach(item => {
        const div = document.createElement("div");
        div.className = `db-list-item ${item.isCustom ? 'custom' : ''}`;
        
        const deleteButton = item.isCustom 
            ? `<button class="btn-delete-item" onclick="deleteDbItem('campaign', '${item.id}')" title="Delete custom campaign">&times;</button>`
            : `<span style="font-size: 0.75rem; color: var(--color-gold);">Canon</span>`;
            
        div.innerHTML = `
            <div class="db-item-info">
                <h4>${item.title}</h4>
                <span>World / Campaign</span>
            </div>
            ${deleteButton}
        `;
        list.appendChild(div);
        hasItems = true;
    });
    
    if (!hasItems) {
        list.innerHTML = `<p class="editor-desc">Registry is empty.</p>`;
    }
}

// Delete item
function deleteDbItem(type, id) {
    if (!confirm(`Are you sure you want to delete this custom ${type}?`)) return;
    
    if (type === "character") {
        db.characters = db.characters.filter(c => c.id !== id);
    } else if (type === "location") {
        db.locations = db.locations.filter(l => l.id !== id);
    } else if (type === "campaign") {
        db.campaigns = db.campaigns.filter(c => c.id !== id);
        // Cascade delete characters & locations of that campaign
        db.characters = db.characters.filter(c => c.campaignId !== id);
        db.locations = db.locations.filter(l => l.campaignId !== id);
    }
    
    saveDbToLocalStorage();
    renderCampaignTabs();
    renderCodex();
    renderQuestSetup();
}

// ==========================================
// 9. IMPORT / EXPORT REGISTRY FILE
// ==========================================
function exportDatabase() {
    const dataStr = "data:text/json;charset=utf-8," + encodeURIComponent(JSON.stringify(db, null, 4));
    const downloadAnchor = document.createElement('a');
    downloadAnchor.setAttribute("href", dataStr);
    downloadAnchor.setAttribute("download", "avantris_world.json");
    document.body.appendChild(downloadAnchor);
    downloadAnchor.click();
    downloadAnchor.remove();
}

function importDatabase(event) {
    const file = event.target.files[0];
    if (!file) return;
    
    const reader = new FileReader();
    reader.onload = function(e) {
        try {
            const importedData = JSON.parse(e.target.result);
            
            // Validate basic structure
            if (!importedData.campaigns || !importedData.characters || !importedData.locations) {
                throw new Error("Invalid format. Missing campaigns, characters, or locations arrays.");
            }
            
            if (confirm("Would you like to completely overwrite your current database with this file? (Click Cancel to MERGE instead)")) {
                db = importedData;
            } else {
                // Merge lists (avoid duplications)
                importedData.campaigns.forEach(c => {
                    if (!db.campaigns.find(existing => existing.id === c.id)) db.campaigns.push(c);
                });
                importedData.characters.forEach(c => {
                    if (!db.characters.find(existing => existing.id === c.id)) db.characters.push(c);
                });
                importedData.locations.forEach(l => {
                    if (!db.locations.find(existing => existing.id === l.id)) db.locations.push(l);
                });
            }
            
            saveDbToLocalStorage();
            renderCampaignTabs();
            renderCodex();
            renderQuestSetup();
            alert("Database imported successfully!");
        } catch (err) {
            alert("Error importing database: " + err.message);
        }
    };
    reader.readAsText(file);
}

// ==========================================
// 10. CHRONICLES & TIMELINE ENGINE
// ==========================================
const TIMELINE_DATA = [
    {
        era: "1000 BP (Before Prime)",
        class: "icebound",
        campaign: "Icebound",
        summary: "The earliest recorded era of Avantris lore. A group of five shipwrecked survivalists (including the triton Barnabos and the firbolg Jornir) struggle against the biting frost of the glacial peaks of northern Avantris.",
        connection: "This era establishes the ancient frost magic and primordial deities of the northern wastes. The survival techniques and mystical frost ruins explored here set the historical boundaries of the civilized continent.",
        episodes: [
            { num: "Ep. 1", title: "The Southward Gambit", summary: "The shipwreck of the More Abound; party struggles to establish basic shelter in subzero Drakkar." },
            { num: "Ep. 12", title: "Make No Fire", summary: "Trapped in a magical blizzard; heavy survival checks and tracking of rations." },
            { num: "Ep. 26", title: "Hollowed Out", summary: "Uncovering the first signs of the frozen leviathan's influence under the ice." },
            { num: "Ep. 45", title: "The Eternal Frost", summary: "The final stand against the cult; sealing the leviathan and heading south." }
        ]
    },
    {
        era: "400 BP",
        class: "curse-of-strahdanya",
        campaign: "Curse of Strahdanya",
        summary: "Professor Clayton Azran leads an academic expedition into the fog-shrouded valley of Barovia. They encounter Countess Strahdanya von Zarovich and struggle to survive planar isolation.",
        connection: "This campaign introduces planar rifts and the mists of Ravenloft. The planar theories documented by Professor Azran are later used to explain the dimensional leakage that corrupts the fey borders in later eras.",
        episodes: [
            { num: "Prologue", title: "The Doomed Expedition", summary: "Professor Azran's team crosses the mist boundary to study planar anomalies." },
            { num: "Ep. 1", title: "Death House", summary: "Investigating a haunted manor on the edge of the Barovian woods." },
            { num: "Ep. 15", title: "Phantasmagoria", summary: "Clayton receives a vision from the Divination deck showing Strahdanya's past." },
            { num: "Ep. 45", title: "Blood Moon", summary: "Final battle in Castle Ravenloft; Countess Strahdanya is sealed in her coffin." }
        ]
    },
    {
        era: "200 BP",
        class: "beneath-dark-wings",
        campaign: "Beneath Dark Wings",
        summary: "An age of floating cities and magnificent airships. The goliath Toa Kamanui and tabaxi cleric Iris of the Sands sail the skies, defending the heavens from planar incursions.",
        connection: "Sky-ports established during this era fell to earth during the great aerial wars, their ruins sinking into the oceans and directly creating the dangerous reefs and sunken shipwrecks found in Shroud Over Saltmarsh.",
        episodes: [
            { num: "Ep. 1", title: "Skyborn", summary: "The crew steals the imperial airship, The Silver Kestrel, escaping sky patrols." },
            { num: "Ep. 14", title: "The Aether Storm", summary: "Maneuvering through a tempest; Lufti performs an inter-ship jump between rigging." },
            { num: "Ep. 35", title: "Crimson Sails", summary: "Battle of Sky Fortress; imperial fleet destroyed, ports fall to the sea." }
        ]
    },
    {
        era: "190 BP",
        class: "shroud-over-saltmarsh",
        campaign: "Shroud Over Saltmarsh",
        summary: "Set shortly after the fall of the sky empires. The paladin Poros of Malthea sails the Azure Maiden through the smuggler-infested waters of the coastal town of Saltmarsh.",
        connection: "The oceanic rifts and cults encountered in the Saltmarsh seas weaken the material plane boundaries. This planar thinning eventually allows fey wild-magic to bleed into the world, forming the Witchlight Carnival gateway.",
        episodes: [
            { num: "Ep. 1", title: "Smuggler's Run", summary: "Uncovering illegal trade routes and contraband underneath the cliffs of Saltmarsh." },
            { num: "Ep. 10", title: "Sunken Reefs", summary: "Navigating the reefs of the crashed Kestrel airship port." },
            { num: "Ep. 25", title: "Oceanic Vortex", summary: "Defeating the high priest of the sea cult, sealing the coastal rift." }
        ]
    },
    {
        era: "100 BP",
        class: "edge-of-midnight",
        campaign: "Edge of Midnight",
        summary: "A folk-horror story set in the steam-filled, eternal night of Druskenvald. The Twilight Elf Lethica and the scarecrow bard Jericho Sticks confront dark covenants and the beast Stryga.",
        connection: "The dark rituals of Stryga corrupt the local planar boundaries. This lingering gothic shadow seeps through the earth, directly weakening the barriers to the Feywild and setting up the fey corruption.",
        episodes: [
            { num: "Ep. 1", title: "Mill Street Murders", summary: "Finding straw dolls left at the murder scenes; Jericho joins the party." },
            { num: "Ep. 18", title: "The Wolf's Den", summary: "Infiltrating a werewolf den in the industrial district." },
            { num: "Ep. 35", title: "Broken Gears", summary: "Disabling the eclipse tower; fey gates start to escape and destabilize." }
        ]
    },
    {
        era: "15 BP",
        class: "once-upon-a-witchlight",
        campaign: "Once Upon a Witchlight",
        summary: "The Carnivàle Lecroux (Kremy, Gideon, Gricko, Morning Frost) crosses the boundary into the Feywild plane of Prismeer. Gideon Coal accidentally punches the clown Chuckles to death.",
        connection: "Chuckles' death binds him as a malevolent spirit haunting Gideon Coal. The group's actions in restoring the Feywild rulers stabilize the planar thinning, preventing the total collapse of the material plane before Year 0.",
        episodes: [
            { num: "Ep. 1", title: "The Southward Scam", summary: "Kremy sells false youth potions; Gideon punches a clown." },
            { num: "Ep. 6", title: "Guys' Night", summary: "The party gets drunk at a fey tavern, summoning a magic beast." },
            { num: "Ep. 16", title: "Monarch for a Day", summary: "Gricko is crowned king of the swamp frogs, causing complete chaos." },
            { num: "Ep. 42", title: "All Dolled Up", summary: "The party is shrunk and forced to navigate a creepy dollhouse." }
        ]
    },
    {
        era: "Year 0 (Present Day)",
        class: "prime",
        campaign: "Prime",
        summary: "The central campaign in the present day. Legendary heroes like Rodek Stonehearth and Vandrys Truestrike stand together to defend the continent from contemporary threats.",
        connection: "The anchor of the timeline. The historic footprints of all previous eras (ancient ruins, planar documents, airship wrecks, and the lingering spirit of Chuckles) converge in this modern age, defining the state of the world today.",
        episodes: [
            { num: "Ch. 1", title: "Stone and Steel", summary: "The party defends a dwarven caravan from goblin raiders near the forge." },
            { num: "Ch. 32", title: "Anthem", summary: "A dimensional rift brings the ghost ship Azure Maiden into the harbor." },
            { num: "Ch. 35", title: "Going Down the Bayou", summary: "The party traverses a swamp that has warped into the Feywild." },
            { num: "Ch. 91", title: "The Prime Seal", summary: "The global portals are sealed, leaking raw magic into space." }
        ]
    },
    {
        era: "Spin-Off Dimension",
        class: "uprooted",
        campaign: "Uprooted: Dimwits of the Dimwood",
        summary: "A woodland adventure in the Dimwood, featuring animal vagabonds like the mouse rogue Bitsy and badger Grumley dealing with forest wars.",
        connection: "While set in an alternate animal-centric woodland plane, ancient druidic circles and portals link the Dimwood directly to the Feywild swamps traversed by the Carnivàle Lecroux.",
        episodes: [
            { num: "S1 Ep. 1", title: "Cat and Mouse", summary: "Bitsy slips into a cat outpost to steal political maps." },
            { num: "S1 Ep. 5", title: "Crazy River", summary: "Crossing a rushing river on a fragile raft under fire." },
            { num: "S2 Ep. 14", title: "Plague Reigns", summary: "Defeating the mad scientist rat, saving the forest." }
        ]
    },
    {
        era: "Cosmic Future",
        class: "stardust-rhapsody",
        campaign: "Stardust Rhapsody",
        summary: "A sci-fi space opera set in the far future where the crew of the Rhapsody travels the galaxy, dealing with space portals and alien empires.",
        connection: "The descendants and reincarnations of the ancient heroes venture into space. The legendary Chuckles the Clown returns here as a space jester clone, maintaining the chaotic legacy of the clown-o-verse.",
        episodes: [
            { num: "Prelude", title: "Bounty Days", summary: "Pyke and Rett's early bounty-hunting days in space." },
            { num: "Ep. 1", title: "Space Goblins", summary: "The crew of the Rhapsody takes a contract on a space goblin." },
            { num: "Ep. 20", title: "The Comet Chase", summary: "Pursuing a comet containing frozen magical cores." }
        ]
    },
    {
        era: "Neon Future",
        class: "neon-odyssey",
        campaign: "Neon Odyssey",
        summary: "A cyberpunk space odyssey featuring massive corporate wars, cybernetic rogue fighters, and conflicts with the Bloodfleet faction.",
        connection: "The ultimate culmination of the technology and magic of Avantris, where the Bloodfleet megacorp exploits ancient planar magic artifacts salvaged from the ruins of Year 0.",
        episodes: [
            { num: "Ep. 1", title: "System Hack", summary: "Hacking corporate database; escaping scanner drones." },
            { num: "Ep. 15", title: "Nebula Strike", summary: "Disabling a Bloodfleet flagship cruiser using a stealth pod." },
            { num: "Ep. 30", title: "Neon Horizon", summary: "Defeating the corporate AI; restoring digital freedom." }
        ]
    }
];

function renderTimeline() {
    const container = document.getElementById("timeline-list-container");
    if (!container) return;
    
    container.innerHTML = "";
    
    TIMELINE_DATA.forEach(item => {
        const div = document.createElement("div");
        div.className = `timeline-item ${item.class}`;
        
        let episodesHtml = "";
        if (item.episodes && item.episodes.length > 0) {
            episodesHtml = `
                <div class="timeline-episodes-section">
                    <h4>Timeline Chronology & Episodes</h4>
                    <table class="timeline-episodes-table">
                        <thead>
                            <tr>
                                <th>Episode</th>
                                <th>Title</th>
                                <th>Legacy Event / Description</th>
                            </tr>
                        </thead>
                        <tbody>
            `;
            item.episodes.forEach(ep => {
                episodesHtml += `
                    <tr>
                        <td class="ep-num">${ep.num}</td>
                        <td class="ep-title">${ep.title}</td>
                        <td class="ep-summary">${ep.summary}</td>
                    </tr>
                `;
            });
            episodesHtml += `
                        </tbody>
                    </table>
                </div>
            `;
        }
        
        div.innerHTML = `
            <div class="timeline-node-dot"></div>
            <div class="timeline-item-card">
                <div class="timeline-card-header">
                    <h3>${item.campaign}</h3>
                    <span class="timeline-era-badge">${item.era}</span>
                </div>
                <div class="timeline-content">
                    <p>${item.summary}</p>
                    <div class="timeline-connection-box">
                        <h4>Timeline Connection & Legacy</h4>
                        <p>${item.connection}</p>
                    </div>
                    ${episodesHtml}
                </div>
            </div>
        `;
        container.appendChild(div);
    });
}

