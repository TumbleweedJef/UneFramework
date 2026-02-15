using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace UneFramework
{
    public class Actor : MonoBehaviour, IActor
    {
        protected IGameMode mGameMode;
        protected EventMgr mEventMgr;

        [SerializeField]
        private List<BaseComponent> componentList = new List<BaseComponent>();

        public Transform Transform => transform;

        public T GetComp<T>() where T : class, IComponent
        {
            foreach (var comp in componentList)
            {
                if (comp is T typedComp)
                {
                    return typedComp;
                }
            }
            throw new InvalidOperationException($"无法找到类型为 {typeof(T).Name} 的 Component");
        }

        private void Awake()
        {
            //这里要做一个改造 保证时序统一 ，先将自身注册到GameMode的待注册列表
            //由GameMode统一控制时序

            Construct(GameMode.Instance);
        }

        private void Start()
        {
            BeginPlay();
        }

        private void FixedUpdate()
        {
            Tick(Time.deltaTime);
        }

        private void OnDestroy()
        {
            Destruction();
        }

        private void Construct(IGameMode gameMode)
        {
            mGameMode = gameMode;
            mEventMgr = EventMgr.Instance;

            componentList.AddRange(GetComponents(typeof(BaseComponent)));
            componentList.ForEach(a => { a.Construct(this); });
            RegisterEvent();
            OnConstruct();
        }

        protected virtual void RegisterEvent()
        {

        }

        protected virtual void OnConstruct()
        {

        }

        private void Destruction()
        {
            componentList.ForEach(a => { a.Destruction(this); });
        }

        protected virtual void OnDestruction()
        {

        }
        private void BeginPlay()
        {
            componentList.ForEach(a => { a.BeginPlay(this); });
            OnBeginPlay();
        }

        protected virtual void OnBeginPlay()
        {

        }

        /// <summary>
        /// 原则上派生对象不要再这里写逻辑
        /// </summary>
        /// <param name="deltaTime"></param>
        protected virtual void Tick(float deltaTime)
        {
            componentList.ForEach(a => { a.Tick(deltaTime); });
        }

        protected void OnTick()
        {

        }


        /// <summary>
        /// Removes a component from the actor
        /// </summary>
        /// <param name="component">Component to remove</param>
        public void RemoveComp(BaseComponent component)
        {
            
        }

        public void AddComp<T>(bool isSingleton = false) where T : BaseComponent, new()
        {
            // 创建新的组件实例
            if (isSingleton)
            {
                if (transform.GetComponent<T>())
                {
                    return;
                }
            }

            T component = transform.AddComponent<T>();

            if (component == null)
            {
                throw new ArgumentNullException(nameof(component), "Component cannot be null");
            }

            if (!componentList.Contains(component))
            {
                componentList.Add(component);
                component.Construct(this);
                component.BeginPlay(this);
            }
        }

        public void RegisterComp(BaseComponent component)
        {
            if (!componentList.Contains(component))
            {
                componentList.Add(component);
                component.Construct(this);
                component.BeginPlay(this);
            }
        }

        public void RemoveComp<T>(bool isSingleton = false) where T : BaseComponent
        {
            T component = transform.GetComponent<T>();

            if (componentList.Contains(component))
            {
                componentList.Remove(component);
                component.Destruction(this);

                if (component != null)
                {
                    GameObject.Destroy(component);
                }

            }
        }
    }
}