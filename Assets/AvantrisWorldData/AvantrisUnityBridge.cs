using System;
using System.Collections.Generic;
using UnityEngine;

namespace Avantris
{
    // =========================================================================
    // 1. DATA MODELS & JSON SERIALIZATION STRUCTURES
    // =========================================================================
    
    [Serializable]
    public class CharacterStats
    {
        public int strength = 10;
        public int dexterity = 10;
        public int constitution = 10;
        public int intelligence = 10;
        public int wisdom = 10;
        public int charisma = 10;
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

    // =========================================================================
    // 2. DIALOGUE & D&D QUEST ENGINE DATA TYPES
    // =========================================================================
    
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

    // =========================================================================
    // 3. MASTER CONTROLLER (MOVEMENT, COLLISION, ANIMATION, COMBAT, CLIMBING)
    // =========================================================================
    
    [RequireComponent(typeof(CharacterController))]
    public class AvantrisUnityBridge : MonoBehaviour
    {
        [Header("Data References")]
        public TextAsset worldJsonFile;
        public TextAsset episodesJsonFile;

        [Header("Movement & Physics")]
        public float walkSpeed = 3f;
        public float runSpeed = 6f;
        public float gravity = -9.81f;
        public float jumpHeight = 1.5f;
        public Transform cameraPivot;
        public float mouseSensitivity = 2f;

        [Header("Zelda Climbing Settings")]
        public float climbSpeed = 2f;
        public float climbCheckDistance = 0.5f;
        public float sphereRadius = 0.3f;
        public LayerMask climbableLayers;
        public float staminaMax = 100f;
        public float staminaClimbDrain = 12f;

        [Header("God of War Axe Settings")]
        public float throwForce = 35f;
        public float recallTime = 0.8f;
        public float axeRotationSpeed = 600f;
        public Rigidbody axeRigidbody;
        public Transform playerHandSocket;
        public Transform curveControlPoint;

        [Header("Animator Bindings")]
        public Animator animator;

        // Private movement states
        private CharacterController controller;
        private Vector3 velocity;
        private bool isGrounded;
        private float currentSpeed;
        [Header("Camera & View Settings")]
        public float cameraDistance = 8.5f; // Pulled back from player for a wide, comfortable view (was 5.0f)
        public float minCameraDistance = 4.0f;
        public float maxCameraDistance = 16.0f;
        public float cameraHeightOffset = 1.8f; // Elevated slightly so character doesn't block view
        private float cameraPitch = 20f;
        private float cameraYaw = 0f;
        private bool controlsEnabled = true;

        // Private climbing states
        private bool isClimbing = false;
        private Vector3 wallNormal;
        private float currentStamina;

        // Private axe states
        private bool axeIsFlying = false;
        private bool axeIsRecalling = false;
        private float recallProgress = 0f;
        private Vector3 recallStartPos;

        // Private quest engine states
        private AvantrisWorldDatabase worldDatabase;
        private Dictionary<string, List<QuestNode>> campaignQuestTrees = new Dictionary<string, List<QuestNode>>();
        private QuestNode currentNode;
        private MonsterEncounter activeMonsterEncounter;

        [Header("3D D&D Turn-Based Grid Settings")]
        public GridCombatSystem combatSystem;
        public Transform monsterTransform;
        public bool isGridCombatActive = false;
        public int movementLimitPerTurn = 6;
        public string activeCharacterId = "gideon-coal";

        // Private 3D Grid states
        private Vector3 targetGridWorldPos;
        private bool isMovingToGridTile = false;
        private CharacterCombatState playerCombatState;
        private CharacterCombatState monsterCombatState;
        private int playerBaseMovementPool = 6;
        private int playerRemainingMovement = 6;
        private float playerBaseMovementDistance = 9.0f; // 30 feet in meters
        private float playerRemainingMovementDistance = 9.0f;
        private bool playerHasDashedThisTurn = false;
        private int selectedActionButtonIndex = 0;
        private bool playerHasAction = true;
        private bool playerHasBonusAction = true;
        private bool playerHasFreeInteract = true;
        private bool playerHasReaction = true;
        private bool monsterHasReaction = true;
        private bool playerIsDodging = false;
        private bool playerIsDisengaged = false;
        private bool monsterIsDisengaged = false;

        // Dynamic combat guidance & toast feedback
        private string combatActionToastMessage = "";
        private float combatActionToastTimer = 0f;

        public void ShowActionFeedback(string message, float duration = 2.5f)
        {
            combatActionToastMessage = message;
            combatActionToastTimer = duration;
            Debug.Log($"📣 [Combat Guidance] {message}");
        }

        // Battle & QTE Briefing & Preparation state
        private bool isCombatIntroActive = false;
        private bool isQteInPrepPhase = false;
        private string qtePrepTitle = "";
        private string qtePrepControlDevice = "";
        private string qtePrepInstructions = "";
        private string qtePrepTip = "";

        [Header("Active Skill QTE System")]
        public QteType activeQteType = QteType.None;
        public float qteDuration = 1.5f;
        public float qteTimer = 0f;

        // Precision timing fields
        private float timingBarValue = 0f; // 0 to 1
        private float timingBarDirection = 1f;
        private float timingSweetSpotMin = 0.65f;
        private float timingSweetSpotMax = 0.85f;
        private float timingPerfectSpotMin = 0.72f;
        private float timingPerfectSpotMax = 0.78f;

        // Combo / Rune fields
        private string qteTargetSequence = "";
        private int qteSequenceIndex = 0;
        private string qteComboCurrent = "";

        // QTE results
        private enum PendingActionType { None, Strike, CastSpell, MonsterClaw, CastBuff, Taunt }
        private PendingActionType pendingQteAction = PendingActionType.None;
        private QteResult currentQteResult = QteResult.None;
        private bool isQteResolutionPending = false;
        private bool isParryCounterTriggered = false;

        // Physical Melee Strike Animation & Timing fields
        private GameObject physicalWeaponPivot = null;
        private GameObject physicalWeaponBlade = null;
        private float physicalStrikeTimer = 0f;
        private float physicalStrikeDuration = 0.88f; // total animation duration in seconds
        private float physicalStrikeContactTime = 0.52f; // exact contact moment with enemy
        private bool physicalStrikeSpacePressed = false;
        private float physicalStrikePressTime = -1f;
        private string physicalStrikeFeedback = "";
        private Color physicalStrikeFeedbackColor = Color.white;
        private GameObject physicalStrikeImpactVfx = null;

        // Defensive QTE target
        private float defenseWindowStart = 0.4f;
        private float defenseWindowEnd = 0.9f;
        private float defensePerfectStart = 0.6f;
        private float defensePerfectEnd = 0.75f;

        // Rhythm and Mashing fields
        private float rhythmPulseScale = 2.0f;
        private float rhythmPulseTargetMin = 0.8f;
        private float rhythmPulseTargetMax = 1.2f;
        private float rhythmPulsePerfectMin = 0.9f;
        private float rhythmPulsePerfectMax = 1.1f;
        private int qteMashesCount = 0;
        private bool monsterEnraged = false;
        private float qteTimeSpent = 0f;
        private int qteBounceCount = 0;
        private float qteDecayMultiplier = 1.0f;

        // Spell Combo & Multi-Beat Rhythm fields
        private bool inComboPhase = false;
        private string expectedCombo = "";
        private string currentComboInput = "";
        private int currentBeatIndex = 0;
        private int successfulBeatsCount = 0;
        private float beatScale = 2.0f;
        private float beatDirection = -1.0f; // negative means shrinking, positive means expanding

        // Timed Taunt Rhythm fields
        private int currentTauntNode = 0;
        private int tauntSuccessHits = 0;
        private float tauntAccuracyPct = 1.0f;

        // Rune Drawing and Decryption Puzzle variables
        private Vector2[] qteTracePoints = new Vector2[3];
        private int currentTraceIndex = 0;
        // Randomized Key Sequence variables
        private string qteTargetPattern = "";
        private int qtePatternProgress = 0;
        private int qtePatternErrors = 0;
        private int qtePatternMaxKeys = 8;
        // Rune Recognition variables
        private string[] qteRuneRequired;
        private string[] qteRuneOptions = new string[] { "ᚠ", "ᛁ", "ᚦ", "ᛒ", "ᚢ" };
        private List<string> qteRuneSelected = new List<string>();

        // Osu weak point variables
        private Vector2[] qteOsuNodes = new Vector2[3];
        private float[] qteOsuApproachScale = new float[3];
        private int qteOsuCurrentNode = 0;
        private int qteOsuSuccessHits = 0;
        private float qteOsuAccuracySum = 0f;

        public enum GridVisibilityMode { All, InteractionOnly, None }

        [Header("Aiming & Visual Toggles")]
        public GridVisibilityMode currentGridMode = GridVisibilityMode.None;
        public bool isWorldGridToggled = false; // Hidden unless toggled by player (press G just like Minecraft F3+G)
        private bool isAimingAttack = false;
        private string aimingType = "";
        private int currentSpellShapeIndex = 0; // 0 = Sphere, 1 = Cone, 2 = Line, 3 = ZigZag
        private List<Vector3Int> highlightedCells = new List<Vector3Int>();
        private List<string> collateralWarnings = new List<string>();
        private float qteSpeedBonusMultiplier = 1f;
        private bool monsterIsDodging = false;

        [Header("Unity Voxel Visualizers")]
        public bool spawnVisualsInUnity = true;
        private GameObject groundObject;
        private GameObject playerVisualObject;
        private GameObject monsterVisualObject;
        private Dictionary<Vector3Int, GameObject> gridCellVisuals = new Dictionary<Vector3Int, GameObject>();

        private GameObject worldGridMeshObject;
        private Mesh worldGridMesh;
        private MeshFilter worldGridMeshFilter;
        private MeshRenderer worldGridMeshRenderer;
        private Material worldGridLineMaterial;
        private Material highlightFillMaterial;
        private Material highlightLineMaterial;

        private class HighlightCellInstance
        {
            public GameObject rootObject;
            public LineRenderer lineRenderer;
            public Renderer fillRenderer;
        }
        private List<HighlightCellInstance> highlightCellPool = new List<HighlightCellInstance>();

        private struct HighlightCellRequest
        {
            public Color fillColor;
            public Color lineColor;
        }

        private class VoxelCellData
        {
            public GameObject gameObject;
            public LineRenderer lineRenderer;
            public Renderer fillRenderer;
            public bool isInteracting;
        }
        private Dictionary<Vector3Int, VoxelCellData> voxelCellDataMap = new Dictionary<Vector3Int, VoxelCellData>();

        // 16 points tracing all 12 edges of a unit cube (-0.5 to +0.5)
        private static readonly Vector3[] BoxWireframePoints = new Vector3[]
        {
            new Vector3(-0.5f, -0.5f, -0.5f),
            new Vector3( 0.5f, -0.5f, -0.5f),
            new Vector3( 0.5f, -0.5f,  0.5f),
            new Vector3(-0.5f, -0.5f,  0.5f),
            new Vector3(-0.5f, -0.5f, -0.5f), // Bottom square
            new Vector3(-0.5f,  0.5f, -0.5f), // Pillar 1
            new Vector3( 0.5f,  0.5f, -0.5f),
            new Vector3( 0.5f,  0.5f,  0.5f),
            new Vector3(-0.5f,  0.5f,  0.5f),
            new Vector3(-0.5f,  0.5f, -0.5f), // Top square
            new Vector3(-0.5f,  0.5f,  0.5f),
            new Vector3(-0.5f, -0.5f,  0.5f), // Pillar 2
            new Vector3( 0.5f, -0.5f,  0.5f),
            new Vector3( 0.5f,  0.5f,  0.5f), // Pillar 3
            new Vector3( 0.5f,  0.5f, -0.5f),
            new Vector3( 0.5f, -0.5f, -0.5f)  // Pillar 4
        };

        void Start()
        {
            controller = GetComponent<CharacterController>();
            if (controller == null) controller = gameObject.AddComponent<CharacterController>();
            controller.stepOffset = 0.3f;
            controller.slopeLimit = 45f;
            currentSpeed = walkSpeed;
            currentStamina = staminaMax;
            if (climbableLayers.value == 0) climbableLayers = ~0;

            // Clean up any lingering placeholder capsules/cubes from previous scene sessions
            var legacyCapsule = GameObject.Find("[Player Visual Capsule]");
            if (legacyCapsule != null) Destroy(legacyCapsule);
            var legacyCube = GameObject.Find("[Monster Visual Cube]");
            if (legacyCube != null) Destroy(legacyCube);

            // Find or set cameraPivot
            if (cameraPivot == null)
            {
                Camera mainCam = Camera.main;
                if (mainCam != null) cameraPivot = mainCam.transform;
            }

            cameraYaw = transform.eulerAngles.y;
            cameraPitch = 20f;

            // Ensure axe Rigidbody reference
            if (axeRigidbody == null)
            {
                var foundAxe = GameObject.Find("LeviathanAxe");
                if (foundAxe != null) axeRigidbody = foundAxe.GetComponent<Rigidbody>();
            }

            // Ensure monster reference and position in the distance
            if (monsterTransform == null)
            {
                var foundMonster = GameObject.Find("Monster");
                if (foundMonster != null)
                {
                    monsterTransform = foundMonster.transform;
                }
                else
                {
                    var foundEncounter = FindObjectOfType<MonsterEncounter>();
                    if (foundEncounter != null) monsterTransform = foundEncounter.transform;
                }
            }

            if (monsterTransform != null)
            {
                monsterTransform.position = new Vector3(10f, 0.75f, 10f);
            }
            else
            {
                // Spawn Monster in the distance
                GameObject monsterGo = CreateOutlinedPrimitive(PrimitiveType.Cube, new Color(1f, 0f, 0.35f, 1f), 0.08f);
                monsterGo.name = "Monster";
                monsterGo.transform.position = new Vector3(10f, 0.75f, 10f);
                monsterGo.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
                monsterGo.AddComponent<MonsterEncounter>();
                monsterTransform = monsterGo.transform;
            }

            // Cursor lock
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            // Load data
            LoadWorldDatabase();
            InitializeQuestTrees();

            if (combatSystem == null) combatSystem = FindObjectOfType<GridCombatSystem>();
            if (combatSystem == null) combatSystem = gameObject.AddComponent<GridCombatSystem>();

            if (spawnVisualsInUnity)
            {
                InitializeUnityVoxelVisuals();
            }

            // Grid is hidden by default unless toggled on by player (press G just like Minecraft F3+G)
            isWorldGridToggled = false;
            currentGridMode = GridVisibilityMode.None;
            if (worldGridMeshObject != null) worldGridMeshObject.SetActive(false);
        }

        void Update()
        {
            // Toggle cursor lock with Escape / Click for easy focus in Game View (only during free-roam)
            if (!isGridCombatActive && activeQteType == QteType.None)
            {
                if (AvantrisInput.GetKeyDown(KeyCode.Escape))
                {
                    Cursor.lockState = (Cursor.lockState == CursorLockMode.Locked) ? CursorLockMode.None : CursorLockMode.Locked;
                    Cursor.visible = (Cursor.lockState != CursorLockMode.Locked);
                }
                else if (AvantrisInput.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
            }

            // Update combat guidance toast timer
            if (combatActionToastTimer > 0f)
            {
                combatActionToastTimer -= Time.deltaTime;
            }

            // Keyboard shortcut to cancel aiming overlay
            if (isAimingAttack && (AvantrisInput.GetKeyDown(KeyCode.Escape) || AvantrisInput.GetKeyDown(KeyCode.Backspace)))
            {
                CancelAimingMode();
            }

            // 1. If active QTE is running, update it and skip other player movement
            if (activeQteType != QteType.None)
            {
                UpdateActiveQte();
                return;
            }

            // 2. Handle QTE resolution callbacks
            CheckQteResolution();

            // Toggle world block grid (like pressing F3+G in Minecraft)
            if (AvantrisInput.GetKeyDown(KeyCode.G))
            {
                isWorldGridToggled = !isWorldGridToggled;
                currentGridMode = isWorldGridToggled ? GridVisibilityMode.All : GridVisibilityMode.None;
                combatActionToastMessage = isWorldGridToggled ? "🌐 World Block Grid: ON [G] (Minecraft Style)" : "🌐 World Block Grid: OFF [G]";
                combatActionToastTimer = 2.0f;
                Debug.Log($"[World Grid Toggle] {(isWorldGridToggled ? "ENABLED" : "DISABLED")} - Whole world grid mode");
            }

            // Ground check
            isGrounded = (controller != null) ? controller.isGrounded : true;
            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
            }

            // Combat & Movement Handling
            if (isGridCombatActive)
            {
                Handle3DGridCombat();
            }
            else if (controlsEnabled)
            {
                HandleCameraLook();

                if (isClimbing)
                {
                    HandleClimbingMovement();
                }
                else
                {
                    HandleStandardMovement();
                    CheckForClimbWall();
                    HandleAxeActions();
                }
            }

            // Apply gravity (if not climbing)
            if (!isClimbing && controller != null)
            {
                velocity.y += gravity * Time.deltaTime;
                controller.Move(velocity * Time.deltaTime);
            }

            // Sync States with Animator Parameters
            UpdateAnimatorParameters();

            if (spawnVisualsInUnity)
            {
                UpdateUnityVoxelVisuals();
            }
        }

        void LateUpdate()
        {
            if (cameraPivot != null)
            {
                // Seamless 3rd-person camera follower ALWAYS (in both free-roam and combat)
                Vector3 targetFocus = transform.position + Vector3.up * cameraHeightOffset;
                Quaternion camRot = Quaternion.Euler(cameraPitch, cameraYaw, 0f);
                Vector3 camOffset = camRot * new Vector3(0f, 0f, -cameraDistance);
                cameraPivot.position = Vector3.Lerp(cameraPivot.position, targetFocus + camOffset, Time.deltaTime * 15f);
                cameraPivot.rotation = Quaternion.LookRotation(targetFocus - cameraPivot.position);
            }
        }

        // =========================================================================
        // 4. THIRD-PERSON MOVEMENT & CAMERA LOOK
        // =========================================================================
        
        private void HandleStandardMovement()
        {
            float horizontal = AvantrisInput.GetAxis("Horizontal");
            float vertical = AvantrisInput.GetAxis("Vertical");

            // Sprint check
            currentSpeed = AvantrisInput.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

            // Camera-relative movement
            Vector3 camFwd = (cameraPivot != null) ? cameraPivot.forward : transform.forward;
            Vector3 camRight = (cameraPivot != null) ? cameraPivot.right : transform.right;
            camFwd.y = 0;
            camRight.y = 0;
            camFwd.Normalize();
            camRight.Normalize();

            Vector3 moveDirection = camFwd * vertical + camRight * horizontal;
            if (moveDirection.magnitude > 0.05f)
            {
                if (controller != null)
                {
                    controller.Move(moveDirection.normalized * currentSpeed * Time.deltaTime);
                }
                // Face movement direction
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(moveDirection.normalized), Time.deltaTime * 12f);
            }

            // Jump
            if (AvantrisInput.GetButtonDown("Jump") && isGrounded)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                if (animator != null) animator.SetTrigger("JumpTrigger");
            }
        }

        private void HandleCameraLook()
        {
            float mouseX = AvantrisInput.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = AvantrisInput.GetAxis("Mouse Y") * mouseSensitivity;

            cameraYaw += mouseX;
            cameraPitch -= mouseY;
            cameraPitch = Mathf.Clamp(cameraPitch, -25f, 65f);

            // Dynamic mouse scroll wheel zoom
            float scroll = AvantrisInput.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.005f)
            {
                cameraDistance = Mathf.Clamp(cameraDistance - scroll * 5.0f, minCameraDistance, maxCameraDistance);
            }
        }

        // =========================================================================
        // 5. ZELDA BOTW CLIMBING LOGIC
        // =========================================================================
        
        private void CheckForClimbWall()
        {
            RaycastHit hit;
            Vector3 rayOrigin = transform.position + Vector3.up * 0.5f;
            if (Physics.SphereCast(rayOrigin, sphereRadius, transform.forward, out hit, climbCheckDistance, climbableLayers))
            {
                // Enter climbing state on wall contact + jump button hold
                if (AvantrisInput.GetButton("Jump") && currentStamina > 0)
                {
                    isClimbing = true;
                    wallNormal = hit.normal;
                    transform.rotation = Quaternion.LookRotation(-wallNormal);
                    velocity = Vector3.zero;
                }
            }
        }

        private void HandleClimbingMovement()
        {
            float horiz = AvantrisInput.GetAxis("Horizontal");
            float vert = AvantrisInput.GetAxis("Vertical");

            Vector3 climbDir = transform.up * vert + transform.right * horiz;
            if (climbDir.magnitude > 0.1f)
            {
                controller.Move(climbDir * climbSpeed * Time.deltaTime);
                currentStamina -= staminaClimbDrain * Time.deltaTime;
            }

            // Idle stamina drain
            currentStamina -= (staminaClimbDrain * 0.15f) * Time.deltaTime;

            // Check if still on the wall
            RaycastHit hit;
            if (!Physics.SphereCast(transform.position, sphereRadius, transform.forward, out hit, climbCheckDistance, climbableLayers) || currentStamina <= 0)
            {
                isClimbing = false;
            }
        }

        // =========================================================================
        // 6. GOD OF WAR AXE MECHANICS (THROW & RECALL)
        // =========================================================================
        
        private void HandleAxeActions()
        {
            if (axeRigidbody == null) return;

            // Throw Axe (Left Click)
            if (AvantrisInput.GetMouseButtonDown(0) && !axeIsFlying && !axeIsRecalling)
            {
                ThrowAxe();
            }
            // Recall Axe (Right Click)
            else if (AvantrisInput.GetMouseButtonDown(1) && axeIsFlying && !axeIsRecalling)
            {
                StartRecall();
            }

            if (axeIsFlying && !axeIsRecalling)
            {
                axeRigidbody.transform.Rotate(Vector3.right, axeRotationSpeed * Time.deltaTime);
            }

            if (axeIsRecalling)
            {
                HandleAxeRecall();
            }
        }

        private void ThrowAxe()
        {
            if (animator != null) animator.SetTrigger("ThrowTrigger");
            axeIsFlying = true;
            axeRigidbody.isKinematic = false;
            axeRigidbody.transform.parent = null;
            
            Vector3 throwDirection = cameraPivot != null ? cameraPivot.forward : transform.forward;
            axeRigidbody.AddForce(throwDirection * throwForce, ForceMode.Impulse);
        }

        private void StartRecall()
        {
            axeIsRecalling = true;
            axeRigidbody.isKinematic = true;
            recallProgress = 0f;
            recallStartPos = axeRigidbody.position;
        }

        private void HandleAxeRecall()
        {
            recallProgress += Time.deltaTime / recallTime;
            
            if (recallProgress >= 1.0f)
            {
                FinishAxeRecall();
            }
            else
            {
                // Quadratic Bezier Curve calculation
                Vector3 p0 = recallStartPos;
                Vector3 p1 = curveControlPoint != null ? curveControlPoint.position : (recallStartPos + playerHandSocket.position) / 2f + Vector3.up * 3f;
                Vector3 p2 = playerHandSocket.position;

                float t = recallProgress;
                Vector3 targetPos = Mathf.Pow(1 - t, 2) * p0 + 2 * (1 - t) * t * p1 + Mathf.Pow(t, 2) * p2;

                axeRigidbody.transform.position = targetPos;
                axeRigidbody.transform.Rotate(Vector3.right, -axeRotationSpeed * Time.deltaTime);
            }
        }

        private void FinishAxeRecall()
        {
            axeIsRecalling = false;
            axeIsFlying = false;
            axeRigidbody.transform.position = playerHandSocket.position;
            axeRigidbody.transform.rotation = playerHandSocket.rotation;
            axeRigidbody.transform.parent = playerHandSocket;
        }

        // Called by trigger collider on the Axe object script
        public void RegisterAxeCollision(Collision collision)
        {
            if (axeIsFlying && !axeIsRecalling)
            {
                axeIsFlying = false;
                axeRigidbody.isKinematic = true;
                axeRigidbody.transform.parent = collision.transform;
            }
        }

        // =========================================================================
        // 7. ANIMATOR INTERFACE
        // =========================================================================
        
        private void UpdateAnimatorParameters()
        {
            if (animator == null) return;

            // Speed calculation for blend trees
            float moveInputMagnitude = new Vector2(AvantrisInput.GetAxis("Horizontal"), AvantrisInput.GetAxis("Vertical")).magnitude;
            float targetAnimSpeed = moveInputMagnitude * (currentSpeed / runSpeed);
            animator.SetFloat("Speed", targetAnimSpeed, 0.1f, Time.deltaTime);

            animator.SetBool("IsGrounded", isGrounded);
            animator.SetBool("IsClimbing", isClimbing);
            animator.SetBool("HasAxe", !axeIsFlying && !axeIsRecalling);
            animator.SetFloat("ClimbSpeed", isClimbing ? moveInputMagnitude : 0f);
        }

        // =========================================================================
        // 8. DATABASE LOADER & D&D STAT ENGINE
        // =========================================================================
        
        public void LoadWorldDatabase()
        {
            if (worldJsonFile != null)
            {
                worldDatabase = JsonUtility.FromJson<AvantrisWorldDatabase>(worldJsonFile.text);
                Debug.Log($"[AvantrisEngine] Scanned {worldDatabase.characters.Count} characters, {worldDatabase.campaigns.Count} campaigns.");
            }
        }

        public RollResult PerformDnDCheck(CharacterData character, AbilityType checkType, int targetDC)
        {
            int naturalRoll = UnityEngine.Random.Range(1, 21);
            int statVal = 10;

            if (character != null && character.stats != null)
            {
                switch (checkType)
                {
                    case AbilityType.Strength: statVal = character.stats.strength; break;
                    case AbilityType.Dexterity: statVal = character.stats.dexterity; break;
                    case AbilityType.Constitution: statVal = character.stats.constitution; break;
                    case AbilityType.Intelligence: statVal = character.stats.intelligence; break;
                    case AbilityType.Wisdom: statVal = character.stats.wisdom; break;
                    case AbilityType.Charisma: statVal = character.stats.charisma; break;
                }
            }

            int modifier = Mathf.FloorToInt((statVal - 10) / 2f);
            int finalValue = naturalRoll + modifier;

            Debug.Log($"[D&D Roll] rolled {naturalRoll} (+{modifier}) = {finalValue} vs DC {targetDC}");

            if (naturalRoll == 20) return RollResult.CriticalSuccess;
            if (naturalRoll == 1) return RollResult.CriticalFailure;

            return (finalValue >= targetDC) ? RollResult.Success : RollResult.Failure;
        }

        public void SetControlsEnabled(bool isEnabled)
        {
            controlsEnabled = isEnabled;
            if (!isEnabled)
            {
                // Reset animator movement parameters when controls locked
                if (animator != null) animator.SetFloat("Speed", 0f);
            }
        }

        private void InitializeQuestTrees()
        {
            // Initializing seed quest trees
            List<QuestNode> witchlightTree = new List<QuestNode>();
            
            QuestNode intro = new QuestNode
            {
                id = "witchlight_start",
                title = "Witchlight Carnivàle Escapade",
                dialogueText = "You hear the sirens. The guards are tracking morning frost! What will you do?"
            };

            QuestChoice runChoice = new QuestChoice
            {
                choiceText = "Vault the ticket stand (DEX Check)",
                requiredCheck = AbilityType.Dexterity,
                difficultyClass = 10,
                successNodeId = "witchlight_run_win",
                failureNodeId = "witchlight_run_fail"
            };

            intro.choices.Add(runChoice);
            witchlightTree.Add(intro);
            campaignQuestTrees.Add("once-upon-a-witchlight", witchlightTree);
        }

        // =========================================================================
        // 9. D&D 3D TURN-BASED GRID COMBAT STATE MACHINE & GUI
        // =========================================================================
        
        private enum CombatStep
        {
            Idle,
            MovingToTarget,
            Striking,
            ReturningToHome,
            MovingToTile
        }
        private CombatStep currentCombatStep = CombatStep.Idle;
        private Vector3 homePosition;
        private Vector3 targetPosition;
        private float combatTimer = 0f;
        private bool isMonsterAttacking = false;

        public void Trigger3DGridCombat(MonsterEncounter encounter = null)
        {
            if (combatSystem == null) combatSystem = FindObjectOfType<GridCombatSystem>();
            if (combatSystem == null) combatSystem = gameObject.AddComponent<GridCombatSystem>();

            // Create Player combatant
            string pId = "gideon-coal";
            string pName = "Gideon Coal";
            int pHP = 25;
            int pMaxHP = 25;
            int pAC = 16;
            int pInitMod = 2;
            CharacterStats pStats = new CharacterStats { strength = 16, dexterity = 14, constitution = 15, intelligence = 10, wisdom = 12, charisma = 8 };

            if (worldDatabase != null && worldDatabase.characters != null)
            {
                CharacterData foundHero = worldDatabase.characters.Find(ch => ch.id == activeCharacterId);
                if (foundHero != null)
                {
                    pId = foundHero.id;
                    pName = foundHero.name;
                    pStats = foundHero.stats;
                    pInitMod = Mathf.FloorToInt((foundHero.stats.dexterity - 10) / 2f);
                    pAC = 10 + pInitMod + 4;
                    pHP = 20 + Mathf.FloorToInt((foundHero.stats.constitution - 10) / 2f) * 2;
                    pMaxHP = pHP;
                }
            }

            playerCombatState = new CharacterCombatState
            {
                characterId = pId,
                name = pName,
                gridPosition = new Vector3Int(1, 0, 1),
                currentHP = pHP,
                maxHP = pMaxHP,
                armorClass = pAC,
                initiativeModifier = pInitMod,
                isPlayerControlled = true,
                stats = pStats,
                canFly = true,
                canBurrow = true,
                landSpeed = 6,
                flySpeed = 6,
                burrowSpeed = 3
            };

            // Set monster defaults or load from encounter trigger
            string mId = "chuckles";
            string mName = "Chuckles the Clown";
            int mHP = 30;
            int mAC = 13;
            int mInitMod = 1;
            CharacterStats mStats = new CharacterStats { strength = 14, dexterity = 13, constitution = 14, intelligence = 10, wisdom = 10, charisma = 12 };

            activeMonsterEncounter = encounter;

            if (encounter != null)
            {
                mId = encounter.monsterId;
                mName = encounter.monsterName;
                mHP = encounter.currentHP;
                mAC = encounter.armorClass;
                mInitMod = encounter.initiativeModifier;
                mStats = encounter.stats;
                monsterTransform = encounter.transform;
            }

            // Create Monster combatant placed strategically in the 3D grid
            monsterCombatState = new CharacterCombatState
            {
                characterId = mId,
                name = mName,
                gridPosition = new Vector3Int(6, 0, 6),
                currentHP = mHP,
                maxHP = mHP,
                armorClass = mAC,
                initiativeModifier = mInitMod,
                isPlayerControlled = false,
                stats = mStats,
                canFly = false,
                canBurrow = false,
                landSpeed = 4,
                flySpeed = 0,
                burrowSpeed = 0
            };

            List<CharacterCombatState> participants = new List<CharacterCombatState> { playerCombatState, monsterCombatState };
            
            // Characters remain in their exact natural 3D world positions - seamless transition without teleportation!
            if (combatSystem != null)
            {
                playerCombatState.gridPosition = combatSystem.WorldToGrid(transform.position);
                if (monsterTransform != null)
                {
                    monsterCombatState.gridPosition = combatSystem.WorldToGrid(monsterTransform.position);
                }
            }

            isGridCombatActive = true;
            // Keep grid hidden unless toggled on by player (default OFF, toggle with [G] just like Minecraft)
            isCombatIntroActive = true; // Show combat intro modal before starting round!
            SetControlsEnabled(false);

            // Ensure player character renderer remains visible
            var playerRend = GetComponent<MeshRenderer>();
            if (playerRend != null)
            {
                playerRend.enabled = true;
            }

            // Unlock mouse cursor for combat UI interaction
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            
            // Reset player turn pools
            ResetPlayerTurnPools();

            // Start system combat turns
            combatSystem.StartCombat(participants);
            Debug.Log($"⚔️ [Tactical Combat Active] Fluid arena initialized! Player at {transform.position}, Boss at {(monsterTransform != null ? monsterTransform.position.ToString() : "N/A")}.");
        }

        private void ResetPlayerTurnPools()
        {
            CleanupPhysicalWeapon();
            int maxMove = playerCombatState.landSpeed;
            if (playerCombatState.canFly && playerCombatState.flySpeed > maxMove) maxMove = playerCombatState.flySpeed;
            if (playerCombatState.canBurrow && playerCombatState.burrowSpeed > maxMove) maxMove = playerCombatState.burrowSpeed;

            playerBaseMovementPool = maxMove;
            playerRemainingMovement = maxMove;

            // D&D 30 ft movement in meters (6 tiles * 1.5m = 9.0 meters)
            playerBaseMovementDistance = maxMove * 1.5f;
            playerRemainingMovementDistance = playerBaseMovementDistance;

            playerHasDashedThisTurn = false;
            playerHasAction = true;
            playerHasBonusAction = true;
            playerHasFreeInteract = true;
            playerHasReaction = true;
            playerIsDodging = false;
            playerIsDisengaged = false;

            if (playerCombatState.isStaggered)
            {
                playerCombatState.isStaggered = false;
                playerHasAction = false;
                Debug.LogWarning("[Stagger Penalty] Caster is Staggered! Lost major Action this turn.");
            }
        }

        private void Handle3DGridCombat()
        {
            // Pause combat processing while combat intro modal is being read
            if (isCombatIntroActive) return;

            // 1. Direct fluid 3D combat processing (no tile-by-tile lerp lock)
            if (currentCombatStep == CombatStep.Striking)
            {
                combatTimer -= Time.deltaTime;
                if (combatTimer <= 0)
                {
                    currentCombatStep = CombatStep.Idle;
                    if (animator != null) animator.SetFloat("Speed", 0f);
                }
            }
            else if (currentCombatStep != CombatStep.Idle)
            {
                // Failsafe auto-recovery: never stay stuck in non-idle state
                currentCombatStep = CombatStep.Idle;
            }

            // Check turn
            var active = combatSystem.GetActiveCombatant();
            if (active == null) return;

            if (active.isPlayerControlled)
            {
                if (active.isDying)
                {
                    // Unconscious and dying, cannot move. Must roll death saves via GUI.
                    return;
                }
                if (active.isStable)
                {
                    // Stable but unconscious. Automatically pass turn.
                    Debug.Log($"[Turn] {active.name} is stable but unconscious. Automatically passing turn.");
                    EndPlayerTurn();
                    return;
                }

                // Let player move via natural fluid WASD within turn movement budget
                HandlePlayerTurnCombatMovement();

                // Handle keyboard action hotkeys (1-7, Space, Tab, Enter)
                HandlePlayerActionKeyboardInputs();
            }
            else
            {
                // Run monster turn AI step-by-step
                ExecuteMonsterTurnAI();
            }
        }

        private void HandlePlayerActionKeyboardInputs()
        {
            if (isAimingAttack || activeQteType != QteType.None || isQteInPrepPhase) return;

            // Direct Number Hotkeys 1-7 & Space to End Turn
            if (AvantrisInput.GetKeyDown(KeyCode.Alpha1) || AvantrisInput.GetKeyDown(KeyCode.Keypad1))
            {
                selectedActionButtonIndex = 0;
                ExecuteActionButtonByIndex(0);
            }
            else if (AvantrisInput.GetKeyDown(KeyCode.Alpha2) || AvantrisInput.GetKeyDown(KeyCode.Keypad2))
            {
                selectedActionButtonIndex = 1;
                ExecuteActionButtonByIndex(1);
            }
            else if (AvantrisInput.GetKeyDown(KeyCode.Alpha3) || AvantrisInput.GetKeyDown(KeyCode.Keypad3))
            {
                selectedActionButtonIndex = 2;
                ExecuteActionButtonByIndex(2);
            }
            else if (AvantrisInput.GetKeyDown(KeyCode.Alpha4) || AvantrisInput.GetKeyDown(KeyCode.Keypad4))
            {
                selectedActionButtonIndex = 3;
                ExecuteActionButtonByIndex(3);
            }
            else if (AvantrisInput.GetKeyDown(KeyCode.Alpha5) || AvantrisInput.GetKeyDown(KeyCode.Keypad5))
            {
                selectedActionButtonIndex = 4;
                ExecuteActionButtonByIndex(4);
            }
            else if (AvantrisInput.GetKeyDown(KeyCode.Alpha6) || AvantrisInput.GetKeyDown(KeyCode.Keypad6))
            {
                selectedActionButtonIndex = 5;
                ExecuteActionButtonByIndex(5);
            }
            else if (AvantrisInput.GetKeyDown(KeyCode.Alpha7) || AvantrisInput.GetKeyDown(KeyCode.Keypad7))
            {
                selectedActionButtonIndex = 6;
                ExecuteActionButtonByIndex(6);
            }
            else if (AvantrisInput.GetKeyDown(KeyCode.Space))
            {
                selectedActionButtonIndex = 7;
                ExecuteActionButtonByIndex(7);
            }

            // Tab / Bracket navigation between buttons
            if (AvantrisInput.GetKeyDown(KeyCode.Tab) || AvantrisInput.GetKeyDown(KeyCode.RightBracket))
            {
                selectedActionButtonIndex = (selectedActionButtonIndex + 1) % 8;
            }
            else if (AvantrisInput.GetKeyDown(KeyCode.LeftBracket))
            {
                selectedActionButtonIndex = (selectedActionButtonIndex - 1 + 8) % 8;
            }
            else if (AvantrisInput.GetKeyDown(KeyCode.Return) || AvantrisInput.GetKeyDown(KeyCode.KeypadEnter))
            {
                ExecuteActionButtonByIndex(selectedActionButtonIndex);
            }
        }

        private void ExecuteActionButtonByIndex(int index)
        {
            switch (index)
            {
                case 0: // Strike
                    if (!playerHasAction)
                    {
                        ShowActionFeedback("❌ Main Action already spent! Use [4] Taunt (Bonus Action), reposition with WASD, or press [Space] to End Turn.");
                        return;
                    }
                    EnterAimingMode("Strike");
                    break;
                case 1: // Spell
                    if (!playerHasAction)
                    {
                        ShowActionFeedback("❌ Main Action already spent! Use [4] Taunt (Bonus Action), reposition with WASD, or press [Space] to End Turn.");
                        return;
                    }
                    EnterAimingMode("Spell");
                    break;
                case 2: // Buff
                    if (!playerHasAction)
                    {
                        ShowActionFeedback("❌ Main Action already spent! Use [4] Taunt (Bonus Action), reposition with WASD, or press [Space] to End Turn.");
                        return;
                    }
                    EnterAimingMode("Buff");
                    break;
                case 3: // Taunt (Bonus Action)
                    if (!playerHasBonusAction)
                    {
                        ShowActionFeedback("❌ Bonus Action already spent this turn! Press [Space] to End Turn or move with WASD.");
                        return;
                    }
                    EnterAimingMode("Taunt");
                    break;
                case 4: // Dash
                    if (!playerHasAction)
                    {
                        ShowActionFeedback("❌ Main Action already spent! Cannot Dash.");
                        return;
                    }
                    if (playerHasDashedThisTurn)
                    {
                        ShowActionFeedback("❌ Dash has already been used this turn!");
                        return;
                    }
                    TryPlayerDash();
                    break;
                case 5: // Dodge
                    if (!playerHasAction)
                    {
                        ShowActionFeedback("❌ Main Action already spent! Cannot Dodge.");
                        return;
                    }
                    TryPlayerDodge();
                    break;
                case 6: // Disengage
                    if (!playerHasAction)
                    {
                        ShowActionFeedback("❌ Main Action already spent! Cannot Disengage.");
                        return;
                    }
                    TryPlayerDisengage();
                    break;
                case 7: // End Turn
                    EndPlayerTurn();
                    break;
            }
        }

        private void HandlePlayerTurnCombatMovement()
        {
            // Keep mouse look active so 3rd-person camera behaves identically in combat
            HandleCameraLook();

            float horizontal = AvantrisInput.GetAxis("Horizontal");
            float vertical = AvantrisInput.GetAxis("Vertical");

            Vector3 camFwd = (cameraPivot != null) ? cameraPivot.forward : transform.forward;
            Vector3 camRight = (cameraPivot != null) ? cameraPivot.right : transform.right;
            camFwd.y = 0;
            camRight.y = 0;
            camFwd.Normalize();
            camRight.Normalize();

            Vector3 moveDirection = camFwd * vertical + camRight * horizontal;

            if (moveDirection.magnitude > 0.05f)
            {
                float speed = AvantrisInput.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

                if (playerRemainingMovementDistance > 0.02f)
                {
                    Vector3 prevPos = transform.position;
                    Vector3 moveStep = moveDirection.normalized * speed * Time.deltaTime;

                    if (controller != null)
                    {
                        controller.Move(moveStep);
                    }
                    else
                    {
                        transform.position += moveStep;
                    }

                    // Deduct horizontal distance traveled
                    Vector3 delta = transform.position - prevPos;
                    delta.y = 0;
                    float distMoved = delta.magnitude;
                    if (distMoved == 0f) distMoved = moveStep.magnitude;

                    playerRemainingMovementDistance = Mathf.Max(0f, playerRemainingMovementDistance - distMoved);
                    playerRemainingMovement = Mathf.CeilToInt(playerRemainingMovementDistance / 1.5f);

                    // Face move direction smoothly
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(moveDirection.normalized), Time.deltaTime * 12f);

                    if (animator != null)
                    {
                        animator.SetFloat("Speed", speed > walkSpeed ? 1.0f : 0.5f);
                    }

                    // Dynamically sync grid position in background
                    if (combatSystem != null && playerCombatState != null)
                    {
                        playerCombatState.gridPosition = combatSystem.WorldToGrid(transform.position);
                    }

                    // Opportunity attack trigger: moving away from monster while within reach
                    if (monsterTransform != null && !playerIsDisengaged && monsterHasReaction && monsterCombatState != null && monsterCombatState.currentHP > 0)
                    {
                        float prevDist = Vector3.Distance(prevPos, monsterTransform.position);
                        float currentDist = Vector3.Distance(transform.position, monsterTransform.position);
                        if (prevDist <= 2.5f && currentDist > 2.5f)
                        {
                            TriggerMonsterOpportunityAttack();
                        }
                    }
                }
                else
                {
                    // Out of base movement: check if Action can be used to Dash
                    if (playerHasAction && !playerHasDashedThisTurn)
                    {
                        playerHasAction = false;
                        playerHasDashedThisTurn = true;
                        playerRemainingMovementDistance += playerBaseMovementDistance;
                        playerRemainingMovement += playerBaseMovementPool;
                        Debug.Log($"⚡ [D&D Dash] Movement exceeded base speed! Action slot used to DASH (+{playerBaseMovementDistance:F1}m / {Mathf.RoundToInt(playerBaseMovementDistance * 3.28f)} ft)!");
                    }
                    else
                    {
                        if (animator != null) animator.SetFloat("Speed", 0f);
                    }
                }
            }
            else
            {
                if (animator != null) animator.SetFloat("Speed", 0f);
            }
        }

        private void TriggerMonsterOpportunityAttack()
        {
            monsterHasReaction = false;
            Debug.Log("⚔️ [Opportunity Attack] You provoke an Opportunity Attack by moving out of Chuckles' reach!");
            
            int roll;
            bool isCrit;
            RollModifiers rollMod = playerIsDodging ? RollModifiers.Disadvantage : RollModifiers.None;
            bool hit = combatSystem.PerformAttackRoll(monsterCombatState, playerCombatState, 3, rollMod, out roll, out isCrit);

            if (hit)
            {
                int diceCount = isCrit ? 2 : 1;
                int dmg = 0;
                for (int i = 0; i < diceCount; i++) dmg += UnityEngine.Random.Range(1, 7);
                dmg += 2;

                playerCombatState.currentHP = Mathf.Max(0, playerCombatState.currentHP - dmg);
                Debug.Log($"💥 {(isCrit ? "CRITICAL " : "")}HIT! Chuckles strikes you on Opportunity Attack for {dmg} damage! (HP: {playerCombatState.currentHP}/{playerCombatState.maxHP})");
                if (playerCombatState.currentHP <= 0)
                {
                    playerCombatState.isDying = true;
                    playerCombatState.deathSaveSuccesses = 0;
                    playerCombatState.deathSaveFailures = 0;
                    Debug.LogWarning($"💥 {playerCombatState.name} has dropped to 0 HP and is DYING!");
                }
            }
            else
            {
                Debug.Log("💨 MISS! You dodged the opportunity attack.");
            }
        }

        private void TryPlayerStrike()
        {
            if (!playerHasAction)
            {
                Debug.LogWarning("[Combat] No Action remaining this turn!");
                return;
            }

            float distToMonster = monsterTransform != null ? Vector3.Distance(transform.position, monsterTransform.position) : 999f;
            List<Vector3Int> reachCells = combatSystem != null ? combatSystem.CalculateAoE(AbilityAoEShape.Blast, playerCombatState.gridPosition, 2) : new List<Vector3Int>();
            bool monsterInReach = (distToMonster <= 2.5f) ||
                (combatSystem != null && monsterTransform != null && combatSystem.IsTargetIntersectingCells(monsterTransform.position, 0.75f, 2.0f, reachCells));

            if (!monsterInReach)
            {
                Debug.LogWarning($"[Combat] Target is too far for melee strike ({distToMonster:F1}m away)! Use WASD to move closer (Melee reach is 2.5m / 2 grid cells).");
                return;
            }

            playerHasAction = false;
            
            // Turn to face monster
            if (monsterTransform != null)
            {
                Vector3 directionToMonster = (monsterTransform.position - transform.position);
                directionToMonster.y = 0;
                if (directionToMonster.magnitude > 0.05f)
                {
                    transform.rotation = Quaternion.LookRotation(directionToMonster.normalized);
                }
            }

            // Play strike animation
            if (animator != null)
            {
                animator.SetTrigger("ThrowTrigger");
            }

            // Set brief visual follow-through
            currentCombatStep = CombatStep.Striking;
            combatTimer = 0.35f;

            // Attack roll calculation in 3D: D&D 5e AC Check with timing-modulated Critical Hit Chance
            int roll = 0;
            bool isCrit = false;
            int strMod = Mathf.FloorToInt((playerCombatState.stats.strength - 10) / 2f);
            int bonus = strMod;
            bool hit = combatSystem != null 
                ? combatSystem.PerformAttackRoll(playerCombatState, monsterCombatState, bonus, RollModifiers.None, out roll, out isCrit)
                : ((roll = UnityEngine.Random.Range(1, 21)) + bonus >= (monsterCombatState != null && monsterCombatState.stats != null ? monsterCombatState.stats.armorClass : 14));

            int targetAC = (monsterCombatState != null && monsterCombatState.stats != null) ? monsterCombatState.stats.armorClass : 14;

            if (hit)
            {
                // Modulate Critical Hit based on Spacebar timing precision:
                if (currentQteResult == QteResult.Perfect)
                {
                    // Exact frame contact: Guaranteed Critical Hit!
                    isCrit = true;
                    Debug.Log($"🎯 PERFECT TIMING! Slashing strike is a guaranteed Critical Hit! (Roll: {roll} + {bonus} vs AC {targetAC})");
                }
                else if (currentQteResult == QteResult.NormalSuccess)
                {
                    // Good timing: Crit chance boosted to 35%
                    isCrit = isCrit || (roll >= 14) || (UnityEngine.Random.value <= 0.35f);
                    Debug.Log($"⚔️ SOLID TIMING! Attack landed with boosted critical chance (Crit: {isCrit}, Roll: {roll} + {bonus} vs AC {targetAC}).");
                }
                else // QteResult.Fail or mistimed
                {
                    // Mistimed timing: Crit chance reduced to natural 20 only
                    isCrit = (roll == 20);
                    Debug.LogWarning($"⚠️ MISTIMED TIMING! Attack landed on AC, but critical chance was reduced (Crit: {isCrit}, Roll: {roll} + {bonus} vs AC {targetAC}).");
                }

                // 1d8 weapon damage (double dice count if critical hit)
                int diceCount = isCrit ? 2 : 1;
                int dmg = 0;
                for (int i = 0; i < diceCount; i++) dmg += UnityEngine.Random.Range(1, 9);
                dmg += bonus;

                // Apply speed / decay multiplier
                dmg = Mathf.Max(1, Mathf.RoundToInt(dmg * qteDecayMultiplier * qteSpeedBonusMultiplier));

                monsterCombatState.currentHP = Mathf.Max(0, monsterCombatState.currentHP - dmg);
                string critLabel = isCrit ? "💥 CRITICAL HIT!" : "⚔️ HIT!";
                ShowActionFeedback($"{critLabel} Dealt {dmg} DMG to {monsterCombatState.name}!");
                Debug.Log($"[Strike] {(isCrit ? "CRITICAL HIT! " : "")}Dealt {dmg} damage to {monsterCombatState.name}! (HP: {monsterCombatState.currentHP}/{monsterCombatState.maxHP})");
                
                if (monsterCombatState.currentHP <= 0)
                {
                    ResolveCombatVictory();
                }
            }
            else
            {
                ShowActionFeedback($"💨 MISS! Attack roll ({roll + bonus}) failed to beat AC {targetAC}.");
                Debug.Log($"[Strike] MISS! Attack roll {roll + bonus} did not beat AC {targetAC}. {monsterCombatState.name} dodged.");
            }
        }

        private void TryPlayerCastSpell()
        {
            if (!playerHasAction)
            {
                Debug.LogWarning("[Combat] No Action remaining this turn!");
                return;
            }

            playerHasAction = false;
            if (animator != null) animator.SetTrigger("ThrowTrigger"); // play casting animation

            // Spell Range & Partial Cell Overlap Check:
            int dist = Mathf.Max(
                Mathf.Abs(playerCombatState.gridPosition.x - monsterCombatState.gridPosition.x),
                Mathf.Max(
                    Mathf.Abs(playerCombatState.gridPosition.y - monsterCombatState.gridPosition.y),
                    Mathf.Abs(playerCombatState.gridPosition.z - monsterCombatState.gridPosition.z)
                )
            );

            bool monsterInSpellArea = (dist <= 6) ||
                (combatSystem != null && monsterTransform != null && combatSystem.IsTargetIntersectingCells(monsterTransform.position, 0.75f, 2.0f, highlightedCells));

            if (monsterInSpellArea)
            {
                // Check 3D Line of Sight
                if (!combatSystem.HasLineOfSight(playerCombatState.gridPosition, monsterCombatState.gridPosition))
                {
                    Debug.LogWarning("[Spell] No Line of Sight! Obstacles block the path to the monster.");
                    return;
                }

                // Apply QTE modifiers to spell save DC (Standard DC is 13)
                int saveDC = 13;
                if (currentQteResult == QteResult.Perfect)
                {
                    saveDC = 16;
                    Debug.Log("[QTE Spell Boost] Perfect Rune glyph trace! Spell Save DC increased to 16!");
                }
                else if (currentQteResult == QteResult.NormalSuccess)
                {
                    saveDC = 14;
                    Debug.Log("[QTE Spell Boost] Success drawing glyph! Spell Save DC increased to 14.");
                }
                else if (currentQteResult == QteResult.Fail)
                {
                    saveDC = 11;
                    Debug.Log("[QTE Spell Penalty] Failed drawing glyph! Spell Save DC reduced to 11.");
                }

                int saveRoll;
                bool saved = combatSystem.PerformSavingThrow(monsterCombatState, SavingThrowType.Dexterity, saveDC, RollModifiers.None, out saveRoll);
                
                // Base damage 3d6
                int damage = UnityEngine.Random.Range(1, 7) + UnityEngine.Random.Range(1, 7) + UnityEngine.Random.Range(1, 7);
                
                // Perfect QTE adds +1d6 extra flame damage
                if (currentQteResult == QteResult.Perfect)
                {
                    int extraDmg = UnityEngine.Random.Range(1, 7);
                    damage += extraDmg;
                    Debug.Log($"🔥 [Rune Fire] Perfect casting adds {extraDmg} extra fire damage!");
                }

                if (saved)
                {
                    damage = Mathf.FloorToInt(damage / 2f);
                    Debug.Log($"[Spell] Chuckles succeeded Dexterity save (rolled {saveRoll})! Takes half damage: {damage}");
                }
                else
                {
                    Debug.Log($"[Spell] Chuckles failed save! Takes full damage: {damage}");
                }

                // Apply QTE decay factor (less reward for hesitating) and speed bonus multiplier
                damage = Mathf.Max(1, Mathf.RoundToInt(damage * qteDecayMultiplier * qteSpeedBonusMultiplier));

                monsterCombatState.currentHP = Mathf.Max(0, monsterCombatState.currentHP - damage);

                if (monsterCombatState.currentHP <= 0)
                {
                    ResolveCombatVictory();
                }
            }
            else
            {
                Debug.LogWarning("[Spell] Spell went wide! Target out of range.");
            }
        }

        private void TryPlayerDash()
        {
            if (!playerHasAction)
            {
                Debug.LogWarning("[Combat] No Action remaining to Dash!");
                return;
            }
            if (playerHasDashedThisTurn)
            {
                Debug.LogWarning("[Combat] Already used Dash this turn!");
                return;
            }
            playerHasAction = false;
            playerHasDashedThisTurn = true;
            playerRemainingMovement += playerBaseMovementPool;
            playerRemainingMovementDistance += playerBaseMovementDistance;
            Debug.Log($"⚡ [Action] Cast Dash! Added {playerBaseMovementDistance:F1}m ({Mathf.RoundToInt(playerBaseMovementDistance * 3.28f)} ft) to your movement allowance.");
        }

        private void TryPlayerInteract()
        {
            if (!playerHasFreeInteract)
            {
                Debug.LogWarning("[Combat] Already used object interaction this turn.");
                return;
            }
            playerHasFreeInteract = false;
            Debug.Log("[Action] Interacted with local surroundings.");
        }

        private void TryPlayerDodge()
        {
            if (!playerHasAction)
            {
                Debug.LogWarning("[Combat] No Action remaining to Dodge!");
                return;
            }
            playerHasAction = false;
            playerIsDodging = true;
            Debug.Log("🛡️ DODGE! You take a defensive stance. Attacks against you have disadvantage.");
        }

        private void TryPlayerDisengage()
        {
            if (!playerHasAction)
            {
                Debug.LogWarning("[Combat] No Action remaining to Disengage!");
                return;
            }
            playerHasAction = false;
            playerIsDisengaged = true;
            Debug.Log("💨 DISENGAGE! Your movement won't provoke opportunity attacks this turn.");
        }

        private bool isMonsterActionTaken = false;
        private float monsterTurnMovementRemaining = 4.0f;

        private void EndPlayerTurn()
        {
            isMonsterActionTaken = false;
            monsterTurnMovementRemaining = 4.0f;
            combatSystem.NextTurn();
        }

        private void ExecuteMonsterTurnAI()
        {
            if (monsterTransform == null) return;
            if (activeQteType != QteType.None || isQteInPrepPhase || isQteResolutionPending) return;

            if (isMonsterActionTaken)
            {
                isMonsterActionTaken = false;
                combatSystem.NextTurn();
                ResetPlayerTurnPools();
                return;
            }

            float dist = Vector3.Distance(monsterTransform.position, transform.position);

            if (dist > 2.5f && monsterTurnMovementRemaining > 0.05f)
            {
                Vector3 toPlayer = (transform.position - monsterTransform.position);
                toPlayer.y = 0;
                float moveDist = Mathf.Min(monsterTurnMovementRemaining, 3.5f * Time.deltaTime * 3f);
                Vector3 step = toPlayer.normalized * moveDist;
                monsterTransform.position += step;
                monsterTurnMovementRemaining -= moveDist;

                if (toPlayer.magnitude > 0.1f)
                {
                    monsterTransform.rotation = Quaternion.Slerp(monsterTransform.rotation, Quaternion.LookRotation(toPlayer.normalized), Time.deltaTime * 8f);
                }

                if (combatSystem != null) monsterCombatState.gridPosition = combatSystem.WorldToGrid(monsterTransform.position);
                dist = Vector3.Distance(monsterTransform.position, transform.position);
            }

            if (dist <= 2.5f)
            {
                Vector3 toPlayer = (transform.position - monsterTransform.position);
                toPlayer.y = 0;
                if (toPlayer.magnitude > 0.05f) monsterTransform.rotation = Quaternion.LookRotation(toPlayer.normalized);

                isMonsterActionTaken = true;
                StartMonsterClawDefensiveQte();
            }
            else if (monsterTurnMovementRemaining <= 0.05f)
            {
                Debug.Log($"[Monster AI] {monsterCombatState.name} moved closer ({dist:F1}m). Ending monster turn.");
                isMonsterActionTaken = false;
                combatSystem.NextTurn();
                ResetPlayerTurnPools();
            }
        }

        private void ResolveCombatVictory()
        {
            CleanupPhysicalWeapon();
            isGridCombatActive = false;
            isCombatIntroActive = false;
            isQteInPrepPhase = false;
            SetControlsEnabled(true);
            Cursor.lockState = CursorLockMode.Locked; // Restore standard locked cursor
            Cursor.visible = false;
            Debug.Log($"🏆 VICTORY! {monsterCombatState.name} has been defeated on the 3D grid!");
            
            var playerRend = GetComponent<MeshRenderer>();
            if (playerRend != null)
            {
                playerRend.enabled = true; // Restore free-roam visual
            }

            if (activeMonsterEncounter != null)
            {
                activeMonsterEncounter.gameObject.SetActive(false); // Disable defeated monster
            }
        }
 
        private void ResolveCombatDefeat()
        {
            isGridCombatActive = false;
            isCombatIntroActive = false;
            isQteInPrepPhase = false;
            SetControlsEnabled(true);
            Cursor.lockState = CursorLockMode.Locked; // Restore standard locked cursor
            Cursor.visible = false;
            Debug.LogWarning("💀 DEFEAT! You have fallen in 3D combat.");
            
            var playerRend = GetComponent<MeshRenderer>();
            if (playerRend != null)
            {
                playerRend.enabled = true; // Restore free-roam visual
            }

            // Teleport player back to the beginning starting zone
            ZoneManager zm = FindObjectOfType<ZoneManager>();
            if (zm != null)
            {
                zm.SwitchZone(zm.startingZoneId);
            }
        }

        private string GetMonsterVisualCondition(CharacterCombatState monster)
        {
            if (monster == null || monster.maxHP <= 0) return "Unknown";
            float pct = (float)monster.currentHP / monster.maxHP;

            if (pct >= 0.85f)
            {
                return "<color=#55FF66>Healthy & Vigilant</color>";
            }
            else if (pct >= 0.60f)
            {
                return "<color=#FFEE44>Lightly Wounded & Agitated</color>";
            }
            else if (pct >= 0.35f)
            {
                return "<color=#FF9933>Battered & Panting</color>";
            }
            else if (pct >= 0.15f)
            {
                return "<color=#FF4444>Bleeding & Heavily Injured</color>";
            }
            else
            {
                return "<color=#FF0055><b>💀 Limping & Near Death</b></color>";
            }
        }

        // =========================================================================
        // 10. ON-GUI HUD (FINAL FANTASY STYLE OVERLAY)
        // =========================================================================
        
        void OnGUI()
        {
            // If in free-roam mode, draw quick toast when grid is toggled via [G]
            if (!isGridCombatActive)
            {
                if (combatActionToastTimer > 0f)
                {
                    float tw = 380f;
                    float th = 34f;
                    float tx = (Screen.width - tw) / 2f;
                    float ty = 20f;
                    GUI.color = new Color(0.06f, 0.08f, 0.12f, 0.95f);
                    GUI.DrawTexture(new Rect(tx, ty, tw, th), Texture2D.whiteTexture);
                    GUI.color = new Color(0.25f, 0.80f, 1.0f, 0.95f);
                    GUI.DrawTexture(new Rect(tx, ty + th - 2.5f, tw, 2.5f), Texture2D.whiteTexture);
                    GUI.color = Color.white;
                    GUIStyle toastStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, richText = true, fontSize = 12, fontStyle = FontStyle.Bold };
                    GUI.Label(new Rect(tx, ty, tw, th), combatActionToastMessage, toastStyle);
                }
                return;
            }

            // 1. Draw Combat Intro overlay if active
            if (isCombatIntroActive)
            {
                DrawCombatIntroOverlay();
                return;
            }

            // 2. Draw QTE overlay if active
            if (activeQteType != QteType.None)
            {
                DrawActiveQteInterface();
                return; // Exclusively render QTE interface during active reflex events, prevent bottom panel overlap!
            }

            // 3. Draw Target Aiming overlay if active
            if (isAimingAttack)
            {
                DrawAimingOverlayInterface();
                return; // Exclusively render Target Aiming modal, never overlapping with bottom action bar!
            }

            // Display RPG combat stats panel at the bottom center of the screen
            float screenWidth = Screen.width;
            float screenHeight = Screen.height;
            float panelWidth = Mathf.Min(880f, screenWidth - 16f);
            float panelHeight = 270f;
            float startX = (screenWidth - panelWidth) / 2f;
            float startY = Mathf.Max(6f, screenHeight - panelHeight - 12f);

            // 1. Dark semi-transparent panel background with deep charcoal blue gradient
            GUI.color = new Color(0.05f, 0.07f, 0.11f, 0.96f);
            GUI.DrawTexture(new Rect(startX, startY, panelWidth, panelHeight), Texture2D.whiteTexture);

            // 2. High-contrast metallic outer border
            GUI.color = new Color(0.35f, 0.45f, 0.60f, 0.95f);
            GUI.DrawTexture(new Rect(startX, startY, panelWidth, 2f), Texture2D.whiteTexture); // top
            GUI.DrawTexture(new Rect(startX, startY + panelHeight - 2f, panelWidth, 2f), Texture2D.whiteTexture); // bottom
            GUI.DrawTexture(new Rect(startX, startY, 2f, panelHeight), Texture2D.whiteTexture); // left
            GUI.DrawTexture(new Rect(startX + panelWidth - 2f, startY, 2f, panelHeight), Texture2D.whiteTexture); // right
            GUI.color = Color.white;

            // Header title row
            GUIStyle headerStyle = new GUIStyle(GUI.skin.label) { richText = true, fontSize = 12, fontStyle = FontStyle.Bold };
            GUI.Label(new Rect(startX + 14f, startY + 5f, 500f, 22f), "🛡️ <color=#f8fafc><b>LEGENDS OF AVANTRIS</b></color> <color=#94a3b8>| D&D 5e Tactical Combat System</color>", headerStyle);

            bool isGridActive = (currentGridMode == GridVisibilityMode.All || isWorldGridToggled);
            string gridBtnText = isGridActive ? "🌐 Grid: <color=#4ade80><b>ON</b></color> [G]" : "🌐 Grid: <color=#94a3b8>OFF</color> [G]";
            GUIStyle gridBtnStyle = new GUIStyle(GUI.skin.button) { richText = true, fontSize = 11 };
            if (GUI.Button(new Rect(startX + panelWidth - 175f, startY + 4f, 160f, 22f), gridBtnText, gridBtnStyle))
            {
                isWorldGridToggled = !isWorldGridToggled;
                currentGridMode = isWorldGridToggled ? GridVisibilityMode.All : GridVisibilityMode.None;
            }

            // Distance calculation to monster
            float distToMonster = monsterTransform != null ? Vector3.Distance(transform.position, monsterTransform.position) : 999f;
            bool isMeleeReach = distToMonster <= 2.5f;
            var activeUnit = combatSystem != null ? combatSystem.GetActiveCombatant() : null;

            // 3. DYNAMIC "WHAT TO DO NEXT" GUIDANCE BANNER
            float bannerX = startX + 12f;
            float bannerY = startY + 28f;
            float bannerW = panelWidth - 24f;
            float bannerH = 44f;

            Color bannerBg;
            Color bannerBorder;
            string bannerText = "";

            if (combatActionToastTimer > 0f)
            {
                // Immediate feedback alert
                bannerBg = new Color(0.28f, 0.06f, 0.08f, 0.98f);
                bannerBorder = new Color(1.0f, 0.30f, 0.30f, 1.0f);
                bannerText = combatActionToastMessage;
            }
            else if (activeUnit == null || !activeUnit.isPlayerControlled)
            {
                // Enemy Turn
                bannerBg = new Color(0.24f, 0.05f, 0.06f, 0.98f);
                bannerBorder = new Color(0.95f, 0.35f, 0.35f, 1.0f);
                string enemyName = activeUnit != null ? activeUnit.name : "Enemy";
                bannerText = $"⚔️ <color=#f87171><b>ENEMY TURN:</b></color> {enemyName} is preparing an attack! Stay alert to defend with <b>[Space]</b> when timing begins!";
            }
            else if (playerCombatState != null && playerCombatState.isDying)
            {
                bannerBg = new Color(0.32f, 0.04f, 0.04f, 0.98f);
                bannerBorder = new Color(1.0f, 0.25f, 0.25f, 1.0f);
                bannerText = "💀 <color=#f87171><b>CRITICAL: YOU ARE UNCONSCIOUS & DYING!</b></color> Press <b>[Space]</b> to roll a Death Saving Throw!";
            }
            else if (playerCombatState != null && playerCombatState.isStable)
            {
                bannerBg = new Color(0.22f, 0.17f, 0.04f, 0.98f);
                bannerBorder = new Color(1.0f, 0.80f, 0.25f, 1.0f);
                bannerText = "💤 <color=#fbbf24><b>STABILIZED:</b></color> You are stable but unconscious. Press <b>[Space]</b> to pass turn.";
            }
            else if (playerHasAction)
            {
                if (isMeleeReach)
                {
                    bannerBg = new Color(0.04f, 0.20f, 0.09f, 0.98f);
                    bannerBorder = new Color(0.25f, 0.92f, 0.45f, 1.0f);
                    bannerText = $"⚔️ <color=#4ade80><b>READY TO STRIKE:</b></color> Target in Melee Reach ({distToMonster:F1}m)! Press <b>[1] Strike</b> or <b>[2] Spell</b>. <b>[4] Taunt</b> is ready as Bonus Action!";
                }
                else if (playerRemainingMovementDistance > 0.5f)
                {
                    bannerBg = new Color(0.04f, 0.16f, 0.24f, 0.98f);
                    bannerBorder = new Color(0.18f, 0.82f, 1.0f, 1.0f);
                    bannerText = $"🏃 <color=#38bdf8><b>MOVE CLOSER:</b></color> Target is {distToMonster:F1}m away (Reach: 2.5m). Walk closer with <b>WASD</b> ({playerRemainingMovementDistance:F1}m left) to Strike, or cast <b>[2] Spell</b> from distance!";
                }
                else
                {
                    bannerBg = new Color(0.18f, 0.09f, 0.24f, 0.98f);
                    bannerBorder = new Color(0.82f, 0.50f, 1.0f, 1.0f);
                    bannerText = $"🔮 <color=#c084fc><b>OUT OF MOVEMENT:</b></color> Cast <b>[2] Spell</b> from range (Range 6), press <b>[5] Dash</b> to spend Action for +{playerBaseMovementDistance:F1}m movement, or <b>[Space] End Turn</b>.";
                }
            }
            else if (playerHasBonusAction)
            {
                bannerBg = new Color(0.20f, 0.07f, 0.25f, 0.98f);
                bannerBorder = new Color(0.90f, 0.42f, 1.0f, 1.0f);
                bannerText = $"✨ <color=#e879f9><b>BONUS ACTION READY:</b></color> Main Action used! Press <b>[4] Taunt</b>, maneuver with <b>WASD</b> ({playerRemainingMovementDistance:F1}m remaining), or press <b>[Space] End Turn</b>.";
            }
            else if (playerRemainingMovementDistance > 1.0f)
            {
                bannerBg = new Color(0.09f, 0.14f, 0.20f, 0.98f);
                bannerBorder = new Color(0.45f, 0.68f, 0.95f, 1.0f);
                bannerText = $"👟 <color=#93c5fd><b>REPOSITION:</b></color> Actions used. You have {playerRemainingMovementDistance:F1}m movement left to position safely with <b>WASD</b>. Press <b>[Space] End Turn</b> when finished.";
            }
            else
            {
                bannerBg = new Color(0.04f, 0.20f, 0.09f, 0.98f);
                bannerBorder = new Color(0.25f, 0.92f, 0.45f, 1.0f);
                bannerText = "✅ <color=#34d399><b>TURN COMPLETE:</b></color> All actions and movement used. Press <b>[Space]</b> or click <b>[Space] End Turn</b> to proceed!";
            }

            // Draw Guidance Banner background & border
            GUI.color = bannerBg;
            GUI.DrawTexture(new Rect(bannerX, bannerY, bannerW, bannerH), Texture2D.whiteTexture);
            GUI.color = bannerBorder;
            GUI.DrawTexture(new Rect(bannerX, bannerY, bannerW, 2f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(bannerX, bannerY + bannerH - 2f, bannerW, 2f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(bannerX, bannerY, 2f, bannerH), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(bannerX + bannerW - 2f, bannerY, 2f, bannerH), Texture2D.whiteTexture);
            GUI.color = Color.white;

            GUIStyle bannerStyle = new GUIStyle(GUI.skin.label) { richText = true, fontSize = 13, alignment = TextAnchor.MiddleLeft };
            GUI.Label(new Rect(bannerX + 12f, bannerY + 2f, bannerW - 24f, bannerH - 4f), bannerText, bannerStyle);

            // 4. HERO & OPPONENT STATS + ACTION ECONOMY PILLS
            float statsY = startY + 78f;

            // Left: Player stats
            float maxDist = playerBaseMovementDistance * (playerHasDashedThisTurn ? 2 : 1);
            int ftRemaining = Mathf.RoundToInt(playerRemainingMovementDistance * 3.28f);
            string dashTag = playerHasDashedThisTurn ? " <color=#38bdf8>[DASHED]</color>" : "";

            GUI.Label(new Rect(startX + 14f, statsY, 410f, 22f), $"❤️ <b>Hero:</b> {playerCombatState.name} | HP: <b>{playerCombatState.currentHP}/{playerCombatState.maxHP}</b> | AC: <b>{playerCombatState.armorClass}</b>", headerStyle);

            // Movement gauge bar
            float moveBarX = startX + 14f;
            float moveBarY = statsY + 23f;
            float moveBarW = 180f;
            float moveBarH = 13f;
            float moveRatio = maxDist > 0f ? Mathf.Clamp01(playerRemainingMovementDistance / maxDist) : 0f;

            GUI.color = new Color(0.12f, 0.16f, 0.22f, 0.9f);
            GUI.DrawTexture(new Rect(moveBarX, moveBarY, moveBarW, moveBarH), Texture2D.whiteTexture);
            GUI.color = moveRatio > 0.3f ? new Color(0.18f, 0.82f, 0.95f, 0.95f) : new Color(0.95f, 0.65f, 0.15f, 0.95f);
            GUI.DrawTexture(new Rect(moveBarX + 1f, moveBarY + 1f, (moveBarW - 2f) * moveRatio, moveBarH - 2f), Texture2D.whiteTexture);
            GUI.color = Color.white;

            GUI.Label(new Rect(moveBarX + moveBarW + 8f, moveBarY - 3f, 215f, 20f), $"🏃 {playerRemainingMovementDistance:F1}/{maxDist:F1}m ({ftRemaining}ft){dashTag}", headerStyle);

            // Action Economy Badges (Pills)
            float pillY = statsY + 41f;
            void DrawEconomyPill(Rect r, string label, bool isAvailable, Color activeCol)
            {
                Color bg = isAvailable ? new Color(activeCol.r * 0.25f, activeCol.g * 0.25f, activeCol.b * 0.25f, 0.92f) : new Color(0.14f, 0.08f, 0.08f, 0.88f);
                Color border = isAvailable ? activeCol : new Color(0.65f, 0.25f, 0.25f, 0.75f);
                GUI.color = bg;
                GUI.DrawTexture(r, Texture2D.whiteTexture);
                GUI.color = border;
                GUI.DrawTexture(new Rect(r.x, r.y, r.width, 1.5f), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(r.x, r.y + r.height - 1.5f, r.width, 1.5f), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(r.x, r.y, 1.5f, r.height), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(r.x + r.width - 1.5f, r.y, 1.5f, r.height), Texture2D.whiteTexture);
                GUI.color = Color.white;

                string badgeText = isAvailable ? $"<color=#{ColorUtility.ToHtmlStringRGB(activeCol)}><b>{label}: READY</b></color>" : $"<color=#f87171><b>{label}: USED</b></color>";
                GUIStyle pillStyle = new GUIStyle(GUI.skin.label) { richText = true, fontSize = 11, alignment = TextAnchor.MiddleCenter };
                GUI.Label(r, badgeText, pillStyle);
            }

            DrawEconomyPill(new Rect(startX + 14f, pillY, 130f, 23f), "⚡ Action", playerHasAction, new Color(0.25f, 0.90f, 0.45f));
            DrawEconomyPill(new Rect(startX + 150f, pillY, 135f, 23f), "✨ Bonus Act", playerHasBonusAction, new Color(0.85f, 0.40f, 0.95f));
            DrawEconomyPill(new Rect(startX + 291f, pillY, 135f, 23f), "🛡️ Reaction", playerHasReaction, new Color(0.25f, 0.80f, 0.95f));

            // Right: Opponent stats
            float rightX = startX + 440f;
            GUI.Label(new Rect(rightX, statsY, 420f, 22f), $"🎯 <b>Target:</b> {monsterCombatState.name} | Distance: <b>{distToMonster:F1}m</b>", headerStyle);
            GUI.Label(new Rect(rightX, statsY + 21f, 420f, 22f), $"🩺 <b>State:</b> {GetMonsterVisualCondition(monsterCombatState)}", headerStyle);
            string reachStatus = isMeleeReach ? "<color=#4ade80>● In Melee Reach (2.5m)</color>" : $"<color=#fbbf24>○ Walk {distToMonster - 2.5f:F1}m closer for Melee</color>";
            GUI.Label(new Rect(rightX, statsY + 42f, 420f, 22f), $"🛡️ <b>AC:</b> {monsterCombatState.armorClass} | {reachStatus}", headerStyle);

            // 5. ACTION CARDS / DYING ACTIONS
            float cardY = startY + 156f;
            float cardH = 92f;

            if (activeUnit != null && activeUnit.isPlayerControlled)
            {
                if (activeUnit.isDying)
                {
                    if (GUI.Button(new Rect(startX + 14f, cardY + 20f, 380f, 44f), "💀 [Space] ROLL DEATH SAVING THROW (3 Succ = Stabilize, 3 Fail = Death)"))
                    {
                        int rolledDeathSave;
                        combatSystem.PerformDeathSavingThrow(activeUnit, out rolledDeathSave);
                        if (activeUnit.isDead) ResolveCombatDefeat();
                        else EndPlayerTurn();
                    }
                }
                else if (activeUnit.isStable)
                {
                    if (GUI.Button(new Rect(startX + 14f, cardY + 20f, 380f, 44f), "💤 [Space] PASS TURN (Stabilized)"))
                    {
                        EndPlayerTurn();
                    }
                }
                else
                {
                    // Helper to draw an unmistakable high-contrast action card
                    bool DrawActionCard(Rect r, int index, string hotkey, string name, string subBadge, bool isUsable, Color accentCol, bool isHighlight = false)
                    {
                        bool isHover = r.Contains(Event.current.mousePosition);
                        bool isSelected = (selectedActionButtonIndex == index);

                        Color bgCol;
                        Color borderCol;

                        if (!isUsable)
                        {
                            bgCol = new Color(0.08f, 0.09f, 0.12f, 0.88f);
                            borderCol = new Color(0.42f, 0.22f, 0.22f, 0.68f);
                        }
                        else if (isHighlight || isSelected)
                        {
                            bgCol = new Color(accentCol.r * 0.35f + 0.08f, accentCol.g * 0.35f + 0.08f, accentCol.b * 0.35f + 0.08f, 0.98f);
                            borderCol = isSelected ? Color.yellow : accentCol;
                        }
                        else
                        {
                            bgCol = new Color(accentCol.r * 0.18f + 0.05f, accentCol.g * 0.18f + 0.05f, accentCol.b * 0.18f + 0.05f, 0.94f);
                            borderCol = isHover ? Color.white : accentCol;
                        }

                        // Background
                        GUI.color = bgCol;
                        GUI.DrawTexture(r, Texture2D.whiteTexture);

                        // 4-side borders
                        float borderThickness = (isSelected || isHighlight) ? 2.5f : 1.8f;
                        GUI.color = borderCol;
                        GUI.DrawTexture(new Rect(r.x, r.y, r.width, borderThickness), Texture2D.whiteTexture);
                        GUI.DrawTexture(new Rect(r.x, r.y + r.height - borderThickness, r.width, borderThickness), Texture2D.whiteTexture);
                        GUI.DrawTexture(new Rect(r.x, r.y, borderThickness, r.height), Texture2D.whiteTexture);
                        GUI.DrawTexture(new Rect(r.x + r.width - borderThickness, r.y, borderThickness, r.height), Texture2D.whiteTexture);
                        GUI.color = Color.white;

                        // Content text
                        int calcTitleSize = (name.Length + hotkey.Length > 8) ? 11 : 12;
                        GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { richText = true, fontSize = calcTitleSize, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                        GUIStyle badgeStyle = new GUIStyle(GUI.skin.label) { richText = true, fontSize = 10, fontStyle = FontStyle.Normal, alignment = TextAnchor.MiddleCenter };

                        string titleText = isUsable ? $"<color=#ffffff><b>{hotkey}</b> {name}</color>" : $"<color=#64748b><s>{hotkey} {name}</s></color>";
                        GUI.Label(new Rect(r.x, r.y + 8f, r.width, 24f), titleText, titleStyle);
                        GUI.Label(new Rect(r.x, r.y + 36f, r.width, 48f), subBadge, badgeStyle);

                        // Transparent click target button
                        if (GUI.Button(r, "", GUIStyle.none))
                        {
                            selectedActionButtonIndex = index;
                            if (!isUsable)
                            {
                                ExecuteActionButtonByIndex(index); // Triggers appropriate toast feedback!
                                return false;
                            }
                            return true;
                        }
                        return false;
                    }

                    float gap = 6f;
                    float cardW = Mathf.Floor((panelWidth - 24f - (gap * 7f)) / 8f);
                    float curX = startX + 12f;

                    // 1. Strike
                    string strikeSub = !playerHasAction ? "<color=#ef4444>SPENT ❌\nAction Used</color>" :
                        (isMeleeReach ? "<color=#4ade80>READY ⚔️\nIn Reach</color>" : $"<color=#fbbf24>READY 🚶\n{distToMonster:F1}m Away</color>");
                    Color strikeCol = !playerHasAction ? Color.gray : (isMeleeReach ? new Color(0.25f, 0.85f, 0.40f) : new Color(0.95f, 0.65f, 0.20f));
                    if (DrawActionCard(new Rect(curX, cardY, cardW, cardH), 0, "[1]", "STRIKE", strikeSub, playerHasAction, strikeCol, playerHasAction && isMeleeReach))
                    {
                        EnterAimingMode("Strike");
                    }
                    curX += cardW + gap;

                    // 2. Spell
                    string spellSub = !playerHasAction ? "<color=#ef4444>SPENT ❌\nAction Used</color>" : "<color=#38bdf8>READY 🔮\nRange 6</color>";
                    if (DrawActionCard(new Rect(curX, cardY, cardW, cardH), 1, "[2]", "SPELL", spellSub, playerHasAction, new Color(0.15f, 0.75f, 0.95f), playerHasAction && !isMeleeReach))
                    {
                        EnterAimingMode("Spell");
                    }
                    curX += cardW + gap;

                    // 3. Buff
                    string buffSub = !playerHasAction ? "<color=#ef4444>SPENT ❌\nAction Used</color>" : "<color=#4ade80>READY 🛡️\nSelf Aura</color>";
                    if (DrawActionCard(new Rect(curX, cardY, cardW, cardH), 2, "[3]", "BUFF", buffSub, playerHasAction, new Color(0.20f, 0.85f, 0.50f)))
                    {
                        EnterAimingMode("Buff");
                    }
                    curX += cardW + gap;

                    // 4. Taunt (Bonus Action)
                    string tauntSub = !playerHasBonusAction ? "<color=#ef4444>SPENT ❌\nBonus Used</color>" : "<color=#c084fc>READY ✨\nBonus Action</color>";
                    if (DrawActionCard(new Rect(curX, cardY, cardW, cardH), 3, "[4]", "TAUNT", tauntSub, playerHasBonusAction, new Color(0.75f, 0.35f, 0.95f), !playerHasAction && playerHasBonusAction))
                    {
                        EnterAimingMode("Taunt");
                    }
                    curX += cardW + gap;

                    // 5. Dash
                    string dashSub = playerHasDashedThisTurn ? "<color=#ef4444>DASHED ❌\n1/Turn</color>" :
                        (!playerHasAction ? "<color=#ef4444>SPENT ❌\nAction Used</color>" : "<color=#fde047>READY 🏃\n+Move Speed</color>");
                    bool dashUsable = playerHasAction && !playerHasDashedThisTurn;
                    if (DrawActionCard(new Rect(curX, cardY, cardW, cardH), 4, "[5]", "DASH", dashSub, dashUsable, new Color(0.95f, 0.80f, 0.20f)))
                    {
                        TryPlayerDash();
                    }
                    curX += cardW + gap;

                    // 6. Dodge
                    string dodgeSub = playerIsDodging ? "<color=#2dd4bf>ACTIVE 💨\nDisadvantage</color>" :
                        (!playerHasAction ? "<color=#ef4444>SPENT ❌\nAction Used</color>" : "<color=#2dd4bf>READY 💨\nDisadvantage</color>");
                    if (DrawActionCard(new Rect(curX, cardY, cardW, cardH), 5, "[6]", "DODGE", dodgeSub, playerHasAction, new Color(0.18f, 0.80f, 0.75f)))
                    {
                        TryPlayerDodge();
                    }
                    curX += cardW + gap;

                    // 7. Disengage
                    string disSub = playerIsDisengaged ? "<color=#38bdf8>ACTIVE 👟\nNo Free Hits</color>" :
                        (!playerHasAction ? "<color=#ef4444>SPENT ❌\nAction Used</color>" : "<color=#38bdf8>READY 👟\nNo Free Hits</color>");
                    if (DrawActionCard(new Rect(curX, cardY, cardW, cardH), 6, "[7]", "DISENG", disSub, playerHasAction, new Color(0.25f, 0.65f, 0.95f)))
                    {
                        TryPlayerDisengage();
                    }
                    curX += cardW + gap;

                    // 8. End Turn
                    bool allSpent = !playerHasAction && !playerHasBonusAction;
                    string endSub = allSpent ? "<color=#34d399>👉 READY!\nPress Space</color>" :
                        (!playerHasAction ? "<color=#fbbf24>👉 PASS TURN\nPress Space</color>" : "<color=#94a3b8>PASS TURN\nPress Space</color>");
                    Color endCol = allSpent ? new Color(0.20f, 0.90f, 0.45f) : (playerHasAction ? new Color(0.40f, 0.50f, 0.65f) : new Color(0.95f, 0.75f, 0.25f));
                    if (DrawActionCard(new Rect(curX, cardY, cardW, cardH), 7, "[Space]", "END", endSub, true, endCol, allSpent))
                    {
                        EndPlayerTurn();
                    }
                }
            }
        }

        private void UpdateActiveQte()
        {
            if (activeQteType == QteType.None) return;

            // If in Preparation / Briefing Phase: DO NOT run timer or needles!
            if (isQteInPrepPhase)
            {
                // Can cancel offensive QTE prep with Escape or Backspace
                if (pendingQteAction != PendingActionType.MonsterClaw && (AvantrisInput.GetKeyDown(KeyCode.Escape) || AvantrisInput.GetKeyDown(KeyCode.Backspace)))
                {
                    CancelQtePrep();
                    return;
                }

                // Confirm start with Space, Return, or KeypadEnter
                if (AvantrisInput.GetKeyDown(KeyCode.Space) || AvantrisInput.GetKeyDown(KeyCode.Return) || AvantrisInput.GetKeyDown(KeyCode.KeypadEnter))
                {
                    ConfirmQtePrepStart();
                }
                return;
            }

            // 1. Check timer rules (PrecisionTiming, ActiveDefense, and PhysicalStrike manage custom timing)
            if (activeQteType != QteType.PrecisionTiming && activeQteType != QteType.ActiveDefense && activeQteType != QteType.PhysicalStrike)
            {
                qteTimer -= Time.deltaTime;
                if (qteTimer <= 0f)
                {
                    if (activeQteType == QteType.ButtonMash)
                    {
                        if (qteMashesCount >= 15) ResolveQte(QteResult.Perfect);
                        else if (qteMashesCount >= 8) ResolveQte(QteResult.NormalSuccess);
                        else ResolveQte(QteResult.Fail);
                    }
                    else if (pendingQteAction == PendingActionType.CastBuff)
                    {
                        // Check Rune Recognition selections on timeout
                        if (qteRuneSelected.Count >= qteRuneRequired.Length)
                        {
                            ResolveQte(QteResult.Perfect);
                        }
                        else if (qteRuneSelected.Count > 0)
                        {
                            qteSpeedBonusMultiplier = 0.5f; // half efficacy
                            Debug.Log($"⏳ [QTE Buff Timeout] Partially solved! ({qteRuneSelected.Count}/{qteRuneRequired.Length})");
                            ResolveQte(QteResult.NormalSuccess);
                        }
                        else
                        {
                            ResolveQte(QteResult.Fail);
                        }
                    }
                    else
                    {
                        ResolveQte(QteResult.Fail);
                    }
                    return;
                }
            }
            else
            {
                qteTimeSpent += Time.deltaTime;
                qteDecayMultiplier = Mathf.Max(0.3f, 1.0f - qteTimeSpent / 4.0f);
            }

            switch (activeQteType)
            {
                case QteType.PhysicalStrike:
                    {
                        UpdatePhysicalStrike();
                    }
                    break;

                case QteType.PrecisionTiming:
                    {
                        float speed = 2.0f * (1.0f + qteBounceCount * 0.4f);
                        timingBarValue += Time.deltaTime * speed * timingBarDirection;
                        if (timingBarValue >= 1f) { timingBarValue = 1f; timingBarDirection = -1f; qteBounceCount++; }
                        else if (timingBarValue <= 0f) { timingBarValue = 0f; timingBarDirection = 1f; qteBounceCount++; }

                        // Press Space to check timing
                        if (AvantrisInput.GetKeyDown(KeyCode.Space))
                        {
                            EvaluateTimingCheck(timingBarValue);
                        }
                    }
                    break;

                case QteType.ActiveDefense:
                    {
                        float speedDef = 1.5f * (1.0f + qteBounceCount * 0.4f);
                        timingBarValue += Time.deltaTime * speedDef * timingBarDirection;
                        if (timingBarValue >= 1f) { timingBarValue = 1f; timingBarDirection = -1f; qteBounceCount++; }
                        else if (timingBarValue <= 0f) { timingBarValue = 0f; timingBarDirection = 1f; qteBounceCount++; }

                        // Single Defense trigger: Space (or F / Shift as alternative keybinds)
                        // Timing dictates Parry vs Block vs Fail
                        if (AvantrisInput.GetKeyDown(KeyCode.Space) || AvantrisInput.GetKeyDown(KeyCode.F) || AvantrisInput.GetKeyDown(KeyCode.LeftShift))
                        {
                            EvaluateDefenseCheck(timingBarValue);
                        }
                    }
                    break;

                case QteType.RuneSequence:
                    {
                        if (pendingQteAction == PendingActionType.CastBuff)
                        {
                            // Rune Recognition choices are clicked via GUI.Buttons in DrawActiveQteInterface
                        }
                        else if (inComboPhase)
                        {
                            // Combo Phase checks (Tekken/Street Fighter inputs)
                            string inputString = AvantrisInput.GetInputString().ToUpper();
                            if (!string.IsNullOrEmpty(inputString))
                            {
                                char pressedChar = inputString[0];
                                char nextExpected = expectedCombo[currentComboInput.Length];
                                if (pressedChar == nextExpected)
                                {
                                    currentComboInput += pressedChar;
                                    Debug.Log($"[Combo Spell] Correct combo key: {currentComboInput}");
                                    if (currentComboInput == expectedCombo)
                                    {
                                        // Transition to Rhythm Beats phase
                                        inComboPhase = false;
                                        activeQteType = QteType.RhythmTempo;
                                        currentBeatIndex = 0;
                                        successfulBeatsCount = 0;
                                        beatScale = 2.0f;
                                        beatDirection = -1.0f; // shrinking
                                        qteDuration = 1.2f;
                                        qteTimer = qteDuration;
                                        Debug.Log("[Combo Spell] Combo Successful! Rhythmic casts activated! Press SPACE as the pulsing rings align!");
                                    }
                                }
                                else
                                {
                                    Debug.LogWarning($"[Combo Spell] Mistyped combo! Expected: {nextExpected}, Pressed: {pressedChar}. SPELL FIZZLE!");
                                    ResolveQte(QteResult.Fail);
                                }
                            }
                        }
                        else
                        {
                            // Randomized Pattern Matcher checks (QE / QER keys sequence)
                            string inputString = AvantrisInput.GetInputString().ToUpper();
                            if (!string.IsNullOrEmpty(inputString))
                            {
                                char pressedChar = inputString[0];
                                char nextExpected = qteTargetPattern[qtePatternProgress];
                                if (pressedChar == nextExpected)
                                {
                                    qtePatternProgress++;
                                    Debug.Log($"[Sequence Match] Correct key: {pressedChar} (Progress: {qtePatternProgress}/{qtePatternMaxKeys})");
                                    if (qtePatternProgress >= qtePatternMaxKeys)
                                    {
                                        // Successfully solved! Calculate accuracy based on errors count
                                        float accuracy = Mathf.Max(0.1f, 1.0f - qtePatternErrors * 0.15f);
                                        float speedBonus = Mathf.Max(1.0f, 1.0f + qteTimer * 0.25f) * accuracy;
                                        qteSpeedBonusMultiplier = speedBonus;
                                        
                                        if (pendingQteAction == PendingActionType.Taunt)
                                        {
                                            tauntAccuracyPct = accuracy;
                                        }

                                        Debug.Log($"[Sequence Match] Solved! Accuracy: {accuracy:P0}. Speed bonus: {speedBonus:F2}x!");
                                        ResolveQte(accuracy >= 0.85f ? QteResult.Perfect : (accuracy >= 0.4f ? QteResult.NormalSuccess : QteResult.Fail));
                                    }
                                }
                                else
                                {
                                    qtePatternErrors++;
                                    Debug.LogWarning($"[Sequence Match] Wrong key! Expected: {nextExpected}, Pressed: {pressedChar}. Error count: {qtePatternErrors}");
                                }
                            }
                        }
                    }
                    break;

                case QteType.RhythmTempo:
                    {
                        // Beat scale collapses or expands
                        beatScale += Time.deltaTime * 1.5f * beatDirection;

                        if (beatDirection < 0f && beatScale <= 0.5f)
                        {
                            Debug.LogWarning($"[Rhythm] Beat {currentBeatIndex + 1} missed (shrank too far)!");
                            NextRhythmBeat(false);
                        }
                        else if (beatDirection > 0f && beatScale >= 2.0f)
                        {
                            Debug.LogWarning($"[Rhythm] Beat {currentBeatIndex + 1} missed (expanded too far)!");
                            NextRhythmBeat(false);
                        }
                        else if (AvantrisInput.GetKeyDown(KeyCode.Space))
                        {
                            // Target bounds (Perfect: 0.9 to 1.1, Success: 0.8 to 1.2)
                            if (beatScale >= 0.9f && beatScale <= 1.1f)
                            {
                                Debug.Log($"[Rhythm] Beat {currentBeatIndex + 1} PERFECT HIT!");
                                NextRhythmBeat(true);
                            }
                            else if (beatScale >= 0.8f && beatScale <= 1.2f)
                            {
                                Debug.Log($"[Rhythm] Beat {currentBeatIndex + 1} SUCCESSFUL HIT!");
                                NextRhythmBeat(true);
                            }
                            else
                            {
                                Debug.LogWarning($"[Rhythm] Beat {currentBeatIndex + 1} BAD TIMING missed!");
                                NextRhythmBeat(false);
                            }
                        }
                    }
                    break;

                case QteType.ButtonMash:
                    {
                        // Time sweep for the taunt rhythm timeline
                        timingBarValue += Time.deltaTime * 0.66f;
                        if (timingBarValue >= 1.0f)
                        {
                            // Finished the timeline sweep, evaluate results
                            timingBarValue = 1.0f;
                            ResolveQte(EvaluateTauntAccuracy());
                            break;
                        }

                        // Listen to E and Q keys
                        if (AvantrisInput.GetKeyDown(KeyCode.E) || AvantrisInput.GetKeyDown(KeyCode.Q))
                        {
                            char pressedKey = AvantrisInput.GetKeyDown(KeyCode.E) ? 'E' : 'Q';
                            EvaluateTauntRhythmTap(pressedKey);
                        }
                    }
                    break;

                case QteType.RuneDrawing:
                    {
                        // Mouse-Gesture Tracing click evaluation
                        if (AvantrisInput.GetMouseButtonDown(0))
                        {
                            Vector2 targetPos = qteTracePoints[currentTraceIndex];
                            // Translate Unity Screen coordinates to GUI coordinates
                            Vector2 mouseGUI = new Vector2(AvantrisInput.GetMousePosition().x, Screen.height - AvantrisInput.GetMousePosition().y);
                            float dist = Vector2.Distance(mouseGUI, targetPos);
                            if (dist <= 48.0f) // Generous 48 pixel click radius
                            {
                                currentTraceIndex++;
                                Debug.Log($"🎯 [Rune Trace] Hit Point {currentTraceIndex - 1}! Distance: {dist:F2}");
                                if (currentTraceIndex >= 3)
                                {
                                    // Successfully completed! Calculate speed factor
                                    float speedFactor = Mathf.Max(0.5f, 1.5f - qteTimeSpent / qteDuration);
                                    qteSpeedBonusMultiplier = speedFactor;
                                    Debug.Log($"🎯 [Rune Trace] Glyphs connected! Accuracy multiplier: {speedFactor:F2}x!");
                                    ResolveQte(QteResult.Perfect);
                                }
                            }
                            else
                            {
                                Debug.LogWarning($"💥 [Rune Trace] Clicked outside target point {currentTraceIndex}! Distance: {dist:F2}");
                            }
                        }
                    }
                    break;

                case QteType.OsuTarget:
                    {
                        if (qteOsuCurrentNode < 3)
                        {
                            // Shrink the active node approach ring
                            qteOsuApproachScale[qteOsuCurrentNode] -= Time.deltaTime * 1.25f;

                            // If scale falls below 0.5f, it auto-misses and advances
                            if (qteOsuApproachScale[qteOsuCurrentNode] <= 0.5f)
                            {
                                Debug.LogWarning($"[Osu Target] Spot {qteOsuCurrentNode + 1} missed (shrank past threshold)!");
                                qteOsuCurrentNode++;
                                if (qteOsuCurrentNode >= 3)
                                {
                                    ResolveOsuQteResult();
                                }
                            }
                            else if (AvantrisInput.GetMouseButtonDown(0))
                            {
                                Vector2 targetPos = qteOsuNodes[qteOsuCurrentNode];
                                Vector2 mouseGUI = new Vector2(AvantrisInput.GetMousePosition().x, Screen.height - AvantrisInput.GetMousePosition().y);
                                float dist = Vector2.Distance(mouseGUI, targetPos);

                                if (dist <= 48.0f) // Generous 48 pixel click radius
                                {
                                    float timingDiff = Mathf.Abs(qteOsuApproachScale[qteOsuCurrentNode] - 1.0f);
                                    if (timingDiff <= 0.15f)
                                    {
                                        qteOsuSuccessHits++;
                                        qteOsuAccuracySum += 1.0f;
                                        Debug.Log($"🎯 [Osu Target] Spot {qteOsuCurrentNode + 1} PERFECT HIT! Timing diff: {timingDiff:F2}");
                                    }
                                    else if (timingDiff <= 0.35f)
                                    {
                                        qteOsuSuccessHits++;
                                        qteOsuAccuracySum += 0.5f;
                                        Debug.Log($"🎯 [Osu Target] Spot {qteOsuCurrentNode + 1} GOOD HIT! Timing diff: {timingDiff:F2}");
                                    }
                                    else
                                    {
                                        Debug.LogWarning($"[Osu Target] Spot {qteOsuCurrentNode + 1} BAD TIMING hit! Timing diff: {timingDiff:F2}");
                                    }

                                    qteOsuCurrentNode++;
                                    if (qteOsuCurrentNode >= 3)
                                    {
                                        ResolveOsuQteResult();
                                    }
                                }
                            }
                        }
                    }
                    break;
            }
        }

        private void EvaluateTimingCheck(float value)
        {
            if (value >= timingPerfectSpotMin && value <= timingPerfectSpotMax)
            {
                ResolveQte(QteResult.Perfect);
            }
            else if (value >= timingSweetSpotMin && value <= timingSweetSpotMax)
            {
                ResolveQte(QteResult.NormalSuccess);
            }
            else
            {
                ResolveQte(QteResult.Fail);
            }
        }

        private void EvaluateDefenseCheck(float value)
        {
            // Single defense input: Timing dictates Parry vs Block vs Fail
            if (value >= defensePerfectStart && value <= defensePerfectEnd)
            {
                // Perfectly timed -> Parry! (0 damage + counter-strike)
                ResolveQte(QteResult.Perfect);
            }
            else if (value >= defenseWindowStart && value <= defenseWindowEnd)
            {
                // Kind of timed -> Block! (50% damage reduction)
                ResolveQte(QteResult.NormalSuccess);
            }
            else
            {
                // Poorly timed -> Fail (Full damage taken + stagger)
                ResolveQte(QteResult.Fail);
            }
        }

        private void CheckSequenceInputs()
        {
            if (qteSequenceIndex >= qteTargetSequence.Length) return;

            char targetKey = qteTargetSequence[qteSequenceIndex];
            string inputString = AvantrisInput.GetInputString().ToUpper();
            if (!string.IsNullOrEmpty(inputString))
            {
                char pressedChar = inputString[0];
                if (pressedChar == targetKey)
                {
                    qteSequenceIndex++;
                    qteComboCurrent += pressedChar;
                    Debug.Log($"[QTE Sequence] Correct key! Progress: {qteComboCurrent}");

                    if (qteSequenceIndex >= qteTargetSequence.Length)
                    {
                        if (qteTimer >= qteDuration * 0.4f)
                        {
                            ResolveQte(QteResult.Perfect);
                        }
                        else
                        {
                            ResolveQte(QteResult.NormalSuccess);
                        }
                    }
                }
                else
                {
                    Debug.LogWarning($"[QTE Sequence] Wrong key! Pressed: {pressedChar}, Target: {targetKey}");
                    ResolveQte(QteResult.Fail);
                }
            }
        }

        private void CheckQteResolution()
        {
            if (!isQteResolutionPending) return;
            isQteResolutionPending = false;

            switch (pendingQteAction)
            {
                case PendingActionType.Strike:
                    ExecuteQteStrike();
                    break;
                case PendingActionType.CastSpell:
                    ExecuteQteCastSpell();
                    break;
                case PendingActionType.MonsterClaw:
                    ExecuteQteMonsterClaw();
                    break;
                case PendingActionType.CastBuff:
                    ExecuteQteCastBuff();
                    break;
                case PendingActionType.Taunt:
                    ExecuteQteTaunt();
                    break;
            }
            pendingQteAction = PendingActionType.None;
        }

        private void EnterQtePrepPhase(string title, string controlDevice, string instructions, string tip)
        {
            isQteInPrepPhase = true;
            qtePrepTitle = title;
            qtePrepControlDevice = controlDevice;
            qtePrepInstructions = instructions;
            qtePrepTip = tip;

            // Temporarily hide 3D world battle grid and voxel highlights during skill checks
            // to eliminate background clutter so the player can see everything clearly
            if (worldGridMeshObject != null) worldGridMeshObject.SetActive(false);
            for (int i = 0; i < highlightCellPool.Count; i++)
            {
                if (highlightCellPool[i] != null && highlightCellPool[i].rootObject != null && highlightCellPool[i].rootObject.activeSelf)
                {
                    highlightCellPool[i].rootObject.SetActive(false);
                }
            }

            // Keep cursor unlocked during preparation so player can click Start or settle in
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Debug.Log($"[QTE Briefing] {title} | Device: {controlDevice}. Waiting for player ready confirmation.");
        }

        private void ConfirmQtePrepStart()
        {
            isQteInPrepPhase = false;
            qteTimeSpent = 0f;
            if (activeQteType == QteType.PhysicalStrike)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                physicalStrikeSpacePressed = false;
                physicalStrikePressTime = -1f;
                physicalStrikeFeedback = "";
                physicalStrikeFeedbackColor = Color.white;
                physicalStrikeTimer = 0f;
                SpawnPhysicalWeapon();
                Debug.Log("[Physical Strike] Swing animation starting! Tap [SPACE] on impact.");
            }
            // For mouse-based QTEs, ensure cursor remains unlocked and visible
            else if (activeQteType == QteType.RuneDrawing || activeQteType == QteType.OsuTarget || (activeQteType == QteType.RuneSequence && pendingQteAction == PendingActionType.CastBuff))
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            Debug.Log($"[QTE] Player confirmed ready for {qtePrepTitle}! Active check starting.");
        }

        private void CancelQtePrep()
        {
            isQteInPrepPhase = false;
            activeQteType = QteType.None;
            CleanupPhysicalWeapon();
            if (pendingQteAction == PendingActionType.Taunt)
            {
                playerHasBonusAction = true;
                Debug.Log("[QTE] Canceled QTE preparation. Bonus Action refunded.");
            }
            else
            {
                playerHasAction = true;
                Debug.Log("[QTE] Canceled QTE preparation. Action refunded.");
            }
            pendingQteAction = PendingActionType.None;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void SpawnPhysicalWeapon()
        {
            CleanupPhysicalWeapon();

            // Root Pivot at player's right shoulder/hand
            physicalWeaponPivot = new GameObject("PhysicalWeaponPivot");
            Vector3 origin = transform.position + transform.right * 0.42f + Vector3.up * 1.05f;
            physicalWeaponPivot.transform.position = origin;
            physicalWeaponPivot.transform.rotation = transform.rotation;

            // Long rectangular blade (e.g. 1.5m length, 0.14m width, 0.06m thickness)
            physicalWeaponBlade = GameObject.CreatePrimitive(PrimitiveType.Cube);
            physicalWeaponBlade.name = "PhysicalWeaponBlade";
            Destroy(physicalWeaponBlade.GetComponent<Collider>());
            physicalWeaponBlade.transform.SetParent(physicalWeaponPivot.transform, false);
            physicalWeaponBlade.transform.localScale = new Vector3(0.14f, 1.5f, 0.06f);
            physicalWeaponBlade.transform.localPosition = new Vector3(0f, 0.75f, 0f);
            physicalWeaponBlade.transform.localRotation = Quaternion.identity;

            // Rectangular crossguard
            GameObject hilt = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hilt.name = "PhysicalWeaponHilt";
            Destroy(hilt.GetComponent<Collider>());
            hilt.transform.SetParent(physicalWeaponPivot.transform, false);
            hilt.transform.localScale = new Vector3(0.42f, 0.08f, 0.12f);
            hilt.transform.localPosition = new Vector3(0f, 0.04f, 0f);

            // Shaders and materials (Safe URP shaders, no magenta/purple)
            Material bladeMat = new Material(GetSafeShader());
            SetMaterialColorSafe(bladeMat, new Color(0.85f, 0.94f, 1.0f)); // sleek radiant silver/steel
            var bladeRend = physicalWeaponBlade.GetComponent<MeshRenderer>();
            if (bladeRend != null) bladeRend.material = bladeMat;

            Material hiltMat = new Material(GetSafeShader());
            SetMaterialColorSafe(hiltMat, new Color(0.85f, 0.68f, 0.22f)); // gilded bronze crossguard
            var hiltRend = hilt.GetComponent<MeshRenderer>();
            if (hiltRend != null) hiltRend.material = hiltMat;
        }

        private void CleanupPhysicalWeapon()
        {
            if (physicalWeaponPivot != null)
            {
                Destroy(physicalWeaponPivot);
                physicalWeaponPivot = null;
                physicalWeaponBlade = null;
            }
            if (physicalStrikeImpactVfx != null)
            {
                Destroy(physicalStrikeImpactVfx);
                physicalStrikeImpactVfx = null;
            }
        }

        private void OnDestroy()
        {
            CleanupPhysicalWeapon();
        }

        private void SpawnImpactEffect(bool isPerfect)
        {
            if (physicalStrikeImpactVfx != null) Destroy(physicalStrikeImpactVfx);
            if (monsterTransform == null) return;

            Vector3 impactPos = monsterTransform.position + Vector3.up * 1.0f;
            physicalStrikeImpactVfx = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(physicalStrikeImpactVfx.GetComponent<Collider>());
            physicalStrikeImpactVfx.transform.position = impactPos;
            physicalStrikeImpactVfx.transform.localScale = isPerfect ? Vector3.one * 0.9f : Vector3.one * 0.5f;

            Material mat = new Material(GetSafeShader());
            SetMaterialColorSafe(mat, isPerfect ? new Color(0.2f, 0.95f, 1f, 0.9f) : new Color(1f, 0.85f, 0.25f, 0.9f));
            var rend = physicalStrikeImpactVfx.GetComponent<MeshRenderer>();
            if (rend != null) rend.material = mat;
            Destroy(physicalStrikeImpactVfx, 0.35f);
        }

        private void UpdatePhysicalStrike()
        {
            if (physicalWeaponPivot == null)
            {
                SpawnPhysicalWeapon();
            }

            physicalStrikeTimer += Time.deltaTime;
            qteTimer = Mathf.Max(0f, physicalStrikeDuration - physicalStrikeTimer);
            float progress = Mathf.Clamp01(physicalStrikeTimer / physicalStrikeDuration);

            // Keep player facing monster
            if (monsterTransform != null)
            {
                Vector3 lookDir = monsterTransform.position - transform.position;
                lookDir.y = 0;
                if (lookDir.sqrMagnitude > 0.001f)
                {
                    transform.rotation = Quaternion.LookRotation(lookDir.normalized);
                }
            }

            // Real-time Spacebar timing detection
            if (!physicalStrikeSpacePressed && (AvantrisInput.GetKeyDown(KeyCode.Space) || AvantrisInput.GetMouseButtonDown(0)))
            {
                physicalStrikeSpacePressed = true;
                physicalStrikePressTime = physicalStrikeTimer;
                float timeDiff = Mathf.Abs(physicalStrikePressTime - physicalStrikeContactTime);

                // Exact frame or few frames around contact (0.52s):
                if (timeDiff <= 0.075f)
                {
                    currentQteResult = QteResult.Perfect;
                    physicalStrikeFeedback = "🎯 PERFECT IMPACT! GUARANTEED CRITICAL HIT!";
                    physicalStrikeFeedbackColor = new Color(0.2f, 0.95f, 1.0f);
                    SpawnImpactEffect(true);
                }
                else if (timeDiff <= 0.18f)
                {
                    currentQteResult = QteResult.NormalSuccess;
                    physicalStrikeFeedback = "⚔️ SOLID HIT! CRITICAL CHANCE BOOSTED!";
                    physicalStrikeFeedbackColor = new Color(0.3f, 0.92f, 0.45f);
                    SpawnImpactEffect(false);
                }
                else
                {
                    currentQteResult = QteResult.Fail;
                    if (physicalStrikePressTime < physicalStrikeContactTime)
                    {
                        physicalStrikeFeedback = "⚠️ TOO EARLY! Swung before contact!";
                    }
                    else
                    {
                        physicalStrikeFeedback = "⚠️ TOO LATE! Swung after contact!";
                    }
                    physicalStrikeFeedbackColor = new Color(1.0f, 0.35f, 0.35f);
                }

                Debug.Log($"[Physical Strike Timing] Tapped at {physicalStrikePressTime:F2}s (Target: {physicalStrikeContactTime:F2}s, Diff: {timeDiff:F3}s) -> {currentQteResult}");
            }

            // Animate 3D physical weapon along swing arc
            if (physicalWeaponPivot != null)
            {
                Vector3 shoulderOrigin = transform.position + transform.right * 0.42f + Vector3.up * 1.05f;
                Quaternion lookAtMonster = transform.rotation;

                if (progress < 0.40f)
                {
                    // Phase 1: Wind-Up (bring the rectangle backwards over the right shoulder)
                    float tWindup = progress / 0.40f;
                    float smoothW = Mathf.SmoothStep(0f, 1f, tWindup);

                    Vector3 readyPos = shoulderOrigin + transform.forward * 0.2f;
                    Vector3 windupPos = shoulderOrigin - transform.forward * 0.40f + Vector3.up * 0.35f + transform.right * 0.15f;

                    Quaternion readyRot = lookAtMonster * Quaternion.Euler(20f, 15f, -10f);
                    Quaternion windupRot = lookAtMonster * Quaternion.Euler(-70f, -40f, -30f); // blade pointed back and up

                    physicalWeaponPivot.transform.position = Vector3.Lerp(readyPos, windupPos, smoothW);
                    physicalWeaponPivot.transform.rotation = Quaternion.Slerp(readyRot, windupRot, smoothW);
                }
                else if (progress < 0.76f)
                {
                    // Phase 2: Forward Swing (powerful arc forward towards enemy)
                    float tSwing = (progress - 0.40f) / (0.76f - 0.40f);
                    float swingCurve = Mathf.Pow(tSwing, 1.4f); // slight acceleration into impact

                    Vector3 windupPos = shoulderOrigin - transform.forward * 0.40f + Vector3.up * 0.35f + transform.right * 0.15f;
                    Vector3 forwardSlashPos = shoulderOrigin + transform.forward * 0.85f - Vector3.up * 0.15f - transform.right * 0.20f;

                    Quaternion windupRot = lookAtMonster * Quaternion.Euler(-70f, -40f, -30f);
                    // Slashes forward and across from high-right to low-left across the enemy
                    Quaternion slashRot = lookAtMonster * Quaternion.Euler(45f, 55f, 40f);

                    physicalWeaponPivot.transform.position = Vector3.Lerp(windupPos, forwardSlashPos, swingCurve);
                    physicalWeaponPivot.transform.rotation = Quaternion.Slerp(windupRot, slashRot, swingCurve);
                }
                else
                {
                    // Phase 3: Follow-through and hold
                    float tRecovery = (progress - 0.76f) / 0.24f;
                    Vector3 forwardSlashPos = shoulderOrigin + transform.forward * 0.85f - Vector3.up * 0.15f - transform.right * 0.20f;
                    Vector3 settlePos = shoulderOrigin + transform.forward * 0.45f;
                    Quaternion slashRot = lookAtMonster * Quaternion.Euler(45f, 55f, 40f);
                    Quaternion settleRot = lookAtMonster * Quaternion.Euler(15f, 15f, 0f);

                    physicalWeaponPivot.transform.position = Vector3.Lerp(forwardSlashPos, settlePos, Mathf.SmoothStep(0f, 1f, tRecovery));
                    physicalWeaponPivot.transform.rotation = Quaternion.Slerp(slashRot, settleRot, Mathf.SmoothStep(0f, 1f, tRecovery));
                }
            }

            // Finish animation
            if (physicalStrikeTimer >= physicalStrikeDuration)
            {
                if (!physicalStrikeSpacePressed)
                {
                    currentQteResult = QteResult.Fail;
                    physicalStrikeFeedback = "❌ MISSED TIMING! (No Spacebar pressed)";
                    Debug.LogWarning("[Physical Strike] No input received during swing! Result: Fail.");
                }

                CleanupPhysicalWeapon();
                ResolveQte(currentQteResult);
            }
        }

        private void StartOffensiveStrikeQte()
        {
            activeQteType = QteType.PhysicalStrike;
            qteDuration = 0.88f;
            qteTimer = qteDuration;
            currentQteResult = QteResult.None;
            isQteResolutionPending = false;
            pendingQteAction = PendingActionType.Strike;
            qteTimeSpent = 0f;
            qteBounceCount = 0;
            qteDecayMultiplier = 1.0f;
            qteSpeedBonusMultiplier = 1.0f;

            EnterQtePrepPhase(
                "⚔️ PHYSICAL MELEE STRIKE",
                "⌨️ KEYBOARD [SPACE]",
                "Your hero will pull back a massive rectangular blade and swing it directly at the enemy!\n\n" +
                "• Watch the 3D blade swing forward in real time.\n" +
                "• Tap <b>[SPACE]</b> on the exact frame the blade strikes the enemy.\n" +
                "• <b>Exact contact</b> guarantees a <b>Critical Hit</b>!\n" +
                "• Must meet or beat target's Armor Class (AC) to hit.",
                "Get ready! Press [SPACE] or [Enter] to initiate the swing!"
            );
        }

        private void ExecuteQteStrike()
        {
            TryPlayerStrike();
        }

        private void StartSpellCastQte()
        {
            activeQteType = QteType.RuneSequence;
            expectedCombo = "SDF";
            currentComboInput = "";
            inComboPhase = true;
            currentBeatIndex = 0;
            successfulBeatsCount = 0;
            qteDuration = 2.5f;
            qteTimer = qteDuration;
            currentQteResult = QteResult.None;
            isQteResolutionPending = false;
            pendingQteAction = PendingActionType.CastSpell;
            qteTimeSpent = 0f;
            qteBounceCount = 0;
            qteDecayMultiplier = 1.0f;

            EnterQtePrepPhase(
                "🔥 SPELL INCANTATION - FIGHTING COMBO",
                "⌨️ KEYBOARD [S] [D] [F] & [SPACE]",
                "This spell is cast in two phases:\n\n" +
                "1. <b>Combo Phase</b>: Type keys <b>[S]</b>, then <b>[D]</b>, then <b>[F]</b> within 2.5s.\n" +
                "2. <b>Rhythm Phase</b>: 3 pulsing rings will appear. Tap <b>[SPACE]</b> as each ring aligns!",
                "Position your left hand on keys S, D, and F now."
            );
        }

        private void ExecuteQteCastSpell()
        {
            TryPlayerCastSpell();
        }

        private void StartMonsterClawDefensiveQte()
        {
            activeQteType = QteType.ActiveDefense;
            qteDuration = 1.5f;
            qteTimer = qteDuration;
            timingBarValue = 0f;
            timingBarDirection = 1f;
            currentQteResult = QteResult.None;
            isQteResolutionPending = false;
            pendingQteAction = PendingActionType.MonsterClaw;
            qteTimeSpent = 0f;
            qteBounceCount = 0;
            qteDecayMultiplier = 1.0f;

            EnterQtePrepPhase(
                "🛡️ INCOMING MONSTER ATTACK - ACTIVE DEFENSE!",
                "⌨️ KEYBOARD [SPACE] (or [F])",
                "Chuckles lunges forward with razor claws! Time your defense reaction:\n\n" +
                "• Tap <b>[SPACE]</b> in the <color=#38bdf8>CYAN core</color> (Perfect timing) to <b>PARRY</b> (0 damage + Counter-Strike!)\n" +
                "• Tap <b>[SPACE]</b> in the <color=#4ade80>GREEN zone</color> (Good timing) to <b>BLOCK</b> (reduces damage by 50%)\n" +
                "• <i>Hesitating or mistiming results in a <b>FAILED DEFENSE</b> (full damage + off-guard stagger).</i>",
                "Thumb on Spacebar (or index on F). Tap when the needle hits the defense zones!"
            );
        }

        private void ExecuteQteMonsterClaw()
        {
            int roll;
            bool isCrit;
            RollModifiers rollMod = playerIsDodging ? RollModifiers.Disadvantage : RollModifiers.None;
            if (monsterEnraged)
            {
                monsterEnraged = false;
                rollMod = RollModifiers.Advantage;
                Debug.Log("[Monster Attack] Chuckles attacks with ADVANTAGE due to Enraged state!");
            }
            bool hit = combatSystem.PerformAttackRoll(monsterCombatState, playerCombatState, 3, rollMod, out roll, out isCrit);

            if (hit)
            {
                int diceCount = isCrit ? 2 : 1;
                int dmg = 0;
                for (int i = 0; i < diceCount; i++) dmg += UnityEngine.Random.Range(1, 7);
                dmg += 2;

                if (currentQteResult == QteResult.Perfect)
                {
                    dmg = 0;
                    isParryCounterTriggered = true;
                    Debug.Log("✨ PERFECT PARRY! Negated all incoming damage and triggered a Counter-Strike Reaction!");
                }
                else if (currentQteResult == QteResult.NormalSuccess)
                {
                    dmg = Mathf.FloorToInt(dmg / 2f);
                    Debug.Log($"🛡️ BLOCKED! Damage reduced by 50%. You take {dmg} damage.");
                }
                else
                {
                    dmg = Mathf.FloorToInt(dmg * 1.25f);
                    playerCombatState.isStaggered = true;
                    Debug.LogWarning($"💥 FAILED BLOCK! Taken ruthless off-guard hit for {dmg} damage! Staggered for next turn.");
                }

                if (dmg > 0)
                {
                    playerCombatState.currentHP = Mathf.Max(0, playerCombatState.currentHP - dmg);
                    Debug.Log($"[Monster AI] Chuckles deals {dmg} damage! (Your HP: {playerCombatState.currentHP}/{playerCombatState.maxHP})");

                    if (playerCombatState.currentHP <= 0)
                    {
                        playerCombatState.isDying = true;
                        playerCombatState.deathSaveSuccesses = 0;
                        playerCombatState.deathSaveFailures = 0;
                        Debug.LogWarning($"💥 {playerCombatState.name} has dropped to 0 HP and is DYING!");
                    }
                }
            }
            else
            {
                Debug.Log("[Monster AI] Chuckles missed his claw swipe.");
            }

            if (isParryCounterTriggered && playerHasReaction && playerCombatState.currentHP > 0)
            {
                playerHasReaction = false;
                isParryCounterTriggered = false;
                Debug.Log("⚔️ [Reaction Counter-Attack] Launching immediate parry strike!");
                TryPlayerStrike();
            }

            combatSystem.NextTurn();
            ResetPlayerTurnPools();

            monsterHasReaction = true;
            monsterIsDisengaged = false;
            monsterIsDodging = false;
        }

        private void ResolveQte(QteResult result)
        {
            currentQteResult = result;
            activeQteType = QteType.None;
            isQteResolutionPending = true;
            Debug.Log($"[QTE Resolution] Result: {result}");
            Cursor.lockState = CursorLockMode.None;
        }

        private void ResolveOsuQteResult()
        {
            float avgAccuracy = qteOsuAccuracySum / 3f;
            qteSpeedBonusMultiplier = avgAccuracy * 1.5f; // Up to 1.5x critical boost multiplier!
            
            QteResult res = QteResult.Fail;
            if (avgAccuracy >= 0.85f) res = QteResult.Perfect;
            else if (avgAccuracy >= 0.4f) res = QteResult.NormalSuccess;
            
            Debug.Log($"🎯 [Osu Target] Finished. Average Accuracy: {avgAccuracy:P0}. Hits: {qteOsuSuccessHits}/3. Speed bonus multiplier: {qteSpeedBonusMultiplier:F2}x!");
            ResolveQte(res);
        }

        private void DrawCombatIntroOverlay()
        {
            float screenWidth = Screen.width;
            float screenHeight = Screen.height;
            float modalW = 640f;
            float modalH = 410f;
            float modalX = (screenWidth - modalW) / 2f;
            float modalY = (screenHeight - modalH) / 2f - 10f;

            GUI.Box(new Rect(modalX, modalY, modalW, modalH), "");

            GUIStyle titleStyle = new GUIStyle();
            titleStyle.fontSize = 19;
            titleStyle.fontStyle = FontStyle.Bold;
            titleStyle.alignment = TextAnchor.MiddleCenter;
            titleStyle.normal.textColor = new Color(1f, 0.35f, 0.35f);
            GUI.Label(new Rect(modalX + 20f, modalY + 16f, modalW - 40f, 32f), $"⚔️ BATTLE INITIATED: {monsterCombatState.name.ToUpper()} ⚔️", titleStyle);

            GUIStyle introStyle = new GUIStyle();
            introStyle.richText = true;
            introStyle.fontSize = 13;
            introStyle.wordWrap = true;
            introStyle.normal.textColor = Color.white;

            string info = "You have engaged tactical turn-based combat!\n\n" +
                          "🎮 <b>Fluid Controls (No Jarring Perspective Shifts):</b>\n" +
                          "• <b>Movement (WASD / Left Shift to Sprint)</b>: Move naturally in 3D using your 30 ft (9.0m) turn allowance.\n" +
                          "• <b>Camera Look</b>: Mouse look and 3rd-person perspective remain fully active.\n" +
                          "• <b>Actions [1-7]</b>: Strike [1], Spell [2], Buff [3], Taunt [4], Dash [5], Dodge [6], Disengage [7], End Turn [Space].\n" +
                          "• <b>Melee Reach</b>: Strike when within 2.5m reach of the target (use WASD to close the distance).\n" +
                          "• <b>Active Timed Defense</b>: Tap <b>[SPACE]</b> when attacked (Cyan = Parry, Green = Block).\n\n" +
                          "<color=#4ade80>No rigid board-game grid lock. Fight seamlessly directly inside the world!</color>";

            GUI.Label(new Rect(modalX + 30f, modalY + 56f, modalW - 60f, 270f), info, introStyle);

            if (GUI.Button(new Rect(modalX + 130f, modalY + 345f, 380f, 46f), "🟢 [SPACE / ENTER] I'M READY - BEGIN COMBAT") ||
                AvantrisInput.GetKeyDown(KeyCode.Space) || AvantrisInput.GetKeyDown(KeyCode.Return) || AvantrisInput.GetKeyDown(KeyCode.KeypadEnter))
            {
                isCombatIntroActive = false;
                Debug.Log("[Combat] Combat intro dismissed by player. Starting round 1.");
            }
        }

        private void DrawQtePrepOverlay()
        {
            float screenWidth = Screen.width;
            float screenHeight = Screen.height;
            float modalW = 640f;
            float modalH = 340f;
            float modalX = (screenWidth - modalW) / 2f;
            float modalY = (screenHeight - modalH) / 2f - 20f;

            GUI.Box(new Rect(modalX, modalY, modalW, modalH), "");

            // Title
            GUIStyle headerStyle = new GUIStyle();
            headerStyle.fontSize = 18;
            headerStyle.fontStyle = FontStyle.Bold;
            headerStyle.alignment = TextAnchor.MiddleCenter;
            headerStyle.normal.textColor = new Color(1f, 0.85f, 0.2f);
            GUI.Label(new Rect(modalX + 20f, modalY + 16f, modalW - 40f, 28f), qtePrepTitle, headerStyle);

            // Device requirement banner
            GUIStyle deviceStyle = new GUIStyle();
            deviceStyle.fontSize = 14;
            deviceStyle.fontStyle = FontStyle.Bold;
            deviceStyle.alignment = TextAnchor.MiddleCenter;
            deviceStyle.normal.textColor = new Color(0.3f, 0.9f, 1f);
            GUI.Label(new Rect(modalX + 20f, modalY + 48f, modalW - 40f, 24f), $"👉 REQUIRED: {qtePrepControlDevice}", deviceStyle);

            // Instructions body
            GUIStyle bodyStyle = new GUIStyle();
            bodyStyle.richText = true;
            bodyStyle.fontSize = 14;
            bodyStyle.wordWrap = true;
            bodyStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(modalX + 35f, modalY + 80f, modalW - 70f, 130f), qtePrepInstructions, bodyStyle);

            // Tip footer
            if (!string.IsNullOrEmpty(qtePrepTip))
            {
                GUIStyle tipStyle = new GUIStyle();
                tipStyle.richText = true;
                tipStyle.fontSize = 12;
                tipStyle.fontStyle = FontStyle.Italic;
                tipStyle.alignment = TextAnchor.MiddleCenter;
                tipStyle.normal.textColor = new Color(0.95f, 0.90f, 0.40f);
                GUI.Label(new Rect(modalX + 30f, modalY + 215f, modalW - 60f, 26f), $"💡 {qtePrepTip}", tipStyle);
            }

            // Confirm Start Button
            if (GUI.Button(new Rect(modalX + 130f, modalY + 248f, 380f, 44f), "🟢 [SPACE / ENTER] I'M READY - START") ||
                AvantrisInput.GetKeyDown(KeyCode.Space) || AvantrisInput.GetKeyDown(KeyCode.Return) || AvantrisInput.GetKeyDown(KeyCode.KeypadEnter))
            {
                ConfirmQtePrepStart();
            }

            // Cancel button for offensive QTEs
            if (pendingQteAction != PendingActionType.MonsterClaw)
            {
                if (GUI.Button(new Rect(modalX + 130f, modalY + 298f, 380f, 26f), "Cancel (Esc)"))
                {
                    CancelQtePrep();
                }
            }
        }

        private string GetQteDisplayTitle()
        {
            if (activeQteType == QteType.PhysicalStrike)
                return "⚔️ <color=#ffffff>PHYSICAL MELEE STRIKE</color> <color=#38bdf8>(Timing Check)</color>";
            if (activeQteType == QteType.PrecisionTiming)
                return $"🎯 <color=#ffffff>STRIKE PRECISION TIMING</color> <color=#94a3b8>({qteDecayMultiplier:F2}x)</color>";
            if (activeQteType == QteType.ActiveDefense)
                return $"🛡️ <color=#38bdf8>ACTIVE DEFENSIVE REACTION</color> <color=#94a3b8>({qteDecayMultiplier:F2}x)</color>";
            if (activeQteType == QteType.RuneSequence)
            {
                if (pendingQteAction == PendingActionType.CastBuff) return "🪄 <color=#c084fc>RUNE FORMULA SELECTION</color>";
                if (inComboPhase) return "🕹️ <color=#38bdf8>SPELL COMBO SEQUENCE</color>";
                return $"🧩 <color=#fbbf24>KEY PATTERN MATCH</color> <color=#ef4444>(Errors: {qtePatternErrors})</color>";
            }
            if (activeQteType == QteType.RhythmTempo)
                return $"✨ <color=#f472b6>RHYTHM TEMPO BEAT {currentBeatIndex + 1}/3</color>";
            if (activeQteType == QteType.ButtonMash)
                return $"🗣️ <color=#fbbf24>TIMED TAUNT CADENCE</color> <color=#4ade80>({tauntSuccessHits}/3)</color>";
            if (activeQteType == QteType.RuneDrawing)
                return $"🪄 <color=#38bdf8>RUNE TRACING GLYPHS</color> <color=#4ade80>({currentTraceIndex}/3)</color>";
            if (activeQteType == QteType.OsuTarget)
                return $"🎯 <color=#ef4444>WEAK SPOT ASSASSINATION</color> <color=#4ade80>({qteOsuCurrentNode + 1}/3)</color>";
            return "⚔️ <color=#ffffff>SKILL CHECK</color>";
        }

        private void DrawActiveQteInterface()
        {
            if (playerCombatState == null) return;

            // If in Preparation / Briefing Phase: Render the briefing card and wait for the player!
            if (isQteInPrepPhase)
            {
                DrawQtePrepOverlay();
                return;
            }

            // Screen-space prominent fighting-game / action-rpg QTE display
            float screenWidth = Screen.width;
            float screenHeight = Screen.height;
            float qteWidth = 620f;
            float qteHeight = 152f;
            float qteX = (screenWidth - qteWidth) / 2f;
            float qteY = screenHeight * 0.14f; // Anchored high-center: prominent, steady, unmistakable

            // 1. Dark sleek glowing container box
            GUI.color = new Color(0.04f, 0.06f, 0.10f, 0.97f);
            GUI.DrawTexture(new Rect(qteX - 12f, qteY - 10f, qteWidth + 24f, qteHeight + 20f), Texture2D.whiteTexture);

            // 2. High-contrast neon cyan/gold border
            Color borderColor = activeQteType == QteType.ActiveDefense ? new Color(0.2f, 0.85f, 1.0f, 0.95f) : new Color(1.0f, 0.85f, 0.25f, 0.95f);
            GUI.color = borderColor;
            GUI.DrawTexture(new Rect(qteX - 12f, qteY - 10f, qteWidth + 24f, 2.5f), Texture2D.whiteTexture); // top
            GUI.DrawTexture(new Rect(qteX - 12f, qteY + qteHeight + 7.5f, qteWidth + 24f, 2.5f), Texture2D.whiteTexture); // bottom
            GUI.DrawTexture(new Rect(qteX - 12f, qteY - 10f, 2.5f, qteHeight + 20f), Texture2D.whiteTexture); // left
            GUI.DrawTexture(new Rect(qteX + qteWidth + 9.5f, qteY - 10f, 2.5f, qteHeight + 20f), Texture2D.whiteTexture); // right
            GUI.color = Color.white;

            // Header row: Action Title + Timer
            GUIStyle qteHeaderStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 17,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft,
                richText = true
            };
            GUIStyle qteTimerStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleRight,
                richText = true
            };

            float timerPercent = Mathf.Clamp01(qteTimer / Mathf.Max(0.1f, qteDuration));
            string timerColor = timerPercent > 0.4f ? "#facc15" : "#ef4444";
            GUI.Label(new Rect(qteX + 6f, qteY - 4f, qteWidth * 0.65f, 28f), GetQteDisplayTitle(), qteHeaderStyle);
            GUI.Label(new Rect(qteX + qteWidth * 0.60f, qteY - 4f, qteWidth * 0.40f - 6f, 28f), $"<color={timerColor}>⏱️ {qteTimer:F1}s LEFT</color>", qteTimerStyle);

            // Timer line indicator underneath header
            GUI.color = new Color(0.18f, 0.22f, 0.30f, 0.8f);
            GUI.DrawTexture(new Rect(qteX, qteY + 27f, qteWidth, 3f), Texture2D.whiteTexture);
            GUI.color = timerPercent > 0.4f ? new Color(1.0f, 0.85f, 0.2f, 1.0f) : new Color(1.0f, 0.25f, 0.25f, 1.0f);
            GUI.DrawTexture(new Rect(qteX, qteY + 27f, qteWidth * timerPercent, 3f), Texture2D.whiteTexture);
            GUI.color = Color.white;

            if (activeQteType == QteType.PhysicalStrike)
            {
                float barWidth = qteWidth - 32f;
                float barHeight = 36f;
                float barX = qteX + 16f;
                float barY = qteY + 38f;

                // 1. Dark Background Track
                GUI.color = new Color(0.06f, 0.08f, 0.12f, 0.98f);
                GUI.DrawTexture(new Rect(barX, barY, barWidth, barHeight), Texture2D.whiteTexture);

                // 2. Crisp Border Outline
                GUI.color = new Color(0.35f, 0.70f, 0.95f, 0.95f);
                GUI.DrawTexture(new Rect(barX, barY, barWidth, 2f), Texture2D.whiteTexture); // top
                GUI.DrawTexture(new Rect(barX, barY + barHeight - 2f, barWidth, 2f), Texture2D.whiteTexture); // bottom
                GUI.DrawTexture(new Rect(barX, barY, 2f, barHeight), Texture2D.whiteTexture); // left
                GUI.DrawTexture(new Rect(barX + barWidth - 2f, barY, 2f, barHeight), Texture2D.whiteTexture); // right

                // 3. Good zone (+/- 0.18s) and Sweet Spot (+/- 0.075s)
                float goodNormStart = Mathf.Clamp01((physicalStrikeContactTime - 0.18f) / physicalStrikeDuration);
                float goodNormEnd = Mathf.Clamp01((physicalStrikeContactTime + 0.18f) / physicalStrikeDuration);
                float contactNormStart = Mathf.Clamp01((physicalStrikeContactTime - 0.075f) / physicalStrikeDuration);
                float contactNormEnd = Mathf.Clamp01((physicalStrikeContactTime + 0.075f) / physicalStrikeDuration);

                // Draw Good Zone (Green)
                float goodLeftX = barX + goodNormStart * barWidth;
                float goodW = (goodNormEnd - goodNormStart) * barWidth;
                GUI.color = new Color(0.20f, 0.80f, 0.40f, 0.70f);
                GUI.DrawTexture(new Rect(goodLeftX, barY + 2f, goodW, barHeight - 4f), Texture2D.whiteTexture);

                // Draw Perfect Spot (Cyan)
                float sweetX = barX + contactNormStart * barWidth;
                float sweetW = (contactNormEnd - contactNormStart) * barWidth;
                GUI.color = new Color(0.08f, 0.88f, 1.0f, 1.0f);
                GUI.DrawTexture(new Rect(sweetX, barY + 2f, sweetW, barHeight - 4f), Texture2D.whiteTexture);

                // 4. Moving Swing Cursor Needle (Yellow / Gold)
                float curProgress = Mathf.Clamp01(physicalStrikeTimer / physicalStrikeDuration);
                float curX = barX + curProgress * barWidth;
                GUI.color = new Color(1.0f, 0.90f, 0.25f, 1.0f);
                GUI.DrawTexture(new Rect(curX - 3f, barY - 6f, 6f, barHeight + 12f), Texture2D.whiteTexture);

                // If tapped, show tapped position marker
                if (physicalStrikeSpacePressed && physicalStrikePressTime >= 0f)
                {
                    float tapX = barX + Mathf.Clamp01(physicalStrikePressTime / physicalStrikeDuration) * barWidth;
                    GUI.color = physicalStrikeFeedbackColor;
                    GUI.DrawTexture(new Rect(tapX - 4f, barY - 9f, 8f, barHeight + 18f), Texture2D.whiteTexture);
                }

                GUI.color = Color.white;

                // 5. Dynamic instruction / result text below bar
                GUIStyle statusStyle = new GUIStyle(GUI.skin.label)
                {
                    richText = true,
                    fontSize = 13,
                    alignment = TextAnchor.MiddleCenter,
                    fontStyle = FontStyle.Bold
                };

                string statusMessage;
                if (physicalStrikeSpacePressed)
                {
                    statusMessage = $"<color=#{ColorUtility.ToHtmlStringRGB(physicalStrikeFeedbackColor)}><b>{physicalStrikeFeedback}</b></color>";
                }
                else if (physicalStrikeTimer >= (physicalStrikeContactTime - 0.12f) && physicalStrikeTimer <= (physicalStrikeContactTime + 0.12f))
                {
                    statusMessage = "<size=14><color=#facc15><b>💥 IMPACT IMMINENT! TAP [SPACE] NOW! 💥</b></color></size>";
                }
                else if (physicalStrikeTimer < physicalStrikeContactTime)
                {
                    statusMessage = "<color=#38bdf8>Winding back... Watch the 3D blade swing towards the enemy!</color>";
                }
                else
                {
                    statusMessage = "<color=#94a3b8>Follow-through...</color>";
                }

                GUI.Label(new Rect(barX, barY + barHeight + 6f, barWidth, 30f), statusMessage, statusStyle);

                // Legend
                GUIStyle legendStyle = new GUIStyle(GUI.skin.label) { richText = true, fontSize = 11, alignment = TextAnchor.MiddleCenter };
                string legend = "<color=#38bdf8>■ EXACT FRAME (100% Critical Hit)</color>   <color=#4ade80>■ CONTACT ZONE (+35% Crit)</color>   <color=#ef4444>■ OFF-TIME (Reduced)</color>";
                GUI.Label(new Rect(barX, barY + barHeight + 36f, barWidth, 20f), legend, legendStyle);
            }
            else if (activeQteType == QteType.PrecisionTiming || activeQteType == QteType.ActiveDefense)
            {
                float barWidth = qteWidth - 32f;
                float barHeight = 40f;
                float barX = qteX + 16f;
                float barY = qteY + 38f;

                // 1. Dark Background Track
                GUI.color = new Color(0.06f, 0.08f, 0.12f, 0.98f);
                GUI.DrawTexture(new Rect(barX, barY, barWidth, barHeight), Texture2D.whiteTexture);

                // 2. Crisp Border Outline
                GUI.color = new Color(0.40f, 0.50f, 0.65f, 0.95f);
                GUI.DrawTexture(new Rect(barX, barY, barWidth, 2f), Texture2D.whiteTexture); // top
                GUI.DrawTexture(new Rect(barX, barY + barHeight - 2f, barWidth, 2f), Texture2D.whiteTexture); // bottom
                GUI.DrawTexture(new Rect(barX, barY, 2f, barHeight), Texture2D.whiteTexture); // left
                GUI.DrawTexture(new Rect(barX + barWidth - 2f, barY, 2f, barHeight), Texture2D.whiteTexture); // right

                if (activeQteType == QteType.PrecisionTiming)
                {
                    // Draw Sweet Spot (Vivid Emerald Green Zone: Normal Hit)
                    float sweetX = barX + timingSweetSpotMin * barWidth;
                    float sweetW = (timingSweetSpotMax - timingSweetSpotMin) * barWidth;
                    GUI.color = new Color(0.18f, 0.88f, 0.38f, 0.95f);
                    GUI.DrawTexture(new Rect(sweetX, barY + 2f, sweetW, barHeight - 4f), Texture2D.whiteTexture);

                    // Draw Perfect Spot (Vivid Electric Cyan Zone: Critical Strike)
                    float perfectX = barX + timingPerfectSpotMin * barWidth;
                    float perfectW = (timingPerfectSpotMax - timingPerfectSpotMin) * barWidth;
                    GUI.color = new Color(0.08f, 0.88f, 1.0f, 1.0f);
                    GUI.DrawTexture(new Rect(perfectX, barY + 2f, perfectW, barHeight - 4f), Texture2D.whiteTexture);

                    // Legend and guide prompt below bar
                    GUIStyle legendStyle = new GUIStyle(GUI.skin.label) { richText = true, fontSize = 13, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                    GUI.color = Color.white;
                    string legend = "<color=#38bdf8><b>■ CRITICAL HIT [0.90-1.00] (+4 Dmg, 1.5x)</b></color>      <color=#4ade80><b>■ HIT [0.70-0.90] (+2 Dmg)</b></color>      <color=#94a3b8>■ MISS [0.00-0.70]</color>\n<size=12><color=#fef08a>👉 PRESS <b>[SPACE]</b> WHEN NEEDLE HITS HIGHLIGHTED ZONES!</color></size>";
                    GUI.Label(new Rect(barX, barY + barHeight + 8f, barWidth, 38f), legend, legendStyle);
                }
                else // ActiveDefense
                {
                    // Draw Block Window (Vivid Emerald Green Zone: 50% Dmg Block)
                    float blockX = barX + defenseWindowStart * barWidth;
                    float blockW = (defenseWindowEnd - defenseWindowStart) * barWidth;
                    GUI.color = new Color(0.18f, 0.88f, 0.38f, 0.95f);
                    GUI.DrawTexture(new Rect(blockX, barY + 2f, blockW, barHeight - 4f), Texture2D.whiteTexture);

                    // Draw Parry Window (Vivid Electric Cyan Zone: 100% Parry & Counter)
                    float parryX = barX + defensePerfectStart * barWidth;
                    float parryW = (defensePerfectEnd - defensePerfectStart) * barWidth;
                    GUI.color = new Color(0.08f, 0.88f, 1.0f, 1.0f);
                    GUI.DrawTexture(new Rect(parryX, barY + 2f, parryW, barHeight - 4f), Texture2D.whiteTexture);

                    // Legend and guide prompt below bar
                    GUIStyle legendStyle = new GUIStyle(GUI.skin.label) { richText = true, fontSize = 13, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                    GUI.color = Color.white;
                    string legend = "<color=#38bdf8><b>■ PARRY [0.75-0.95] (100% Negate & Counter)</b></color>      <color=#4ade80><b>■ BLOCK [0.50-0.75] (50% Dmg)</b></color>      <color=#ef4444>■ FAILED</color>\n<size=12><color=#fef08a>👉 PRESS <b>[SPACE]</b> TO DEFEND!</color></size>";
                    GUI.Label(new Rect(barX, barY + barHeight + 8f, barWidth, 38f), legend, legendStyle);
                }

                // 3. Draw prominent cursor needle (8px wide with glowing bright red border and electric core)
                float cursorX = barX + timingBarValue * barWidth;
                GUI.color = new Color(1.0f, 0.15f, 0.15f, 1.0f);
                GUI.DrawTexture(new Rect(cursorX - 4f, barY - 7f, 8f, barHeight + 14f), Texture2D.whiteTexture);
                GUI.color = new Color(1.0f, 1.0f, 0.4f, 1.0f);
                GUI.DrawTexture(new Rect(cursorX - 1.25f, barY - 7f, 2.5f, barHeight + 14f), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }
            else if (activeQteType == QteType.RuneSequence)
            {
                if (pendingQteAction == PendingActionType.CastBuff)
                {
                    // Show prompt and selection count
                    GUIStyle promptStyle = new GUIStyle(GUI.skin.label);
                    promptStyle.richText = true;
                    promptStyle.alignment = TextAnchor.MiddleCenter;
                    promptStyle.normal.textColor = Color.white;
                    promptStyle.fontSize = 13;
                    promptStyle.fontStyle = FontStyle.Bold;

                    string selectedStr = qteRuneSelected.Count > 0 ? string.Join(", ", qteRuneSelected.ToArray()) : "None";
                    string promptText = $"Required Formula: <color=#fde047><b>ᛒ (Life)</b></color> + <color=#38bdf8><b>ᚦ (Shield)</b></color>      |      Selected: <color=#4ade80><b>{selectedStr}</b></color>";
                    GUI.Label(new Rect(qteX, qteY + 36f, qteWidth, 24f), promptText, promptStyle);

                    // Draw 5 large clickable rune stone buttons in a row
                    float btnW = 86f;
                    float btnH = 50f;
                    float gap = 16f;
                    float startP = qteX + (qteWidth - (5 * btnW + 4 * gap)) / 2f;

                    GUIStyle runeBtnStyle = new GUIStyle(GUI.skin.button);
                    runeBtnStyle.fontSize = 28;
                    runeBtnStyle.fontStyle = FontStyle.Bold;
                    runeBtnStyle.alignment = TextAnchor.MiddleCenter;

                    for (int i = 0; i < qteRuneOptions.Length; i++)
                    {
                        string rune = qteRuneOptions[i];
                        Rect r = new Rect(startP + i * (btnW + gap), qteY + 68f, btnW, btnH);

                        if (qteRuneSelected.Contains(rune))
                        {
                            GUI.color = new Color(0.2f, 0.95f, 0.4f);
                        }
                        else
                        {
                            GUI.color = Color.white;
                        }

                        if (GUI.Button(r, rune, runeBtnStyle))
                        {
                            SelectRune(rune);
                        }
                    }
                    GUI.color = Color.white;

                    GUIStyle tipStyle = new GUIStyle(GUI.skin.label) { richText = true, fontSize = 12, alignment = TextAnchor.MiddleCenter };
                    GUI.Label(new Rect(qteX, qteY + 124f, qteWidth, 20f), "<color=#fef08a>👉 Click rune buttons [ᛒ] and [ᚦ] with mouse to seal the blessing!</color>", tipStyle);
                }
                else if (inComboPhase)
                {
                    // Draw combo sequence guide
                    string guide = "";
                    for (int i = 0; i < expectedCombo.Length; i++)
                    {
                        if (i < currentComboInput.Length)
                        {
                            guide += $"<color=#4ade80><b>{expectedCombo[i]}</b></color>  ";
                        }
                        else if (i == currentComboInput.Length)
                        {
                            guide += $"<color=#fde047><b>[{expectedCombo[i]}]</b></color>  ";
                        }
                        else
                        {
                            guide += $"<color=#94a3b8>{expectedCombo[i]}</color>  ";
                        }
                    }

                    GUIStyle style = new GUIStyle(GUI.skin.label);
                    style.richText = true;
                    style.fontSize = 28;
                    style.fontStyle = FontStyle.Bold;
                    style.alignment = TextAnchor.MiddleCenter;
                    style.normal.textColor = Color.white;

                    GUI.Label(new Rect(qteX, qteY + 44f, qteWidth, 42f), guide, style);

                    GUIStyle promptStyle = new GUIStyle(GUI.skin.label) { richText = true, fontSize = 13, alignment = TextAnchor.MiddleCenter };
                    GUI.Label(new Rect(qteX, qteY + 98f, qteWidth, 28f), "<color=#fef08a>👉 Type the highlighted keys on your keyboard sequentially to invoke the spell combo!</color>", promptStyle);
                }
                else
                {
                    float itemW = 48f;
                    float itemH = 46f;
                    float gap = 14f;
                    float startP = qteX + (qteWidth - (qtePatternMaxKeys * itemW + (qtePatternMaxKeys - 1) * gap)) / 2f;

                    GUIStyle boxStyle = new GUIStyle(GUI.skin.box);
                    boxStyle.fontSize = 22;
                    boxStyle.fontStyle = FontStyle.Bold;
                    boxStyle.alignment = TextAnchor.MiddleCenter;

                    for (int i = 0; i < qtePatternMaxKeys; i++)
                    {
                        char ch = qteTargetPattern[i];
                        Rect r = new Rect(startP + i * (itemW + gap), qteY + 44f, itemW, itemH);

                        if (i < qtePatternProgress)
                        {
                            GUI.color = new Color(0.2f, 0.95f, 0.4f); // Completed key
                        }
                        else
                        {
                            if (ch == 'Q') GUI.color = new Color(1.0f, 0.35f, 0.35f);      // Red Q
                            else if (ch == 'E') GUI.color = new Color(0.35f, 0.85f, 1.0f); // Cyan E
                            else GUI.color = new Color(1.0f, 0.92f, 0.3f);                // Yellow R
                        }

                        GUI.Box(r, ch.ToString(), boxStyle);
                    }
                    GUI.color = Color.white;

                    GUIStyle style = new GUIStyle(GUI.skin.label);
                    style.richText = true;
                    style.fontSize = 13;
                    style.fontStyle = FontStyle.Bold;
                    style.alignment = TextAnchor.MiddleCenter;
                    style.normal.textColor = Color.white;
                    GUI.Label(new Rect(qteX, qteY + 102f, qteWidth, 28f), "<color=#fef08a>👉 Type the pattern sequence with [Q], [E], [R] keys from left to right!</color>", style);
                }
            }
            else if (activeQteType == QteType.RhythmTempo)
            {
                float barWidth = qteWidth - 32f;
                float barHeight = 40f;
                float barX = qteX + 16f;
                float barY = qteY + 40f;

                // Dark Track
                GUI.color = new Color(0.06f, 0.08f, 0.12f, 0.98f);
                GUI.DrawTexture(new Rect(barX, barY, barWidth, barHeight), Texture2D.whiteTexture);

                // Border Outline
                GUI.color = new Color(0.40f, 0.50f, 0.65f, 0.95f);
                GUI.DrawTexture(new Rect(barX, barY, barWidth, 2f), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(barX, barY + barHeight - 2f, barWidth, 2f), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(barX, barY, 2f, barHeight), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(barX + barWidth - 2f, barY, 2f, barHeight), Texture2D.whiteTexture);

                // Draw Sweet Zone (Vivid Emerald Green)
                float sweetX = barX + ((rhythmPulseTargetMin - 0.5f) / 1.5f) * barWidth;
                float sweetW = ((rhythmPulseTargetMax - rhythmPulseTargetMin) / 1.5f) * barWidth;
                GUI.color = new Color(0.18f, 0.88f, 0.38f, 0.95f);
                GUI.DrawTexture(new Rect(sweetX, barY + 2f, sweetW, barHeight - 4f), Texture2D.whiteTexture);

                // Draw Perfect Zone (Vivid Electric Cyan)
                float perfectX = barX + ((rhythmPulsePerfectMin - 0.5f) / 1.5f) * barWidth;
                float perfectW = ((rhythmPulsePerfectMax - rhythmPulsePerfectMin) / 1.5f) * barWidth;
                GUI.color = new Color(0.08f, 0.88f, 1.0f, 1.0f);
                GUI.DrawTexture(new Rect(perfectX, barY + 2f, perfectW, barHeight - 4f), Texture2D.whiteTexture);

                // Draw collapsing/expanding ring cursor (8px wide prominent needle)
                float cursorX = barX + ((beatScale - 0.5f) / 1.5f) * barWidth;
                GUI.color = new Color(1.0f, 0.15f, 0.15f, 1.0f);
                GUI.DrawTexture(new Rect(cursorX - 4f, barY - 7f, 8f, barHeight + 14f), Texture2D.whiteTexture);
                GUI.color = new Color(1.0f, 1.0f, 0.4f, 1.0f);
                GUI.DrawTexture(new Rect(cursorX - 1.25f, barY - 7f, 2.5f, barHeight + 14f), Texture2D.whiteTexture);
                GUI.color = Color.white;

                GUIStyle legendStyle = new GUIStyle(GUI.skin.label) { richText = true, fontSize = 13, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                GUI.Label(new Rect(barX, barY + barHeight + 8f, barWidth, 38f), "<color=#38bdf8><b>■ PERFECT (1.0x)</b></color>      <color=#4ade80><b>■ SUCCESS (0.8x-1.2x)</b></color>\n<size=12><color=#fef08a>👉 TAP <b>[SPACE]</b> AS THE EXPANDING/COLLAPSING RING ALIGNS!</color></size>", legendStyle);
            }
            else if (activeQteType == QteType.ButtonMash)
            {
                float barWidth = qteWidth - 32f;
                float barHeight = 40f;
                float barX = qteX + 16f;
                float barY = qteY + 40f;

                // Dark Track
                GUI.color = new Color(0.06f, 0.08f, 0.12f, 0.98f);
                GUI.DrawTexture(new Rect(barX, barY, barWidth, barHeight), Texture2D.whiteTexture);

                // Border Outline
                GUI.color = new Color(0.40f, 0.50f, 0.65f, 0.95f);
                GUI.DrawTexture(new Rect(barX, barY, barWidth, 2f), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(barX, barY + barHeight - 2f, barWidth, 2f), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(barX, barY, 2f, barHeight), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(barX + barWidth - 2f, barY, 2f, barHeight), Texture2D.whiteTexture);

                float nodeW = 56f;
                float nodeH = barHeight - 4f;

                GUIStyle nodeStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, richText = true, fontSize = 18, fontStyle = FontStyle.Bold };

                // Node 1 (E)
                Color c1 = currentTauntNode <= 0 ? new Color(1.0f, 0.85f, 0.2f) : new Color(0.18f, 0.88f, 0.38f);
                GUI.color = c1;
                GUI.DrawTexture(new Rect(barX + 0.25f * barWidth - nodeW / 2f, barY + 2f, nodeW, nodeH), Texture2D.whiteTexture);
                GUI.color = Color.black;
                GUI.Label(new Rect(barX + 0.25f * barWidth - nodeW / 2f, barY + 2f, nodeW, nodeH), "<b>E</b>", nodeStyle);

                // Node 2 (Q)
                Color c2 = currentTauntNode == 1 ? new Color(1.0f, 0.85f, 0.2f) : (currentTauntNode > 1 ? new Color(0.18f, 0.88f, 0.38f) : new Color(0.4f, 0.45f, 0.55f));
                GUI.color = c2;
                GUI.DrawTexture(new Rect(barX + 0.55f * barWidth - nodeW / 2f, barY + 2f, nodeW, nodeH), Texture2D.whiteTexture);
                GUI.color = Color.black;
                GUI.Label(new Rect(barX + 0.55f * barWidth - nodeW / 2f, barY + 2f, nodeW, nodeH), "<b>Q</b>", nodeStyle);

                // Node 3 (E)
                Color c3 = currentTauntNode == 2 ? new Color(1.0f, 0.85f, 0.2f) : (currentTauntNode > 2 ? new Color(0.18f, 0.88f, 0.38f) : new Color(0.4f, 0.45f, 0.55f));
                GUI.color = c3;
                GUI.DrawTexture(new Rect(barX + 0.85f * barWidth - nodeW / 2f, barY + 2f, nodeW, nodeH), Texture2D.whiteTexture);
                GUI.color = Color.black;
                GUI.Label(new Rect(barX + 0.85f * barWidth - nodeW / 2f, barY + 2f, nodeW, nodeH), "<b>E</b>", nodeStyle);

                GUI.color = Color.white;

                // Draw sweeping red timeline cursor needle (8px wide)
                float cursorX = barX + timingBarValue * barWidth;
                GUI.color = new Color(1.0f, 0.15f, 0.15f, 1.0f);
                GUI.DrawTexture(new Rect(cursorX - 4f, barY - 7f, 8f, barHeight + 14f), Texture2D.whiteTexture);
                GUI.color = new Color(1.0f, 1.0f, 0.4f, 1.0f);
                GUI.DrawTexture(new Rect(cursorX - 1.25f, barY - 7f, 2.5f, barHeight + 14f), Texture2D.whiteTexture);
                GUI.color = Color.white;

                GUIStyle legendStyle = new GUIStyle(GUI.skin.label) { richText = true, fontSize = 13, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                GUI.Label(new Rect(barX, barY + barHeight + 8f, barWidth, 38f), "<color=#fde047><b>TIMED HIT NODES [E] -> [Q] -> [E]</b></color>\n<size=12><color=#fef08a>👉 TAP <b>[E]</b> OR <b>[Q]</b> WHEN NEEDLE PASSES THROUGH TARGET NODES!</color></size>", legendStyle);
            }
            else if (activeQteType == QteType.RuneDrawing)
            {
                // Update click checkpoints to float dynamically around the character's head
                Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
                float headX = screenPos.x;
                float headY = Screen.height - screenPos.y - 50f;
                qteTracePoints[0] = new Vector2(headX - 60f, headY + 30f); // bottom left
                qteTracePoints[1] = new Vector2(headX, headY - 50f);      // top peak
                qteTracePoints[2] = new Vector2(headX + 60f, headY + 30f); // bottom right

                GUIStyle glyphBoxStyle = new GUIStyle(GUI.skin.box);
                glyphBoxStyle.fontSize = 20;
                glyphBoxStyle.fontStyle = FontStyle.Bold;
                glyphBoxStyle.alignment = TextAnchor.MiddleCenter;

                for (int i = 0; i < 3; i++)
                {
                    Vector2 pt = qteTracePoints[i];
                    Rect r = new Rect(pt.x - 23f, pt.y - 23f, 46f, 46f);

                    if (i == currentTraceIndex)
                    {
                        GUI.color = new Color(0.2f, 0.95f, 0.4f); // Active target
                    }
                    else if (i < currentTraceIndex)
                    {
                        GUI.color = new Color(0.2f, 0.85f, 1.0f); // Already hit
                    }
                    else
                    {
                        GUI.color = Color.white; // Pending
                    }

                    GUI.Box(r, (i + 1).ToString(), glyphBoxStyle);
                }
                GUI.color = Color.white;

                GUIStyle promptStyle = new GUIStyle(GUI.skin.label) { richText = true, fontSize = 13, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                GUI.Label(new Rect(qteX, qteY + 60f, qteWidth, 32f), "<color=#fef08a>👉 CLICK NUMBERED TARGET CHECKPOINTS 1 -> 2 -> 3 WITH MOUSE!</color>", promptStyle);
            }
            else if (activeQteType == QteType.OsuTarget)
            {
                if (qteOsuCurrentNode < 3)
                {
                    GUIStyle osuBoxStyle = new GUIStyle(GUI.skin.box);
                    osuBoxStyle.fontSize = 18;
                    osuBoxStyle.alignment = TextAnchor.MiddleCenter;

                    // Draw approach spots dynamically over the scene
                    for (int i = 0; i < 3; i++)
                    {
                        Vector2 pt = qteOsuNodes[i];
                        if (i == qteOsuCurrentNode)
                        {
                            // Active core target circle (46px diameter)
                            Rect coreRect = new Rect(pt.x - 23f, pt.y - 23f, 46f, 46f);
                            GUI.color = new Color(0.2f, 0.95f, 0.4f);
                            GUI.Box(coreRect, "🎯", osuBoxStyle);

                            // Shrinking approach ring
                            float currentScale = qteOsuApproachScale[i];
                            float size = 46f * currentScale;
                            Rect approachRect = new Rect(pt.x - size / 2f, pt.y - size / 2f, size, size);

                            float timingDiff = Mathf.Abs(currentScale - 1.0f);
                            GUI.color = timingDiff <= 0.15f ? Color.cyan : (timingDiff <= 0.35f ? Color.green : Color.yellow);
                            GUI.Box(approachRect, "");
                        }
                        else
                        {
                            // Inactive targets
                            Rect r = new Rect(pt.x - 14f, pt.y - 14f, 28f, 28f);
                            GUI.color = i < qteOsuCurrentNode ? Color.cyan : Color.gray;
                            GUI.Box(r, "");
                        }
                    }
                    GUI.color = Color.white;

                    GUIStyle promptStyle = new GUIStyle(GUI.skin.label) { richText = true, fontSize = 13, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                    GUI.Label(new Rect(qteX, qteY + 60f, qteWidth, 32f), "<color=#fef08a>👉 CLICK THE TARGET WITH MOUSE AS THE APPROACH RING COLLAPSES!</color>", promptStyle);
                }
            }

            // Compact battle status footer so player can track HP during skill checks without needing the full bottom HUD
            if (playerCombatState != null && monsterCombatState != null)
            {
                GUIStyle miniStatusStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 11,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter,
                    richText = true
                };
                string heroHpTag = $"<color=#4ade80>Hero: {playerCombatState.currentHP}/{playerCombatState.maxHP} HP</color>";
                string bossHpTag = $"<color=#f87171>{monsterCombatState.name}: {monsterCombatState.currentHP}/{monsterCombatState.maxHP} HP</color>";
                GUI.Label(new Rect(qteX, qteY + qteHeight - 17f, qteWidth, 18f), $"{heroHpTag}    •    {bossHpTag}", miniStatusStyle);
            }
        }

        private void StartCastBuffQte()
        {
            if (!playerHasAction)
            {
                Debug.LogWarning("[Combat] No Action remaining this turn!");
                return;
            }
            playerHasAction = false;

            activeQteType = QteType.RuneSequence;
            qteRuneRequired = new string[] { "ᛒ", "ᚦ" }; // Blessing: Life (ᛒ) + Shield (ᚦ)
            qteRuneSelected.Clear();
            
            qteDuration = 5.0f; // 5 seconds to solve once started
            qteTimer = qteDuration;
            currentQteResult = QteResult.None;
            isQteResolutionPending = false;
            pendingQteAction = PendingActionType.CastBuff;
            qteTimeSpent = 0f;
            qteBounceCount = 0;
            qteDecayMultiplier = 1.0f;
            qtePatternErrors = 0;

            EnterQtePrepPhase(
                "ᛒ HEALING BLESSING - RUNE RECOGNITION",
                "🖱️ SWITCH TO MOUSE",
                "A row of 5 ancient rune buttons will appear above your hero.\n\n" +
                "• Required formula: <b>Life (ᛒ)</b> + <b>Shield (ᚦ)</b>.\n" +
                "• <b>Click rune buttons [ᛒ] and [ᚦ] with your mouse</b> to seal the blessing.\n" +
                "• Grants +1d4 to all rolls for 3 turns and heals 1d8 HP!",
                "Switch your hand to the mouse to click the rune buttons."
            );
        }

        private void SelectRune(string rune)
        {
            if (qteRuneSelected.Contains(rune)) return; // already selected

            bool isCorrect = false;
            foreach (var req in qteRuneRequired)
            {
                if (req == rune) isCorrect = true;
            }

            if (isCorrect)
            {
                qteRuneSelected.Add(rune);
                Debug.Log($"🎯 [Rune Choice] Correct rune selected: {rune} ({qteRuneSelected.Count}/{qteRuneRequired.Length})");
                if (qteRuneSelected.Count >= qteRuneRequired.Length)
                {
                    // Full success!
                    qteSpeedBonusMultiplier = 1.0f;
                    ResolveQte(QteResult.Perfect);
                }
            }
            else
            {
                qtePatternErrors++;
                Debug.LogWarning($"💥 [Rune Choice] Incorrect rune selected: {rune}! Errors: {qtePatternErrors}");
            }
        }

        private void ExecuteQteCastBuff()
        {
            if (currentQteResult == QteResult.Perfect)
            {
                Debug.Log("✨ PERFECT BLESSING! Casting adds +1d4 to all rolls for 3 turns, and heals you for 1d8 HP!");
                int heal = UnityEngine.Random.Range(1, 9);
                playerCombatState.currentHP = Mathf.Min(playerCombatState.maxHP, playerCombatState.currentHP + heal);
                Debug.Log($"[Spell] Healed for {heal} HP! Current HP: {playerCombatState.currentHP}/{playerCombatState.maxHP}");
            }
            else if (currentQteResult == QteResult.NormalSuccess)
            {
                Debug.Log("✨ BLESSING SUCCESS! Cast blessing adds +1d4 to all rolls for 3 turns.");
            }
            else // QteResult.Fail
            {
                int backlash = UnityEngine.Random.Range(1, 5);
                playerCombatState.currentHP = Mathf.Max(0, playerCombatState.currentHP - backlash);
                playerCombatState.isStaggered = true;
                Debug.LogError($"💥 RUTHLESS SPELL BACKFIRE! Took {backlash} psychic damage and got Staggered next turn!");

                if (playerCombatState.currentHP <= 0)
                {
                    playerCombatState.isDying = true;
                    playerCombatState.deathSaveSuccesses = 0;
                    playerCombatState.deathSaveFailures = 0;
                    Debug.LogWarning("💥 Caster has dropped to 0 HP from psychic backlash!");
                }
            }
        }

        private void StartOsuClickQte()
        {
            if (!playerHasAction)
            {
                Debug.LogWarning("[Combat] No Action remaining this turn!");
                return;
            }
            playerHasAction = false;

            activeQteType = QteType.OsuTarget;
            qteOsuCurrentNode = 0;
            qteOsuSuccessHits = 0;
            qteOsuAccuracySum = 0f;
            qteDuration = 4.0f; // 1.3s per weak spot target once started
            qteTimer = qteDuration;
            currentQteResult = QteResult.None;
            isQteResolutionPending = false;
            pendingQteAction = PendingActionType.Strike; // Ranger sniper strike!
            qteTimeSpent = 0f;
            qteBounceCount = 0;
            qteDecayMultiplier = 1.0f;
            qteSpeedBonusMultiplier = 1.0f;

            // Define 3 weak point click positions on screen relative to monster's actual world position
            Vector3 monsterWorldPos = monsterTransform != null ? monsterTransform.position + Vector3.up * 1.0f : new Vector3(3f, 1.0f, 3f);
            Vector3 monsterScreen = Camera.main != null ? Camera.main.WorldToScreenPoint(monsterWorldPos) : new Vector3(Screen.width / 2f, Screen.height / 2f, 5f);
            float screenH = Screen.height;

            // Spot 1: Head (slightly above center)
            qteOsuNodes[0] = new Vector2(monsterScreen.x - 20f, screenH - monsterScreen.y - 65f);
            qteOsuApproachScale[0] = 2.0f;

            // Spot 2: Chest (center)
            qteOsuNodes[1] = new Vector2(monsterScreen.x, screenH - monsterScreen.y - 15f);
            qteOsuApproachScale[1] = 2.0f;

            // Spot 3: Limb (bottom right leg)
            qteOsuNodes[2] = new Vector2(monsterScreen.x + 35f, screenH - monsterScreen.y + 35f);
            qteOsuApproachScale[2] = 2.0f;

            EnterQtePrepPhase(
                "🎯 SNIPER PRECISION - WEAK SPOT CLICKER",
                "🖱️ SWITCH TO MOUSE",
                "3 weak point targets will appear over Chuckles (Head, Chest, Leg).\n\n" +
                "• An outer approach ring shrinks toward each target core.\n" +
                "• <b>Click each target circle with your MOUSE</b> exactly when the shrinking ring aligns!",
                "Move your hand from the keyboard over to your mouse before starting."
            );
        }

        private void StartRuneDrawingQte()
        {
            activeQteType = QteType.RuneDrawing;
            qteDuration = 2.5f;
            qteTimer = qteDuration;
            currentTraceIndex = 0;
            qteTimeSpent = 0f;
            qteSpeedBonusMultiplier = 1.0f;
            currentQteResult = QteResult.None;
            isQteResolutionPending = false;
            pendingQteAction = PendingActionType.CastSpell; // resolves to spell cast!
            
            // Define 3 triangular screen-space coordinates for tracing relative to screen center
            float cenX = Screen.width / 2f;
            float cenY = Screen.height / 2f - 40f;
            qteTracePoints[0] = new Vector2(cenX - 50f, cenY + 30f); // bottom left
            qteTracePoints[1] = new Vector2(cenX, cenY - 50f);      // top peak
            qteTracePoints[2] = new Vector2(cenX + 50f, cenY + 30f); // bottom right
            
            EnterQtePrepPhase(
                "🪄 RUNIC GLYPH TRACING",
                "🖱️ SWITCH TO MOUSE",
                "3 glowing arcane checkpoints will form a triangular circle around your hero.\n\n" +
                "• <b>Move your mouse and CLICK checkpoints 1 -> 2 -> 3 in order</b>.\n" +
                "• Completing the trace quickly grants up to +50% bonus damage!",
                "Take hold of your mouse and get ready to click."
            );
        }

        private string GenerateRandomPattern(string pool, int length)
        {
            string res = "";
            for (int i = 0; i < length; i++)
            {
                res += pool[UnityEngine.Random.Range(0, pool.Length)];
            }
            return res;
        }

        private void StartTauntPatternQte()
        {
            if (!playerHasBonusAction)
            {
                Debug.LogWarning("[Combat] No Bonus Action remaining this turn!");
                return;
            }
            playerHasBonusAction = false;

            activeQteType = QteType.RuneSequence;
            inComboPhase = false;
            qtePatternMaxKeys = 8;
            qteTargetPattern = GenerateRandomPattern("QE", qtePatternMaxKeys);
            qtePatternProgress = 0;
            qtePatternErrors = 0;
            qteDuration = 4.0f;
            qteTimer = qteDuration;
            qteTimeSpent = 0f;
            qteSpeedBonusMultiplier = 1.0f;
            currentQteResult = QteResult.None;
            isQteResolutionPending = false;
            pendingQteAction = PendingActionType.Taunt; // resolves to Taunt!
            
            EnterQtePrepPhase(
                "🗣️ MARTIAL TAUNT - QE SEQUENCE",
                "⌨️ KEYBOARD [Q] and [E]",
                $"A string of 8 characters will appear:\n\n" +
                "• <b>[Q]</b> (Red) and <b>[E]</b> (Cyan).\n" +
                "• Type the letters quickly to rattle the monster and reduce its AC by -2!",
                "Place your fingers on Q and E."
            );
        }

        private void StartRuneSequencePatternQte()
        {
            if (!playerHasAction)
            {
                Debug.LogWarning("[Combat] No Action remaining this turn!");
                return;
            }
            playerHasAction = false;

            activeQteType = QteType.RuneSequence;
            inComboPhase = false;
            qtePatternMaxKeys = 10;
            qteTargetPattern = GenerateRandomPattern("QER", qtePatternMaxKeys);
            qtePatternProgress = 0;
            qtePatternErrors = 0;
            qteDuration = 4.5f;
            qteTimer = qteDuration;
            qteTimeSpent = 0f;
            qteSpeedBonusMultiplier = 1.0f;
            currentQteResult = QteResult.None;
            isQteResolutionPending = false;
            pendingQteAction = PendingActionType.CastSpell; // resolves to Spell!
            
            EnterQtePrepPhase(
                "⚡ ARCANE RUNES - QER PATTERN SEQUENCE",
                "⌨️ KEYBOARD [Q] [E] [R]",
                $"A 10-key sequence of runes will appear:\n\n" +
                "• <b>[Q]</b> (Red), <b>[E]</b> (Cyan), and <b>[R]</b> (Yellow).\n" +
                "• Type each letter from left to right as fast as you can!",
                "Place your left fingers on keys Q, E, and R."
            );
        }

        private void StartTauntQte()
        {
            if (!playerHasBonusAction)
            {
                Debug.LogWarning("[Combat] No Bonus Action remaining this turn!");
                return;
            }
            playerHasBonusAction = false;

            activeQteType = QteType.ButtonMash; // reuse to run rhythm sweep
            qteDuration = 1.8f;
            qteTimer = qteDuration;
            timingBarValue = 0f;
            currentTauntNode = 0;
            tauntSuccessHits = 0;
            tauntAccuracyPct = 1.0f;
            currentQteResult = QteResult.None;
            isQteResolutionPending = false;
            pendingQteAction = PendingActionType.Taunt;

            EnterQtePrepPhase(
                "🗣️ MARTIAL TAUNT - TIMED RHYTHM",
                "⌨️ KEYBOARD [E] and [Q]",
                "A timeline bar will sweep across 3 rhythmic prompt nodes:\n\n" +
                "• Node 1: Tap <b>[E]</b> | Node 2: Tap <b>[Q]</b> | Node 3: Tap <b>[E]</b>.\n" +
                "• Tap each key exactly when the moving needle reaches the letter box.",
                "Place your fingers on keys E and Q."
            );
        }

        private void ExecuteQteTaunt()
        {
            if (currentQteResult == QteResult.Perfect)
            {
                monsterCombatState.isTaunted = true;
                Debug.Log($"⚔️ PERFECT ROAR! Timed Taunt rhythm succeeded with 100% accuracy! Chuckles is TAUNTED (Wisdom DC 16). Attacks against anyone else have disadvantage!");
            }
            else if (currentQteResult == QteResult.NormalSuccess)
            {
                monsterCombatState.isTaunted = true;
                Debug.Log($"⚔️ TAUNT SUCCESS! Timed Taunt rhythm succeeded with {tauntAccuracyPct:P0} accuracy! Chuckles is taunted (Wisdom DC 13).");
            }
            else // QteResult.Fail
            {
                monsterEnraged = true;
                Debug.LogWarning($"💥 TAUNT RHYTHM FAILED! Accuracy: {tauntAccuracyPct:P0}. Chuckles is ENRAGED and gets Advantage on its next attack!");
            }
        }

        private void RecalculateSpellAiming()
        {
            highlightedCells.Clear();
            Vector3Int monsterPos = monsterCombatState.gridPosition;
            Vector3Int playerPos = playerCombatState.gridPosition;
            Vector3Int direction = monsterPos - playerPos;

            switch (currentSpellShapeIndex)
            {
                case 0: // Sphere / Blast (Radius 2 around monster)
                    highlightedCells = combatSystem.CalculateAoE(AbilityAoEShape.Blast, monsterPos, 2);
                    break;
                case 1: // Cone (Radius 3 from player)
                    highlightedCells = combatSystem.CalculateAoE(AbilityAoEShape.Cone, playerPos, 3, direction);
                    break;
                case 2: // Line (Length 5 from player)
                    highlightedCells = combatSystem.CalculateAoE(AbilityAoEShape.Line, playerPos, 5, direction);
                    break;
                case 3: // Zig-Zag (Length 4 from player)
                    highlightedCells = combatSystem.CalculateAoE(AbilityAoEShape.ZigZag, playerPos, 4, direction);
                    break;
            }

            // Recalculate collateral warnings
            collateralWarnings.Clear();
            foreach (var cell in highlightedCells)
            {
                if (cell == playerPos && aimingType != "Buff")
                {
                    collateralWarnings.Add($"⚠️ PLAYER at [{cell.x}, {cell.y}, {cell.z}] (SELF DAMAGE danger!)");
                }
                if (cell == new Vector3Int(2, 0, 2))
                {
                    collateralWarnings.Add($"💥 BARRELS at [2, 0, 2] (Explosive Hazard!)");
                }
                if (cell == new Vector3Int(4, 0, 3))
                {
                    collateralWarnings.Add($"💥 BARRICADE at [4, 0, 3] (Destructible Obstacle)");
                }
            }
        }

        private void EnterAimingMode(string type)
        {
            isAimingAttack = true;
            aimingType = type;
            currentSpellShapeIndex = 0; // default to Sphere
            highlightedCells.Clear();

            if (type == "Spell")
            {
                RecalculateSpellAiming();
            }
            else
            {
                switch (type)
                {
                    case "Strike":
                        if (combatSystem != null && monsterTransform != null)
                        {
                            highlightedCells.AddRange(combatSystem.GetOccupiedCells(monsterTransform.position, 0.75f, 2.0f));
                        }
                        else if (monsterCombatState != null)
                        {
                            highlightedCells.Add(monsterCombatState.gridPosition);
                        }
                        break;
                    case "Buff":
                        highlightedCells = combatSystem.CalculateAoE(AbilityAoEShape.Blast, playerCombatState.gridPosition, 1);
                        break;
                    case "Taunt":
                        Vector3Int dir = monsterCombatState.gridPosition - playerCombatState.gridPosition;
                        highlightedCells = combatSystem.CalculateAoE(AbilityAoEShape.Cone, playerCombatState.gridPosition, 3, dir);
                        break;
                }
                
                // Clear and scan collateral targets in the prepped aiming voxels
                collateralWarnings.Clear();
                foreach (var cell in highlightedCells)
                {
                    // Self damage threat check
                    if (cell == playerCombatState.gridPosition && type != "Buff")
                    {
                        collateralWarnings.Add($"⚠️ PLAYER at [{cell.x}, {cell.y}, {cell.z}] (SELF DAMAGE danger!)");
                    }
                    
                    // Simulated destructibles inside specific voxel nodes
                    if (cell == new Vector3Int(2, 0, 2))
                    {
                        collateralWarnings.Add($"💥 BARRELS at [2, 0, 2] (Explosive Hazard!)");
                    }
                    if (cell == new Vector3Int(4, 0, 3))
                    {
                        collateralWarnings.Add($"💥 BARRICADE at [4, 0, 3] (Destructible Obstacle)");
                    }
                }
            }
            
            Debug.Log($"[Aiming] prepped target aiming for {type}. Highlighting {highlightedCells.Count} cells with {collateralWarnings.Count} collateral warnings.");
        }

        private void DrawAimingOverlayInterface()
        {
            // 1. Keyboard shortcuts while in aiming mode
            if (AvantrisInput.GetKeyDown(KeyCode.Escape) || AvantrisInput.GetKeyDown(KeyCode.Backspace))
            {
                CancelAimingMode();
                return;
            }

            float physicalDistToMonster = monsterTransform != null ? Vector3.Distance(transform.position, monsterTransform.position) : 999f;
            bool isStrikeInRange = physicalDistToMonster <= 2.5f;

            if (aimingType == "Spell")
            {
                // Tab / Bracket cycles spell shapes
                if (AvantrisInput.GetKeyDown(KeyCode.Tab) || AvantrisInput.GetKeyDown(KeyCode.RightBracket))
                {
                    currentSpellShapeIndex = (currentSpellShapeIndex + 1) % 4;
                    RecalculateSpellAiming();
                }
                else if (AvantrisInput.GetKeyDown(KeyCode.LeftBracket))
                {
                    currentSpellShapeIndex = (currentSpellShapeIndex - 1 + 4) % 4;
                    RecalculateSpellAiming();
                }

                // Confirm mode selection via keyboard
                if (AvantrisInput.GetKeyDown(KeyCode.Return) || AvantrisInput.GetKeyDown(KeyCode.KeypadEnter) || AvantrisInput.GetKeyDown(KeyCode.Alpha1) || AvantrisInput.GetKeyDown(KeyCode.Keypad1))
                {
                    isAimingAttack = false;
                    StartSpellCastQte();
                    return;
                }
                else if (AvantrisInput.GetKeyDown(KeyCode.Alpha2) || AvantrisInput.GetKeyDown(KeyCode.Keypad2))
                {
                    isAimingAttack = false;
                    StartRuneDrawingQte();
                    return;
                }
                else if (AvantrisInput.GetKeyDown(KeyCode.Alpha3) || AvantrisInput.GetKeyDown(KeyCode.Keypad3))
                {
                    isAimingAttack = false;
                    StartRuneSequencePatternQte();
                    return;
                }
            }
            else if (aimingType == "Strike")
            {
                if (isStrikeInRange)
                {
                    if (AvantrisInput.GetKeyDown(KeyCode.Return) || AvantrisInput.GetKeyDown(KeyCode.KeypadEnter) || AvantrisInput.GetKeyDown(KeyCode.Alpha1) || AvantrisInput.GetKeyDown(KeyCode.Keypad1))
                    {
                        isAimingAttack = false;
                        StartOffensiveStrikeQte();
                        return;
                    }
                    else if (AvantrisInput.GetKeyDown(KeyCode.Alpha2) || AvantrisInput.GetKeyDown(KeyCode.Keypad2))
                    {
                        isAimingAttack = false;
                        StartOsuClickQte();
                        return;
                    }
                }
            }
            else if (aimingType == "Buff")
            {
                if (AvantrisInput.GetKeyDown(KeyCode.Return) || AvantrisInput.GetKeyDown(KeyCode.KeypadEnter) || AvantrisInput.GetKeyDown(KeyCode.Alpha1) || AvantrisInput.GetKeyDown(KeyCode.Keypad1))
                {
                    isAimingAttack = false;
                    StartCastBuffQte();
                    return;
                }
            }
            else if (aimingType == "Taunt")
            {
                if (AvantrisInput.GetKeyDown(KeyCode.Return) || AvantrisInput.GetKeyDown(KeyCode.KeypadEnter) || AvantrisInput.GetKeyDown(KeyCode.Alpha1) || AvantrisInput.GetKeyDown(KeyCode.Keypad1))
                {
                    isAimingAttack = false;
                    StartTauntQte();
                    return;
                }
                else if (AvantrisInput.GetKeyDown(KeyCode.Alpha2) || AvantrisInput.GetKeyDown(KeyCode.Keypad2))
                {
                    isAimingAttack = false;
                    StartTauntPatternQte();
                    return;
                }
            }

            float screenWidth = Screen.width;
            float screenHeight = Screen.height;
            float aimWidth = 520f;
            float aimHeight = 440f; // taller and wider panel for details + mini 3D slice voxel preview
            float aimX = (screenWidth - aimWidth) / 2f;
            float aimY = (screenHeight - aimHeight) / 2f - 10f;

            GUI.Box(new Rect(aimX, aimY, aimWidth, aimHeight), "");

            GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
            titleStyle.fontSize = 17;
            titleStyle.fontStyle = FontStyle.Bold;
            titleStyle.alignment = TextAnchor.MiddleCenter;
            titleStyle.normal.textColor = new Color(0.3f, 0.9f, 1.0f);
            GUI.Label(new Rect(aimX + 10f, aimY + 10f, aimWidth - 20f, 26f), $"🎯 TARGET AIMING PREVIEW: {aimingType.ToUpper()} 🎯", titleStyle);

            string cellsText = "<b>Targeted 3D Voxel Cells:</b>\n";
            if (currentGridMode != GridVisibilityMode.None)
            {
                string prefix = currentGridMode == GridVisibilityMode.InteractionOnly ? "[Interact-Only] " : "";
                for (int i = 0; i < Mathf.Min(highlightedCells.Count, 3); i++)
                {
                    Vector3Int cell = highlightedCells[i];
                    cellsText += $"  * {prefix}Cube at [{cell.x}, {cell.y}, {cell.z}]\n";
                }
                if (highlightedCells.Count > 3)
                {
                    cellsText += $"  * ... and {highlightedCells.Count - 3} more cells.\n";
                }
            }
            else
            {
                cellsText += "  * [Grid cubes hidden via Mode Cycle/G key] *\n";
            }

            GUIStyle cellTextStyle = new GUIStyle(GUI.skin.label) { richText = true, fontSize = 12 };
            GUI.Label(new Rect(aimX + 20f, aimY + 36f, aimWidth - 40f, 50f), cellsText, cellTextStyle);

            // Spell Shape Selector / Descriptions
            if (aimingType == "Spell")
            {
                GUI.Label(new Rect(aimX + 20f, aimY + 86f, aimWidth - 40f, 20f), "<b>Select Spell Blast Pattern Shape:</b> (Tab to Cycle)", cellTextStyle);
                int prevIndex = currentSpellShapeIndex;
                currentSpellShapeIndex = GUI.Toolbar(new Rect(aimX + 20f, aimY + 108f, aimWidth - 40f, 28f), currentSpellShapeIndex, new string[] { "Sphere", "Cone", "Line", "Zig-Zag" });
                if (currentSpellShapeIndex != prevIndex)
                {
                    RecalculateSpellAiming();
                }

                string desc = "";
                if (currentSpellShapeIndex == 0) desc = "Axe-Sphere Blast: Fireball explodes in a 2-cube radius sphere (range 3).";
                else if (currentSpellShapeIndex == 1) desc = "Breath Cone: Spray hits 3-cube long cone spread from player (range 3).";
                else if (currentSpellShapeIndex == 2) desc = "Spear Line: Piercing beam travels 5 cubes forward in a line (range 5).";
                else desc = "Forked Zig-Zag: Lightning path zigs alternating forward 4 cubes (range 4).";

                GUI.Label(new Rect(aimX + 20f, aimY + 138f, aimWidth - 40f, 20f), $"<color=#fef08a>{desc}</color>", cellTextStyle);
            }
            else if (aimingType == "Strike")
            {
                if (isStrikeInRange)
                {
                    GUI.Label(new Rect(aimX + 20f, aimY + 98f, aimWidth - 40f, 24f), $"<color=#4ade80><strong>In Range:</strong> Target in melee reach ({physicalDistToMonster:F1}m / 2.5m). Press 1 or Enter to slash!</color>", cellTextStyle);
                }
                else
                {
                    GUI.Label(new Rect(aimX + 20f, aimY + 98f, aimWidth - 40f, 24f), $"<color=#f87171><strong>Out of Range:</strong> Target is {physicalDistToMonster:F1}m away (Melee reach: 2.5m). Press Esc to move closer with WASD.</color>", cellTextStyle);
                }
            }
            else if (aimingType == "Buff")
            {
                GUI.Label(new Rect(aimX + 20f, aimY + 98f, aimWidth - 40f, 24f), "<strong>Aiming details:</strong> Healing aura (range self). Shape: 1-cube radius sphere.", cellTextStyle);
            }
            else if (aimingType == "Taunt")
            {
                GUI.Label(new Rect(aimX + 20f, aimY + 98f, aimWidth - 40f, 24f), "<strong>Aiming details:</strong> Intimidating yell (range 3). Shape: 3-cube long cone.", cellTextStyle);
            }

            // 3D Tactical Multi-Layer Preview (converting Sword & Staff 2D into 3D voxel previews!)
            string groundGrid = "GROUND LAYER (Y=0):\n";
            string elevatedGrid = "ELEVATED LAYER (Y=+1):\n";
            Vector3Int playerPos = playerCombatState.gridPosition;

            // Draw Y = 0 (Ground)
            for (int z = 2; z >= -2; z--)
            {
                string row = "  ";
                for (int x = -2; x <= 2; x++)
                {
                    Vector3Int cell = playerPos + new Vector3Int(x, 0, z);
                    if (cell == playerPos) row += " <color=yellow><strong>[P]</strong></color>";
                    else if (cell == monsterCombatState.gridPosition) row += " <color=red><strong>[M]</strong></color>";
                    else if (highlightedCells.Contains(cell)) row += " <color=cyan><strong>[■]</strong></color>";
                    else row += " [.]";
                }
                groundGrid += row + "\n";
            }

            // Draw Y = +1 (Elevated)
            for (int z = 2; z >= -2; z--)
            {
                string row = "  ";
                for (int x = -2; x <= 2; x++)
                {
                    Vector3Int cell = playerPos + new Vector3Int(x, 1, z);
                    if (cell == playerPos + Vector3Int.up) row += " <color=yellow><strong>[P]</strong></color>";
                    else if (cell == monsterCombatState.gridPosition) row += " <color=red><strong>[M]</strong></color>";
                    else if (highlightedCells.Contains(cell)) row += " <color=cyan><strong>[■]</strong></color>";
                    else row += " [.]";
                }
                elevatedGrid += row + "\n";
            }

            GUIStyle gridStyle = new GUIStyle();
            gridStyle.richText = true;
            gridStyle.fontStyle = FontStyle.Bold;
            gridStyle.fontSize = 11;
            gridStyle.normal.textColor = Color.white;

            // Side-by-side 3D slice boxes
            GUI.Box(new Rect(aimX + 18f, aimY + 162f, 235f, 96f), "");
            GUI.Label(new Rect(aimX + 24f, aimY + 166f, 225f, 90f), groundGrid, gridStyle);

            GUI.Box(new Rect(aimX + 267f, aimY + 162f, 235f, 96f), "");
            GUI.Label(new Rect(aimX + 273f, aimY + 166f, 225f, 90f), elevatedGrid, gridStyle);

            // Display Collateral warnings in light orangish-red if scan detected any
            if (collateralWarnings.Count > 0)
            {
                GUI.color = new Color(1.0f, 0.45f, 0.2f); // Light Orangish-Red
                string warningText = "COLLATERAL DANGER WARNINGS:\n" + string.Join("\n", collateralWarnings.ToArray());
                GUI.Label(new Rect(aimX + 20f, aimY + 266f, aimWidth - 40f, 60f), warningText, cellTextStyle);
                GUI.color = Color.white;
            }

            // Draw confirmations based on targeted action type to select the QTE style
            float btnY = aimY + 348f;
            if (aimingType == "Spell")
            {
                if (GUI.Button(new Rect(aimX + 18f, btnY, 155f, 34f), "[1/Enter] Combo"))
                {
                    isAimingAttack = false;
                    StartSpellCastQte();
                }
                if (GUI.Button(new Rect(aimX + 183f, btnY, 155f, 34f), "[2] Trace"))
                {
                    isAimingAttack = false;
                    StartRuneDrawingQte();
                }
                if (GUI.Button(new Rect(aimX + 347f, btnY, 155f, 34f), "[3] 3-Key QER"))
                {
                    isAimingAttack = false;
                    StartRuneSequencePatternQte();
                }
            }
            else if (aimingType == "Taunt")
            {
                if (GUI.Button(new Rect(aimX + 18f, btnY, 235f, 34f), "[1/Enter] Sweep"))
                {
                    isAimingAttack = false;
                    StartTauntQte();
                }
                if (GUI.Button(new Rect(aimX + 267f, btnY, 235f, 34f), "[2] 2-Key QE"))
                {
                    isAimingAttack = false;
                    StartTauntPatternQte();
                }
            }
            else if (aimingType == "Strike")
            {
                GUI.enabled = isStrikeInRange;
                if (GUI.Button(new Rect(aimX + 18f, btnY, 235f, 34f), "[1/Enter] Physical Strike"))
                {
                    isAimingAttack = false;
                    StartOffensiveStrikeQte();
                }
                if (GUI.Button(new Rect(aimX + 267f, btnY, 235f, 34f), "[2] Sniper (Osu)"))
                {
                    isAimingAttack = false;
                    StartOsuClickQte();
                }
                GUI.enabled = true;
            }
            else // Buff
            {
                if (GUI.Button(new Rect(aimX + 18f, btnY, aimWidth - 36f, 34f), "[1/Enter] Bless Runes"))
                {
                    isAimingAttack = false;
                    StartCastBuffQte();
                }
            }

            if (GUI.Button(new Rect(aimX + 18f, btnY + 40f, aimWidth - 36f, 28f), "Cancel (Esc)"))
            {
                CancelAimingMode();
            }
        }

        private void CancelAimingMode()
        {
            isAimingAttack = false;
            highlightedCells.Clear();
            collateralWarnings.Clear();
            Debug.Log("[Aiming] Canceled attack aiming.");
        }

        private void EvaluateTauntRhythmTap(char pressedKey)
        {
            if (currentTauntNode >= 3) return;

            char expectedKey = currentTauntNode == 1 ? 'Q' : 'E';
            float targetCenter = currentTauntNode == 0 ? 0.25f : (currentTauntNode == 1 ? 0.55f : 0.85f);
            
            // Check if cursor is inside the timing window
            float diff = Mathf.Abs(timingBarValue - targetCenter);
            bool isCorrectKey = pressedKey == expectedKey;

            if (isCorrectKey && diff <= 0.08f)
            {
                tauntSuccessHits++;
                Debug.Log($"🎯 [Taunt Rhythm] Hit Node {currentTauntNode} ({pressedKey})! Timing Diff: {diff:F3}");
            }
            else
            {
                // Penalty: degrades accuracy
                tauntAccuracyPct -= 0.25f;
                Debug.LogWarning($"💥 [Taunt Rhythm] Missed Node {currentTauntNode}! Expected: {expectedKey} at {targetCenter}, Pressed: {pressedKey} at {timingBarValue:F2}");
            }
            
            currentTauntNode++;
        }

        private QteResult EvaluateTauntAccuracy()
        {
            float finalScore = (tauntSuccessHits / 3.0f) * tauntAccuracyPct;
            Debug.Log($"[Taunt QTE] Completed. Hits: {tauntSuccessHits}/3, Accuracy: {tauntAccuracyPct:P0}, Final Score: {finalScore:F2}");

            if (tauntSuccessHits == 3 && tauntAccuracyPct >= 0.9f)
            {
                return QteResult.Perfect;
            }
            else if (tauntSuccessHits >= 1 && tauntAccuracyPct >= 0.4f)
            {
                return QteResult.NormalSuccess;
            }
            else
            {
                return QteResult.Fail;
            }
        }

        private void NextRhythmBeat(bool success)
        {
            if (success) successfulBeatsCount++;
            currentBeatIndex++;

            if (currentBeatIndex >= 3)
            {
                if (successfulBeatsCount == 3) ResolveQte(QteResult.Perfect);
                else if (successfulBeatsCount >= 1) ResolveQte(QteResult.NormalSuccess);
                else ResolveQte(QteResult.Fail);
            }
            else
            {
                // Set up next beat pattern (alternate shrinking/growing)
                qteDuration = 1.2f;
                qteTimer = qteDuration;
                
                if (currentBeatIndex == 1)
                {
                    // Beat 1: Expanding from center (0.5 to 2.0)
                    beatScale = 0.5f;
                    beatDirection = 1.0f;
                }
                else
                {
                    // Beat 2: Shrinking from outside (2.0 to 0.5)
                    beatScale = 2.0f;
                    beatDirection = -1.0f;
                }
                Debug.Log($"[QTE Rhythm] Beat {currentBeatIndex + 1} started! {(beatDirection > 0 ? "EXPANDING" : "SHRINKING")} ring!");
            }
        }

        private static Shader GetSafeShader(bool transparent = false)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Unlit");
            if (s == null) s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) s = Shader.Find("Sprites/Default");
            if (s == null) s = Shader.Find("Unlit/Color");
            if (s == null) s = Shader.Find("Standard");
            return s;
        }

        private static void SetMaterialColorSafe(Material mat, Color col)
        {
            if (mat == null) return;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", col);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", col);
            mat.color = col;
        }

        private static void ConfigureMaterialTransparency(Material mat, Color col)
        {
            if (mat == null) return;
            SetMaterialColorSafe(mat, col);

            // URP transparent properties
            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f); // 1 = Transparent in URP
            if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f); // 0 = Alpha blend
            if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);

            // Standard shader fallback properties
            if (mat.HasProperty("_Mode")) mat.SetFloat("_Mode", 3f);

            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
        }

        private GameObject CreateOutlinedPrimitive(PrimitiveType type, Color innerColor, float scaleOffset = 0.08f, bool isTransparent = false, bool disableColliders = false)
        {
            // Create Parent (Outline Shell) - Colored Black
            GameObject outerGo = GameObject.CreatePrimitive(type);
            outerGo.name = $"Outlined_{type}";
            
            // Set outline material
            Renderer outerRenderer = outerGo.GetComponent<Renderer>();
            if (outerRenderer != null)
            {
                Material outlineMat = outerRenderer.material; // Reuses default pipeline-compatible material!
                if (isTransparent)
                {
                    // Transparent primitives (like measuring cells) should not have an opaque black shell
                    outerRenderer.enabled = false;
                }
                else
                {
                    SetMaterialColorSafe(outlineMat, new Color(0.02f, 0.02f, 0.02f, 1f));
                }
            }

            // Create Inner (Colored Fill)
            GameObject innerGo = GameObject.CreatePrimitive(type);
            innerGo.name = "InnerFill";
            innerGo.transform.SetParent(outerGo.transform);
            innerGo.transform.localPosition = Vector3.zero;
            innerGo.transform.localRotation = Quaternion.identity;
            
            // Scale inner slightly smaller than parent
            innerGo.transform.localScale = new Vector3(1f - scaleOffset, 1f - scaleOffset, 1f - scaleOffset);

            // Set inner material color and transparency
            Renderer innerRenderer = innerGo.GetComponent<Renderer>();
            if (innerRenderer != null)
            {
                Material fillMat = innerRenderer.material; // Reuses default pipeline-compatible material!
                if (isTransparent)
                {
                    ConfigureMaterialTransparency(fillMat, innerColor);
                }
                else
                {
                    SetMaterialColorSafe(fillMat, innerColor);
                }
            }

            // Deactivate and destroy collider structures
            Collider outerCol = outerGo.GetComponent<Collider>();
            Collider innerCol = innerGo.GetComponent<Collider>();

            if (disableColliders)
            {
                if (outerCol != null)
                {
                    outerCol.enabled = false;
                    Destroy(outerCol);
                }
                if (innerCol != null)
                {
                    innerCol.enabled = false;
                    Destroy(innerCol);
                }
            }
            else
            {
                // If colliders are kept, disable only the inner fill collider to prevent overlapping friction
                if (innerCol != null)
                {
                    innerCol.enabled = false;
                    Destroy(innerCol);
                }
            }

            return outerGo;
        }

        private void InitializeUnityVoxelVisuals()
        {
            // Expand flat ground so it covers the entire battle arena (60m x 60m)
            groundObject = GameObject.Find("InfiniteGround");
            if (groundObject == null)
            {
                groundObject = GameObject.Find("[Voxel Combat Ground]");
            }
            if (groundObject == null)
            {
                groundObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
                groundObject.name = "[Voxel Combat Ground]";
                groundObject.transform.position = new Vector3(10f, -0.1f, 10f);
                groundObject.transform.localScale = new Vector3(60f, 0.2f, 60f);
                
                Renderer groundRenderer = groundObject.GetComponent<Renderer>();
                if (groundRenderer != null)
                {
                    Material groundMat = new Material(GetSafeShader(false));
                    SetMaterialColorSafe(groundMat, new Color(0.08f, 0.09f, 0.18f, 1f));
                    groundRenderer.sharedMaterial = groundMat;
                }
            }
            else
            {
                // Ensure existing ground is large enough to span the whole battle world
                if (groundObject.name == "[Voxel Combat Ground]")
                {
                    groundObject.transform.position = new Vector3(10f, -0.1f, 10f);
                    groundObject.transform.localScale = new Vector3(60f, 0.2f, 60f);
                }
            }

            // Clean up any legacy placeholder capsule/cube so they never obscure actual character models
            var legacyCapsule = GameObject.Find("[Player Visual Capsule]");
            if (legacyCapsule != null) Destroy(legacyCapsule);
            var legacyCube = GameObject.Find("[Monster Visual Cube]");
            if (legacyCube != null) Destroy(legacyCube);
            playerVisualObject = null;
            monsterVisualObject = null;

            // Ensure player character renderer remains visible
            var pRend = GetComponent<MeshRenderer>();
            if (pRend != null) pRend.enabled = true;

            // Clean up any old individual grid cell objects from earlier passes
            foreach (var kvp in voxelCellDataMap)
            {
                if (kvp.Value != null && kvp.Value.gameObject != null)
                {
                    Destroy(kvp.Value.gameObject);
                }
            }
            voxelCellDataMap.Clear();
            gridCellVisuals.Clear();

            // Build Procedural Line Mesh for the Entire World Grid (Minecraft F3+G Style)
            // Covers a massive radius around player (192m x 192m = 144 chunks) extending high into sky and ground
            float cSize = combatSystem != null ? combatSystem.cellSize : 1.0f; // 1.0m per voxel cube
            int chunkBlocks = 16;
            float chunkSize = chunkBlocks * cSize; // 16m per chunk
            int chunkRadius = 6; // 6 chunks in each direction = 12 chunks = 192m span
            int rangeBlocks = chunkRadius * chunkBlocks; // 96 blocks in each direction (-96 to +96)
            int minX = -rangeBlocks;
            int maxX = rangeBlocks;
            int minZ = -rangeBlocks;
            int maxZ = rangeBlocks;
            
            // Vertical extent: spans from underground (-16m) up to the sky (+64m)
            float groundY = 0f;
            float skyY = 64f * cSize;
            float deepY = -16f * cSize;

            List<Vector3> linePoints = new List<Vector3>();
            List<Color> lineColors = new List<Color>();
            List<int> lineIndices = new List<int>();

            // Authentic Minecraft F3+G Colors
            Color chunkBorderColor = new Color(1.0f, 0.85f, 0.15f, 0.85f); // Bright Gold/Yellow chunk border lines
            Color chunkCornerColor = new Color(0.25f, 0.60f, 1.0f, 0.95f); // Vibrant Electric Blue chunk corner pillars
            Color subChunkColor    = new Color(1.0f, 0.70f, 0.10f, 0.45f); // Sub-chunk section horizontal rings (every 16m)
            Color blockGridColor   = new Color(0.22f, 0.70f, 1.0f, 0.28f); // Crisp subtle Cyan block lines
            Color groundAccentColor= new Color(0.38f, 0.88f, 1.0f, 0.55f); // Ground grid emphasis (Y = 0)

            void AddLine(Vector3 start, Vector3 end, Color col)
            {
                int idx = linePoints.Count;
                linePoints.Add(start);
                linePoints.Add(end);
                lineColors.Add(col);
                lineColors.Add(col);
                lineIndices.Add(idx);
                lineIndices.Add(idx + 1);
            }

            // 1. Full 1m x 1m Ground Block Grid (Y = 0) across entire 192m x 192m world
            for (int z = minZ; z <= maxZ; z++)
            {
                float zPos = z * cSize;
                Color col = (z % 16 == 0) ? chunkBorderColor : groundAccentColor;
                AddLine(new Vector3(minX * cSize, groundY, zPos), new Vector3(maxX * cSize, groundY, zPos), col);
            }
            for (int x = minX; x <= maxX; x++)
            {
                float xPos = x * cSize;
                Color col = (x % 16 == 0) ? chunkBorderColor : groundAccentColor;
                AddLine(new Vector3(xPos, groundY, minZ * cSize), new Vector3(xPos, groundY, maxZ * cSize), col);
            }

            // 2. Immediate 3D Block Grid around the player (at Y = -2, -1, 1, 2, 3, 4, 8)
            int localBlockRange = 32; // 64m x 64m immediate block detail
            int[] detailYLevels = new int[] { -2, -1, 1, 2, 3, 4, 8 };
            for (int i = 0; i < detailYLevels.Length; i++)
            {
                float yPos = detailYLevels[i] * cSize;
                for (int z = -localBlockRange; z <= localBlockRange; z++)
                {
                    float zPos = z * cSize;
                    Color col = (z % 16 == 0) ? chunkBorderColor : blockGridColor;
                    AddLine(new Vector3(-localBlockRange * cSize, yPos, zPos), new Vector3(localBlockRange * cSize, yPos, zPos), col);
                }
                for (int x = -localBlockRange; x <= localBlockRange; x++)
                {
                    float xPos = x * cSize;
                    Color col = (x % 16 == 0) ? chunkBorderColor : blockGridColor;
                    AddLine(new Vector3(xPos, yPos, -localBlockRange * cSize), new Vector3(xPos, yPos, localBlockRange * cSize), col);
                }
            }

            // 3. Sub-Chunk Section Rings across entire 192m world (at Y = -16, 16, 32, 48, 64)
            int[] subChunkY = new int[] { -16, 16, 32, 48, 64 };
            for (int s = 0; s < subChunkY.Length; s++)
            {
                float yPos = subChunkY[s] * cSize;
                for (int z = minZ; z <= maxZ; z += 16)
                {
                    AddLine(new Vector3(minX * cSize, yPos, z * cSize), new Vector3(maxX * cSize, yPos, z * cSize), subChunkColor);
                }
                for (int x = minX; x <= maxX; x += 16)
                {
                    AddLine(new Vector3(x * cSize, yPos, minZ * cSize), new Vector3(x * cSize, yPos, maxZ * cSize), subChunkColor);
                }
            }

            // 4. Tall Vertical Chunk Boundary & Corner Pillars (from Y = -16m deep up to +64m sky)
            for (int x = minX; x <= maxX; x += 16)
            {
                float xPos = x * cSize;
                for (int z = minZ; z <= maxZ; z += 16)
                {
                    float zPos = z * cSize;
                    // Blue pillar at every chunk corner (just like Minecraft F3+G!)
                    AddLine(new Vector3(xPos, deepY, zPos), new Vector3(xPos, skyY, zPos), chunkCornerColor);
                }
            }

            // Vertical lines along chunk boundary walls (every 4m along X and Z chunk edges)
            for (int x = minX; x <= maxX; x += 16)
            {
                float xPos = x * cSize;
                for (int z = minZ; z <= maxZ; z += 4)
                {
                    if (z % 16 != 0) // Skip corners (already blue)
                    {
                        AddLine(new Vector3(xPos, deepY, z * cSize), new Vector3(xPos, skyY, z * cSize), chunkBorderColor);
                    }
                }
            }
            for (int z = minZ; z <= maxZ; z += 16)
            {
                float zPos = z * cSize;
                for (int x = minX; x <= maxX; x += 4)
                {
                    if (x % 16 != 0) // Skip corners (already blue)
                    {
                        AddLine(new Vector3(x * cSize, deepY, zPos), new Vector3(x * cSize, skyY, zPos), chunkBorderColor);
                    }
                }
            }

            // 5. Vertical 1m block lines in player's immediate zone (-20 to +20 blocks, Y = 0 to 4)
            int nearRange = 20;
            for (int x = -nearRange; x <= nearRange; x++)
            {
                float xPos = x * cSize;
                for (int z = -nearRange; z <= nearRange; z++)
                {
                    // Skip if it's already a chunk boundary or corner
                    if (x % 16 == 0 || z % 16 == 0) continue;
                    float zPos = z * cSize;
                    AddLine(new Vector3(xPos, groundY, zPos), new Vector3(xPos, 4f * cSize, zPos), blockGridColor);
                }
            }

            if (worldGridMesh == null)
            {
                worldGridMesh = new Mesh();
                worldGridMesh.name = "WorldBattleGridLines";
            }
            else
            {
                worldGridMesh.Clear();
            }
            worldGridMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            worldGridMesh.SetVertices(linePoints);
            worldGridMesh.SetColors(lineColors);
            worldGridMesh.SetIndices(lineIndices.ToArray(), MeshTopology.Lines, 0);
            worldGridMesh.UploadMeshData(false);

            if (worldGridMeshObject == null)
            {
                worldGridMeshObject = GameObject.Find("[World Battle Grid Mesh]");
                if (worldGridMeshObject == null)
                {
                    worldGridMeshObject = new GameObject("[World Battle Grid Mesh]");
                }
            }
            worldGridMeshFilter = worldGridMeshObject.GetComponent<MeshFilter>();
            if (worldGridMeshFilter == null) worldGridMeshFilter = worldGridMeshObject.AddComponent<MeshFilter>();
            worldGridMeshFilter.sharedMesh = worldGridMesh;

            worldGridMeshRenderer = worldGridMeshObject.GetComponent<MeshRenderer>();
            if (worldGridMeshRenderer == null) worldGridMeshRenderer = worldGridMeshObject.AddComponent<MeshRenderer>();

            if (worldGridLineMaterial == null)
            {
                Shader lineShader = Shader.Find("Sprites/Default") ?? Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
                worldGridLineMaterial = new Material(lineShader);
                worldGridLineMaterial.color = Color.white; // Multiplies with Minecraft-style vertex colors
                worldGridLineMaterial.renderQueue = 3100;
            }
            worldGridMeshRenderer.sharedMaterial = worldGridLineMaterial;
            worldGridMeshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            worldGridMeshRenderer.receiveShadows = false;
            worldGridMeshObject.SetActive(false);

            // Create shared materials for the dynamic interacted voxel highlight pool
            if (highlightFillMaterial == null)
            {
                Shader fillShader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color");
                if (fillShader != null)
                {
                    highlightFillMaterial = new Material(fillShader);
                }
                else
                {
                    var tempCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    highlightFillMaterial = new Material(tempCube.GetComponent<Renderer>().sharedMaterial);
                    Destroy(tempCube);
                }
                ConfigureMaterialTransparency(highlightFillMaterial, new Color(1f, 1f, 1f, 0.25f));
            }
            if (highlightLineMaterial == null)
            {
                Shader lineShader = Shader.Find("Sprites/Default") ?? Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
                highlightLineMaterial = new Material(lineShader);
            }
        }

        private HighlightCellInstance GetOrCreateHighlightInstance(int index)
        {
            while (highlightCellPool.Count <= index)
            {
                int i = highlightCellPool.Count;
                GameObject root = new GameObject($"[Voxel Highlight Cell {i}]");
                
                LineRenderer lr = root.AddComponent<LineRenderer>();
                lr.useWorldSpace = false;
                lr.startWidth = 0.024f;
                lr.endWidth = 0.024f;
                lr.positionCount = 16;
                lr.SetPositions(BoxWireframePoints);
                lr.material = highlightLineMaterial;
                lr.receiveShadows = false;
                lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

                GameObject fillObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                fillObj.name = "InnerFill";
                fillObj.transform.SetParent(root.transform);
                fillObj.transform.localPosition = Vector3.zero;
                fillObj.transform.localRotation = Quaternion.identity;
                fillObj.transform.localScale = Vector3.one * 0.98f;
                Destroy(fillObj.GetComponent<Collider>());

                Renderer fillRend = fillObj.GetComponent<Renderer>();
                fillRend.material = new Material(highlightFillMaterial);
                fillRend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                fillRend.receiveShadows = false;

                root.SetActive(false);
                highlightCellPool.Add(new HighlightCellInstance
                {
                    rootObject = root,
                    lineRenderer = lr,
                    fillRenderer = fillRend
                });
            }
            return highlightCellPool[index];
        }

        private void SpawnStaticObstacleVisual(int x, int y, int z, Color color, string name)
        {
            float cSize = combatSystem != null ? combatSystem.cellSize : 1.0f;
            GameObject obs = CreateOutlinedPrimitive(PrimitiveType.Cube, color, 0.08f);
            obs.name = name;
            obs.transform.position = new Vector3(x * cSize + cSize * 0.5f, y * cSize + cSize * 0.5f, z * cSize + cSize * 0.5f);
            obs.transform.localScale = new Vector3(cSize * 0.9f, cSize * 0.9f, cSize * 0.9f);
        }

        private void UpdateUnityVoxelVisuals()
        {
            float cSize = combatSystem != null ? combatSystem.cellSize : 1.0f;

            // During skill checks, temporarily close 3D world grid lines and voxel highlights
            // so the player has zero visual overlap or distraction and can see everything clearly
            bool isSkillCheckActive = (activeQteType != QteType.None);
            bool isGridActive = (currentGridMode == GridVisibilityMode.All || isWorldGridToggled);
            bool showGridMesh = isGridActive && !isSkillCheckActive;
            bool showHighlights = isGridCombatActive && (currentGridMode != GridVisibilityMode.None) && !isSkillCheckActive;

            if (worldGridMeshObject != null)
            {
                worldGridMeshObject.SetActive(showGridMesh);

                if (showGridMesh)
                {
                    // Snap the grid mesh position to integer multiples of chunkSize (16m) around the player.
                    // Because all mesh lines and chunk borders have 16m periodicity, snapping by 16m locks every line
                    // permanently to absolute world coordinates (0, 1, 2, ... 16, 32, 48), with ZERO jitter or sliding,
                    // allowing the Minecraft-style chunk and block grid to seamlessly fill the entire infinite world!
                    float chunkSize = 16f * cSize;
                    float snapX = Mathf.Floor(transform.position.x / chunkSize) * chunkSize;
                    float snapZ = Mathf.Floor(transform.position.z / chunkSize) * chunkSize;
                    float snapY = Mathf.Floor(transform.position.y / chunkSize) * chunkSize;
                    worldGridMeshObject.transform.position = new Vector3(snapX, snapY, snapZ);
                }
            }

            if (!showHighlights)
            {
                for (int i = 0; i < highlightCellPool.Count; i++)
                {
                    if (highlightCellPool[i] != null && highlightCellPool[i].rootObject != null && highlightCellPool[i].rootObject.activeSelf)
                    {
                        highlightCellPool[i].rootObject.SetActive(false);
                    }
                }
                return;
            }

            Dictionary<Vector3Int, HighlightCellRequest> requests = new Dictionary<Vector3Int, HighlightCellRequest>();

            // 1. Hero Occupied Cells (including all partial cell overlaps!)
            if (playerCombatState != null)
            {
                List<Vector3Int> heroCells = combatSystem != null
                    ? combatSystem.GetOccupiedCells(transform.position, 0.5f, 1.8f)
                    : new List<Vector3Int> { playerCombatState.gridPosition };

                // Clean subtle ground highlight and crisp wireframe (no giant opaque purple/yellow box over hero)
                Color heroFill = new Color(1.0f, 0.9f, 0.1f, 0.06f);
                Color heroLine = new Color(1.0f, 0.95f, 0.3f, 0.90f);
                for (int i = 0; i < heroCells.Count; i++)
                {
                    requests[heroCells[i]] = new HighlightCellRequest { fillColor = heroFill, lineColor = heroLine };
                }
            }

            // 2. Monster / Boss Occupied Cells (including all partial cell overlaps!)
            if (monsterCombatState != null)
            {
                Vector3 mPos = monsterTransform != null ? monsterTransform.position : (combatSystem != null ? combatSystem.GridToWorld(monsterCombatState.gridPosition) : Vector3.zero);
                List<Vector3Int> bossCells = combatSystem != null
                    ? combatSystem.GetOccupiedCells(mPos, 0.75f, 2.0f)
                    : new List<Vector3Int> { monsterCombatState.gridPosition };

                Color bossFill = new Color(1.0f, 0.12f, 0.25f, 0.08f);
                Color bossLine = new Color(1.0f, 0.25f, 0.45f, 0.90f);
                for (int i = 0; i < bossCells.Count; i++)
                {
                    requests[bossCells[i]] = new HighlightCellRequest { fillColor = bossFill, lineColor = bossLine };
                }
            }

            // 3. Highlighted / Targeted / AoE Cells (Spell aim, Melee strike aim, Taunt cone)
            if (highlightedCells != null)
            {
                for (int i = 0; i < highlightedCells.Count; i++)
                {
                    Vector3Int cell = highlightedCells[i];
                    bool isCollateral = false;
                    for (int w = 0; w < collateralWarnings.Count; w++)
                    {
                        if (collateralWarnings[w].Contains($"[{cell.x}, {cell.y}, {cell.z}]"))
                        {
                            isCollateral = true;
                            break;
                        }
                    }

                    Color fillCol;
                    Color lineCol;
                    if (isCollateral)
                    {
                        fillCol = Color.Lerp(new Color(1f, 0.4f, 0f, 0.40f), new Color(1f, 0f, 0f, 0.60f), Mathf.PingPong(Time.time * 4f, 1f));
                        lineCol = new Color(1f, 0.25f, 0f, 0.95f);
                    }
                    else
                    {
                        fillCol = new Color(0.0f, 0.85f, 1.0f, 0.30f);
                        lineCol = new Color(0.3f, 0.95f, 1.0f, 1.0f);
                    }
                    requests[cell] = new HighlightCellRequest { fillColor = fillCol, lineColor = lineCol };
                }
            }

            // Render all active highlight requests using pooled instances
            int reqIndex = 0;
            foreach (var kvp in requests)
            {
                Vector3Int cell = kvp.Key;
                HighlightCellRequest req = kvp.Value;
                HighlightCellInstance inst = GetOrCreateHighlightInstance(reqIndex);

                inst.rootObject.transform.position = new Vector3(cell.x * cSize + cSize * 0.5f, cell.y * cSize + cSize * 0.5f, cell.z * cSize + cSize * 0.5f);
                inst.rootObject.transform.localScale = Vector3.one * cSize;

                inst.lineRenderer.startColor = req.lineColor;
                inst.lineRenderer.endColor = req.lineColor;

                // Only render inner fill if it has visible opacity; otherwise keep it invisible
                if (req.fillColor.a > 0.01f)
                {
                    inst.fillRenderer.enabled = true;
                    SetMaterialColorSafe(inst.fillRenderer.material, req.fillColor);
                }
                else
                {
                    inst.fillRenderer.enabled = false;
                }

                if (!inst.rootObject.activeSelf) inst.rootObject.SetActive(true);
                reqIndex++;
            }

            // Deactivate any unused pooled instances
            for (int i = reqIndex; i < highlightCellPool.Count; i++)
            {
                if (highlightCellPool[i] != null && highlightCellPool[i].rootObject != null && highlightCellPool[i].rootObject.activeSelf)
                {
                    highlightCellPool[i].rootObject.SetActive(false);
                }
            }
        }
    }
}
