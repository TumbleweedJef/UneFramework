using Sirenix.OdinInspector;
using Unity.VisualScripting;
using UnityEngine;

namespace UneFramework
{
    public abstract class BaseSystem : MonoBehaviour, ISerializer, ISystem
    {
        /// <summary>
        /// 数据模板，策划配置的
        /// </summary>
        [Header("是否依赖SO数据模板")] public bool RelyOnSO = false;/// 

        [ShowIf("RelyOnSO", true)] public ScriptableObject TempSO;

        protected IGameMode mGameMode;

        protected EventMgr mEventMgr;

        public void Construct(IGameMode gameMode)
        {
            mGameMode = gameMode;
            mEventMgr = EventMgr.Instance;

            if (TempSO != null)
            {
                Deserialize(TempSO);
            }

            OnConstruct();
            RegisterEvent();
        }

        /// <summary>
        /// 初始化组件前先序列化数据 只构造与自己相关的东西
        /// </summary>
        protected virtual void OnConstruct()
        {

        }

        protected virtual void RegisterEvent()
        {

        }

        public void BeginPlay(IGameMode gameMode)
        {
            Debug.Assert(mGameMode == gameMode);

            OnBeginPlay();
        }

        protected abstract void OnBeginPlay();

        public virtual void Tick(float deltaTime)
        {
        }

        public void Destruction(IGameMode gameMode)
        {
            Debug.Assert(mGameMode == gameMode);

            OnDestruction();
        }

        public virtual void OnDestruction()
        {

        }

        public virtual void Serialize(ScriptableObject scriptableObject)
        {
        }



        public virtual void Deserialize(ScriptableObject scriptableObject)
        {
        }


    }
}