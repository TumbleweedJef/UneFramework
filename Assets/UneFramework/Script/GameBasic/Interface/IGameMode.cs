using System.Collections.Generic;
using UneFramework;
using UnityEngine;

public interface IGameMode
{
    IPlayerController PlayerController { get; }
    IGameState GameState { get; }
    IPlayerState PlayerState { get; }
    IHUD HUD { get; }

    /// <summary>
    /// 获取指定类型的 Mgr
    /// </summary>
    /// <typeparam name="T">指定的 Mgr 类型</typeparam>
    /// <returns>返回类型为 T 的 Mgr</returns>
    T GetMgr<T>() where T : class, IMgr;

    /// <summary>
    /// 获取指定类型的System
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    T GetSystem<T>() where T : class, ISystem;

    /// <summary>
    /// 创建默认角色
    /// </summary>
    /// <param name="trans"></param>
    /// <returns></returns>
    GameObject CreateDefPawnByTransform(Transform trans);

    /// <summary>
    /// 注册 Actor 到 GameMode 管理
    /// </summary>
    void RegisterActor(Actor actor);
    
    /// <summary>
    /// 删除Actor
    /// </summary>
    void KillActor(Actor actor);

    /// <summary>
    /// 根据组件类型查找所有持有该组件的 Actor
    /// </summary>
    IReadOnlyList<Actor> GetActorsWithComponent<T>() where T : class, IComponent;
}

