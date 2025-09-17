using Sirenix.OdinInspector;
using UnityEngine;

namespace UneFramework
{
    [RequireComponent(typeof(Actor))]
    public abstract class BaseComponent : MonoBehaviour, ISerializer, IComponent
    {
        /// <summary>
        /// 数据模板，策划配置的
        /// </summary>
        [Header("是否依赖SO数据")] public bool RelyOnSO = false;/// 

        [Header("数据模板"), ShowIf("RelyOnSO", true)] public ScriptableObject TempSO;

        [Header("是否有持久化数据"), ShowIf("RelyOnSO", true)] public bool HasPersiSO = false;

        [Header("持久化数据"), ShowIf("HasPersiSO", true)]
        public ScriptableObject PersiSO;

        protected IActor mOwnerActor;

        private void Start()
        {
            //TODO:这里时序可能会出问题 后续有待观察
            if (mOwnerActor == null)
            {
                mOwnerActor = GetComponent<Actor>();
                mOwnerActor.RegisterComp(this);
            }
        }

        public void Construct(IActor actor)
        {
            mOwnerActor = actor;

            if (HasPersiSO)
            {
                if (PersiSO != null)
                {
                    Deserialize(PersiSO);
                }
                else
                {
                    Debug.LogError("没有找到持久化数据");
                }
            }
            else
            {
                if (TempSO != null)
                {
                    Deserialize(TempSO);
                }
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

        public void BeginPlay(IActor actor)
        {
            Debug.Assert(mOwnerActor == actor);

            OnBeginPlay();
        }

        protected abstract void OnBeginPlay();

        public virtual void Tick(float deltaTime)
        {
        }

        public void Destruction(IActor actor)
        {
            Debug.Assert(mOwnerActor == actor);

            if (PersiSO != null)
            {
                Serialize(PersiSO);
            }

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