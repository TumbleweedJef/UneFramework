using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

namespace UneFramework
{
    public enum EOwnerType
    {
        Local,
        Net,
        Npc,
        AI
    }

    public class Actor : MonoBehaviour, IActor
    {
        private static string sLocalUID = "local_player";
        private static int sAICounter;

        protected IGameMode mGameMode;
        protected EventMgr mEventMgr;

        [SerializeField] private EOwnerType ownerType = EOwnerType.Npc;
        [SerializeField] private string mOwnerUID;

        [SerializeField] private List<BaseComponent> componentList = new List<BaseComponent>();
        [SerializeField] private List<SubActor> subActorList = new List<SubActor>();

        [SerializeField] private ActorPresentation presentation;

        public EOwnerType OwnerType
        {
            get => ownerType;
            set => ownerType = value;
        }

        public string OwnerUID
        {
            get => mOwnerUID;
            set => mOwnerUID = value;
        }

        public bool IsHostile(Actor other)
        {
            if (other == null) return false;
            return ownerType != other.ownerType;
        }

        public static void SetLocalUID(string uid)
        {
            sLocalUID = uid;
        }

        public static string GetLocalUID() => sLocalUID;

        public Transform Transform => transform;
        public ActorPresentation Presentation => presentation;
        private bool mIsActive;

        public T GetComp<T>() where T : class, IComponent
        {
            foreach (var comp in componentList)
            {
                if (comp is T typedComp)
                {
                    return typedComp;
                }
            }

            throw new InvalidOperationException($"{gameObject.name}Can not find{typeof(T).Name}  ");
        }

        public T TryGetComp<T>() where T : class, IComponent
        {
            foreach (var comp in componentList)
            {
                if (comp is T typedComp)
                {
                    return typedComp;
                }
            }

            return null;
        }

        private void Awake()
        {
            Construct(GameMode.Instance);
            mGameMode.RegisterActor(this);
        }

        private void Start()
        {
            if (!mIsActive)
            {
                BeginPlay();
                mIsActive = true;
            }
        }

        private void Construct(IGameMode gameMode)
        {
            mGameMode = gameMode;
            mEventMgr = EventMgr.Instance;
            presentation = new ActorPresentation(gameObject, presentation?.Animator);

            if (string.IsNullOrEmpty(mOwnerUID))
                mOwnerUID = AllocateUID(ownerType);

            componentList.AddRange(GetComponents(typeof(BaseComponent)));
            componentList.ForEach(a => { a.Construct(this); });

            subActorList.AddRange(GetComponentsInChildren<SubActor>(true));
            subActorList.ForEach(sa => sa.Construct(this));

            RegisterEvent();
            OnConstruct();
        }

        private static string AllocateUID(EOwnerType type)
        {
            switch (type)
            {
                case EOwnerType.Local:
                case EOwnerType.Npc:
                    return sLocalUID;
                case EOwnerType.Net:
                    return $"net_{System.Guid.NewGuid():N}";
                case EOwnerType.AI:
                    return $"ai_{sAICounter++}";
                default:
                    return sLocalUID;
            }
        }

        protected virtual void RegisterEvent()
        {
        }

        protected virtual void OnConstruct()
        {
        }

        public void Destruction()
        {
            if (mIsActive)
            {
                if (this==null || this.gameObject == null)
                {
                    return;
                }
                var childActors = new List<Actor>();
                foreach (var a in GetComponentsInChildren<Actor>(true))
                {
                    if (a != this)
                        childActors.Add(a);
                }
                foreach (var child in childActors)
                {
                    if (child != null)
                        mGameMode.KillActor(child);
                }

                subActorList.ForEach(sa => sa.Destruction());
                componentList.ForEach(a => { a.Destruction(this); });
                OnDestruction();
                mIsActive = false;
                if (this != null && gameObject != null)
                {
                    Destroy(gameObject);
                }
            }
        }

        protected virtual void OnDestruction()
        {
        }

        public void BeginPlay()
        {
            componentList.ForEach(a => { a.BeginPlay(this); });
            subActorList.ForEach(sa => sa.BeginPlay());
            OnBeginPlay();
        }

        protected virtual void OnBeginPlay()
        {
        }

        public virtual void Tick(float deltaTime)
        {
            componentList.ForEach(a => { a.Tick(deltaTime); });
            subActorList.ForEach(sa => sa.Tick(deltaTime));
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

        public bool IsLocal()
        {
            return ownerType == EOwnerType.Local;
        }
    }
}