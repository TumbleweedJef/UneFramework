using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UneFramework;
using UnityEngine.EventSystems;

[CustomEditor(typeof(BaseWidget), true)]
public class BaseWidgetEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        var widget = (BaseWidget)target;

        EditorGUILayout.Space(10);

        if (GUILayout.Button("Auto Create UI Children", GUILayout.Height(30)))
        {
            CreateUIChildren(widget);
        }
    }

    private void CreateUIChildren(BaseWidget widget)
    {
        var type = widget.GetType();
        var fields = type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        Undo.RegisterCompleteObjectUndo(widget, "Auto Create UI Children");

        int created = 0;

        foreach (var field in fields)
        {
            if (field.GetCustomAttribute<SerializeField>() == null && !field.IsPublic)
                continue;
            if (field.GetCustomAttribute<HideInInspector>() != null)
                continue;

            object currentValue = field.GetValue(widget);
            if (currentValue != null && !currentValue.Equals(null))
                continue;

            var fieldType = field.FieldType;
            string childName = field.Name.TrimStart('_', 'm');
            childName = char.ToUpper(childName[0]) + childName.Substring(1);

            GameObject child = CreateChild(widget.transform, childName, fieldType);
            if (child == null) continue;

            Undo.RegisterCreatedObjectUndo(child, "Create UI Child");

            if (fieldType == typeof(GameObject))
            {
                field.SetValue(widget, child);
            }
            else if (typeof(Component).IsAssignableFrom(fieldType))
            {
                var comp = child.GetComponent(fieldType);
                if (comp != null)
                    field.SetValue(widget, comp);
            }

            created++;
        }

        if (created > 0)
        {
            EditorUtility.SetDirty(widget);
            Debug.Log($"[BaseWidgetEditor] Created {created} UI children for {widget.GetType().Name}");
        }
        else
        {
            Debug.Log($"[BaseWidgetEditor] No empty SerializeField to create for {widget.GetType().Name}");
        }
    }

    private static readonly Dictionary<Type, Action<GameObject>> sUIBuilders = new()
    {
        { typeof(Text), go => {
            var text = go.AddComponent<Text>();
            text.text = go.name;
            text.alignment = TextAnchor.MiddleCenter;
            text.fontSize = 24;
            text.color = Color.white;
            text.raycastTarget = false;
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200, 40);
        }},
        { typeof(Image), go => {
            var img = go.AddComponent<Image>();
            img.color = new Color(1, 1, 1, 0.5f);
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(100, 100);
        }},
        { typeof(Slider), go => {
            CreateSlider(go);
        }},
        { typeof(Button), go => {
            go.AddComponent<Image>();
            go.AddComponent<Button>();
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(160, 40);
        }},
        { typeof(Toggle), go => {
            go.AddComponent<Toggle>();
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(160, 30);
        }},
        { typeof(InputField), go => {
            go.AddComponent<Image>();
            go.AddComponent<InputField>();
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200, 40);
        }},
        { typeof(ScrollRect), go => {
            go.AddComponent<Image>();
            go.AddComponent<ScrollRect>();
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(300, 200);
        }},
    };

    private GameObject CreateChild(Transform parent, string childName, Type fieldType)
    {
        if (fieldType == typeof(GameObject))
        {
            return CreateRectChild(parent, childName);
        }

        if (typeof(Component).IsAssignableFrom(fieldType))
        {
            var go = CreateRectChild(parent, childName);

            if (sUIBuilders.TryGetValue(fieldType, out var builder))
            {
                builder(go);
            }
            else if (typeof(UIBehaviour).IsAssignableFrom(fieldType))
            {
                if (go.GetComponent(fieldType) == null)
                    go.AddComponent(fieldType);
            }

            return go;
        }

        return null;
    }

    private static GameObject CreateRectChild(Transform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(100, 30);
        return go;
    }

    private static void CreateSlider(GameObject go)
    {
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(200, 20);

        var bgGo = CreateRectChild(go.transform, "Background");
        var bgImg = bgGo.AddComponent<Image>();
        bgImg.color = new Color(0.2f, 0.2f, 0.2f, 1f);
        var bgRect = bgGo.GetComponent<RectTransform>();
        StretchFull(bgRect);

        var fillAreaGo = CreateRectChild(go.transform, "Fill Area");
        var fillAreaRect = fillAreaGo.GetComponent<RectTransform>();
        StretchFull(fillAreaRect);

        var fillGo = CreateRectChild(fillAreaGo.transform, "Fill");
        var fillImg = fillGo.AddComponent<Image>();
        fillImg.color = new Color(0.3f, 0.8f, 0.3f, 1f);
        var fillRect = fillGo.GetComponent<RectTransform>();
        StretchFull(fillRect);

        var slider = go.AddComponent<Slider>();
        slider.fillRect = fillRect;
        slider.targetGraphic = bgImg;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;
    }

    private static void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
