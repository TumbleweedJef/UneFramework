using System;
using System.Collections.Generic;
using UnityEngine;

namespace UneFramework
{
    /// <summary>
    /// 游戏模式
    /// </summary>
    public class GameMode : Singleton<GameMode>, IGameMode
    {
        [SerializeField] private GameModeSO GameModeData;

        private BasePlayerController mPlayerController;
        private BaseGameState mGameState;
        private BasePlayerState mPlayerState;
        private BaseHUD mHUD;

        public IPlayerController PlayerController
        {
            get
            {
                if (mPlayerController == null)
                {
                    Debug.LogWarning("BasePlayerController 未指定！", this);
                    return null;
                }
                return mPlayerController;
            }
        }

        public IGameState GameState
        {
            get
            {
                if (mGameState == null)
                {
                    Debug.LogWarning("BaseGameState 未指定！", this);
                    return null;
                }
                return mGameState;
            }
        }

        public IPlayerState PlayerState
        {
            get
            {
                if (mPlayerState == null)
                {
                    Debug.LogWarning("PlayerState 未指定！", this);
                    return null;
                }
                return mPlayerState;
            }
        }

        public IHUD HUD
        {
            get
            {
                if (mHUD == null)
                {
                    Debug.LogWarning("BaseHUD 未指定！", this);
                    return null;
                }
                return mHUD;
            }
        }


        //System，顾名思义 内部驱动一些游戏逻辑或驱动一些Actor
        public List<BaseSystem> SystemList = new List<BaseSystem>();

        // 保存所有的 Mgr 管理器旨在为游戏提供一些方便的功能 补完Unity的一些功能不足
        private List<IMgr> mMgrList = new List<IMgr>();
        private List<IActor> mActorList = new List<IActor>();

        #region Impl

        public static T GetMgrSafe<T>() where T : class, IMgr
        {
            return Instance.GetMgr<T>();
        }

        public static T GetSystemSafe<T>() where T : class, ISystem
        {
            return Instance.GetSystem<T>();
        }


        public T GetMgr<T>() where T : class, IMgr
        {
            foreach (var mgr in mMgrList)
            {
                if (mgr is T typedMgr)
                {
                    return typedMgr;
                }
            }
            throw new InvalidOperationException($"无法找到类型为 {typeof(T).Name} 的 Mgr");
        }


        public T GetSystem<T>() where T : class, ISystem
        {
            foreach (var system in SystemList)
            {
                if (system is T typedSystem)
                {
                    return typedSystem;
                }
            }
            throw new InvalidOperationException($"无法找到类型为 {typeof(T).Name} 的 System");
        }


        public GameObject CreateDefPawnByTransform(Transform trans)
        {
            if (GameModeData.defaultPawn)
            {
                GameObject go = GameObject.Instantiate(GameModeData.defaultPawn, trans.position, trans.rotation);
                go.name = "Player";
                return go;
            }
            else
            {
                Debug.LogWarning("DefaultPawn 未指定！", this);
                return null;
            }
        }

        #endregion

        /*时序
         * 加载所有的管理器
         * 构造游戏基础部分
         */

        private void Awake()
        {
            LoadDependentMgr();
            RegisterDependentMgr();

            ConstructBasic();
            ConstructSystem();

            CreateDefPawnByTransform(GameplayStatics.GetStartPoint());
        }

        private void Start()
        {
            SystemBeginPlay();

            GameState.StartGame();
        }

        private void FixedUpdate()
        {
            SystemList.ForEach(a => { a.Tick(Time.deltaTime); });
        }

        private void OnDestroy()
        {
            DestructionAllSystem();
            ReleaseBasic();
            DeserializeDependentFramework();
            Release();
        }

        /// <summary>
        /// 留给自定义的GameMode注册特定需要的Mgr
        /// </summary>
        protected virtual void RegisterDependentMgr()
        {

        }

        private void LoadDependentMgr()
        {
            mMgrList = new List<IMgr>
            {
                new ResMgr(),
                new AudioMgr(),
                new UIMgr()
            };

            foreach (var mgr in mMgrList)
            {
                mgr.Initialize();
            }
        }

        private void DeserializeDependentFramework()
        {
            foreach (var mgr in mMgrList)
            {
                mgr.Deserialize();
            }

            mMgrList.Clear();
            mMgrList = null;
        }

        protected virtual void SystemBeginPlay()
        {
            SystemList.ForEach(a => { a.BeginPlay(this); });
        }

        protected virtual void Release()
        {

        }

        private void ConstructBasic()
        {
            if (GameModeData == null)
            {
                Debug.LogWarning("[mGameMode]没有指定 GameModeData");
                return;
            }


            if (GameModeData.playerController)
            {
                GameObject.Instantiate(GameModeData.playerController, transform)
                    .TryGetComponent(out mPlayerController);
                mPlayerController?.SetGameMode(this);
            }

            if (GameModeData.gameState)
            {
                GameObject.Instantiate(GameModeData.gameState, transform)
                    .TryGetComponent(out mGameState);
                mGameState?.SetGameMode(this);
            }

            if (GameModeData.playerState)
            {
                GameObject.Instantiate(GameModeData.playerState, transform)
                    .TryGetComponent(out mPlayerState);
                mPlayerState?.SetGameMode(this);
            }

            if (GameModeData.HUD)
            {
                GameObject.Instantiate(GameModeData.HUD, transform)
                    .TryGetComponent(out mHUD);
                mHUD?.SetGameMode(this);
                mHUD?.InitHUD();
            }
        }

        private void ReleaseBasic()
        {
            mPlayerController = null;
            mGameState = null;
            mPlayerState = null;
        }

        public void ConstructSystem()
        {
            foreach (var system in SystemList)
            {
                system.Construct(this);
            }
        }

        private void DestructionAllSystem()
        {
            foreach (var system in SystemList)
            {
                system.Destruction(this);
            }

            SystemList.Clear();
        }
    }
}