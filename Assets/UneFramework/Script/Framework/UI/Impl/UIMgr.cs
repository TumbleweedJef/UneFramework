using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace UneFramework
{
    public class UIMgr : IUIMgr
    {
        private Transform canvasRoot;
        private Dictionary<UILayer, Transform> layerDic;
        private Dictionary<string, IPanel> panelDic = new();
        private IResMgr mResMgr;
        private Text mTipsText;
        private TipsHideRunner mTipsHideRunner;
        private const float TipsDuration = 3f;

        private const string UIPath = "Assets/GameRes/UI";
        private const string UIExtension = ".prefab";
        private AssetLoader mLoader;

        public void Initialize()
        {
            mLoader = new AssetLoader
            {
                Path = UIPath,
                Extension = UIExtension
            };

            mResMgr = GameMode.Instance.GetMgr<ResMgr>();
            layerDic = new Dictionary<UILayer, Transform>();
            panelDic = new Dictionary<string, IPanel>();

            CreateCanvasRoot();
            CreateLayers();
        }

        public void Deserialize()
        {
        }

        private void CreateCanvasRoot()
        {
            if (canvasRoot != null) return;

            canvasRoot = GameObject.Find("UIRootCanvas")?.transform;
            if (canvasRoot == null)
            {
                canvasRoot = new GameObject("UIRootCanvas").transform;
                Canvas canvas = canvasRoot.gameObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasRoot.gameObject.AddComponent<CanvasScaler>();
                canvasRoot.gameObject.AddComponent<GraphicRaycaster>();
            }
        }

        private void CreateLayers()
        {
            foreach (UILayer layer in System.Enum.GetValues(typeof(UILayer)))
            {
                string layerName = layer.ToString();
                Transform layerTrans = canvasRoot.Find(layerName);
                if (layerTrans == null)
                {
                    GameObject go = new GameObject(layerName);
                    RectTransform rect = go.AddComponent<RectTransform>();
                    layerTrans = go.transform;
                    layerTrans.SetParent(canvasRoot);
                    layerTrans.localPosition = Vector3.zero;
                    layerTrans.localScale = Vector3.one;
                    rect.anchorMin = Vector2.zero;
                    rect.anchorMax = Vector2.one;
                    rect.offsetMin = Vector2.zero;
                    rect.offsetMax = Vector2.zero;
                }
                layerDic[layer] = layerTrans;
            }
        }

        public T ShowPanel<T>(string panelName, UILayer layer = UILayer.Normal) where T : IPanel
        {
            if (panelDic.TryGetValue(panelName, out var existing))
            {
                existing.Show();
                return (T)existing;
            }

            var panelObj = Object.Instantiate(mResMgr.Load<GameObject>(mLoader, panelName), layerDic[layer]);
            if (panelObj.TryGetComponent(out T panel))
            {
                InitPanel(panel);
                panelDic.Add(panelName, panel);
                return panel;
            }

            Debug.LogError($"[UIMgr] ShowPanel failed: {panelObj.name} does not have component {typeof(T).Name}");
            return default;
        }

        public T ShowPanel<T>(UILayer layer = UILayer.Normal) where T : IPanel
        {
            string panelName = typeof(T).Name;
            if (panelDic.TryGetValue(panelName, out var existing))
            {
                existing.Show();
                return (T)existing;
            }

            var panelObj = Object.Instantiate(mResMgr.Load<GameObject>(mLoader, panelName), layerDic[layer]);
            if (panelObj.TryGetComponent(out T panel))
            {
                InitPanel(panel);
                panel.Show();
                panelDic.Add(panelName, panel);
                return panel;
            }

            Debug.LogError($"[UIMgr] ShowPanel failed: {panelObj.name} does not have component {typeof(T).Name}");
            return default;
        }

        private void InitPanel(IPanel panel)
        {
            if (panel is UneUI uneUI)
                uneUI.Construct();
        }

        public void HidePanel(string panelName)
        {
            if (panelDic.TryGetValue(panelName, out var panel))
                panel.Hide();
        }

        public void HidePanel(IPanel panel)
        {
            panel?.Hide();
        }

        public void DestroyPanel(string panelName)
        {
            if (panelDic.TryGetValue(panelName, out var panel))
            {
                GameObject.Destroy(panel.gameObject);
                panelDic.Remove(panelName);
            }
        }

        public void ShowTips(string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            EnsureTipsText();
            if (mTipsText != null && mTipsHideRunner != null)
            {
                mTipsText.text = text;
                mTipsText.gameObject.SetActive(true);
                mTipsHideRunner.HideAfter(TipsDuration);
            }
        }

        private void EnsureTipsText()
        {
            if (mTipsText != null) return;
            if (canvasRoot == null || !layerDic.TryGetValue(UILayer.Tips, out var tipsLayer))
                return;

            var go = new GameObject("TipsText");
            go.transform.SetParent(tipsLayer, false);

            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);

            mTipsText = go.AddComponent<Text>();
            mTipsText.text = "";
            mTipsText.color = Color.white;
            mTipsText.fontSize = 28;
            mTipsText.alignment = TextAnchor.MiddleCenter;
            mTipsText.raycastTarget = false;
            var defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (defaultFont != null) mTipsText.font = defaultFont;
            mTipsText.gameObject.SetActive(false);

            mTipsHideRunner = go.AddComponent<TipsHideRunner>();
            mTipsHideRunner.Init(mTipsText);
        }
    }

    internal class TipsHideRunner : MonoBehaviour
    {
        private Text mText;
        private Coroutine mCoroutine;

        public void Init(Text text) => mText = text;

        public void HideAfter(float seconds)
        {
            if (mCoroutine != null) StopCoroutine(mCoroutine);
            mCoroutine = StartCoroutine(HideAfterRoutine(seconds));
        }

        private IEnumerator HideAfterRoutine(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            if (mText != null) mText.gameObject.SetActive(false);
            mCoroutine = null;
        }
    }

    public static class EventTriggerListener
    {
        public static void AddClick(GameObject go, UnityEngine.Events.UnityAction action)
        {
            Button btn = go.GetComponent<Button>();
            if (btn == null) btn = go.AddComponent<Button>();
            btn.onClick.AddListener(action);
        }
    }

    public class MessageBox : BasePanel
    {
        protected override void OnShow() { }
        protected override void OnHide() { }
    }
}
