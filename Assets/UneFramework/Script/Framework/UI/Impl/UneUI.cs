using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UneFramework
{
    public abstract class UneUI : MonoBehaviour
    {
        private readonly Dictionary<string, UIBehaviour> mControlCache = new();
        private readonly List<BaseWidget> mChildWidgets = new();
        private CanvasGroup mCanvasGroup;

        private EUIVisibility mVisibility = EUIVisibility.Visible;
        public EUIVisibility Visibility => mVisibility;

        public bool IsConstructed { get; private set; }

        public RectTransform RectTransform => transform as RectTransform;

        public void Construct()
        {
            if (IsConstructed) return;
            IsConstructed = true;
            OnConstruct();
        }

        protected virtual void OnConstruct() { }

        protected virtual void OnDestruct() { }

        protected void AddListener<T>(Action<T> handler, EventPriority priority = EventPriority.Normal)
            where T : GameEvent
        {
            EventMgr.Instance.AddListener(this, handler, priority);
        }

        public void SetVisibility(EUIVisibility visibility)
        {
            if (mVisibility == visibility) return;
            mVisibility = visibility;
            ApplyVisibility();
        }

        public virtual void Show()
        {
            SetVisibility(EUIVisibility.Visible);
        }

        public virtual void Hide()
        {
            SetVisibility(EUIVisibility.Collapsed);
        }

        protected T GetControl<T>(string controlName) where T : UIBehaviour
        {
            string key = $"{typeof(T).Name}_{controlName}";
            if (mControlCache.TryGetValue(key, out var cached))
                return cached as T;

            var control = FindInChildren<T>(controlName);
            if (control != null)
                mControlCache[key] = control;
            return control;
        }

        protected T BindWidget<T>(string widgetName) where T : BaseWidget
        {
            var widget = GetComponentsInChildren<T>(true)
                .FirstOrDefault(w => w.gameObject.name == widgetName);

            if (widget == null)
            {
                Debug.LogWarning($"[UneUI] Widget '{widgetName}' ({typeof(T).Name}) not found on {gameObject.name}");
                return null;
            }

            widget.Initialize(this);
            if (!mChildWidgets.Contains(widget))
                mChildWidgets.Add(widget);
            return widget;
        }

        protected List<T> BindWidgets<T>() where T : BaseWidget
        {
            var widgets = GetComponentsInChildren<T>(true);
            var result = new List<T>(widgets.Length);
            foreach (var widget in widgets)
            {
                widget.Initialize(this);
                if (!mChildWidgets.Contains(widget))
                    mChildWidgets.Add(widget);
                result.Add(widget);
            }
            return result;
        }

        protected T GetWidget<T>() where T : BaseWidget
        {
            return mChildWidgets.OfType<T>().FirstOrDefault();
        }

        protected T GetWidget<T>(string widgetName) where T : BaseWidget
        {
            return mChildWidgets.OfType<T>().FirstOrDefault(w => w.gameObject.name == widgetName);
        }

        private CanvasGroup EnsureCanvasGroup()
        {
            if (mCanvasGroup == null)
            {
                mCanvasGroup = GetComponent<CanvasGroup>();
                if (mCanvasGroup == null)
                    mCanvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
            return mCanvasGroup;
        }

        private void ApplyVisibility()
        {
            var cg = EnsureCanvasGroup();

            switch (mVisibility)
            {
                case EUIVisibility.Visible:
                    gameObject.SetActive(true);
                    cg.alpha = 1f;
                    cg.interactable = true;
                    cg.blocksRaycasts = true;
                    break;

                case EUIVisibility.HitTestInvisible:
                    gameObject.SetActive(true);
                    cg.alpha = 1f;
                    cg.interactable = false;
                    cg.blocksRaycasts = false;
                    break;

                case EUIVisibility.SelfHitTestInvisible:
                    gameObject.SetActive(true);
                    cg.alpha = 1f;
                    cg.interactable = false;
                    cg.blocksRaycasts = true;
                    break;

                case EUIVisibility.Hidden:
                    gameObject.SetActive(true);
                    cg.alpha = 0f;
                    cg.interactable = false;
                    cg.blocksRaycasts = false;
                    break;

                case EUIVisibility.Collapsed:
                    gameObject.SetActive(false);
                    break;
            }
        }

        private T FindInChildren<T>(string controlName) where T : UIBehaviour
        {
            return FindInChildrenRecursive<T>(transform, controlName);
        }

        private T FindInChildrenRecursive<T>(Transform parent, string controlName) where T : UIBehaviour
        {
            for (int i = 0; i < parent.childCount; i++)
            {
                var child = parent.GetChild(i);
                if (child.name == controlName)
                {
                    var comp = child.GetComponent<T>();
                    if (comp != null) return comp;
                }

                var result = FindInChildrenRecursive<T>(child, controlName);
                if (result != null) return result;
            }
            return null;
        }

        protected virtual void OnDestroy()
        {
            EventMgr.Instance.RemoveAllListeners(this);
            foreach (var widget in mChildWidgets)
            {
                if (widget != null)
                    widget.OnOwnerDestruct();
            }
            mChildWidgets.Clear();
            mControlCache.Clear();
            OnDestruct();
        }
    }
}
