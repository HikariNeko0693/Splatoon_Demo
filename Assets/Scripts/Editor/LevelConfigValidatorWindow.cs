using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelConfigValidatorWindow : EditorWindow
{
    const string ConfigPath = "Assets/Resources/Configs/levels.json";

    Vector2 scrollPosition;
    LevelConfigDatabase database;
    readonly List<string> errors = new List<string>();
    readonly List<string> warnings = new List<string>();
    readonly List<string> validationDetails = new List<string>();

    [MenuItem("Tools/Level Config Validator")]
    public static void Open()
    {
        GetWindow<LevelConfigValidatorWindow>("Level Config Validator");
    }

    void OnEnable()
    {
        LoadConfig();
        Validate();
    }

    void OnGUI()
    {
        EditorGUILayout.LabelField("Level Config Validator", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Config", ConfigPath);

        EditorGUILayout.Space(8f);
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Reload JSON", GUILayout.Width(120f)))
            {
                LoadConfig();
                Validate();
            }

            if (GUILayout.Button("Validate", GUILayout.Width(120f)))
            {
                Validate();
            }

            if (GUILayout.Button("Ping Config", GUILayout.Width(120f)))
            {
                Object asset = AssetDatabase.LoadAssetAtPath<TextAsset>(ConfigPath);
                EditorGUIUtility.PingObject(asset);
            }
        }

        EditorGUILayout.Space(8f);
        DrawSummary();

        EditorGUILayout.Space(8f);
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
        DrawLevelList();
        EditorGUILayout.Space(8f);
        DrawValidationDetails();
        EditorGUILayout.Space(8f);
        DrawIssues();
        EditorGUILayout.EndScrollView();
    }

    void LoadConfig()
    {
        errors.Clear();
        warnings.Clear();
        validationDetails.Clear();
        database = null;

        if (!File.Exists(ConfigPath))
        {
            errors.Add("Missing config file: " + ConfigPath);
            return;
        }

        string json = File.ReadAllText(ConfigPath);
        database = JsonUtility.FromJson<LevelConfigDatabase>(json);
        if (database == null)
        {
            errors.Add("Failed to parse level config JSON.");
            database = new LevelConfigDatabase();
            return;
        }

        if (database.levels == null)
            database.levels = new List<LevelConfig>();
    }

    void Validate()
    {
        errors.Clear();
        warnings.Clear();
        validationDetails.Clear();

        if (database == null)
            LoadConfig();

        if (database == null)
            return;

        if (database.levels == null || database.levels.Count == 0)
        {
            errors.Add("Config has no levels.");
            return;
        }
        validationDetails.Add("PASS: Config file loaded.");
        validationDetails.Add("PASS: Level list contains " + database.levels.Count + " entries.");

        Dictionary<int, int> idCounts = new Dictionary<int, int>();
        HashSet<int> levelIDs = new HashSet<int>();
        Dictionary<string, string> buildScenePaths = GetEnabledBuildScenePaths();

        for (int i = 0; i < database.levels.Count; i++)
        {
            LevelConfig level = database.levels[i];
            if (level == null)
            {
                errors.Add("Level entry " + i + " is null.");
                continue;
            }

            if (!idCounts.ContainsKey(level.levelID))
                idCounts[level.levelID] = 0;
            idCounts[level.levelID]++;
            levelIDs.Add(level.levelID);

            string label = "levelID " + level.levelID;
            if (level.levelID <= 0)
                errors.Add(label + ": levelID must be positive.");

            if (string.IsNullOrWhiteSpace(level.sceneName))
            {
                errors.Add(label + ": sceneName is empty.");
            }
            else if (!buildScenePaths.ContainsKey(level.sceneName))
            {
                errors.Add(label + ": sceneName is not enabled in Build Settings: " + level.sceneName);
            }

            if (level.targetInkCoverage <= 0f || level.targetInkCoverage > 1f)
                errors.Add(label + ": targetInkCoverage must be greater than 0 and less than or equal to 1. Current value: " + level.targetInkCoverage);

            if (level.rewardCoin < 0)
                errors.Add(label + ": rewardCoin cannot be negative.");
        }

        foreach (KeyValuePair<int, int> pair in idCounts)
        {
            if (pair.Value > 1)
                errors.Add("Duplicate levelID: " + pair.Key);
        }
        if (NoDuplicateLevelIDs(idCounts))
            validationDetails.Add("PASS: All levelID values are unique.");

        foreach (LevelConfig level in database.levels)
        {
            if (level == null) continue;

            if (level.nextLevelID != 0 && !levelIDs.Contains(level.nextLevelID))
                errors.Add("levelID " + level.levelID + ": nextLevelID points to a missing level: " + level.nextLevelID);

            if (level.nextLevelID == level.levelID)
                errors.Add("levelID " + level.levelID + ": nextLevelID cannot point to itself.");
        }

        if (errors.Count == 0 && !HasTerminalLevel())
            warnings.Add("No terminal level found. Use nextLevelID = 0 for the last level.");
        else if (HasTerminalLevel())
            validationDetails.Add("PASS: Terminal level found.");

        ValidateLevelGraph(levelIDs);
        ValidateSceneBindings(buildScenePaths);
    }

    void DrawSummary()
    {
        int levelCount = database != null && database.levels != null ? database.levels.Count : 0;
        EditorGUILayout.LabelField("Levels", levelCount.ToString());

        if (errors.Count == 0)
        {
            EditorGUILayout.HelpBox("Validation passed.", MessageType.Info);
        }
        else
        {
            EditorGUILayout.HelpBox("Validation failed: " + errors.Count + " error(s).", MessageType.Error);
        }
    }

    void DrawLevelList()
    {
        EditorGUILayout.LabelField("Levels", EditorStyles.boldLabel);

        if (database == null || database.levels == null || database.levels.Count == 0)
        {
            EditorGUILayout.LabelField("No levels loaded.");
            return;
        }

        using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
        {
            DrawRow("ID", "Scene", "Target", "Reward", "Next");
            for (int i = 0; i < database.levels.Count; i++)
            {
                LevelConfig level = database.levels[i];
                if (level == null)
                {
                    DrawRow("-", "Null", "-", "-", "-");
                    continue;
                }

                DrawRow(
                    level.levelID.ToString(),
                    level.sceneName,
                    level.targetInkCoverage.ToString("0.###"),
                    level.rewardCoin.ToString(),
                    level.nextLevelID.ToString());
            }
        }
    }

    void DrawIssues()
    {
        EditorGUILayout.LabelField("Issues", EditorStyles.boldLabel);

        foreach (string error in errors)
            EditorGUILayout.HelpBox(error, MessageType.Error);

        foreach (string warning in warnings)
            EditorGUILayout.HelpBox(warning, MessageType.Warning);

        if (errors.Count == 0 && warnings.Count == 0)
            EditorGUILayout.LabelField("No issues.");
    }

    void DrawValidationDetails()
    {
        EditorGUILayout.LabelField("Validation Details", EditorStyles.boldLabel);

        if (validationDetails.Count == 0)
        {
            EditorGUILayout.LabelField("No validation details.");
            return;
        }

        foreach (string detail in validationDetails)
            EditorGUILayout.HelpBox(detail, MessageType.None);
    }

    void DrawRow(string id, string scene, string target, string reward, string next)
    {
        using (new EditorGUILayout.HorizontalScope())
        {
            GUILayout.Label(id, GUILayout.Width(45f));
            GUILayout.Label(scene, GUILayout.Width(160f));
            GUILayout.Label(target, GUILayout.Width(70f));
            GUILayout.Label(reward, GUILayout.Width(70f));
            GUILayout.Label(next, GUILayout.Width(45f));
        }
    }

    Dictionary<string, string> GetEnabledBuildScenePaths()
    {
        Dictionary<string, string> scenePaths = new Dictionary<string, string>();

        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (!scene.enabled) continue;

            string sceneName = Path.GetFileNameWithoutExtension(scene.path);
            scenePaths[sceneName] = scene.path;
        }

        return scenePaths;
    }

    void ValidateLevelGraph(HashSet<int> levelIDs)
    {
        if (database == null || database.levels == null || database.levels.Count == 0)
            return;

        LevelConfig firstLevel = database.levels[0];
        if (firstLevel == null)
            return;

        HashSet<int> visited = new HashSet<int>();
        HashSet<int> visiting = new HashSet<int>();
        int currentID = firstLevel.levelID;

        while (currentID != 0)
        {
            if (!levelIDs.Contains(currentID))
                return;

            if (visiting.Contains(currentID))
            {
                errors.Add("Level chain has a cycle at levelID: " + currentID);
                return;
            }

            visiting.Add(currentID);
            visited.Add(currentID);

            LevelConfig level = FindLevel(currentID);
            if (level == null)
                return;

            currentID = level.nextLevelID;
        }

        foreach (int levelID in levelIDs)
        {
            if (!visited.Contains(levelID))
                warnings.Add("levelID " + levelID + " is not reachable from the first configured level.");
        }

        if (warnings.Count == 0 && errors.Count == 0)
            validationDetails.Add("PASS: Level chain is reachable and terminates.");
    }

    void ValidateSceneBindings(Dictionary<string, string> buildScenePaths)
    {
        if (database == null || database.levels == null)
            return;

        foreach (LevelConfig level in database.levels)
        {
            if (level == null || string.IsNullOrWhiteSpace(level.sceneName))
                continue;

            if (!buildScenePaths.TryGetValue(level.sceneName, out string scenePath))
                continue;

            ValidateSceneBinding(level, scenePath);
        }
    }

    void ValidateSceneBinding(LevelConfig level, string scenePath)
    {
        if (!File.Exists(scenePath))
        {
            errors.Add("levelID " + level.levelID + ": scene file does not exist: " + scenePath);
            return;
        }

        Scene scene = GetLoadedScene(scenePath);
        bool openedScene = !scene.IsValid();

        try
        {
            if (openedScene)
                scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);

            List<Level1Controller> legacyControllers = FindSceneComponents<Level1Controller>(scene);
            List<InkCoverageLevelController> genericControllers = FindSceneComponents<InkCoverageLevelController>(scene);
            int controllerCount = legacyControllers.Count + genericControllers.Count;

            if (controllerCount == 0)
            {
                errors.Add("levelID " + level.levelID + ": scene has no ink coverage level controller.");
                return;
            }

            if (controllerCount > 1)
            {
                errors.Add("levelID " + level.levelID + ": scene has multiple ink coverage level controllers.");
                return;
            }

            if (legacyControllers.Count == 1)
            {
                ValidateControllerBinding(level, legacyControllers[0].levelID, legacyControllers[0].paintables);
                validationDetails.Add("PASS: " + level.sceneName + " has a scene controller.");
            }

            if (genericControllers.Count == 1)
            {
                ValidateControllerBinding(level, genericControllers[0].levelID, genericControllers[0].paintables);
                validationDetails.Add("PASS: " + level.sceneName + " has a scene controller.");
            }
        }
        finally
        {
            if (openedScene && scene.IsValid() && EditorSceneManager.sceneCount > 1)
                EditorSceneManager.CloseScene(scene, true);
        }
    }

    Scene GetLoadedScene(string scenePath)
    {
        for (int i = 0; i < EditorSceneManager.sceneCount; i++)
        {
            Scene scene = EditorSceneManager.GetSceneAt(i);
            if (scene.path == scenePath)
                return scene;
        }

        return default;
    }

    void ValidateControllerBinding(LevelConfig level, int controllerLevelID, Paintable[] paintables)
    {
        string label = "levelID " + level.levelID;

        if (controllerLevelID != level.levelID)
            errors.Add(label + ": scene controller levelID is " + controllerLevelID + ", expected " + level.levelID + ".");

        if (paintables == null || paintables.Length == 0)
        {
            errors.Add(label + ": scene controller has no paintables assigned.");
            return;
        }

        for (int i = 0; i < paintables.Length; i++)
        {
            if (paintables[i] == null)
                errors.Add(label + ": paintables[" + i + "] is missing.");
        }

        if (controllerLevelID == level.levelID)
            validationDetails.Add("PASS: " + label + " scene controller levelID matches config.");

        bool hasMissingPaintable = false;
        for (int i = 0; i < paintables.Length; i++)
        {
            if (paintables[i] == null)
                hasMissingPaintable = true;
        }

        if (!hasMissingPaintable)
            validationDetails.Add("PASS: " + label + " paintables are assigned.");
    }

    List<T> FindSceneComponents<T>(Scene scene) where T : Component
    {
        List<T> results = new List<T>();
        T[] components = Resources.FindObjectsOfTypeAll<T>();

        foreach (T component in components)
        {
            if (component == null) continue;
            if (component.gameObject.scene == scene)
                results.Add(component);
        }

        return results;
    }

    LevelConfig FindLevel(int levelID)
    {
        if (database == null || database.levels == null)
            return null;

        foreach (LevelConfig level in database.levels)
        {
            if (level != null && level.levelID == levelID)
                return level;
        }

        return null;
    }

    bool NoDuplicateLevelIDs(Dictionary<int, int> idCounts)
    {
        foreach (KeyValuePair<int, int> pair in idCounts)
        {
            if (pair.Value > 1)
                return false;
        }

        return true;
    }

    bool HasTerminalLevel()
    {
        if (database == null || database.levels == null)
            return false;

        foreach (LevelConfig level in database.levels)
        {
            if (level != null && level.nextLevelID == 0)
                return true;
        }

        return false;
    }
}
