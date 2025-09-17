using UneFramework;
using UnityEngine;

public interface IActor
{
    Transform Transform { get; }
    T GetComp<T>() where T : class, IComponent;

    /// <summary>
    /// 主动添加的组件
    /// </summary>
    /// <typeparam name="T"></typeparam>
    void AddComp<T>(bool isSingleton = false) where T : BaseComponent, new();

    /// <summary>
    /// 一般用于依赖组件的自动注册
    /// </summary>
    /// <param name="component"></param>
    void RegisterComp(BaseComponent component);

    /// <summary>
    /// 移除组件
    /// </summary>
    /// <param name="component"></param>
    void RemoveComp<T>(bool isSingleton = false) where T : BaseComponent;
}