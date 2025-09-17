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
        protected IGameMode GameMode { get; private set; }
        public virtual void SetGameMode(IGameMode gameMode)
        {
            this.GameMode = gameMode;
        }

        private GameObject player;

        public GameObject GetPlayer()
        {
            return player;
        }

        public void SetPlayer(GameObject player)
        {
            this.player = player;
        }
    }
}