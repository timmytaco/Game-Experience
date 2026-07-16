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
        private float cameraPitch = 0f;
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

        void Start()
        {
            controller = GetComponent<CharacterController>();
            currentSpeed = walkSpeed;
            currentStamina = staminaMax;

            // Cursor lock
            Cursor.lockState = CursorLockMode.Locked;

            // Load data
            LoadWorldDatabase();
            InitializeQuestTrees();
        }

        void Update()
        {
            // Ground check
            isGrounded = controller.isGrounded;
            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
            }

            if (controlsEnabled)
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
            if (!isClimbing)
            {
                velocity.y += gravity * Time.deltaTime;
                controller.Move(velocity * Time.deltaTime);
            }

            // Sync States with Animator Parameters
            UpdateAnimatorParameters();
        }

        // =========================================================================
        // 4. THIRD-PERSON MOVEMENT & CAMERA LOOK
        // =========================================================================
        
        private void HandleStandardMovement()
        {
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            // Sprint check
            currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

            Vector3 moveDirection = transform.forward * vertical + transform.right * horizontal;
            if (moveDirection.magnitude > 0.1f)
            {
                controller.Move(moveDirection.normalized * currentSpeed * Time.deltaTime);
            }

            // Jump
            if (Input.GetButtonDown("Jump") && isGrounded)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                if (animator != null) animator.SetTrigger("JumpTrigger");
            }
        }

        private void HandleCameraLook()
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            // Rotate player body left-right
            transform.Rotate(Vector3.up * mouseX);

            // Rotate camera pivot up-down
            cameraPitch -= mouseY;
            cameraPitch = Mathf.Clamp(cameraPitch, -45f, 60f);
            if (cameraPivot != null)
            {
                cameraPivot.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
            }
        }

        // =========================================================================
        // 5. ZELDA BOTW CLIMBING LOGIC
        // =========================================================================
        
        private void CheckForClimbWall()
        {
            RaycastHit hit;
            if (Physics.SphereCast(transform.position, sphereRadius, transform.forward, out hit, climbCheckDistance, climbableLayers))
            {
                // Enter climbing state on wall contact + jump button hold
                if (Input.GetButton("Jump") && currentStamina > 0)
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
            float horiz = Input.GetAxis("Horizontal");
            float vert = Input.GetAxis("Vertical");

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
            // Throw Axe (Left Click)
            if (Input.GetMouseButtonDown(0) && !axeIsFlying && !axeIsRecalling)
            {
                ThrowAxe();
            }
            // Recall Axe (Right Click)
            else if (Input.GetMouseButtonDown(1) && axeIsFlying && !axeIsRecalling)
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
            float moveInputMagnitude = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")).magnitude;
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
    }
}
