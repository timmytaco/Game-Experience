using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;

namespace Avantris.Editor
{
    public static class UnityCliHelper
    {
        [MenuItem("Avantris/CLI/Compile Check")]
        public static void CompileCheck()
        {
            Debug.Log("[UnityCLI] Running compilation integrity check...");
            // Unity compiles code automatically on launch. If we reached this method execution,
            // the codebase has compiled successfully without critical compile blockers.
            Debug.Log("[UnityCLI] Compilation check complete: SUCCESS.");
            EditorApplication.Exit(0);
        }

        [MenuItem("Avantris/CLI/Build Standalone Windows")]
        public static void BuildStandalone()
        {
            Debug.Log("[UnityCLI] Initiating Standalone Windows 64-bit Build process...");
            
            string[] scenes = { "Assets/Scenes/SampleScene.unity" }; // Project's active scene
            string buildPath = "Builds/Windows/AvantrisCombat.exe";
            
            // Generate directory if missing
            string dir = Path.GetDirectoryName(buildPath);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
            buildPlayerOptions.scenes = scenes;
            buildPlayerOptions.locationPathName = buildPath;
            buildPlayerOptions.target = BuildTarget.StandaloneWindows64;
            buildPlayerOptions.options = BuildOptions.None;

            BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[UnityCLI] Build succeeded! Size: {summary.totalSize} bytes. Path: {buildPath}");
                EditorApplication.Exit(0);
            }
            else
            {
                Debug.LogError($"[UnityCLI] Build failed! Total errors: {summary.totalErrors}");
                EditorApplication.Exit(1);
            }
        }

        [MenuItem("Avantris/CLI/Setup Sample Scene")]
        public static void SetupSampleScene()
        {
            Debug.Log("[UnityCLI] Running programmatic scene initialization...");
            
            // Create target scene folder if missing
            string sceneFolder = "Assets/Scenes";
            if (!Directory.Exists(sceneFolder))
            {
                Directory.CreateDirectory(sceneFolder);
            }

            // Create new scene
            string scenePath = "Assets/Scenes/SampleScene.unity";
            var scene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(
                UnityEditor.SceneManagement.NewSceneSetup.DefaultGameObjects, 
                UnityEditor.SceneManagement.NewSceneMode.Single
            );

            // Create giant Ground Plane stretching as far as the eye can see
            GameObject groundGo = GameObject.CreatePrimitive(PrimitiveType.Plane);
            groundGo.name = "InfiniteGround";
            groundGo.transform.position = new Vector3(0f, -0.05f, 0f);
            groundGo.transform.localScale = new Vector3(100f, 1f, 100f); // 1000 x 1000 units
            Renderer groundRenderer = groundGo.GetComponent<Renderer>();
            if (groundRenderer != null)
            {
                Material groundMat = groundRenderer.material; // Reuses pipeline-compatible default material
                groundMat.color = new Color(0.15f, 0.15f, 0.15f, 1f); // Dark charcoal grey
            }

            // Create Combat Manager
            GameObject combatManagerGo = new GameObject("CombatManager");
            var combatSystem = combatManagerGo.AddComponent<GridCombatSystem>();

            // Create Player as a visible Capsule primitive
            GameObject playerGo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerGo.name = "Player";
            playerGo.tag = "Player";
            playerGo.transform.position = new Vector3(0f, 1f, 0f);
            
            // Remove primitive CapsuleCollider since CharacterController handles player collisions
            var tempCollider = playerGo.GetComponent<CapsuleCollider>();
            if (tempCollider != null)
            {
                Object.DestroyImmediate(tempCollider);
            }

            // Add CharacterController for movement
            var charController = playerGo.AddComponent<CharacterController>();
            charController.center = new Vector3(0f, 0f, 0f);
            charController.height = 2f;
            charController.radius = 0.5f;

            // Attach controller bridge script
            var playerBridge = playerGo.AddComponent<AvantrisUnityBridge>();
            playerBridge.combatSystem = combatSystem;

            // Set Player Material Color to Gold/Yellow
            Renderer playerRenderer = playerGo.GetComponent<Renderer>();
            if (playerRenderer != null)
            {
                Material playerMat = playerRenderer.material; // Reuses pipeline-compatible default material
                playerMat.color = new Color(1f, 0.85f, 0f, 1f); // Golden Yellow
            }

            // Create Hand Socket & Curve Target for God of War Axe Throw
            GameObject handSocketGo = new GameObject("HandSocket");
            handSocketGo.transform.SetParent(playerGo.transform);
            handSocketGo.transform.localPosition = new Vector3(0.5f, 1f, 0.5f);
            playerBridge.playerHandSocket = handSocketGo.transform;

            GameObject curveControlGo = new GameObject("AxeCurveControl");
            curveControlGo.transform.SetParent(playerGo.transform);
            curveControlGo.transform.localPosition = new Vector3(2f, 3f, 4f);
            playerBridge.curveControlPoint = curveControlGo.transform;

            // Set climbable layers mask to Everything so walls can be climbed instantly
            playerBridge.climbableLayers = ~0;

            // Create Axe Object using outlined editor helper
            GameObject axeGo = CreateEditorOutlinedPrimitive(PrimitiveType.Cube, Color.grey, 0.08f);
            axeGo.name = "LeviathanAxe";
            axeGo.transform.position = new Vector3(0.5f, 1f, 0.5f);
            axeGo.transform.localScale = new Vector3(0.2f, 0.8f, 0.2f);
            var axeRb = axeGo.AddComponent<Rigidbody>();
            axeRb.isKinematic = true;
            playerBridge.axeRigidbody = axeRb;

            // Create Monster
            GameObject monsterGo = CreateEditorOutlinedPrimitive(PrimitiveType.Cube, new Color(1f, 0f, 0.35f, 1f), 0.08f);
            monsterGo.name = "Monster";
            monsterGo.transform.position = new Vector3(10f, 0.75f, 10f);
            monsterGo.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
            
            // Attach Encounter Trigger
            var monsterEncounter = monsterGo.AddComponent<MonsterEncounter>();
            playerBridge.monsterTransform = monsterGo.transform;

            // 1. Create a Climbing Wall (Zelda BOTW Climbing Test slab)
            GameObject climbingWallGo = CreateEditorOutlinedPrimitive(PrimitiveType.Cube, new Color(0.2f, 0.4f, 0.2f, 1f), 0.04f);
            climbingWallGo.name = "ClimbingWall";
            climbingWallGo.transform.position = new Vector3(-4.5f, 2.5f, 0f);
            climbingWallGo.transform.localScale = new Vector3(1f, 5f, 4f);

            // 2. Create a Target Dummy (Leviathan Axe practice)
            GameObject dummyGo = CreateEditorOutlinedPrimitive(PrimitiveType.Cylinder, new Color(0.2f, 0.5f, 0.8f, 1f), 0.06f);
            dummyGo.name = "TargetDummy";
            dummyGo.transform.position = new Vector3(3f, 1f, -3f);
            dummyGo.transform.localScale = new Vector3(0.6f, 1f, 0.6f);

            // 3. Create an Interactable Loot Chest (D&D DC test)
            GameObject chestGo = CreateEditorOutlinedPrimitive(PrimitiveType.Cube, new Color(0.7f, 0.5f, 0.1f, 1f), 0.08f);
            chestGo.name = "LootChest";
            chestGo.transform.position = new Vector3(-3f, 0.5f, 3f);
            chestGo.transform.localScale = new Vector3(0.8f, 0.6f, 0.8f);

            // 4. Create a Quest Trigger Pad (Flat Circle Zone)
            GameObject padGo = CreateEditorOutlinedPrimitive(PrimitiveType.Cylinder, new Color(0.5f, 0f, 0.8f, 1f), 0.06f);
            padGo.name = "QuestTriggerPad";
            padGo.transform.position = new Vector3(0f, 0.01f, -4f);
            padGo.transform.localScale = new Vector3(2f, 0.05f, 2f);

            // Adjust Camera position to overlook the arena nicely
            GameObject mainCamera = GameObject.FindWithTag("MainCamera");
            if (mainCamera != null)
            {
                mainCamera.transform.position = new Vector3(0f, 6f, -9f);
                mainCamera.transform.rotation = Quaternion.Euler(30f, 0f, 0f);
                
                // Set cameraPivot
                playerBridge.cameraPivot = mainCamera.transform;
            }

            // Save the scene
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"[UnityCLI] Successfully generated base layer combat scene and saved to {scenePath}!");
            
            EditorApplication.Exit(0);
        }

        private static GameObject CreateEditorOutlinedPrimitive(PrimitiveType type, Color innerColor, float scaleOffset = 0.08f)
        {
            GameObject outerGo = GameObject.CreatePrimitive(type);
            outerGo.name = $"Outlined_{type}";
            
            Renderer outerRenderer = outerGo.GetComponent<Renderer>();
            if (outerRenderer != null)
            {
                Material outlineMat = outerRenderer.material;
                outlineMat.color = new Color(0.02f, 0.02f, 0.02f, 1f);
            }

            GameObject innerGo = GameObject.CreatePrimitive(type);
            innerGo.name = "InnerFill";
            innerGo.transform.SetParent(outerGo.transform);
            innerGo.transform.localPosition = Vector3.zero;
            innerGo.transform.localRotation = Quaternion.identity;
            innerGo.transform.localScale = new Vector3(1f - scaleOffset, 1f - scaleOffset, 1f - scaleOffset);

            Renderer innerRenderer = innerGo.GetComponent<Renderer>();
            if (innerRenderer != null)
            {
                Material fillMat = innerRenderer.material;
                fillMat.color = innerColor;
            }

            Collider childCol = innerGo.GetComponent<Collider>();
            if (childCol != null) Object.DestroyImmediate(childCol);

            return outerGo;
        }
    }
}
