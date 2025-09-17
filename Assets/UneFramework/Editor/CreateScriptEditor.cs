using UnityEditor;
using UnityEngine;
using System.IO;

public class CreateScriptEditor : EditorWindow
{
    private string scriptName = "";

    [MenuItem("Assets/Create/Create Script", priority = 10)]
    public static void ShowWindow()
    {
        // 弹出窗口
        var window = GetWindow<CreateScriptEditor>("Create Script");
        window.Show();
    }

    private void OnGUI()
    {
        GUILayout.Label("Create Script", EditorStyles.boldLabel);

        scriptName = EditorGUILayout.TextField("Script Name", scriptName);

        if (GUILayout.Button("Create Script"))
        {
            CreateScript(scriptName);
        }
    }

    private void CreateScript(string scriptName)
    {
        string selectedPath = AssetDatabase.GetAssetPath(Selection.activeObject);

        // 确保选中了一个文件夹
        if (string.IsNullOrEmpty(selectedPath) || !Directory.Exists(selectedPath))
        {
            Debug.LogError("Please select a folder.");
            return;
        }

        // 获取父文件夹的名字
        string parentFolderName = Path.GetFileName(selectedPath);

        // 创建 Impl 和 Interface 文件夹
        string implFolderPath = Path.Combine(selectedPath, "Impl");
        string interfaceFolderPath = Path.Combine(selectedPath, "Interface");

        if (!Directory.Exists(implFolderPath))
        {
            Directory.CreateDirectory(implFolderPath);
        }

        if (!Directory.Exists(interfaceFolderPath))
        {
            Directory.CreateDirectory(interfaceFolderPath);
        }

       

        // 如果父文件夹名为 Component，则在 Impl 文件夹下创建 Data 文件夹，并创建带有 Component 后缀的脚本
        if (parentFolderName == "Component")
        {
            // 创建 Interface 下的接口脚本
            string interfaceScriptPath = Path.Combine(interfaceFolderPath, "I" + scriptName + "Comp.cs");
            if (!File.Exists(interfaceScriptPath))
            {
                string interfaceScriptContent = 
                    $@"public interface I{scriptName}Comp
{{
}}";
                File.WriteAllText(interfaceScriptPath, interfaceScriptContent);
                AssetDatabase.ImportAsset(interfaceScriptPath);
            }

            // 创建 Impl 下的实现脚本
            string implScriptPath = Path.Combine(implFolderPath, scriptName + "Comp.cs");
            if (!File.Exists(implScriptPath))
            {
                string implScriptContent = 
                    $@"
using UneFramework;
public partial class {scriptName}Comp :BaseComponent, I{scriptName}Comp
{{
    protected override void OnBeginPlay()
    {{
    }}
}}";
                File.WriteAllText(implScriptPath, implScriptContent);
                AssetDatabase.ImportAsset(implScriptPath);
            }
            
            string dataFolderPath = Path.Combine(implFolderPath, "Data");
            if (!Directory.Exists(dataFolderPath))
            {
                Directory.CreateDirectory(dataFolderPath);
            }

            string dataScriptPath = Path.Combine(dataFolderPath, scriptName + "CompData.cs");
            if (!File.Exists(dataScriptPath))
            {
                string dataScriptContent = 
$@"
using UnityEngine;

public partial class {scriptName}Comp
{{
    #region Serialize

    public override void Serialize(ScriptableObject scriptableObject)
    {{
        if (scriptableObject is {scriptName}CompData componentSO)
        {{
            // 在这里实现序列化逻辑
        }}
        else
        {{
            Debug.LogError(""Failed to serialize: ScriptableObject is not of type {scriptName}ComponentData."");
        }}
    }}

    public override void Deserialize(ScriptableObject scriptableObject)
    {{
        if (scriptableObject is {scriptName}CompData componentSO)
        {{
            // 在这里实现反序列化逻辑
        }}
        else
        {{
            Debug.LogError(""Failed to deserialize: ScriptableObject is not of type {scriptName}ComponentData."");
        }}
    }}

    #endregion
}}

[CreateAssetMenu(fileName = ""{scriptName}Component_SO"", menuName = ""ScriptableObjects/{scriptName}Component_SO"")]
public class {scriptName}CompData : ScriptableObject
{{
}}";
                File.WriteAllText(dataScriptPath, dataScriptContent);
                AssetDatabase.ImportAsset(dataScriptPath);
            }
        }else if (parentFolderName == "System")
        {
            // 创建 Interface 下的接口脚本
            string interfaceScriptPath = Path.Combine(interfaceFolderPath, "I" + scriptName + "System.cs");
            if (!File.Exists(interfaceScriptPath))
            {
                string interfaceScriptContent =
                    $@"public interface I{scriptName}System
{{
}}";
                File.WriteAllText(interfaceScriptPath, interfaceScriptContent);
                AssetDatabase.ImportAsset(interfaceScriptPath);
            }

            // 创建 Impl 下的实现脚本
            string implScriptPath = Path.Combine(implFolderPath, scriptName + "System.cs");
            if (!File.Exists(implScriptPath))
            {
                string implScriptContent =
                    $@"
using UneFramework;
public partial class {scriptName}System :BaseSystem, I{scriptName}System
{{
    protected override void OnBeginPlay()
    {{
    }}
}}";
                File.WriteAllText(implScriptPath, implScriptContent);
                AssetDatabase.ImportAsset(implScriptPath);
            }

            string dataFolderPath = Path.Combine(implFolderPath, "Data");
            if (!Directory.Exists(dataFolderPath))
            {
                Directory.CreateDirectory(dataFolderPath);
            }

            string dataScriptPath = Path.Combine(dataFolderPath, scriptName + "SystemData.cs");
            if (!File.Exists(dataScriptPath))
            {
                string dataScriptContent =
$@"
using UnityEngine;

public partial class {scriptName}System
{{
    #region Serialize

    public override void Serialize(ScriptableObject scriptableObject)
    {{
        if (scriptableObject is {scriptName}SystemData systemDataSO)
        {{
            // 在这里实现序列化逻辑
        }}
        else
        {{
            Debug.LogError(""Failed to serialize: ScriptableObject is not of type {scriptName}systemDataSO."");
        }}
    }}

    public override void Deserialize(ScriptableObject scriptableObject)
    {{
        if (scriptableObject is {scriptName}SystemData systemDataSO)
        {{
            // 在这里实现反序列化逻辑
        }}
        else
        {{
            Debug.LogError(""Failed to deserialize: ScriptableObject is not of type {scriptName}ComponentData."");
        }}
    }}

    #endregion
}}

[CreateAssetMenu(fileName = ""{scriptName}System_SO"", menuName = ""ScriptableObjects/{scriptName}System_SO"")]
public class {scriptName}SystemData : ScriptableObject
{{
}}";
                File.WriteAllText(dataScriptPath, dataScriptContent);
                AssetDatabase.ImportAsset(dataScriptPath);
            }
        }
        else
        {
            // 创建 Interface 下的接口脚本
            string interfaceScriptPath = Path.Combine(interfaceFolderPath, "I" + scriptName + ".cs");
            if (!File.Exists(interfaceScriptPath))
            {
                string interfaceScriptContent = 
                    $@"public interface I{scriptName}
{{
}}";
                File.WriteAllText(interfaceScriptPath, interfaceScriptContent);
                AssetDatabase.ImportAsset(interfaceScriptPath);
            }

            // 创建 Impl 下的实现脚本
            string implScriptPath = Path.Combine(implFolderPath, scriptName + ".cs");
            if (!File.Exists(implScriptPath))
            {
                string implScriptContent = 
                    $@"
public class {scriptName} : I{scriptName}
{{
}}";
                File.WriteAllText(implScriptPath, implScriptContent);
                AssetDatabase.ImportAsset(implScriptPath);
            }
        }

        // 刷新资产数据库以显示新创建的文件
        AssetDatabase.Refresh();
    }
}