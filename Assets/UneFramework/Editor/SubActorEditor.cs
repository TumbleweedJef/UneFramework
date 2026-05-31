using UnityEditor;
using UnityEngine;
using UneFramework;

[CustomEditor(typeof(SubActor))]
public class SubActorEditor : Editor
{
    private SerializedProperty mOwnerActorProp;

    private void OnEnable()
    {
        mOwnerActorProp = serializedObject.FindProperty("ownerActor");
        TryAutoBindOwner();
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        var subActor = (SubActor)target;

        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUILayout.ObjectField("Owner Actor", mOwnerActorProp.objectReferenceValue, typeof(Actor), true);
        }

        if (mOwnerActorProp.objectReferenceValue == null)
        {
            EditorGUILayout.HelpBox("未找到父级 Actor，请确保父物体链上存在 Actor 组件。", MessageType.Warning);
        }

        if (GUILayout.Button("重新查找 Owner Actor"))
        {
            TryAutoBindOwner();
        }

        serializedObject.ApplyModifiedProperties();

        DrawDefaultInspector();
    }

    private void TryAutoBindOwner()
    {
        var subActor = (SubActor)target;
        if (subActor == null) return;

        var parent = subActor.transform.parent;
        while (parent != null)
        {
            var actor = parent.GetComponent<Actor>();
            if (actor != null)
            {
                mOwnerActorProp.objectReferenceValue = actor;
                serializedObject.ApplyModifiedProperties();
                EditorUtility.SetDirty(subActor);
                return;
            }
            parent = parent.parent;
        }

        mOwnerActorProp.objectReferenceValue = null;
        serializedObject.ApplyModifiedProperties();
    }
}
