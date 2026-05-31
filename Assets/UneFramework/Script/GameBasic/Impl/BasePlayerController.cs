using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UneFramework
{
    /// <summary>
    /// 玩家所有的输入控制都应写在这个脚本中
    /// 基于PlayerInput
    /// </summary>
    public abstract class BasePlayerController : MonoBehaviour, IPlayerController
    {
        protected IGameMode mGameMode { get; private set; }
        public virtual void SetGameMode(IGameMode gameMode)
        {
            this.mGameMode = gameMode;
        }

        private GameObject mPlayer;

        public GameObject GetPlayer()
        {
            return mPlayer;
        }

        public void SetPlayer(GameObject player)
        {
            this.mPlayer = player;
        }
    }
}