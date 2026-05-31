using System;
using UnityEngine;

namespace UneFramework
{
    public abstract class BaseSystem : MonoBehaviour, ISystem
    {
        protected IGameMode mGameMode;

        protected EventMgr mEventMgr;

        public void Construct(IGameMode gameMode)
        {
            mGameMode = gameMode;
            mEventMgr = EventMgr.Instance;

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
            mEventMgr.AddListener(this, handler, priority);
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

            mEventMgr.RemoveAllListeners(this);
            OnDestruction();
        }

        public virtual void OnDestruction()
        {
        }
    }
}
