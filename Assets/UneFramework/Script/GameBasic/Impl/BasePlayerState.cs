using UnityEngine;

namespace UneFramework
{
    public abstract class BasePlayerState : MonoBehaviour, IPlayerState
    {
        protected IGameMode GameMode { get; private set; }
        public virtual void SetGameMode(IGameMode gameMode)
        {
            this.GameMode = gameMode;
        }
    }
}

