
public interface IResMgr : IMgr
{
    T Load<T>(string path) where T : UnityEngine.Object;
    T Load<T>(AssetLoader loader, string path) where T : UnityEngine.Object;
}


// 资源项类
public class ResourceItem
{
    public UnityEngine.Object Resource { get; set; }
    public int RefCount { get; set; } // 引用计数
    public ResourceLoadType LoadType { get; set; }
}

public enum ResourceLoadType
{
    Addressables
}

/// <summary>
/// 加载器
/// </summary>
public class AssetLoader
{
    /// <summary>
    /// 资源路径
    /// </summary>
    public string Path { get; set; }
    /// <summary>
    /// 扩展名
    /// </summary>
    public string Extension { get; set; }
}
