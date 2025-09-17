using UnityEngine;

public interface IPanel
{
    void Show();
    void Hide();
    GameObject gameObject { get; } // 继承 Unity 对象基础能力
}