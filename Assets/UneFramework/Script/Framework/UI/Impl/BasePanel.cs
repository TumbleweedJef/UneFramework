using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UneFramework
{
    /// <summary>
    /// 低性能 未来需要改造成MVC
    /// </summary>
    public abstract class BasePanel : Actor, IPanel
    {
        private Dictionary<string, List<UIBehaviour>> controlDic = new Dictionary<string, List<UIBehaviour>>();
        protected IUIMgr uiMgr { get; private set; }

        protected override void OnConstruct()
        {
            uiMgr = mGameMode.GetMgr<IUIMgr>();

            FindChildrenControl<Button>();
            FindChildrenControl<Image>();
            FindChildrenControl<Text>();
            FindChildrenControl<Toggle>();
            FindChildrenControl<Slider>();
            FindChildrenControl<ScrollRect>();
            FindChildrenControl<GridLayoutGroup>();
            FindChildrenControl<InputField>();
        }

        public virtual void Show() => gameObject.SetActive(true);
        public virtual void Hide() => gameObject.SetActive(false);

        protected T GetControl<T>(string name) where T : UIBehaviour
        {
            if (controlDic.ContainsKey(name))
            {
                foreach (var item in controlDic[name])
                {
                    if (item is T) return item as T;
                }
            }
            return null;
        }

        private void FindChildrenControl<T>() where T : UIBehaviour
        {
            T[] controls = GetComponentsInChildren<T>(true);
            foreach (var control in controls)
            {
                string objName = control.gameObject.name;
                if (controlDic.ContainsKey(objName))
                    controlDic[objName].Add(control);
                else
                    controlDic.Add(objName, new List<UIBehaviour>() { control });
            }
        }
    }
}