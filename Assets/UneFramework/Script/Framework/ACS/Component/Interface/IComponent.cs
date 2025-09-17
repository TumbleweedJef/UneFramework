public interface IComponent
{
    /// <summary>
    /// 初始化组件 启动组件自身的生命周期 由Actor决定
    /// </summary>
    void Construct(IActor actor);

    void BeginPlay(IActor actor);

    void Destruction(IActor actor);

}