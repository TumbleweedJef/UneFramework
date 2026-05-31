using System;
using UnityEngine;

namespace UneFramework
{
    public abstract class BaseComponent : MonoBehaviour, IComponent
    {
        protected IActor mOwnerActor;

        private void Start()
        {
            if (mOwnerActor != null) return;

            var actor = GetComponent<Actor>();
            if (actor != null)
            {
                mOwnerActor = actor;
                actor.RegisterComp(this);
            }
        }

        public void Construct(IActor actor)
        {
            mOwnerActor = actor;
            OnConstruct();
            RegisterEvent();
        }

        protected virtual void OnConstruct()
        {
        }

        protected virtual void RegisterEvent()
        {
        }

        protected void AddListener<T>(Action<T> handler, EventPriority priority = EventPriority.Normal)
            where T : GameEvent
        {
            EventMgr.Instance.AddListener(this, handler, priority);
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
            EventMgr.Instance.RemoveAllListeners(this);
            OnDestruction();
        }

        protected virtual void OnDestruction()
        {
        }
    }
}
