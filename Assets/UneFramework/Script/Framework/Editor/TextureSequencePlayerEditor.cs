using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace UneFramework
{
    [CustomEditor(typeof(TextureSequencePlayer))]
    public class TextureSequencePlayerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            GUILayout.Space(8);

            if (GUILayout.Button("从文件夹加载纹理", GUILayout.Height(28)))
                LoadFromFolder();
        }

        private void LoadFromFolder()
        {
            string absFolder = EditorUtility.OpenFolderPanel("选择纹理文件夹", Application.dataPath, "");
            if (string.IsNullOrEmpty(absFolder))
                return;

            if (!absFolder.StartsWith(Application.dataPath))
            {
                EditorUtility.DisplayDialog("错误", "请选择 Assets 目录内的文件夹", "确定");
                return;
            }

            string relFolder = "Assets" + absFolder.Substring(Application.dataPath.Length).Replace('\\', '/');

            string[] guids = AssetDatabase.FindAssets("t:Texture", new[] { relFolder });
            if (guids.Length == 0)
            {
                EditorUtility.DisplayDialog("提示", "该文件夹内没有找到任何纹理", "确定");
                return;
            }

            var paths = new List<string>();
            foreach (var guid in guids)
                paths.Add(AssetDatabase.GUIDToAssetPath(guid));

            paths.Sort(System.StringComparer.OrdinalIgnoreCase);

            var texturesProp = serializedObject.FindProperty("mTextures");
            texturesProp.ClearArray();

            int index = 0;
            foreach (var path in paths)
            {
                var tex = AssetDatabase.LoadAssetAtPath<Texture>(path);
                if (tex == null)
                    continue;

                texturesProp.InsertArrayElementAtIndex(index);
                texturesProp.GetArrayElementAtIndex(index).objectReferenceValue = tex;
                index++;
            }

            serializedObject.ApplyModifiedProperties();
            Debug.Log($"[TextureSequencePlayer] 从 {relFolder} 加载了 {index} 张纹理");
        }
    }
}
