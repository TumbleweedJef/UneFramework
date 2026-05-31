using UneFramework;
using UnityEngine;

public interface IActor
{
    Transform Transform { get; }
    ActorPresentation Presentation { get; }
    T GetComp<T>() where T : class, IComponent;
    T TryGetComp<T>() where T : class, IComponent;
    /// <summary>
    /// �������ӵ����
    /// </summary>
    /// <typeparam name="T"></typeparam>
    void AddComp<T>(bool isSingleton = false) where T : BaseComponent, new();

    /// <summary>
    /// һ����������������Զ�ע��
    /// </summary>
    /// <param name="component"></param>
    void RegisterComp(BaseComponent component);

    /// <summary>
    /// �Ƴ����
    /// </summary>
    /// <param name="component"></param>
    void RemoveComp<T>(bool isSingleton = false) where T : BaseComponent;

    bool IsLocal();
}