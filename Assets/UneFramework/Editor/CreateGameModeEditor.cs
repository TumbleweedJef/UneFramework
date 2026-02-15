using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System;

[InitializeOnLoad]
public class CreateGameModeEditor : EditorWindow
{
    private string gameModeName = "";
    private bool isCreating = false;

    // 用于编译后回调的静态变量（存储在 EditorPrefs 中以便跨编译保持）
    private const string PENDING_GAMEMODE_KEY = "CreateGameModeEditor_PendingName";

    // 模板场景路径
    private const string TEMP_SCENE_PATH = "Assets/UneFramework/TempScene/TempLevel.unity";
    // 基础 GameMode 脚本的 GUID
    private const string BASE_GAMEMODE_GUID = "8ff85dd35de620549a3a68afd6ddfa28";

    static CreateGameModeEditor()
    {
        // 编译完成后检查是否有待处理的任务
        EditorApplication.delayCall += OnCompilationFinished;
    }

    private static void OnCompilationFinished()
    {
        string pendingName = EditorPrefs.GetString(PENDING_GAMEMODE_KEY, "");
        if (!string.IsNullOrEmpty(pendingName))
        {
            // 清除待处理标记
            EditorPrefs.DeleteKey(PENDING_GAMEMODE_KEY);
            
            // 执行第二阶段
            Debug.Log($"Compilation finished. Creating GameMode resources for: {pendingName}");
            CreateGameResourcesWithComponents(pendingName);
        }
    }

    [MenuItem("Assets/Create/Create GameMode", priority = 11)]
    public static void ShowWindow()
    {
        var window = GetWindow<CreateGameModeEditor>("Create GameMode");
        window.Show();
    }

    private void OnGUI()
    {
        GUILayout.Label("Create GameMode", EditorStyles.boldLabel);
        GUILayout.Space(10);

        bool hasPending = !string.IsNullOrEmpty(EditorPrefs.GetString(PENDING_GAMEMODE_KEY, ""));

        EditorGUI.BeginDisabledGroup(isCreating || hasPending);
        gameModeName = EditorGUILayout.TextField("GameMode Name", gameModeName);
        EditorGUI.EndDisabledGroup();

        GUILayout.Space(10);

        EditorGUILayout.HelpBox(
            "此工具将会创建:\n" +
            "1. Assets/Scripts/GameBasic/<Name>/ 文件夹及脚本\n" +
            "   - <Name>GameMode.cs (继承自 GameMode)\n" +
            "   - <Name>GameState.cs\n" +
            "   - <Name>HUD.cs\n" +
            "   - <Name>PlayerController.cs\n" +
            "   - <Name>PlayerState.cs\n" +
            "2. Assets/GameRes/GameBasic/<Name>GameMode/ 文件夹及资源\n" +
            "   - <Name>GameMode.asset\n" +
            "   - <Name>PlayerController.prefab (附带组件)\n" +
            "   - <Name>GameState.prefab (附带组件)\n" +
            "   - <Name>PlayerState.prefab (附带组件)\n" +
            "   - <Name>HUD.prefab (附带组件)\n" +
            "   - <Name>DefPawn.prefab\n" +
            "3. Assets/Levels/<Name>Level.unity 场景文件\n" +
            "   - 使用 <Name>GameMode 组件\n" +
            "   - 关联 <Name>GameMode.asset",
            MessageType.Info);

        GUILayout.Space(10);

        if (hasPending)
        {
            EditorGUILayout.HelpBox("正在等待脚本编译完成，编译完成后将自动创建资源...", MessageType.Warning);
        }

        EditorGUI.BeginDisabledGroup(string.IsNullOrEmpty(gameModeName) || isCreating || hasPending);
        if (GUILayout.Button("Create GameMode"))
        {
            StartCreateGameMode(gameModeName);
        }
        EditorGUI.EndDisabledGroup();
    }

    private void StartCreateGameMode(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            Debug.LogError("GameMode name cannot be empty!");
            return;
        }

        isCreating = true;

        // 第一阶段：创建脚本
        bool scriptsCreated = CreateScripts(name);

        if (scriptsCreated)
        {
            // 保存待处理的GameMode名称到 EditorPrefs（跨编译保持）
            EditorPrefs.SetString(PENDING_GAMEMODE_KEY, name);
            
            Debug.Log($"Scripts created for '{name}'. Unity will now compile. Resources will be created after compilation.");
            
            // 刷新资源并触发编译
            AssetDatabase.Refresh();
        }
        else
        {
            // 脚本已存在，直接创建资源
            Debug.Log($"Scripts already exist. Creating resources directly.");
            CreateGameResourcesWithComponents(name);
        }

        isCreating = false;
    }

    private bool CreateScripts(string name)
    {
        string scriptBasePath = "Assets/Scripts/GameBasic";
        string scriptFolderPath = Path.Combine(scriptBasePath, name);

        // 确保基础目录存在
        if (!Directory.Exists(scriptBasePath))
        {
            Directory.CreateDirectory(scriptBasePath);
        }

        // 创建GameMode专属文件夹
        if (!Directory.Exists(scriptFolderPath))
        {
            Directory.CreateDirectory(scriptFolderPath);
        }

        bool anyCreated = false;

        // 创建 GameMode 脚本 (继承自 UneFramework.GameMode)
        anyCreated |= CreateScriptFile(scriptFolderPath, $"{name}GameMode.cs",
$@"using UneFramework;

public class {name}GameMode : GameMode
{{
    protected override void RegisterDependentMgr()
    {{
        base.RegisterDependentMgr();
        // 在这里注册特定需要的 Mgr
    }}

    protected override void Release()
    {{
        base.Release();
        // 在这里释放资源
    }}
}}
");

        // 创建 GameState 脚本
        anyCreated |= CreateScriptFile(scriptFolderPath, $"{name}GameState.cs",
$@"using UneFramework;

public class {name}GameState : BaseGameState
{{
}}
");

        // 创建 HUD 脚本
        anyCreated |= CreateScriptFile(scriptFolderPath, $"{name}HUD.cs",
$@"using UneFramework;

public class {name}HUD : BaseHUD
{{
}}
");

        // 创建 PlayerController 脚本
        anyCreated |= CreateScriptFile(scriptFolderPath, $"{name}PlayerController.cs",
$@"using UneFramework;

public class {name}PlayerController : BasePlayerController
{{
}}
");

        // 创建 PlayerState 脚本
        anyCreated |= CreateScriptFile(scriptFolderPath, $"{name}PlayerState.cs",
$@"using UneFramework;

public class {name}PlayerState : BasePlayerState
{{
}}
");

        if (anyCreated)
        {
            Debug.Log($"Scripts created at: {scriptFolderPath}");
        }

        return anyCreated;
    }

    private bool CreateScriptFile(string folderPath, string fileName, string content)
    {
        string filePath = Path.Combine(folderPath, fileName);
        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, content);
            return true;
        }
        else
        {
            Debug.LogWarning($"Script already exists: {filePath}");
            return false;
        }
    }

    private static void CreateGameResourcesWithComponents(string name)
    {
        string gameResBasePath = "Assets/GameRes/GameBasic";
        string gameModeFolderPath = Path.Combine(gameResBasePath, $"{name}GameMode");

        // 确保基础目录存在
        if (!Directory.Exists(gameResBasePath))
        {
            Directory.CreateDirectory(gameResBasePath);
        }

        // 创建GameMode资源文件夹
        if (!Directory.Exists(gameModeFolderPath))
        {
            Directory.CreateDirectory(gameModeFolderPath);
        }

        // 获取脚本类型
        Type gameModeType = GetTypeByName($"{name}GameMode");
        Type gameStateType = GetTypeByName($"{name}GameState");
        Type hudType = GetTypeByName($"{name}HUD");
        Type playerControllerType = GetTypeByName($"{name}PlayerController");
        Type playerStateType = GetTypeByName($"{name}PlayerState");

        // 创建 DefPawn Prefab (空GameObject，不需要脚本)
        string defPawnPath = Path.Combine(gameModeFolderPath, $"{name}DefPawn.prefab");
        CreatePrefabWithComponent(defPawnPath, $"{name}DefPawn", null);

        // 创建带组件的 Prefabs
        string playerControllerPath = Path.Combine(gameModeFolderPath, $"{name}PlayerController.prefab");
        CreatePrefabWithComponent(playerControllerPath, $"{name}PlayerController", playerControllerType);

        string gameStatePath = Path.Combine(gameModeFolderPath, $"{name}GameState.prefab");
        CreatePrefabWithComponent(gameStatePath, $"{name}GameState", gameStateType);

        string playerStatePath = Path.Combine(gameModeFolderPath, $"{name}PlayerState.prefab");
        CreatePrefabWithComponent(playerStatePath, $"{name}PlayerState", playerStateType);

        string hudPath = Path.Combine(gameModeFolderPath, $"{name}HUD.prefab");
        CreatePrefabWithComponent(hudPath, $"{name}HUD", hudType);

        // 创建 GameMode ScriptableObject Asset
        string gameModeAssetPath = CreateGameModeAsset(name, gameModeFolderPath);

        // 创建场景
        CreateLevelScene(name, gameModeType, gameModeAssetPath);

        // 只在最后保存一次
        AssetDatabase.SaveAssets();
        
        Debug.Log($"GameMode '{name}' created successfully at: {gameModeFolderPath}");
    }

    private static Type GetTypeByName(string typeName)
    {
        // 在所有程序集中查找类型
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type type = assembly.GetType(typeName);
            if (type != null)
            {
                return type;
            }
        }
        Debug.LogWarning($"Type not found: {typeName}");
        return null;
    }

    private static void CreatePrefabWithComponent(string path, string prefabName, Type componentType)
    {
        if (File.Exists(path))
        {
            Debug.LogWarning($"Prefab already exists: {path}");
            return;
        }

        GameObject tempObj = new GameObject(prefabName);
        
        // 如果有组件类型，则添加组件
        if (componentType != null)
        {
            tempObj.AddComponent(componentType);
            Debug.Log($"Added component {componentType.Name} to {prefabName}");
        }
        
        PrefabUtility.SaveAsPrefabAsset(tempObj, path);
        UnityEngine.Object.DestroyImmediate(tempObj);
    }

    private static string CreateGameModeAsset(string name, string folderPath)
    {
        string assetPath = Path.Combine(folderPath, $"{name}GameMode.asset");

        if (File.Exists(assetPath))
        {
            Debug.LogWarning($"GameMode asset already exists: {assetPath}");
            return assetPath;
        }

        // 创建 GameModeSO 实例
        GameModeSO gameModeSO = ScriptableObject.CreateInstance<GameModeSO>();
        gameModeSO.description = $"{name} GameMode";

        // 加载并关联创建的 Prefabs
        string playerControllerPath = Path.Combine(folderPath, $"{name}PlayerController.prefab");
        string defPawnPath = Path.Combine(folderPath, $"{name}DefPawn.prefab");
        string gameStatePath = Path.Combine(folderPath, $"{name}GameState.prefab");
        string playerStatePath = Path.Combine(folderPath, $"{name}PlayerState.prefab");
        string hudPath = Path.Combine(folderPath, $"{name}HUD.prefab");

        gameModeSO.playerController = AssetDatabase.LoadAssetAtPath<GameObject>(playerControllerPath);
        gameModeSO.defaultPawn = AssetDatabase.LoadAssetAtPath<GameObject>(defPawnPath);
        gameModeSO.gameState = AssetDatabase.LoadAssetAtPath<GameObject>(gameStatePath);
        gameModeSO.playerState = AssetDatabase.LoadAssetAtPath<GameObject>(playerStatePath);
        gameModeSO.HUD = AssetDatabase.LoadAssetAtPath<GameObject>(hudPath);

        AssetDatabase.CreateAsset(gameModeSO, assetPath);
        
        Debug.Log($"GameMode asset created: {assetPath}");
        return assetPath;
    }

    private static void CreateLevelScene(string name, Type gameModeType, string gameModeAssetPath)
    {
        string levelsFolderPath = "Assets/Levels";
        string newScenePath = Path.Combine(levelsFolderPath, $"{name}Level.unity");

        // 确保 Levels 文件夹存在
        if (!Directory.Exists(levelsFolderPath))
        {
            Directory.CreateDirectory(levelsFolderPath);
        }

        // 检查场景是否已存在
        if (File.Exists(newScenePath))
        {
            Debug.LogWarning($"Scene already exists: {newScenePath}");
            return;
        }

        // 检查模板场景是否存在
        if (!File.Exists(TEMP_SCENE_PATH))
        {
            Debug.LogError($"Template scene not found: {TEMP_SCENE_PATH}");
            return;
        }

        // 复制模板场景文件
        File.Copy(TEMP_SCENE_PATH, newScenePath);
        AssetDatabase.ImportAsset(newScenePath);

        // 获取新 GameMode 脚本的 GUID
        string gameModeScriptPath = $"Assets/Scripts/GameBasic/{name}/{name}GameMode.cs";
        string newGameModeGuid = AssetDatabase.AssetPathToGUID(gameModeScriptPath);

        // 获取 GameModeData 的 GUID
        string newGameModeDataGuid = AssetDatabase.AssetPathToGUID(gameModeAssetPath);

        if (string.IsNullOrEmpty(newGameModeGuid))
        {
            Debug.LogError($"Could not find GUID for: {gameModeScriptPath}");
            return;
        }

        if (string.IsNullOrEmpty(newGameModeDataGuid))
        {
            Debug.LogError($"Could not find GUID for: {gameModeAssetPath}");
            return;
        }

        // 读取场景文件内容并替换 GUID
        string sceneContent = File.ReadAllText(newScenePath);

        // 替换 GameMode 脚本的 GUID
        sceneContent = sceneContent.Replace(
            $"guid: {BASE_GAMEMODE_GUID}",
            $"guid: {newGameModeGuid}");

        // 替换 GameModeData 的 GUID (原模板中的 GameModeData GUID)
        // 原模板中: GameModeData: {fileID: 11400000, guid: b0c0c1c33777cac49b41bbf4fd6f7124, type: 2}
        sceneContent = sceneContent.Replace(
            "guid: b0c0c1c33777cac49b41bbf4fd6f7124",
            $"guid: {newGameModeDataGuid}");

        // 替换 GameObject 名称 //GameMode -> //<Name>GameMode
        sceneContent = sceneContent.Replace(
            "m_Name: //GameMode",
            $"m_Name: //{name}GameMode");

        // 写回文件
        File.WriteAllText(newScenePath, sceneContent);

        // 重新导入场景
        AssetDatabase.ImportAsset(newScenePath);

        Debug.Log($"Level scene created: {newScenePath}");
    }
}
