using System;
using UnityEngine;

namespace UneFramework
{
    public class BaseHUD : MonoBehaviour, IHUD
    {
        public IGameMode GameMode { get; private set; }
        public virtual void SetGameMode(IGameMode gameMode)
        {
            this.GameMode = gameMode;
        }

        [SerializeField] protected string StartPanel;
        [SerializeField] protected string ModuleName;


        public string UILoadPath { get; private set; }

        public virtual void InitHUD()
        {
            if (ModuleName != string.Empty)
            {
                UILoadPath = $"{ModuleName}/";
            }
            else
            {
                UILoadPath = "";
            }
           

            if (StartPanel == string.Empty)
                return;

            GameMode.GetMgr<UIMgr>().ShowPanel<BasePanel>($"{UILoadPath}{StartPanel}");
        }

        public BasePanel ShowPanel(string panel)
        {
            return GameMode.GetMgr<UIMgr>().ShowPanel<BasePanel>(panel);
        }


    }
}