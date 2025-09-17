// ---------------------
// UI框架核心类
// ---------------------

using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace UneFramework
{
    public class UIMgr : IUIMgr
    {
        private Transform canvasRoot;
        private Dictionary<UILayer, Transform> layerDic;
        private Dictionary<string, IPanel> panelDic = new Dictionary<string, IPanel>();
        private IResMgr mResMgr;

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
            //TODO
        }

        private void CreateCanvasRoot()
        {
            if (canvasRoot == null)
            {
                canvasRoot = GameObject.Find("Canvas")?.transform;
                if (canvasRoot == null)
                {
                    canvasRoot = new GameObject("Canvas").transform;
                    Canvas canvas = canvasRoot.gameObject.AddComponent<Canvas>();
                    canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                    canvasRoot.gameObject.AddComponent<CanvasScaler>();
                    canvasRoot.gameObject.AddComponent<GraphicRaycaster>();
                }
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
                    layerDic.Add(layer, layerTrans);
                }
            }

            foreach (UILayer layer in System.Enum.GetValues(typeof(UILayer)))
            {
                string layerName = layer.ToString();
                Transform layerTrans = canvasRoot.Find(layerName);
            }
        }

        public T ShowPanel<T>(string panelName, UILayer layer = UILayer.Normal) where T : IPanel
        {
            if (panelDic.ContainsKey(panelName))
            {
                panelDic[panelName].Show();
                return (T)panelDic[panelName];
            }

            GameObject panelObj = Object.Instantiate(mResMgr.Load<GameObject>(mLoader, panelName), layerDic[layer]);
            panelObj.TryGetComponent(out T panel);
            if (panel != null)
            {
                panelDic.Add(panelName, panel);
                return panel;
            }
            else
            {
                Debug.LogError($"{panelObj.name} ShowPanel 出错啦！");
                return default(T);
            }
        }


        //TODO:这里要传入模块名字
        public T ShowPanel<T>(UILayer layer = UILayer.Normal) where T : IPanel
        {
            string panelName = typeof(T).Name;
            if (panelDic.ContainsKey(panelName))
            {
                panelDic[panelName].Show();
                return (T)panelDic[panelName];
            }

            GameObject panelObj = Object.Instantiate(mResMgr.Load<GameObject>(panelName), layerDic[layer]);
            panelObj.TryGetComponent(out T panel);
            if (panel != null)
            {
                panelDic.Add(panelName, panel);
                panel.Show();
                return panel;
            }
            else
            {
                Debug.LogError($"{panelObj.name} ShowPanel 出错啦！");
                return default(T);
            }
        }

        public void HidePanel(string panelName)
        {
            if (panelDic.ContainsKey(panelName))
            {
                panelDic[panelName].Hide();
            }
        }

        public void DestroyPanel(string panelName)
        {
            if (panelDic.ContainsKey(panelName))
            {
                GameObject.Destroy(panelDic[panelName].gameObject);
                panelDic.Remove(panelName);
            }
        }

        public void HidePanel(IPanel panel)
        {
            foreach (var kv in panelDic)
            {
                if (kv.Value == panel)
                {
                    panel.Hide(); // 调用面板的隐藏方法
                    break;
                }
            }
        }
    }

    // ---------------------
    // 事件系统扩展
    // ---------------------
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
        // 弹窗具体实现...
    }
}