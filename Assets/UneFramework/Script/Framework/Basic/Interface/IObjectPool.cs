/// <summary>
/// 对象池接口
/// </summary>
/// <typeparam name="T">池中对象的类型</typeparam>
public interface IObjectPool<T> where T : class
{
    /// <summary>
    /// 当前池中的对象数量
    /// </summary>
    int Count { get; }

    /// <summary>
    /// 从对象池中获取一个对象
    /// </summary>
    /// <returns>获取的对象</returns>
    T Get();

    /// <summary>
    /// 将对象归还到对象池
    /// </summary>
    /// <param name="obj">归还的对象</param>
    void Release(T obj);

    /// <summary>
    /// 清空对象池
    /// </summary>
    void Clear();
}