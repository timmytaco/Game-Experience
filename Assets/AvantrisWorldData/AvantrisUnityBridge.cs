using System;
using System.Collections.Generic;
using UnityEngine;

namespace Avantris
{
    // ========================================================
    // 1. DATABASE MODELS (JSON SERIALIZATION)
    // ========================================================
    
    [Serializable]
    public class CharacterStats
    {
        public int strength;
        public int dexterity;
        public int constitution;
        public int intelligence;
        public int wisdom;
        public int charisma;
    }

    [Serializable]
    public class CharacterData
    {
        public string id;
        public string name;
        public string campaignId;
        public string race;
        public string charClass;
        public string background;
        public string quote;
        public CharacterStats stats;
        public bool isCustom;
    }

    [Serializable]
    public class LocationData
    {
        public string id;
        public string name;
        public string campaignId;
        public string description;
        public bool isCustom;
    }

    [Serializable]
    public class CampaignData
    {
        public string id;
        public string name;
        public string era;
        public string summary;
        public bool isCustom;
    }

    [Serializable]
    public class AvantrisWorldDatabase
    {
        public List<CampaignData> campaigns = new List<CampaignData>();
        public List<CharacterData> characters = new List<CharacterData>();
        public List<LocationData> locations = new List<LocationData>();
    }

    // ========================================================
    // 2. DIALOGUE & D&D QUEST ENGINE MODELS
    // ========================================================
    
    public enum AbilityType { Strength, Dexterity, Constitution, Intelligence, Wisdom, Charisma, None }
    public enum RollResult { CriticalFailure, Failure, Success, CriticalSuccess }

    [Serializable]
    public class QuestChoice
    {
        public string choiceText;
        public string targetNodeId;
        public AbilityType requiredCheck = AbilityType.None;
        public int difficultyClass = 10;
        public string successNodeId;
        public string failureNodeId;
    }

    [Serializable]
    public class QuestNode
    {
        public string id;
        public string title;
        public string dialogueText;
        public List<QuestChoice> choices = new List<QuestChoice>();
    }

    // ========================================================
    // 3. MAIN GAME CONTROLLER & BRIDGE LOGIC
    // ========================================================
    
    public class AvantrisUnityBridge : MonoBehaviour
    {
        [Header("Data Files")]
        public TextAsset worldJsonFile;
        public TextAsset episodesJsonFile;

        [Header("State Controllers")]
        public BotwClimbingController climbingController;
        public LeviathanAxeController axeController;

        // In-memory runtime data cache
        private AvantrisWorldDatabase worldDatabase;
        private Dictionary<string, List<QuestNode>> campaignQuestTrees = new Dictionary<string, List<QuestNode>>();
        private QuestNode currentNode;

        void Start()
        {
            LoadWorldDatabase();
            InitializeQuestTrees();
        }

        // Parse JSON file into C# classes
        public void LoadWorldDatabase()
        {
            if (worldJsonFile != null)
            {
                try
                {
                    worldDatabase = JsonUtility.FromJson<AvantrisWorldDatabase>(worldJsonFile.text);
                    Debug.Log($"[AvantrisBridge] Loaded database: {worldDatabase.campaigns.Count} campaigns, {worldDatabase.characters.Count} characters.");
                }
                catch (Exception e)
                {
                    Debug.LogError($"[AvantrisBridge] Error parsing database JSON: {e.Message}");
                }
            }
            else
            {
                Debug.LogWarning("[AvantrisBridge] No World JSON file provided to the inspector.");
            }
        }

        // Replicates D20 rolling logic with character ability modifiers
        public RollResult ExecuteD20AbilityCheck(CharacterData character, AbilityType checkType, int targetDC, out int finalRollValue)
        {
            // Roll D20
            int naturalRoll = UnityEngine.Random.Range(1, 21);
            
            // Get stat modifier: (Stat - 10) / 2
            int statValue = 10;
            if (character != null && character.stats != null)
            {
                switch (checkType)
                {
                    case AbilityType.Strength: statValue = character.stats.strength; break;
                    case AbilityType.Dexterity: statValue = character.stats.dexterity; break;
                    case AbilityType.Constitution: statValue = character.stats.constitution; break;
                    case AbilityType.Intelligence: statValue = character.stats.intelligence; break;
                    case AbilityType.Wisdom: statValue = character.stats.wisdom; break;
                    case AbilityType.Charisma: statValue = character.stats.charisma; break;
                }
            }
            int modifier = Mathf.FloorToInt((statValue - 10) / 2f);
            finalRollValue = naturalRoll + modifier;

            Debug.Log($"[D20 Check] Natural Roll: {naturalRoll} (Mod: +{modifier}) = {finalRollValue} vs DC {targetDC}");

            // Natural 20 = Critical Success
            if (naturalRoll == 20) return RollResult.CriticalSuccess;
            // Natural 1 = Critical Failure
            if (naturalRoll == 1) return RollResult.CriticalFailure;

            // Standard check
            return (finalRollValue >= targetDC) ? RollResult.Success : RollResult.Failure;
        }

        // Handles choice execution and outputs dialogue results
        public void MakeChoice(QuestChoice choice, CharacterData activeCharacter)
        {
            if (choice.requiredCheck == AbilityType.None)
            {
                // Simple transition
                TransitionToNode(choice.targetNodeId);
            }
            else
            {
                // Perform D&D Ability Check
                int finalValue;
                RollResult result = ExecuteD20AbilityCheck(activeCharacter, choice.requiredCheck, choice.difficultyClass, out finalValue);
                
                if (result == RollResult.Success || result == RollResult.CriticalSuccess)
                {
                    Debug.Log($"[Check Success] Passing check! Transitioning to: {choice.successNodeId}");
                    TransitionToNode(choice.successNodeId);
                }
                else
                {
                    Debug.Log($"[Check Failure] Failing check! Transitioning to: {choice.failureNodeId}");
                    TransitionToNode(choice.failureNodeId);
                }
            }
        }

        private void TransitionToNode(string nodeId)
        {
            // Traverse quest tree
            foreach (var campaignTree in campaignQuestTrees.Values)
            {
                QuestNode target = campaignTree.Find(node => node.id == nodeId);
                if (target != null)
                {
                    currentNode = target;
                    DisplayCurrentNode();
                    return;
                }
            }
            Debug.LogError($"[Quest Engine] Quest Node with ID {nodeId} not found in database.");
        }

        private void DisplayCurrentNode()
        {
            if (currentNode == null) return;
            
            // Pause player inputs on action controllers during dialogues/cutscenes
            SetPlayerControlsActive(false);

            Debug.Log($"[Dialogue UI] {currentNode.title}: {currentNode.dialogueText}");
            // (You would wire this directly to your Unity UI Text meshes here)
        }

        public void CloseDialogue()
        {
            // Restore player controller states
            SetPlayerControlsActive(true);
        }

        private void SetPlayerControlsActive(bool isActive)
        {
            if (climbingController != null) climbingController.enabled = isActive;
            if (axeController != null) axeController.enabled = isActive;
        }

        // Seed default branching quests (e.g. Escape Witchlight Carnivale)
        private void InitializeQuestTrees()
        {
            List<QuestNode> witchlightQuest = new List<QuestNode>();

            QuestNode intro = new QuestNode
            {
                id = "witchlight_intro",
                title = "Fleeing the Scam",
                dialogueText = "Baron Alistair's guards spot your false youth elixir booth. Kremy yells to run!"
            };

            QuestChoice choiceClimb = new QuestChoice
            {
                choiceText = "Climb the tent rigging to escape onto the roof",
                requiredCheck = AbilityType.Dexterity,
                difficultyClass = 12,
                successNodeId = "witchlight_climb_success",
                failureNodeId = "witchlight_climb_fail"
            };

            QuestChoice choiceFight = new QuestChoice
            {
                choiceText = "Gideon: Smash the guards with heavy chains!",
                requiredCheck = AbilityType.Strength,
                difficultyClass = 14,
                successNodeId = "witchlight_fight_success",
                failureNodeId = "witchlight_fight_fail"
            };

            intro.choices.Add(choiceClimb);
            intro.choices.Add(choiceFight);
            witchlightQuest.Add(intro);

            // Add node definitions to tree dictionary
            campaignQuestTrees.Add("once-upon-a-witchlight", witchlightQuest);
            
            // Set active node
            currentNode = intro;
        }
    }
}
