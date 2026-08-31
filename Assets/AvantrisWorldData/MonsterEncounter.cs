using UnityEngine;

namespace Avantris
{
    public class MonsterEncounter : MonoBehaviour
    {
        [Header("Monster Statistics")]
        public string monsterId = "chuckles";
        public string monsterName = "Chuckles the Clown (Boss)";
        public int currentHP = 30;
        public int maxHP = 30;
        public int armorClass = 13;
        public int initiativeModifier = 1;
        public CharacterStats stats = new CharacterStats { strength = 14, dexterity = 13, constitution = 14, intelligence = 10, wisdom = 10, charisma = 12 };

        [Header("Proximity Detection")]
        public float triggerDistance = 4.0f;
        public bool showEncounterBeacon = true;

        private Transform playerTransform;
        private AvantrisUnityBridge playerBridge;

        private void Start()
        {
            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.isTrigger = true;
            }

            FindPlayerReference();
        }

        private void FindPlayerReference()
        {
            if (playerBridge == null)
            {
                playerBridge = FindObjectOfType<AvantrisUnityBridge>();
                if (playerBridge != null) playerTransform = playerBridge.transform;
            }
        }

        private void Update()
        {
            if (playerTransform == null)
            {
                FindPlayerReference();
                return;
            }

            if (playerBridge != null && playerBridge.isGridCombatActive) return;

            // Free-roam idle bobbing animation to make the monster look alive in the 3D world
            transform.position = new Vector3(
                transform.position.x,
                0.75f + Mathf.Sin(Time.time * 2f) * 0.1f,
                transform.position.z
            );

            // Proximity check: Trigger turn-based battle if player walks close enough
            float distance = Vector3.Distance(transform.position, playerTransform.position);
            if (distance <= triggerDistance)
            {
                TriggerBattle();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (playerBridge != null && playerBridge.isGridCombatActive) return;

            AvantrisUnityBridge bridge = other.GetComponent<AvantrisUnityBridge>();
            if (bridge == null) bridge = other.GetComponentInParent<AvantrisUnityBridge>();

            if (bridge != null)
            {
                playerBridge = bridge;
                TriggerBattle();
            }
        }

        public void TriggerBattle()
        {
            if (playerBridge != null && !playerBridge.isGridCombatActive)
            {
                Debug.Log($"⚔️ [Encounter] Player entered encounter range with {monsterName}! Commencing 3D D&D tactical turn-based combat...");
                playerBridge.Trigger3DGridCombat(this);
            }
        }

        private void OnGUI()
        {
            // In free-roam mode, draw a stylized name banner over the monster in 3D screen space
            if (playerBridge != null && playerBridge.isGridCombatActive) return;
            if (!showEncounterBeacon || Camera.main == null) return;

            Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.6f);
            if (screenPos.z > 0 && screenPos.z < 40f) // Only if in front of camera and within 40m
            {
                float x = screenPos.x - 110f;
                float y = Screen.height - screenPos.y - 30f;

                GUI.color = new Color(1f, 0.2f, 0.4f, 0.9f);
                GUI.Box(new Rect(x, y, 220f, 32f), $"💀 <b>{monsterName}</b>\n<size=10><color=yellow>Walk close (within 4m) to engage</color></size>");
                GUI.color = Color.white;
            }
        }
    }
}
