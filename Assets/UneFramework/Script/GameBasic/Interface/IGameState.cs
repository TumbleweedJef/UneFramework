using System;


/// <summary>
/// 游戏状态枚举，表示游戏在不同阶段的状态。
/// </summary>
public enum GameStateType
{
    /// <summary>初始状态，未定义。</summary>
    None,

    /// <summary>开始菜单状态。</summary>
    StartMenu,

    /// <summary>游戏进行中状态。</summary>
    Playing,

    /// <summary>游戏暂停状态。</summary>
    Paused,

    /// <summary>游戏结束状态。</summary>
    GameOver
}

/// <summary>
/// 游戏状态管理接口，定义了游戏状态相关的功能。
/// </summary>
public interface IGameState
{
    /// <summary>
    /// 当前的游戏状态。
    /// </summary>
    GameStateType CurrentGameState { get; }

    /// <summary>
    /// 游戏状态变更事件，当状态变化时触发。
    /// </summary>
    event Action<GameStateType> OnGameStateChanged;

    /// <summary>
    /// 进入开始菜单。
    /// </summary>
    void StartGame();

    /// <summary>
    /// 进入游戏（加载游戏主场景）。
    /// </summary>
    void EnterGame();

    /// <summary>
    /// 暂停游戏。
    /// </summary>
    void PauseGame();

    /// <summary>
    /// 恢复游戏（从暂停状态恢复到进行状态）。
    /// </summary>
    void ResumeGame();

    /// <summary>
    /// 结束游戏（跳转到游戏结束场景）。
    /// </summary>
    void GameOver();
}
