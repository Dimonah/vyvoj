// File: Assets/Editor/GenerateTutorialScene.cs
// Usage: Put this file into Assets/Editor/ and then in Unity menu: Tools -> Generate Tutorial Scene
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GenerateTutorialScene : MonoBehaviour
{
    [MenuItem("Tools/Generate Tutorial Scene")]
    public static void Generate()
    {
        // Create new scene
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "Level_01_Tutorial";

        // Root: Add directional light
        var lightGO = new GameObject("Directional Light");
        var light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1f;
        lightGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // Create simple ground/start platform
        GameObject start = GameObject.CreatePrimitive(PrimitiveType.Cube);
        start.name = "StartPlatform";
        start.transform.position = new Vector3(0f, 0f, 0f);
        start.transform.localScale = new Vector3(12f, 1f, 12f);
        start.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Standard"));
        start.isStatic = true;

        // Add player
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1.1f, -1f);
        // Remove collider from primitive then add CharacterController
        DestroyImmediate(player.GetComponent<CapsuleCollider>());
        var cc = player.AddComponent<CharacterController>();
        cc.radius = 0.35f;
        cc.height = 1.8f;
        cc.center = new Vector3(0, 0.9f, 0);

        // Tag player
        AddTagIfMissing("Player");
        player.tag = "Player";

        // Add PlayerMovement if exists
        var playerMovementType = typeof(MonoBehaviour);
        var pm = (MonoBehaviour)player.AddComponent(System.Type.GetType("PlayerMovement"));
        if (pm == null)
        {
            // try via assembly-qualified name fallback
            var t = FindTypeInProject("PlayerMovement");
            if (t != null) player.AddComponent(t);
            else Debug.LogWarning("PlayerMovement script not found in project. Add it to Assets/Scripts before generating scene.");
        }

        // Camera
        GameObject camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        var camera = camGO.AddComponent<Camera>();
        camera.transform.position = new Vector3(0f, 3f, -6f);
        camera.transform.rotation = Quaternion.Euler(10f, 0f, 0f);
        camGO.AddComponent<AudioListener>();
        var camFollowType = FindTypeInProject("CameraFollow");
        if (camFollowType != null)
        {
            var camFollow = camGO.AddComponent(camFollowType);
        }

        // GameManager
        GameObject gm = new GameObject("GameManager");
        var gmType = FindTypeInProject("GameManager");
        if (gmType != null) gm.AddComponent(gmType);
        else Debug.LogWarning("GameManager script not found. Please add it to Assets/Scripts.");

        // UI Canvas
        GameObject canvasGO = new GameObject("Canvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        // UIManager
        var uimType = FindTypeInProject("UIManager");
        if (uimType != null)
        {
            canvasGO.AddComponent(uimType);
        }
        else
        {
            Debug.LogWarning("UIManager script not found. Add it to Assets/Scripts for full UI functionality.");
        }

        // Timer Text
        GameObject timeTextGO = CreateUIText("TimeText", canvasGO.transform, new Vector2(-300, -20), "00:00");
        var timeText = timeTextGO.GetComponent<Text>();

        // Score Text
        GameObject scoreTextGO = CreateUIText("ScoreText", canvasGO.transform, new Vector2(300, -20), "Score: 0", TextAnchor.UpperRight);
        var scoreText = scoreTextGO.GetComponent<Text>();

        // Hint Text (bottom center)
        GameObject hintTextGO = CreateUIText("HintText", canvasGO.transform, new Vector2(0, 120), "", TextAnchor.LowerCenter);
        hintTextGO.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 120);
        hintTextGO.SetActive(false);

        // Create simple tutorial triggers and platform chain
        // Helper: create platform with position and scale
        CreatePlatform(new Vector3(0f, 0f, 10f), new Vector3(4f,1f,4f), "Platform_A");
        CreatePlatform(new Vector3(0f, 0f, 18f), new Vector3(4f,1f,4f), "Platform_B");
        CreatePlatform(new Vector3(0f, 0f, 28f), new Vector3(6f,1f,6f), "Platform_C");
        CreatePlatform(new Vector3(0f, 0f, 42f), new Vector3(1f,1f,12f), "Sprint_Bridge");
        CreatePlatform(new Vector3(0f, 0f, 65f), new Vector3(12f,1f,12f), "GoalPlatform");

        // Checkpoint
        GameObject cp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cp.name = "Checkpoint";
        cp.transform.localScale = new Vector3(0.6f, 1.2f, 0.6f);
        cp.transform.position = new Vector3(0f, 1f, 52f);
        DestroyImmediate(cp.GetComponent<Collider>());
        var cpCol = cp.AddComponent<SphereCollider>();
        cpCol.isTrigger = true;
        AddTagIfMissing("Checkpoint");
        cp.tag = "Checkpoint";
        var cpType = FindTypeInProject("Checkpoint");
        if (cpType != null) cp.AddComponent(cpType);

        // LevelGoal
        GameObject goal = GameObject.CreatePrimitive(PrimitiveType.Cube);
        goal.name = "LevelGoal";
        goal.transform.position = new Vector3(0f, 1f, 65f);
        goal.transform.localScale = new Vector3(2f,2f,0.5f);
        DestroyImmediate(goal.GetComponent<Collider>());
        var gcol = goal.AddComponent<BoxCollider>();
        gcol.isTrigger = true;
        AddTagIfMissing("LevelGoal");
        goal.tag = "LevelGoal";
        var lgType = FindTypeInProject("LevelGoal");
        if (lgType != null) goal.AddComponent(lgType);

        // Collectible on platform A
        GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        orb.name = "Collectible_1";
        orb.transform.localScale = Vector3.one * 0.4f;
        orb.transform.position = new Vector3(0f, 1.2f, 10f);
        var orbCol = orb.AddComponent<SphereCollider>();
        orbCol.isTrigger = true;
        AddTagIfMissing("Collectible");
        orb.tag = "Collectible";
        var collectType = FindTypeInProject("Collectible");
        if (collectType != null) orb.AddComponent(collectType);

        // Tutorial triggers (WASD, Jump, DoubleJump, Sprint)
        CreateHintTrigger(new Vector3(0f, 0.5f, -3f), new Vector3(6f,2f,4f), "MoveHint", "Pohyb: WASD");
        CreateHintTrigger(new Vector3(0f, 0.5f, 14f), new Vector3(4f,2f,4f), "JumpHint", "Skok: Space");
        CreateHintTrigger(new Vector3(0f, 0.5f, 24f), new Vector3(6f,2f,6f), "DoubleJumpHint", "Dvojskok: Space + Space");
        CreateHintTrigger(new Vector3(0f, 0.5f, 44f), new Vector3(3f,2f,6f), "SprintHint", "Šprint: Shift (drž)");

        // Save scene asset
        string path = "Assets/Scenes";
        if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder("Assets", "Scenes");
        string scenePath = path + "/Level_01_Tutorial.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        Debug.Log("Level_01_Tutorial created at: " + scenePath);
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);
    }

    // Utility helpers
    static GameObject CreateUIText(string name, Transform parent, Vector2 anchoredPos, string initialText, TextAnchor anchor = TextAnchor.UpperLeft)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent.transform);
        var rect = go.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(300, 40);
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.anchoredPosition = anchoredPos;
        var txt = go.AddComponent<Text>();
        txt.text = initialText;
        txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        txt.fontSize = 20;
        txt.alignment = anchor;
        txt.color = Color.white;
        return go;
    }

    static void CreatePlatform(Vector3 pos, Vector3 scale, string name)
    {
        GameObject plat = GameObject.CreatePrimitive(PrimitiveType.Cube);
        plat.name = name;
        plat.transform.position = pos;
        plat.transform.localScale = scale;
        plat.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Standard"));
        plat.isStatic = true;
    }

    static void CreateHintTrigger(Vector3 pos, Vector3 size, string name, string message)
    {
        GameObject trig = new GameObject(name);
        trig.transform.position = pos;
        var col = trig.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = size;
        var tType = FindTypeInProject("TutorialHint");
        if (tType != null) {
            var comp = trig.AddComponent(tType);
        } else {
            var placeholder = trig.AddComponent<HintPlaceholder>();
            var ph = placeholder as HintPlaceholder;
            ph.message = message;
        }
    }

    // Fallback helper class for hint if TutorialHint missing
    public class HintPlaceholder : MonoBehaviour
    {
        public string message = "Hint";
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                Debug.Log("HINT: " + message);
                Destroy(gameObject);
            }
        }
    }

    static System.Type FindTypeInProject(string typeName)
    {
        // Try in loaded assemblies
        foreach (var asm in System.AppDomain.CurrentDomain.GetAssemblies())
        {
            var t = asm.GetType(typeName);
            if (t != null) return t;
        }
        return null;
    }

    static void AddTagIfMissing(string tag)
    {
        // UnityEditor internal tag add
        if (string.IsNullOrEmpty(tag)) return;
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        bool found = false;
        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            SerializedProperty t = tagsProp.GetArrayElementAtIndex(i);
            if (t.stringValue.Equals(tag)) { found = true; break; }
        }

        if (!found)
        {
            tagsProp.InsertArrayElementAtIndex(0);
            tagsProp.GetArrayElementAtIndex(0).stringValue = tag;
            tagManager.ApplyModifiedProperties();
            Debug.Log("Added Tag: " + tag);
        }
    }
}
