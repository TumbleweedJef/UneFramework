using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class PlayEntryEditor
{
    // 静态构造函数，确保编辑器初始化时会注册
    static PlayEntryEditor()
    {
    }
    // 这个方法会在编辑器窗口渲染时触发
    [MenuItem("Tools/Play Entry %#e")]  // 这里添加一个自定义快捷键 (Ctrl/Cmd + Shift + P)
    static void PlayEntryButton()
    {
        // 切换场景并开始播放
        StartPlayModeWithScene("MainGame");
    }

    // 自定义播放逻辑：首先切换场景，然后播放
    static void StartPlayModeWithScene(string sceneName)
    {
        // 检查当前是否已经在播放模式
        if (!EditorApplication.isPlaying)
        {
            // 保存当前打开的场景
            EditorSceneManager.SaveOpenScenes();

            // 检查场景是否已加载，如果未加载则加载
            if (SceneManager.GetActiveScene().name != sceneName)
            {
                // 打开指定的场景
                EditorSceneManager.OpenScene($"Assets/{sceneName}.unity");
            }

            // 启动播放模式
            EditorApplication.isPlaying = true;
        }
    }

    // 监听层级窗口变化，确保在播放模式之前切换场景
    static void OnHierarchyWindowChanged()
    {
        // 如果当前即将进入播放模式
        if (EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isPlaying)
        {
            // 切换到 MainGame 场景
            StartPlayModeWithScene("MainGame");
        }
    }
}