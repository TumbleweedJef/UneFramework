using System;
using UnityEngine;

namespace UneFramework
{
    public abstract class BaseGameState : MonoBehaviour, IGameState
    {
        protected IGameMode mGameMode { get; private set; }
        public virtual void SetGameMode(IGameMode gameMode)
        {
            this.mGameMode = gameMode;
        }


        private GameStateType _currentGameState = GameStateType.None;
        public GameStateType CurrentGameState => _currentGameState;

        public event Action<GameStateType> OnGameStateChanged;

        public virtual void StartGame()
        {

        }

        public virtual void EnterGame()
        {

        }

        public virtual void PauseGame()
        {
            if (_currentGameState == GameStateType.Playing)
            {
                SetGameState(GameStateType.Paused);
                Time.timeScale = 0;
                Debug.Log("Game paused.");
            }
        }

        public virtual void ResumeGame()
        {
            if (_currentGameState == GameStateType.Paused)
            {
                SetGameState(GameStateType.Playing);
                Time.timeScale = 1;
                Debug.Log("Game resumed.");
            }
        }

        public virtual void GameOver()
        {
            SetGameState(GameStateType.GameOver);
        }


        private void SetGameState(GameStateType gameState)
        {
            _currentGameState = gameState;
            OnGameStateChanged?.Invoke(gameState);
        }

        private void OnDestroy()
        {

        }
    }
}